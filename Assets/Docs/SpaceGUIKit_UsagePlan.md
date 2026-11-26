# Space Exploration GUI Kit 使用分析

## 1. 素材包目录结构

素材包根目录：`Assets/Space_Exploration_GUI_Kit`

主要文件夹：

| 文件夹 | 内容判断 | 当前项目相关性 |
|---|---|---|
| `Background_Images` | 星球/宇宙主题背景，含 small / medium / large / extra large | 可用于 StartScene、Story 背景、商店或结局背景 |
| `Button_Images` | 按钮 Sprite，按 Source / Highlighted / Pressed / Disabled 分状态，按尺寸和颜色分类 | 最适合第一阶段替换按钮 |
| `Containers` | 大面板、商店框、道具框、胜负框、设置框 | 适合 Panel、Popup、商店、结局卡片 |
| `Grid_Components` | 背包格子、选中框、锁定框、物品格 | 适合卡牌框、Buff 卡、结局收集卡片 |
| `Icons` | 彩色太空主题图标，64/128/256/512 多尺寸 | 可做状态栏、商店、Boss、奖励图标 |
| `Picto_Icons` | 单色图标，Dark_Purple / Light_Purple / White 三套颜色 | 适合按钮小图标、返回/跳过/商店/战斗符号 |
| `Prefabs` | 已配置好的 Button、Currency Bar、Slider、Menu Button 等 UI Prefab | 可直接参考结构，但当前运行时代码生成 UI，短期更适合拿 Sprite 用 |
| `Rank_System_Components` | 排行/名次组件、排名高亮框 | 可用于结局评级、成就/收集界面 |
| `Settings_&_Menu_Components` | 复选框、进度条、滚动条、短按钮、货币条、任务条 | 适合 Boss HP、消费力条、菜单按钮 |
| `Shop_Assets` | coin/gem 分级图片、sale banner | 适合欠条商店、金钱/欠条显示 |
| `Other_Images` | 星星、流星、云、阴影等装饰 | 适合少量点缀，不建议大面积使用 |
| `Fonts` | 素材包字体 | 可选，中文兼容性需另测 |
| `Scenes` / `Scripts` | 示例场景和演示脚本 | 当前不建议直接接入 MVP |

## 2. 可用 Button 资源

按钮资源非常完整，推荐优先使用 `Button_Images/Source_Image_Sprites` 的 Sprite，再按需配置 Highlight / Pressed / Disabled 状态。

| 资源路径 | 类型 | 视觉特点 | 是否适合 9-slice | 推荐用途 |
|---|---|---|---|---|
| `Assets/Space_Exploration_GUI_Kit/Button_Images/Source_Image_Sprites/large/large-blue-large.png` | Sprite | 蓝色科幻长按钮，边框明显，适合主操作 | 适合，但需设置 Sprite Editor Border | StartScene “新游戏”、战斗“开始消费” |
| `Assets/Space_Exploration_GUI_Kit/Button_Images/Source_Image_Sprites/large/large-yellow-large.png` | Sprite | 黄色高亮按钮，更强调奖励/确认 | 适合，但需设置 Border | 掷骰子、领取奖励、Buff 选择确认 |
| `Assets/Space_Exploration_GUI_Kit/Button_Images/Source_Image_Sprites/large/large-purple-large.png` | Sprite | 紫色科幻按钮，与现有暗色 UI 兼容 | 适合，但需设置 Border | 收集结局、欠条商店按钮 |
| `Assets/Space_Exploration_GUI_Kit/Button_Images/Source_Image_Sprites/large/large-pink-large.png` | Sprite | 粉色按钮，更接近猫猫/消费主题 | 适合，但需设置 Border | Story 跳过、Buff 三选一 |
| `Assets/Space_Exploration_GUI_Kit/Button_Images/Source_Image_Sprites/large/extra-long-blue-large.png` | Sprite | 更窄更长，适合横向菜单按钮 | 适合，但需设置 Border | StartScene 双按钮、商店商品按钮 |
| `Assets/Space_Exploration_GUI_Kit/Button_Images/Source_Image_Sprites/medium/medium-yellow-medium.png` | Sprite | 中等尺寸，适合紧凑操作 | 适合，但需设置 Border | 地图 DicePanel 内按钮 |
| `Assets/Space_Exploration_GUI_Kit/Button_Images/Source_Image_Sprites/small/short-purple-small.png` | Sprite | 小型短按钮 | 适合，但需设置 Border | Story 右上角“跳过”、返回按钮 |
| `Assets/Space_Exploration_GUI_Kit/Button_Images/Source_Image_Sprites/*/*-sparkle-*.png` | Sprite | 带闪光装饰，更强奖励感 | 不建议强拉伸，适合原比例或小范围缩放 | Buff 奖励、结局评级、领取按钮 |
| `Assets/Space_Exploration_GUI_Kit/Prefabs/Buttons_Simple/Large/Blue/Blue_Large_Button.prefab` | Prefab | 已配置 Button 组件和状态 | Prefab 内 Sprite 可 9-slice，但仍需 Border | 若后续改为 Prefab UI，可用于主按钮 |
| `Assets/Space_Exploration_GUI_Kit/Prefabs/Buttons_Simple/Large/Yellow/Large_Yellow_Large_Button.prefab` | Prefab | 黄色按钮 Prefab | 同上 | 掷骰子、确认、领取 |

