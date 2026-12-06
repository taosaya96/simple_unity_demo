# 安卓工程导出

在 Unity 中打开「工具 > 构建工程」，或「工具 > 项目工具 > 构建工程 / 导出 Android」。

填写包名（例如 `com.company.blockgame`）、App 名称、独立的空导出目录，点击「构建资源并导出安卓工程」。Icon 可选，留空使用 Unity 默认图标，并清除上一次导出的自定义图标覆盖；选择图片时使用该自定义 Icon（须为正方形，建议 1024×1024）。输入按项目保存到 UserSettings，重新打开窗口后保留。

点击后会自动准备 Android 平台，并在脚本重载后继续导出；构建 YooAsset 的 Android DefaultPackage，使用现有 AES 加密并拷贝到配置的内置资源目录，再仅用 Main 场景导出 Gradle 工程。导出的文件夹可用 Android Studio 打开。

窗口检查 Android Build Support、SDK/JDK 路径；使用 IL2CPP 时还检查 NDK。缺失时先在 Unity Hub 安装对应模块，或在 Unity Preferences > External Tools 配置现有工具路径。导出路径必须为空，避免覆盖已经手动调整的 Android 工程。

「构建前检查（YooAsset）」检查 Android DefaultPackage 的构建报告、内置版本、AES 加密、清单、Catalog，以及各内置资源是否存在且大小与报告一致。支持本工具的 Builds/YooAsset 和 YooAsset 默认 Bundles 输出目录；编辑器模拟资源不会被当作 Android 资源。缺失时列出原因；通过时显示版本、文件数量和检查时间。该检查不判断源资产是否比产物更新，导出按钮始终重新构建资源并在构建后复查。

「工具 > 构建检查 > 安卓工程导出自检」检查输入规则、目录保护及 Main/YooAsset 构建参数，不会实际导出或更改应用信息。
