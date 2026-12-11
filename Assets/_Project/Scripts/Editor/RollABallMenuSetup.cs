using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace RollABall.EditorTools
{
    /// <summary>
    /// Homework 12：建立 MainMenu 場景、在既有 Main 場景加入 BACK TO MENU 按鈕，並設定 Build Profiles 的 Scene List。
    /// Main 場景只「就地新增」UIManager 與按鈕，不移動既有物件。
    /// 選單：Tools > Roll a Ball > Setup Main Menu；或 batchmode 以 -executeMethod 呼叫 SetupFromCommandLine。
    /// 需要先匯入 TMP Essential Resources（Window > TextMeshPro > Import TMP Essential Resources）。
    /// </summary>
    public static class RollABallMenuSetup
    {
        public const string MenuSceneName = "MainMenu";
        public const string GameSceneName = "Main";
        private const string MenuScenePath = "Assets/_Project/Scenes/" + MenuSceneName + ".unity";
        private const string GameScenePath = "Assets/_Project/Scenes/" + GameSceneName + ".unity";
        private const string BackButtonName = "BackToMenuButton";
        private const string UIManagerName = "UIManager";

        /// <summary>所有按鈕共用的大小與文字大小（Homework 13 統一介面）。</summary>
        internal static readonly Vector2 ButtonSize = new Vector2(360f, 90f);
        internal const float ButtonFontSize = 36f;
        internal const float ButtonSpacing = 30f;

        [MenuItem("Tools/Roll a Ball/Setup Main Menu")]
        public static void SetupMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScenePath) != null &&
                !EditorUtility.DisplayDialog("Setup Main Menu", "這會覆寫 " + MenuScenePath + "，確定？", "建立", "取消")) return;
            Setup();
        }

        public static void SetupFromCommandLine()
        {
            Setup();
            Debug.Log("[RollABallMenuSetup] Done: " + MenuScenePath + " / " + GameScenePath);
        }

        private static void Setup()
        {
            if (TMP_Settings.defaultFontAsset == null)
            {
                throw new System.Exception("找不到 TMP 預設字型，請先執行 Window > TextMeshPro > Import TMP Essential Resources。");
            }

            BuildMainMenuScene();
            AddBackButtonToGameScene();
            ConfigureBuildScenes();
            AssetDatabase.SaveAssets();
        }

        private static void BuildMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.12f, 0.16f, 0.24f);

            var canvas = CreateCanvas();

            var title = CreateTmpText(canvas.transform, "Title", "Roll a Ball", 140f);
            var titleRect = title.rectTransform;
            titleRect.anchorMin = titleRect.anchorMax = titleRect.pivot = new Vector2(0.5f, 0.5f);
            titleRect.anchoredPosition = new Vector2(0f, 180f);
            titleRect.sizeDelta = new Vector2(1200f, 200f);
            title.fontStyle = FontStyles.Bold;

            var navigation = CreateUIManager();

            var start = CreateTmpButton(canvas.transform, "StartGameButton", "START GAME",
                new Vector2(0.5f, 0.5f), new Vector2(0f, -80f), ButtonSize, ButtonFontSize);
            UnityEventTools.AddStringPersistentListener(start.onClick, navigation.GoToScene, GameSceneName);

            CreateEventSystem();

            EditorSceneManager.SaveScene(scene, MenuScenePath);
        }

        private static void AddBackButtonToGameScene()
        {
            var scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);

            var canvas = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(c => c.isRootCanvas);
            if (canvas == null) throw new System.Exception("Main 場景找不到 Canvas。");

            CreateBackToMenuUI(canvas.transform);

            if (Object.FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include) == null) CreateEventSystem();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        /// <summary>
        /// 在遊戲場景建立 UIManager（SceneNavigation）與右上角 BACK TO MENU 按鈕；重複執行會先移除舊的。
        /// RollABallSceneBuilder 重建 Main 場景時也會呼叫。
        /// </summary>
        public static SceneNavigation CreateBackToMenuUI(Transform canvas)
        {
            var oldButton = canvas.Find(BackButtonName);
            if (oldButton != null) Object.DestroyImmediate(oldButton.gameObject);
            var oldManager = GameObject.Find(UIManagerName);
            if (oldManager != null) Object.DestroyImmediate(oldManager);

            var navigation = CreateUIManager();
            var back = CreateTmpButton(canvas, BackButtonName, "BACK TO MENU",
                new Vector2(1f, 1f), new Vector2(-30f, -30f), ButtonSize, ButtonFontSize);

            // 遊戲用 WASD 移動；關閉 UI 導覽，避免按鈕被選取後被鍵盤導覽或 Submit 誤觸。
            back.navigation = new Navigation { mode = Navigation.Mode.None };
            UnityEventTools.AddStringPersistentListener(back.onClick, navigation.GoToScene, MenuSceneName);
            return navigation;
        }

        /// <summary>Scene List：MainMenu 第一個（若存在），接著 Main，其餘場景保留在後面。</summary>
        public static void ConfigureBuildScenes()
        {
            var ordered = new List<EditorBuildSettingsScene>();
            foreach (var path in new[] { MenuScenePath, GameScenePath })
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
                {
                    ordered.Add(new EditorBuildSettingsScene(path, true));
                }
            }

            ordered.AddRange(EditorBuildSettings.scenes.Where(s => ordered.All(o => o.path != s.path)));
            EditorBuildSettings.scenes = ordered.ToArray();
        }

        private static Canvas CreateCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            ConfigureCanvasScaler(go.GetComponent<CanvasScaler>());
            return canvas;
        }

        /// <summary>Scale With Screen Size、1920×1080、Match Width Or Height = 0.5（寬高各半）。</summary>
        internal static void ConfigureCanvasScaler(CanvasScaler scaler)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        internal static SceneNavigation CreateUIManager()
        {
            return new GameObject(UIManagerName).AddComponent<SceneNavigation>();
        }

        internal static void CreateEventSystem()
        {
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        internal static TextMeshProUGUI CreateTmpText(Transform parent, string name, string content, float size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<TextMeshProUGUI>();
            text.text = content;
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
            return text;
        }

        internal static Button CreateTmpButton(Transform parent, string name, string label,
            Vector2 anchor, Vector2 anchoredPosition, Vector2 size, float fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var image = go.GetComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.color = Color.white;

            var button = go.GetComponent<Button>();
            button.targetGraphic = image;

            var text = CreateTmpText(go.transform, "Text (TMP)", label, fontSize);
            text.color = new Color(0.12f, 0.16f, 0.24f);
            text.fontStyle = FontStyles.Bold;
            var textRect = text.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = textRect.offsetMax = Vector2.zero;

            return button;
        }
    }
}
