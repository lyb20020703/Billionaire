# Colorful UI Progress Bar 使用说明

## 1. 使用素材

本次从 `Assets/Colorful_UI/colorful/sprites/slider/` 中选用了以下资源：

| 用途 | 原始素材路径 | Resources 路径 | 说明 |
| --- | --- | --- | --- |
| 进度条外框/底 | `Assets/Colorful_UI/colorful/sprites/slider/progress_bar (1).png` | `Assets/Resources/UI/Progress/progress-frame.png` | 卡通圆角横向条，作为统一边框与底框 |
| 消费进度填充 | `Assets/Colorful_UI/colorful/sprites/slider/pinkBarFill.png` | `Assets/Resources/UI/Progress/spend-fill.png` | 粉色高饱和填充，用于 Boss 消费进度 |
| 消费力 HP 填充 | `Assets/Colorful_UI/colorful/sprites/slider/blueBarFill.png` | `Assets/Resources/UI/Progress/power-fill.png` | 蓝色填充，用于玩家消费力 HP |

同目录还可替换为：

- `greenBarFill.png`
- `yellowBarFill.png`
- `purpleBarFill.png`

## 2. 应用位置

| UI | 对象/代码 | 使用素材 |
| --- | --- | --- |
| 战斗页面顶部消费进度条 | `UIManager.CreateStylizedProgressBar(..., "SpendProgressBar", "UI/Progress/spend-fill")` | `progress-frame.png` + `spend-fill.png` |
| 左下角玩家消费力 HP 条 | `UIManager.CreateStylizedProgressBar(..., "SpendPowerBar", "UI/Progress/power-fill")` | `progress-frame.png` + `power-fill.png` |

## 3. 9-slice 状态

当前 MVP 使用运行时 `Resources.Load` / `Texture2D` fallback 加载，并通过 `Image.Type.Filled` 控制填充。

暂未设置 Sprite Editor Border / 9-slice。素材本身是横向圆角条，当前尺寸拉伸幅度不大，视觉可接受。

如果后续要做更宽的条，建议在 Unity Sprite Editor 中给 `progress-frame.png` 设置左右圆角边框，再将 Frame 的 `Image.type` 改为 `Sliced`。

## 4. 后续替换方式

只换颜色：

1. 将新的填充图复制到 `Assets/Resources/UI/Progress/`。
2. 覆盖 `spend-fill.png` 或 `power-fill.png`。
3. 重新进入 Play 即可验证。

换整套进度条：

1. 替换 `progress-frame.png`。
2. 替换对应填充图。
3. 如新素材边距不同，调整 `UIManager.CreateStylizedProgressBar()` 中 `BarFill` 的 anchor 内边距。

## 5. 代码入口

新增组件：

- `Assets/Scripts/UI/StylizedProgressBar.cs`

主要负责：

- `SetValue(current, max)`
- 更新 `Image.fillAmount`
- Clamp 进度到 0-1
- 防止 `max <= 0` 异常

创建与绑定位置：

- `Assets/Scripts/Core/UIManager.cs`
  - `CreateStylizedProgressBar`
  - `UpdateBattleProgressVisual`
  - `RefreshBattleSpendPower`

所有进度条图片均设置 `raycastTarget = false`，不会拦截按钮点击、卡牌拖拽或 Tooltip。