按钮状态资源：

| 状态 | 文件夹 |
|---|---|
| 正常 | `Button_Images/Source_Image_Sprites` |
| 悬停 | `Button_Images/Highlighted_Sprite` |
| 按下 | `Button_Images/Pressed_Sprites` |
| 禁用 | `Button_Images/Disabled_Sprites` |

## 3. 可用 Panel / Window 资源

| 资源路径 | 类型 | 视觉特点 | 是否适合 9-slice | 推荐用途 |
|---|---|---|---|---|
| `Assets/Space_Exploration_GUI_Kit/Containers/Large/shop-container-large.png` | Sprite | 大型商店窗口，边框和内部区块明确 | 适合，但需设置 Border | 欠条商店主面板 |
| `Assets/Space_Exploration_GUI_Kit/Containers/Large/shop-item-container-large.png` | Sprite | 单个商品格，尺寸接近商品卡 | 不建议大幅拉伸；可轻微 9-slice | 欠条商店商品按钮/卡 |
| `Assets/Space_Exploration_GUI_Kit/Containers/Large/item-info-container-large.png` | Sprite | 信息框，适合说明文字 | 适合，但需设置 Border | TileInfoCard、Tooltip、剧情说明 |
| `Assets/Space_Exploration_GUI_Kit/Containers/Large/inventory-menu-container-large.png` | Sprite | 背包/卡槽感强 | 适合，但需设置 Border | 手牌区、战斗玩家区、卡牌收藏区 |
| `Assets/Space_Exploration_GUI_Kit/Containers/Large/victory-defeat-container-large.png` | Sprite | 胜负结算框 | 适合，但需设置 Border | 结局界面、战斗失败面板 |
| `Assets/Space_Exploration_GUI_Kit/Containers/Large/loot-found-container-large.png` | Sprite | 奖励弹窗风格 | 适合，但需设置 Border | Reward 格、Buff 三选一标题框 |
| `Assets/Space_Exploration_GUI_Kit/Containers/Large/pause-container-large.png` | Sprite | 通用弹窗框 | 适合，但需设置 Border | 随机事件面板、设置/提示 |
| `Assets/Space_Exploration_GUI_Kit/Grid_Components/Large/inventory-item-container copy-large.png` | Sprite | 单格框，适合卡片槽位 | 不建议过度拉伸 | 结局收集卡片、Buff 卡、卡牌框 |
| `Assets/Space_Exploration_GUI_Kit/Grid_Components/Large/selected-icon-container-large.png` | Sprite | 高亮选择框 | 不建议过度拉伸 | 当前格子、已选 Buff、选中卡牌 |
| `Assets/Space_Exploration_GUI_Kit/Rank_System_Components/Large/ranking-container-large.png` | Sprite | 排名/评级面板 | 适合轻微 9-slice | 结局评级卡 |

## 4. 可用 Progress Bar / Slider 资源

| 资源路径 | 类型 | 特点 | 推荐用途 |
|---|---|---|---|
| `Assets/Space_Exploration_GUI_Kit/Settings_&_Menu_Components/Large/level-bar-empty-large.png` | Sprite | 空进度条外框 | Boss HP 背景、消费力条背景 |
| `Assets/Space_Exploration_GUI_Kit/Settings_&_Menu_Components/Large/level-bar-full-large.png` | Sprite | 满进度条 | Boss HP Fill、消费力 Fill |
| `Assets/Space_Exploration_GUI_Kit/Settings_&_Menu_Components/Large/mission-bar-empty-large.png` | Sprite | 任务式进度条背景 | 地图 Day 目标/今日消费进度 |
| `Assets/Space_Exploration_GUI_Kit/Settings_&_Menu_Components/Large/mission-bar-full-large.png` | Sprite | 任务式进度条填充 | 今日消费进度、Boss HP |
| `Assets/Space_Exploration_GUI_Kit/Settings_&_Menu_Components/Large/mission-bar-completed-large.png` | Sprite | 完成态进度条 | 达标提示、Boss 已击败状态 |
| `Assets/Space_Exploration_GUI_Kit/Settings_&_Menu_Components/Large/sound-bar-container-large.png` | Sprite | 分段条容器 | 消费力分段、Boss 大招倒计时 |
| `Assets/Space_Exploration_GUI_Kit/Settings_&_Menu_Components/Large/sound-bar-fill-segment-large.png` | Sprite | 分段条填充 | 骰子数量、回合数、Buff 层数 |
| `Assets/Space_Exploration_GUI_Kit/Prefabs/UI_Elements/Large/Slider Bars/Progress_Slider_Large.prefab` | Prefab | 已配置 Slider | 后续如果改 Prefab UI，可参考其层级 |
| `Assets/Space_Exploration_GUI_Kit/Prefabs/UI_Elements/Large/Slider Bars/Experience_Points_Container_Large.prefab` | Prefab | 经验条/进度容器 | Boss HP / 消费进度 Prefab 参考 |

