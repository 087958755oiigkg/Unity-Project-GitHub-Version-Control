using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace RollABall.EditorTools
{
    /// <summary>
    /// Homework 13：在既有 Main 場景加入 WinPanel（YOU WIN! / RESTART / BACK TO MENU），
    /// 移除舊的 WinText，統一按鈕大小與 Canvas Scaler，並指派勝利音效。
    /// 只就地修改 UI 與 BallController 欄位，不移動場景中的遊戲物件。
    /// 選單：Tools > Roll a Ball > Setup Win Panel；或 batchmode 以 -executeMethod 呼叫 SetupFromCommandLine。
    /// </summary>
    public static class RollABallWinPanelSetup
    {
        private const string GameScenePath = "Assets/_Project/Scenes/Main.unity";
        private const string MenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string WinSoundPath = "Assets/_Project/Audio/SFX/WinFanfare.wav";
        private const string WinPanelName = "WinPanel";
        private const string OldWinTextName = "WinText";

        [MenuItem("Tools/Roll a Ball/Setup Win Panel")]
        public static void SetupMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Setup();
            EditorUtility.DisplayDialog("Setup Win Panel", "已完成並儲存 Main 與 MainMenu 場景。", "OK");
        }

        public static void SetupFromCommandLine()
        {
            Setup();
            Debug.Log("[RollABallWinPanelSetup] Done: " + GameScenePath + " / " + MenuScenePath);
        }

        private static void Setup()
        {
            if (TMP_Settings.defaultFontAsset == null)
            {
                throw new System.Exception("找不到 TMP 預設字型，請先執行 Window > TextMeshPro > Import TMP Essential Resources。");
            }

            SetupGameScene();
            PolishMenuScene();
            RollABallMenuSetup.ConfigureBuildScenes();
            AssetDatabase.SaveAssets();
        }

        private static void SetupGameScene()
        {
            var scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
            var canvas = FindRootCanvas();
            RollABallMenuSetup.ConfigureCanvasScaler(canvas.GetComponent<CanvasScaler>());

            // 重新建立右上角 BACK TO MENU（統一按鈕大小），並取得 UIManager 給 WinPanel 按鈕使用。
            var navigation = RollABallMenuSetup.CreateBackToMenuUI(canvas.transform);

            var oldWinText = canvas.transform.Find(OldWinTextName);
            if (oldWinText != null) Object.DestroyImmediate(oldWinText.gameObject);

            var winPanel = CreateWinPanel(canvas.transform, navigation);

            var ball = Object.FindFirstObjectByType<BallController>(FindObjectsInactive.Include);
            if (ball == null) throw new System.Exception("場景中找不到 BallController：" + GameScenePath);

            var winSound = AssetDatabase.LoadAssetAtPath<AudioClip>(WinSoundPath);
            if (winSound == null) Debug.LogWarning("[RollABallWinPanelSetup] 找不到勝利音效：" + WinSoundPath + "，請手動指派 Win Sound。");

            var so = new SerializedObject(ball);
            so.FindProperty("winPanel").objectReferenceValue = winPanel;
            if (winSound != null) so.FindProperty("winSound").objectReferenceValue = winSound;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void PolishMenuScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScenePath) == null) return;

            var scene = EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);
            var canvas = FindRootCanvas();
            RollABallMenuSetup.ConfigureCanvasScaler(canvas.GetComponent<CanvasScaler>());

            var start = canvas.transform.Find("StartGameButton") as RectTransform;
            if (start != null)
            {
                start.sizeDelta = RollABallMenuSetup.ButtonSize;
                var label = start.GetComponentInChildren<TextMeshProUGUI>(true);
                if (label != null) label.fontSize = RollABallMenuSetup.ButtonFontSize;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        /// <summary>
        /// 建立置中的 WinPanel（預設隱藏）：YOU WIN! 標題、RESTART、BACK TO MENU。
        /// 重複執行會先移除舊的 WinPanel。RollABallSceneBuilder 重建 Main 場景時也會呼叫。
        /// </summary>
        public static GameObject CreateWinPanel(Transform canvas, SceneNavigation navigation)
        {
            var old = canvas.Find(WinPanelName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var buttonSize = RollABallMenuSetup.ButtonSize;
            float spacing = RollABallMenuSetup.ButtonSpacing;

            var panel = new GameObject(WinPanelName, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvas, false);
            panel.transform.SetAsLastSibling();
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(760f, 520f);

            var image = panel.GetComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.color = new Color(0.08f, 0.1f, 0.16f, 0.9f);

            var title = RollABallMenuSetup.CreateTmpText(panel.transform, "WinTitle", "YOU WIN!", 120f);
            title.fontStyle = FontStyles.Bold;
            title.color = new Color(1f, 0.85f, 0.2f);
            var titleRect = title.rectTransform;
            titleRect.anchorMin = titleRect.anchorMax = titleRect.pivot = new Vector2(0.5f, 0.5f);
            titleRect.anchoredPosition = new Vector2(0f, 130f);
            titleRect.sizeDelta = new Vector2(700f, 160f);

            float restartY = -30f;
            float menuY = restartY - buttonSize.y - spacing;

            var restart = RollABallMenuSetup.CreateTmpButton(panel.transform, "RestartButton", "RESTART",
                new Vector2(0.5f, 0.5f), new Vector2(0f, restartY), buttonSize, RollABallMenuSetup.ButtonFontSize);
            restart.navigation = new Navigation { mode = Navigation.Mode.None };
            UnityEventTools.AddVoidPersistentListener(restart.onClick, navigation.RestartCurrentScene);

            var menu = RollABallMenuSetup.CreateTmpButton(panel.transform, "BackToMenuButton", "BACK TO MENU",
                new Vector2(0.5f, 0.5f), new Vector2(0f, menuY), buttonSize, RollABallMenuSetup.ButtonFontSize);
            menu.navigation = new Navigation { mode = Navigation.Mode.None };
            UnityEventTools.AddStringPersistentListener(menu.onClick, navigation.GoToScene, RollABallMenuSetup.MenuSceneName);

            panel.SetActive(false);
            return panel;
        }

        private static Canvas FindRootCanvas()
        {
            var canvas = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(c => c.isRootCanvas);
            if (canvas == null) throw new System.Exception("場景找不到 Canvas。");
            return canvas;
        }
    }
}
