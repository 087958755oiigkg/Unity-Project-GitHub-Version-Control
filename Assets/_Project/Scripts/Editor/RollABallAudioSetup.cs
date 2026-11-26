using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RollABall.EditorTools
{
    /// <summary>
    /// Homework 11：在「現有」Main 場景加入收集音效設定，不重建場景、不移動物件。
    /// 1. 建立 PickUp Tag 並套用到所有 Pickup 物件。
    /// 2. 在 Player 加入 AudioSource（Play On Awake / Loop 關閉，Spatial Blend = 0）。
    /// 3. 將 AudioSource 與 CollectChime.wav 指派到 BallController。
    /// 選單：Tools > Roll a Ball > Setup Collect Audio；或 batchmode 以 -executeMethod 呼叫 SetupFromCommandLine。
    /// </summary>
    public static class RollABallAudioSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Main.unity";
        private const string ClipPath = "Assets/_Project/Audio/SFX/CollectChime.wav";
        public const string PickUpTag = "PickUp";

        [MenuItem("Tools/Roll a Ball/Setup Collect Audio")]
        public static void SetupMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Setup();
        }

        public static void SetupFromCommandLine()
        {
            Setup();
            Debug.Log("[RollABallAudioSetup] Done: " + ScenePath);
        }

        private static void Setup()
        {
            EnsureTag(PickUpTag);

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            foreach (var pickup in Object.FindObjectsByType<Pickup>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                pickup.gameObject.tag = PickUpTag;
            }

            var ball = Object.FindFirstObjectByType<BallController>(FindObjectsInactive.Include);
            if (ball == null) throw new System.Exception("場景中找不到 BallController：" + ScenePath);

            var source = ball.GetComponent<AudioSource>();
            if (source == null) source = ball.gameObject.AddComponent<AudioSource>();
            ConfigureAudioSource(source);

            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(ClipPath);
            if (clip == null) Debug.LogWarning("[RollABallAudioSetup] 找不到音效：" + ClipPath + "，請手動指派 Collect Sound。");

            var so = new SerializedObject(ball);
            so.FindProperty("audioSource").objectReferenceValue = source;
            if (clip != null) so.FindProperty("collectSound").objectReferenceValue = clip;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        public static void ConfigureAudioSource(AudioSource source)
        {
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            source.volume = 0.8f;
        }

        public static void EnsureTag(string tag)
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0) return;

            var tagManager = new SerializedObject(assets[0]);
            var tags = tagManager.FindProperty("tags");
            for (int i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
            }

            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