抽样尺寸：

| 资源 | 尺寸 |
|---|---|
| `large-blue-large.png` | 712 x 192 |
| `extra-long-blue-large.png` | 608 x 104 |
| `shop-container-large.png` | 1592 x 952 |
| `shop-item-container-large.png` | 400 x 440 |
| `level-bar-empty-large.png` | 416 x 76 |
| `level-bar-full-large.png` | 416 x 76 |

## 5. 可用 Icon 资源

| 当前用途 | 推荐资源 | 说明 |
|---|---|---|
| 金钱/资产 | `Assets/Space_Exploration_GUI_Kit/Icons/coin-128.png` 或 `Shop_Assets/coins-tier-2-large.png` | coin 更通用；coins-tier 更适合商店奖励 |
| 欠条/信用货币 | `Assets/Space_Exploration_GUI_Kit/Icons/gem-1-128.png` / `gem-2-128.png` | 可先把欠条表现为紫色宝石，后续再换正式 IOU 图标 |
| 消费力 | `Assets/Space_Exploration_GUI_Kit/Icons/heart-128.png` 或 `empty-heart-128.png` | 与 HP 语义最贴近 |
| 骰子 | 无直接 dice 图标；可用 `Picto_Icons/*/random-128.png` 若存在，或暂用 `Icons/cube` 类资源若后续发现 | 当前包不是桌游包，骰子图标不明显；建议后续自制 |
| Boss | `Assets/Space_Exploration_GUI_Kit/Icons/alien-128.png`、`black-hole-128.png`、`rocket-128.png` | 外星/黑洞/火箭适合 Boss 意图或火箭公司 |
| Buff | `Assets/Space_Exploration_GUI_Kit/Icons/crown-128.png`、`gift-128.png`、`gem-2-128.png` | 皇冠适合高级 Buff，礼物适合奖励 |
| 商店 | `Assets/Space_Exploration_GUI_Kit/Picto_Icons/White/buy-128.png` 或 `Icons/chest-1-128.png` | buy 是直接语义，chest 更偏奖励 |
| 返回 | `Assets/Space_Exploration_GUI_Kit/Picto_Icons/White/back-128.png` | 适合返回主页/返回地图 |
| 跳过/关闭 | `Assets/Space_Exploration_GUI_Kit/Picto_Icons/White/forward-128.png`、`cross-128.png` | 跳过用 forward，关闭用 cross |
| 地图 | `Assets/Space_Exploration_GUI_Kit/Icons/map-128.png` | 适合地图页标题或当前位置 |
| 战斗 | `Assets/Space_Exploration_GUI_Kit/Picto_Icons/White/battle-128.png` | 适合 Boss 战按钮或战斗标题 |
| 奖励 | `Assets/Space_Exploration_GUI_Kit/Icons/chest-1-128.png`、`gift-128.png` | Reward 格 |
| 结局/评级 | `Assets/Space_Exploration_GUI_Kit/Icons/crown-128.png`、`Rank_System_Components/*/ranking-1st-*.png` | 结局收集和评级页 |

## 6. 推荐替换方案

### StartScene

- “新游戏”：`Button_Images/Source_Image_Sprites/large/large-yellow-large.png` 或 `Prefabs/Buttons_Simple/Large/Yellow/Large_Yellow_Large_Button.prefab`
- “收集结局”：`Button_Images/Source_Image_Sprites/large/large-purple-large.png`
- 主背景可试：`Background_Images/large/home-background-large.png`
- 标题下装饰可少量用：`Other_Images/Large/sparkle-large.png`

### Story

- “跳过”：`Button_Images/Source_Image_Sprites/small/short-purple-small.png`，也可配 `Picto_Icons/White/forward-64.png`
- 对话框：`Containers/Large/item-info-container-large.png` 或 `Containers/Large/pause-container-large.png`
- 背景：`Background_Images/large/background-1-large.png`，后续替换视频时保留 StoryBackground 容器即可

### Map UI

