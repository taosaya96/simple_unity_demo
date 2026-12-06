# 方块不打烊

打开 `Assets/Scenes/Main.unity`，点击 Unity 的 Play 即可运行。构建入口只有 Main 场景，屏幕方向为竖屏。

Main 在 AssetManager 初始化后，通过 YooAsset 加载地址 `TetrisGame`，并将 `Assets/Game/Res/Prefabs/TetrisGame.prefab` 实例化到 Main 节点下。游戏控制器、UIRoot、EventSystem 和窗口引用都封装在该预制体内；Main 场景不预放游戏实例。Res 下按资源类型分类，不为玩法单独建总目录。

玩法代码位于 `Assets/Game/Scripts/Game/Tetris`，命名空间统一为 `GameDemo`。所有界面文字使用 TextMeshProUGUI，绑定与更新通过 TMP_Text，随项目提供中文 SDF 字体。

## 玩法

- 10×20 棋盘、七袋随机方块，显示接下来三个方块与落点轮廓。
- 填满整行即可消除。每消除 10 行提升一级，落块逐渐加快。
- 单次消除 1/2/3/4 行分别获得 100/300/500/800 × 当前等级分；软降每格 1 分，硬降每格 2 分。
- 落地有 0.45 秒调整时间，每块最多重置 15 次。支持基础墙踢旋转。
- 没有胜利条件或通关界面；堆顶时失败，可以一直挑战最高分。

## 操作

手机：左右按钮支持长按；旋转按钮顺时针旋转；下箭头长按软降；「一键落下」立即锁定方块。

键盘：← / → 或 A / D 移动；↑ / X 顺时针旋转；Z 逆时针旋转；↓ / S 软降；空格硬降；Esc 暂停、继续或关闭设置。

## 窗口与设置

主菜单、游戏 HUD、设置、暂停、失败共五个 UIView 预制体，位于 `Assets/Game/Res/UI`，使用现有 UIManager 和 PrefabBinder。遮罩在各预制体内，动画只作用于 Content。UI 按安全区域适配，并在 750×1334、1080×2340 两种竖屏尺寸进行截图检查。

设置支持音效开关、音量和落点预览。最高分及设置通过现有存档工具保存。切换后台或失去窗口焦点会自动暂停。

编辑器使用现有 YooAsset 模拟模式直接运行，播放器沿用项目的离线资源包流程。窗口使用框架 UIManager，点击音效使用 Main 配置的 YooAsset 音效加载器；游戏不再替换公共加载器。离开游戏时清理相关窗口。

游戏专用的工具菜单已移除。内部仍保留 `TetrisProjectBuilder.Build()`、`TetrisValidation.ModelChecks()` 和 `TetrisValidation.RunEditor()`，供明确需要时调用；生成方法会覆盖示例资产，完整验证会进入 Play。常规启动只需打开 Main 场景运行。

中文字体随项目附带，字体许可证和来源说明位于 `Assets/Game/Res/Fonts`。
