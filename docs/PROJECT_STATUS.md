# 專案現況

- 更新日期：2026-12-04。
- 本次任務：Homework 12 — Roll a Ball 主選單與場景切換（`SceneManager.LoadScene()`）。
- 分支：`main`；開始前與遠端同步於 `4f69419`（Homework 11 收集音效）。
- 遠端網址：https://github.com/087958755oiigkg/Unity-Project-GitHub-Version-Control 。
- Unity 版本：`6000.3.17f1`。套件：`com.unity.inputsystem` 1.19.0、`com.unity.cinemachine` 3.1.7、`com.unity.ugui` 2.0.0（Unity 6 內含 TextMeshPro）；`activeInputHandler: 1`（Input System Package (New)）。本次未新增或升級套件。

## Homework 12 修改

| 檔案 | 目的 |
| --- | --- |
| `Assets/_Project/Scripts/Runtime/SceneNavigation.cs` | `GoToScene(string sceneName)` 呼叫 `SceneManager.LoadScene()`，掛在各場景的 UIManager 上。 |
| `Assets/_Project/Scenes/MainMenu.unity` | 新主選單：Main Camera、Canvas、TMP 標題 `Roll a Ball`、`START GAME` 按鈕、UIManager、EventSystem（InputSystemUIInputModule）。 |
| `Assets/_Project/Scenes/Main.unity` | 遊戲場景就地新增 UIManager 與右上角 `BACK TO MENU` 按鈕；既有物件、位置與音效設定不變。 |
| `ProjectSettings/EditorBuildSettings.asset` | Build Profiles → Scene List：`MainMenu`（第 0 個）、`Main`（第 1 個），皆啟用。 |
| `Assets/_Project/Scripts/Editor/RollABallMenuSetup.cs` | Editor 工具 `Tools > Roll a Ball > Setup Main Menu`：建立 MainMenu、在 Main 加返回按鈕、設定 Scene List。 |
| `Assets/_Project/Scripts/Editor/RollABallSceneBuilder.cs` | 重建 Main 場景時也加入返回按鈕，並沿用同一套 Scene List 排序（MainMenu 優先）。 |
| `Assets/TextMesh Pro/` | Unity 官方 TMP Essential Resources（預設字型、Shader、TMP Settings），由 Unity 匯入 ugui 2.0.0 內附的 unitypackage 產生。TMP 依預設路徑與 Resources 讀取設定，因此保留在原位置、不移到 `Assets/ThirdParty`，也不手動修改。 |

## Inspector 設定

- 遊戲場景名稱是 `Main`（不是範例的 `S1`）。
- MainMenu / `StartGameButton` → On Click()：`UIManager` → `SceneNavigation.GoToScene`，參數 `Main`。
- Main / `BackToMenuButton` → On Click()：`UIManager` → `SceneNavigation.GoToScene`，參數 `MainMenu`。按鈕 Navigation 設為 None，避免被選取後讓鍵盤導覽或 Submit 誤觸。
- 兩個場景的 EventSystem 都使用 InputSystemUIInputModule（Default Actions），沒有舊 StandaloneInputModule。
- 重新進入遊戲時：BallController 的輸入在 OnEnable/OnDisable 成對訂閱與停用；分數與收集物數量在場景載入時重新計算，沒有跨場景的 static 狀態。

## 驗證

- Unity 6000.3.17f1 batchmode：匯入 TMP Essential Resources 與執行 `RollABallMenuSetup.SetupFromCommandLine`，皆結束碼 0，無編譯錯誤。
- YAML 檢查：Scene List 順序正確；兩顆按鈕的 persistent listener 與字串參數正確；TMP 文字都有字型；Main.unity 的 diff 只有新增、沒有刪除。
- Play Mode：**待 Editor 驗證**。請測 `MainMenu → START GAME → WASD 移動與收集 → BACK TO MENU → START GAME`。

## 下一步（本人操作）

1. 開啟 `MainMenu` 場景後進 Play Mode，完成上面的往返流程。
2. 錄 15～30 秒展示影片，上傳 YouTube（公開或不公開列出），用無痕視窗確認可播放。
3. Commit：`feat: add main menu and scene navigation`，Push 後到 GitHub 確認。

每次交接更新：任務、分支、commit、已完成、驗證證據、問題、下一步。不要在公開文件記錄秘密或個資。
