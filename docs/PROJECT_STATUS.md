# 專案現況

- 更新日期：2026-11-26。
- 本次任務：Homework 11 — Roll a Ball 收集物音效（AudioSource + `PlayOneShot()`）。
- 分支：`main`；開始前已從遠端 fast-forward 同步到 `edcbcfe`（Cinemachine 攝影機與收集物位置調整）。
- 遠端網址：https://github.com/087958755oiigkg/Unity-Project-GitHub-Version-Control 。
- Unity 版本：`6000.3.17f1`。套件：`com.unity.inputsystem` 1.19.0、`com.unity.cinemachine` 3.1.7；`activeInputHandler: 1`（Input System Package (New)）。本次未變更套件或輸入設定。

## Homework 11 修改

| 檔案 | 目的 |
| --- | --- |
| `Assets/_Project/Scripts/Runtime/BallController.cs` | 新增 `audioSource`、`collectSound` 欄位；新增 `OnTriggerEnter()`，碰到 `PickUp` Tag 時先 `PlayOneShot()`，再停用收集物並計分，保留 Score 與 You Win。 |
| `Assets/_Project/Scripts/Runtime/Pickup.cs` | 只保留旋轉；碰撞判斷移到玩家，避免重複計分。 |
| `Assets/_Project/Audio/SFX/CollectChime.wav` | 收集音效（44.1kHz 16-bit 單聲道，約 0.35 秒）。以程式自行合成的兩音「叮」聲，原創素材，無第三方授權問題；可換成 Kenney / Pixabay 等合法素材。 |
| `Assets/_Project/Scripts/Editor/RollABallAudioSetup.cs` | Editor 工具 `Tools > Roll a Ball > Setup Collect Audio`：在現有 Main 場景就地加入 PickUp Tag、AudioSource 與指派，不重建場景、不移動物件。 |
| `Assets/_Project/Scripts/Editor/RollABallSceneBuilder.cs` | 重建場景時同樣加入 PickUp Tag 與 AudioSource，與上面設定一致。 |
| `ProjectSettings/TagManager.asset` | 新增 `PickUp` Tag（由 Editor 工具透過 Unity API 寫入）。 |
| `Assets/_Project/Scenes/Main.unity` | 8 個 Pickup 設為 `PickUp` Tag；Player 加入 AudioSource 並完成指派（由 Unity batchmode 執行工具產生）。 |

## Inspector 設定（Player）

- AudioSource：Play On Awake 關、Loop 關、Spatial Blend 0（2D）、Volume 0.8、AudioClip 留空（由 `PlayOneShot` 指定）。
- BallController：`Audio Source` = Player 的 AudioSource；`Collect Sound` = `CollectChime.wav`。任一欄位為空時不播放音效，但仍會計分。
- 收集物：Tag `PickUp`、BoxCollider 勾選 Is Trigger。
- AudioSource 放在一直存在的 Player 上，收集物被停用後聲音仍會播完。

## 驗證

- 編譯：Unity 6000.3.17f1 batchmode 執行 `RollABallAudioSetup.SetupFromCommandLine`，無編譯錯誤，結束碼 0。
- 場景檢查：YAML 確認 8 個 `PickUp` Tag、AudioSource 設定值與欄位指派正確，收集物位置沒有變動。
- Play Mode：**待 Editor 驗證**（AI 無法聽音效或操作 Play Mode）。請確認 WASD 移動、收集物消失、Score 增加、每次收集都有聲音。

## 下一步（本人操作）

1. 開 Unity，進 Play Mode 測試並錄 15～30 秒含遊戲聲音的影片，上傳 YouTube（公開或不公開列出），用無痕視窗確認可播放。
2. 用 Rider 檢查變更，Commit：`feat: add collectible sound effects`，Push 到 GitHub 並確認最新 Commit。
3. 繳交 Repository 網址與 YouTube 網址。

每次交接更新：任務、分支、commit、已完成、驗證證據、問題、下一步。不要在公開文件記錄秘密或個資。
