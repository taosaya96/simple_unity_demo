# 方块美术与特效

原创建模方向：午夜蓝底、薄荷绿/金色强调、七色晶面方块。保持棋盘和触控按钮清楚可读。

## 资源

| 文件（相对 Assets/Game/Res） | 规格 | 用途 |
| --- | --- | --- |
| Sprites/TetrisAuroraBackground.png | 512×1024 RGBA | 主菜单和游戏背景，边缘柔光 |
| Sprites/TetrisGlassPanel.png | 128×128 RGBA，九宫格 | 五个窗口的圆角晶面按钮 |
| Textures/TetrisCrystalTile.png | 128×128 RGBA | 棋盘、预览和菜单装饰共用的方块贴图 |
| Textures/TetrisCrystalNormal.png | 128×128，Normal Map，线性采样 | 原创倒角高度场导出的切线空间法线 |
| Textures/TetrisStarGlow.png | 128×128 RGBA | 落地星芒、硬降光迹、消行扫光/碎光 |
| Materials/TetrisBlockLit.mat | UI 专用受光材质 | 法线漫反射、Blinn 高光、环境光 |

来源：本项目原创、确定性几何绘制，无外部下载或第三方素材。绘制源保存在 `Assets/Editor/TetrisArtInstaller.cs`，静态 `Apply()` 可重建上述资源并更新既有五个 UI 预制体，保留 GUID、MASK 与节点绑定。不会添加专用菜单，也不会覆盖 Main 场景。

曾尝试图像生成服务，但服务拒绝该模型路由（403），没有使用生成图；最终全部资源由 Unity Texture2D 绘制并导出 PNG。

## 接入与边界

- 纹理与背景通过 UI 预制体引用，随 Main → YooAsset → TetrisGame 的既有依赖链加载。
- `TetrisBoardGraphic.blockTexture` 可替换方块美术；`TetrisBoardEffects.sparkleTexture` 可替换特效贴图。
- 特效位于 HUD 的 Content 内棋盘下，固定 192 个结构体槽位复用，不为每粒子生成 GameObject。
- 每次锁定仅发射一次：落地亮光与星芒；硬降增加短光迹；消行按压缩前行号播放扫光和彩色碎光。
- 特效不修改游戏规则、输入、窗口根或 MASK，不添加全屏闪烁或镜头震动。暂停停止特效计时，重开/关闭清理。
- 自动验证复用 `TetrisValidation.RunEditor()`，输出 `Docs/Tetris/validation.txt` 和截图（含 `08-clear-effects.png`）。未增加 Tests 或俄罗斯方块工具菜单。

PNG 不启用 mipmap，Clamp + Bilinear，保留透明通道；背景最大 1024。目标为当前普通竖屏与全面屏布局。编辑器验证不代表已完成安卓资源构建或真机性能测试。

## 方块法线与光照

- 棋盘、待出现预览、菜单装饰共用 `TetrisBlockLit.mat`，材质使用 `Assets/Game/Shaders/TetrisBlockLit.shader`。底色不再绘制固定方向高光，倒角由实际法线与光源计算。
- Overlay Canvas 不会自动接收内置 Forward 光照。游戏预制体内 `BlockLight` 是真实的 Unity Directional Light，`TetrisLighting` 将其方向、颜色、强度转换到 Canvas 空间供专用 Shader 使用。当前只桥接这一盏方向光，不支持点光/聚光、实时阴影或物理 PBR。
- 调整 `Assets/Game/Res/Prefabs/TetrisGame.prefab` 的 `BlockLight`：旋转控制受光方向，Light 的 Color/Intensity 控制颜色与亮度。运行时调整也会即时生效；保存默认效果请编辑预制体。
- `TetrisLighting.ambient` 控制基础环境亮度；材质的 Normal Strength、Glossiness、Specular Strength 分别控制凹凸、高光锐度与高光强度。
- Canvas 开启 TexCoord1。只有实心方块顶点标记为受光，棋盘网格、投影轮廓、文字、按钮与粒子保持自己的渲染方式；保留 uGUI Stencil、RectMask2D 裁切与透明度支持。
- 光照参数用该游戏专用的 Shader 全局变量传递，面向当前单游戏/单 Canvas，退出时解除渲染回调并清理参数。
- `TetrisArtInstaller.ApplyLighting()` 只更新方块底色/法线、材质、菜单/HUD 方块引用与游戏光源；`Apply()` 会一并执行该接入。不新增菜单。

## 验证记录（2026-12-06）

- Unity 2022.3.62f3 编译成功，新增代码无编译错误。
- 已执行 Apply 与 ApplyLighting，五张 PNG 和受光材质已导入，既有预制体已更新。
- 已执行 RunEditor：从 Main 初始化资源并加载游戏预制体；菜单、设置、暂停、重开、失败与场景重载通过。
- 硬降及四行消除发射粒子、消行原始行坐标、暂停冻结特效时钟、重开清理粒子、特效不接收射线检查通过。
- 实际截图人工检查：01-menu、03-game、08-clear-effects、07-game-tall；750×1334 / 1080×2340 的布局检查通过。
- 光照专项通过：Shader 编译、Normal Map 导入、旋转实际方向光（方块区域归一化 RGB 平均像素差 0.0227）、关闭法线（差 0.0112）、光强归零、普通 UI 不受光检查。参数与测试临时材质在 finally 中恢复，不修改材质资产默认值。
- 对比截图：09-light-left、10-light-right、11-normal-flat、12-light-off；已人工查看左右光照与关闭光源截图。
- 未进行 Android 导出或真机测试。控制台时间筛选未发现本次 Error，但日志接口返回 complete:false，不将其作为“全项目零错误”的证据。
