# 1151VR-HW8 貓咪跳雲朵 2D 物理遊戲

- **學號**：414262337
- **姓名**：徐宇駿
- **GitHub 連結**：https://github.com/yujyunhsu-ui/1151VR-HW8-414262337--
- **YouTube 展示影片**：https://youtu.be/7iCC2ZsETYA

## 專案簡介
使用 Unity 6 (URP 2D) 製作的 9:16 直式 2D 平台跳躍遊戲。玩家操控貓咪在雲朵階梯間向上跳躍，觸碰最高處的終點旗即可通關並切換至過關畫面。

## 操作方式
- **左右方向鍵（← / →）**：控制貓咪左右移動與翻轉面向，並依據移動速度調整走路動畫。
- **空白鍵（Space）**：向上跳躍（僅在落地時觸發，防止空中無限連跳）。
- **滑鼠左鍵（過關畫面）**：點擊畫面重新開始遊戲。

## 製作流程與功能實作
1. **環境與輸入設定**：建立 Unity 6 (URP 2D) 專案，將 Game 視窗設定為 9:16 直式比例，並於 `Project Settings > Player` 將 Active Input Handling 調整為 `Both`。
2. **素材匯入與場景配置**：將背景、貓咪三張走路圖、雲朵與終點旗匯入並調整 Sprite Mode（Single）與 Mesh Type（Full Rect），建立雲朵 Prefab 排列出上升階梯，於終點處擺放旗幟。
3. **物理碰撞與動畫**：
   - 貓咪加入 `Rigidbody 2D`（Dynamic、凍結 Z 軸旋轉）、`Box Collider 2D` 與 `Circle Collider 2D`，並製作 `Walk` 走路動畫。
   - 雲朵加入 `Rigidbody 2D`（Kinematic）與 `Box Collider 2D`；終點旗加入 `Box Collider 2D` 並勾選 `Is Trigger`。
4. **C# 腳本邏輯**：
   - `PlayerController.cs`：實作左右加速移動、單段跳躍、面向翻轉、動畫速度連動、掉落重置以及觸碰終點旗切換至 `ClearScene`。
   - `CameraController.cs`：使用 `Mathf.Lerp` 搭配高度記錄，讓鏡頭隨貓咪高度平滑向上延伸，並調整相機 `Size` 聚焦角色與前方平台。
   - `ClearDirector.cs`：於 `ClearScene` 偵測滑鼠左鍵點擊，切回 `GameScene` 重新遊玩。
5. **場景登錄**：於 `Build Profiles > Scene List` 登錄 `GameScene` 與 `ClearScene`，完成跨場景切換測試。

## 執行畫面截圖
<img width="1917" height="988" alt="image" src="https://github.com/user-attachments/assets/1d6be927-da63-48ae-aabd-f9f7c7a446e1" />
