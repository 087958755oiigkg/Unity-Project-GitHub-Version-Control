# 專案現況

- 更新日期：2026-12-11。
- 本次任務：Homework 13 — 勝利面板、重新開始與介面完善。
- 分支：`main`；開始前與遠端同步於 `f9ba2c1`（Homework 12 主選單與場景切換）。
- 遠端網址：https://github.com/087958755oiigkg/Unity-Project-GitHub-Version-Control 。
- Unity 版本：`6000.3.17f1`。套件：`com.unity.inputsystem` 1.19.0、`com.unity.cinemachine` 3.1.7、`com.unity.ugui` 2.0.0（內含 TextMeshPro）；`activeInputHandler: 1`（Input System Package (New)）。本次未新增或升級套件。
- 場景名稱對照：作業的 `S0` = `MainMenu`，`S1` = `Main`。專案沒有 `S1Mgr.cs`，場景切換統一由 `SceneNavigation`（UIManager）處理。

## Homework 13 修改

| 檔案 | 目的 |
| --- | --- |
| `Assets/_Project/Scripts/Runtime/BallController.cs` | 新增 `isGameWon`，勝利事件 `WinGame()` 只執行一次：顯示 WinPanel、播放一次勝利音效。`winText` 改名為 `winPanel`（`FormerlySerializedAs` 保留舊指派）；新增 `winSound`。計分、收集音效與移動不變。 |
| `Assets/_Project/Scripts/Runtime/SceneNavigation.cs` | 新增 `RestartCurrentScene()`，以 `SceneManager.LoadScene()` 重新載入目前場景。 |
| `Assets/_Project/Audio/SFX/WinFanfare.wav` | 勝利音效（C–E–G–C 上行琶音，約 1.2 秒）。用程式自行合成，原創素材，無第三方授權問題。 |
| `Assets/_Project/Scenes/Main.unity` | 新增置中、預設隱藏的 `WinPanel`（TMP `YOU WIN!`、`RESTART`、`BACK TO MENU`）；移除舊的 legacy `WinText`；右上角 BACK TO MENU 改成統一尺寸；Canvas Scaler 的 Match 改為 0.5。 |
| `Assets/_Project/Scenes/MainMenu.unity` | START GAME 改成統一按鈕尺寸；Canvas Scaler 同上。 |
| `Assets/_Project/Scripts/Editor/RollABallWinPanelSetup.cs` | Editor 工具 `Tools > Roll a Ball > Setup Win Panel`：就地完成上面兩個場景的修改。 |
| `Assets/_Project/Scripts/Editor/RollABallMenuSetup.cs` | 共用按鈕規格（360×90、字級 36、間距 30）、Canvas Scaler 設定；UI 建立方法開放給其他工具使用。 |
| `Assets/_Project/Scripts/Editor/RollABallSceneBuilder.cs` | 重建 Main 場景時改建 WinPanel 並指派勝利音效（不再使用 `winText`）。 |

## Inspector 設定

- Player / BallController：`Win Panel` = Canvas/WinPanel；`Win Sound` = `WinFanfare.wav`；`Audio Source`、`Collect Sound`、`Score Text` 沿用。
- WinPanel：GameObject 預設停用（遊戲開始時隱藏），Anchor 與 Pivot 置中，大小 760×520，深色半透明背景。
- `WinPanel/RestartButton` → On Click()：UIManager → `SceneNavigation.RestartCurrentScene`。
- `WinPanel/BackToMenuButton` 與右上角 `BackToMenuButton` → On Click()：UIManager → `SceneNavigation.GoToScene("MainMenu")`。
- 每顆按鈕只在 Inspector 註冊一次 persistent listener，程式沒有另外 AddListener，因此不會重複註冊。按鈕 Navigation 皆為 None，避免 WASD 或 Submit 誤觸。
- Canvas Scaler（兩個場景）：Scale With Screen Size、1920×1080、Match Width Or Height、Match 0.5。ScoreText Anchor 在左上，BACK TO MENU 在右上，WinPanel 置中。
- Restart 後分數與收集物恢復：場景重新載入，`score`、`isGameWon` 與收集物都會重新建立，沒有 static 狀態。

## 驗證

- 套用方式：Unity Editor 開著此專案，因此由本人在 Editor 執行 `Tools > Roll a Ball > Setup Win Panel`。Editor.log 沒有編譯錯誤。
- 場景比對（與上一版 Commit 比較）：只移除 `WinText`，新增 `WinPanel`、`WinTitle`、`RestartButton`；21 個 3D Transform 的位置、旋轉、縮放全部相同；WinPanel `m_IsActive: 0`；BallController 的 `winPanel`、`winSound` 已指派；三顆按鈕的方法與參數正確。
- 解析度版面計算（Canvas Scaler 公式，Match 0.5）：1920×1080、1280×720（兩者邏輯畫布都是 1920×1080）、1280×1024、2560×1080、1024×768 都不會讓 HUD 左右重疊（需要 920 單位寬），WinPanel 也都完整落在畫布內。這是用公式算出來的，**不是實際畫面截圖**。
- Play Mode 與 Game 視窗切換解析度：**待 Editor 驗證**。

## 下一步（本人操作）

1. 從 MainMenu 進 Play Mode：收集全部 8 個 → 出現 YOU WIN!，勝利音效只播一次 → RESTART（Score 歸 0、收集物重新出現）→ BACK TO MENU。
2. 在 Game 視窗分別切換 1920×1080 與 1280×720，確認 UI 位置正常。
3. 錄 20～40 秒影片上傳 YouTube（公開或不公開列出），用無痕視窗確認可播放。
4. Commit：`feat: add win panel restart and UI polish`，Push 後到 GitHub 確認。

每次交接更新：任務、分支、commit、已完成、驗證證據、問題、下一步。不要在公開文件記錄秘密或個資。
