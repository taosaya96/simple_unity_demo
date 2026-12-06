# 项目入口与当前基线

所有路径相对 Unity 项目根目录。这里只给定位信息；执行时读文件的当前实现，不把本页当作永久固定配置。

## 包与采集

- `Assets/Editor/CorePackageChecker.cs`、`CorePackageCheckWindow.cs`：UnitySkills、UIParticle、UniTask、YooAsset 四包白名单，声明/解析/内嵌/重复检查，以及 scopedRegistries 展示与合并。保留其他包、现有版本和未知字段。
- `Assets/Editor/CorePackageChecks.cs`：内存清单自检；`Docs/Packages/README.md` 为操作与引导恢复说明。
- `Packages/manifest.json`、`Packages/packages-lock.json`：YooAsset/UniTask/JSON 实际版本与来源。
- `Assets/Resources/AssetBundleCollectorSetting.asset`：包、组、采集路径、寻址与分包规则。
- `Assets/Game/Res.meta`：采集器记录的目录 GUID 应与实际目录对应。
- `Library/PackageCache/com.tuyoogame.yooasset@*/`：已安装版本的运行时与 Editor API。升级到 3.x 时重新查 API，不能套用 2.x 的枚举、参数和文件格式。

当前采集基线：`DefaultPackage`，地址启用，`AddressByFileName`，`PackDirectory`，`CollectAll`，采集 `Assets/Game/Res`，组 `Game`，tag 为 `game`。这些是检查起点，不意味着不经分析就要把用户的新配置强改回来。

## 初始化与加载

- `Assets/Game/Scripts/Main.cs`：`gamePrefabAddress`，初始化资源、配置音效加载池、加载并实例化游戏预制体；销毁后取消等待。
- `Assets/Game/Scripts/Core/Assets/AssetInitializer.cs`：`PackageName`，模拟/离线模式，初始化、版本、清单，Android AES / iOS 偏移解密选择。
- `Assets/Game/Scripts/Core/Assets/AssetManager.cs`：初始化 UniTask 缓存、异步加载、按地址缓存 handle、并发请求合并后的重复 handle 释放、`ReleaseAll()`。
- `Assets/Game/Scripts/Core/AudioKit/Scripts/YooAssetLoader.cs`：音频 handle 所有权、异步 generation、Unload。
- `Assets/Game/Scripts/Core/UI/UIManager.cs`：按地址打开与直接 prefab 打开两种接口，UI 缓存及 pending load 失效。
- `Assets/Game/Scripts/Core/Assets/AssetDecryption/`：运行时解密与 `Editor` 下构建加密服务。不把代码中的密钥值复制到检查报告或 Skill。

当前 `AssetManager.LoadAsset<T>` **只读缓存**，不是同步磁盘加载 API。未先加载时返回 null 是现有语义。`LoadAssetAsync<T>` 会等待 Init，并检查失败、类型与销毁状态。

当前入口资源例子：

- `Assets/Scenes/Main.unity`：唯一游戏构建场景。
- `Assets/Game/Res/Prefabs/TetrisGame.prefab`：地址 `TetrisGame`，Main 动态实例化。
- `Assets/Game/Res/UI/`：各窗口 prefab。
- `Assets/Game/Res/Fonts/`：中文字体、SDF 资产与许可证。
- `Assets/Game/Res/Audio/`：音效，按钮使用地址 `click`。

## 构建与导出

- `Assets/Editor/AndroidProjectExportWindow.cs`：`工具 > 构建工程`，项目级表单保存，SDK 提示、Icon 可选、YooAsset 检查按钮。
- `Assets/Editor/AndroidProjectExporter.cs`：验证、异步切换 Android 后继续构建、应用配置、构建资源、复查、导出 Main 的 Gradle 工程。
- `Assets/Editor/YooAssetPrebuildCheck.cs`：`CheckCurrent()` 检查实际 Android 报告及内置文件；可单独调用，不要求 SDK 已配置。
- `Assets/Editor/AndroidProjectExportChecks.cs`：菜单自检，合成文件集只证明检查逻辑，不是真实资源构建。
- `Assets/Editor/TetrisValidation.cs`：Main 经 YooAsset 加载游戏与完整窗口操作的 Play 验证。
- `Docs/AndroidExport/README.md`：用户导出操作说明。
- `Docs/AndroidExport/validation.txt`、`Docs/Tetris/validation.txt`：以前的检查结果。检查时间和输入变化后不能拿旧报告当本次证据。

当前 Android 资源参数由 `CreateResourceParameters()` 产生：ScriptableBuildPipeline、AssetBundle、LZ4、AES、ClearAndCopyAll、VerifyBuildingResult。构建输出在 `Builds/YooAsset/Android/DefaultPackage/<版本>`；内置根使用 `AssetBundleBuilderHelper.GetStreamingAssetsRoot()` 配置，不在新工具中手拼一个不同路径。

构建前检查还查找 YooAsset 默认 `Bundles/Android/DefaultPackage/<版本>`。用户从其他自定义输出目录构建时，应核对真实目录；现有检查器找不到报告不等于全电脑没有产物，不要无边界扫描用户磁盘。

`UserSettings/AndroidProjectExport.asset` 保存导出表单和等待平台切换的状态。只读审查不编辑它，也不触发 pending 构建。