- “掷骰子”：`Button_Images/Source_Image_Sprites/large/large-yellow-large.png`
- 顶部状态栏卡片：`Containers/Small/item-info-container-small.png` 或 `Settings_&_Menu_Components/Large/heart-gem-coin-bar-large.png`
- 当前格子卡片：`Containers/Large/item-info-container-large.png`
- 日志框：`Containers/Medium/inventory-menu-container-medium.png`
- 地图格/节点高亮：`Grid_Components/Large/selected-icon-container-large.png`

### Battle UI

- 玩家区：`Containers/Large/inventory-menu-container-large.png`
- Boss 区：`Containers/Large/item-info-container-large.png` 或 `victory-defeat-container-large.png`
- 手牌区：`Containers/Large/inventory-menu-container-large.png`
- 行动槽/道具槽：`Grid_Components/Large/inventory-item-container copy-large.png`
- “开始消费”：`Button_Images/Source_Image_Sprites/large/large-pink-large.png` 或 `large-yellow-large.png`
- Boss HP：`Settings_&_Menu_Components/Large/level-bar-empty-large.png` + `level-bar-full-large.png`
- 消费力：`mission-bar-empty-large.png` + `mission-bar-full-large.png`
- Boss 意图图标：`Picto_Icons/White/battle-128.png`、`Icons/black-hole-128.png`

### Shop / Buff / Ending

- 欠条商店主框：`Containers/Large/shop-container-large.png`
- 商店商品项：`Containers/Large/shop-item-container-large.png`
- 商店购买按钮：`Button_Images/Source_Image_Sprites/medium/medium-purple-medium.png` 或 `medium-yellow-medium.png`
- Buff 三选一：`Grid_Components/Large/selected-icon-container-large.png` + `Containers/Large/loot-found-container-large.png`
- 结局收集卡片：`Rank_System_Components/Large/ranking-container-large.png` 或 `Grid_Components/Large/inventory-item-container copy-large.png`
- 结局评级：`Rank_System_Components/Large/ranking-1st-large.png` / `ranking-highlight-large.png`

## 7. 需要注意的地方

- 风格偏科幻/太空，和当前“猫猫 + 败家 + 多巴胺消费”方向有一点冲突。建议优先使用按钮、框体、进度条这些中性 UI，不要一开始大量换背景和图标。
- 素材颜色以蓝、紫、黄、粉为主。蓝紫适合基础 UI，黄粉更接近消费/奖励氛围。
- 抽样检查 `.meta` 后，当前 Sprite 的 `spriteBorder` 都是 `{x:0,y:0,z:0,w:0}`。也就是说：它们虽然有边框视觉，但还没有配置 9-slice Border。
- 需要 9-slice 的资源包括按钮、container、bar 背景。建议在 Sprite Editor 中设置 Border 后再把 Image Type 改为 Sliced。
- 带 sparkle 的按钮不建议大幅拉伸，装饰会变形；更适合固定尺寸主按钮或奖励按钮。
- `shop-container-large.png` 这类大面板如果直接缩得很小，细节会糊；更适合商店/弹窗大容器。
- `shop-item-container-large.png` 适合商品卡，但 400 x 440 比例偏竖，不适合横向按钮。
- `level-bar-*` 和 `mission-bar-*` 是最适合立即替换进度条的资源，但 Fill 需要用 Image Filled 或裁剪方式处理。
- Icons 有大量太空语义，不一定都有当前游戏所需的“骰子/欠条/奶茶/购物”语义。骰子、欠条建议后续单独做更贴题的图标。
- Prefab 可作为参考，但当前项目 UI 多为运行时生成。第一阶段直接加载 Sprite 替换 Image 更稳。

## 8. 下一步建议

最小替换计划：

1. 第一阶段只替换 Button：
   - StartScene 新游戏/收集结局
   - Story 跳过
   - Map 掷骰子
   - Battle 开始消费
   - Shop/Buff 选择按钮
   - 优先使用 Source/Highlighted/Pressed/Disabled 四态 Sprite。

2. 第二阶段替换 Panel：
   - Map TopStatusBar、TileInfoCard、LogPanel
   - Battle PlayerPanel、BossPortraitPanel、HandPanel
   - Shop 主窗口和商品卡。

3. 第三阶段替换 Progress Bar：
   - Boss HP
   - 消费力
   - 今日消费目标
   - 使用 `level-bar-*` 或 `mission-bar-*`。

4. 第四阶段替换 Popup 和 Shop：
   - 欠条商店完整换成 `shop-container` + `shop-item-container`
   - Buff 三选一用 `loot-found-container`
   - 结局收集用 `ranking-container` 和 crown/ranking 图标。

推荐优先级：

1. 按钮：收益最大，改动最小。
2. 进度条：战斗反馈提升明显。
3. 商店/弹窗面板：能快速提升完整度。
4. 背景和大面积装饰：最后做，避免科幻风压过猫猫消费主题。
