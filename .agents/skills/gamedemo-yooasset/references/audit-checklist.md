# YooAsset 全链路检查清单

## 资源设置与分包

- 自动补齐清单按用户指定只有 UnitySkills、UIParticle、UniTask、YooAsset；同时检查 YooAsset scopedRegistries。TMP、uGUI、Newtonsoft.Json 等业务依赖仍可审查是否可用，但不自行扩展自动补齐白名单。声明存在不等于 UPM 已解析成功，不为了对齐基准自动升级或降级。
- UniTask 若已由 Assets/Plugins 提供，缺少 UPM 声明不算缺少运行能力。UPM 与内嵌副本并存时报告重复及 GUID 冲突，不自动删除任一份。
- 版本号来源的 YooAsset 需要可用的 scopedRegistry 覆盖；补齐时合并 OpenUPM scope，保留其他注册表和 manifest 未知字段。Git/file 来源不强加注册表。
- 核对真实版本、package 名、默认包设置和运行时引用一致；检查采集器路径与目录 GUID，而不是只看目录名称。
- 核对组是否启用、主资源是否进入采集结果，tag 是否满足按 tag 加载的调用。
- `AddressByFileName` 下跨目录的同名主资源可能冲突。按实际规则生成/查询地址，检查大小写、扩展名兼容设置和重命名后的调用；不要只查 prefab 文件名。
- 资源按类型置于 Res 下；检查生成器、导出器和测试是否仍指向已迁移的旧目录。迁移保留 GUID，并确认 prefab/font/material 等依赖仍能解析。
- 检查 shared shader/material/font/atlas 和跨 bundle 依赖。大目录分包、重复依赖、过大的字体包属于需数据支持的优化判断，不能仅凭目录名宣布有性能问题。
- Editor-only 工具、测试场景、无运行时用途的文件若被 CollectAll 收集，先确认采集结果及必要性；不擅自删除字体许可证或第三方声明。
- 不以更改采集范围、复制资源到 Resources、关闭地址检查来掩盖缺失问题。

## 初始化

- 主入口等待 `AssetManager.Init()`，未完成前不加载 UI、游戏 prefab 或播放需要 YooAsset 的音效。
- YooAssets driver、package 创建与默认包归属明确；相同初始化请求不重复创建 package 或并发执行初始化。
- 本项目顺序：初始化 package → 请求版本 → 更新清单 → 加载资源。逐阶段检查操作 Status、Error/LastError；清单成功前不能设置业务就绪。
- 编辑器使用模拟构建；播放器使用离线模式与已内置的同平台资源。检查宏分支实际编译路径，不只读 Editor 分支。
- Android 的 `AesFileEncryption` 与 `AesFileDecryption` 配对；iOS 的偏移服务配对。校对版本、报告里的加密类型和运行时服务，不记录密钥。
- 当前 Init 使用 `.Preserve()` 共享 UniTask。检查重复 await 是否仍符合该语义；若需求包含失败重试，检查是否永远复用失败 task，以及是否需要清理半初始化状态。没有重试需求时不要无证据改写整个启动系统。
- 场景退出取消业务等待，避免晚到结果实例化到已销毁节点；外部取消等待不代表底层 YooAsset 操作已停止，底层 handle 仍需有所有者处理。
- 不擅自引入联网下载。若用户明确要 Host 模式，另行核对远端版本、manifest、下载和错误恢复，不宣称本项目已有该能力。

## 加载与释放

- 业务调用公共 AssetManager，地址来自实际 package；类型参数加载 GameObject/AudioClip 等 Unity 资产，而不是 MonoBehaviour 脚本组件类型。
- 排查顺序：初始化与清单状态 → 正确包 → 地址与大小写 → 资源类型 → 依赖 → 生命周期。保留首个错误，避免后续 null 引用盖住根因。
- 当前 `LoadAsset<T>` 仅查缓存。需要真正加载时使用 `LoadAssetAsync<T>`，不要把缓存 miss 当作坏包。
- 检查并发同地址请求：只保留一个缓存 handle，多余成功 handle 释放；失败 handle 释放；缓存类型不符给出明确错误。
- handle 所有权明确，成功与失败路径都处理。AssetManager 缓存的 handle 不由随意的 UI/业务调用者释放。
- `ReleaseAll` 在消费者、UI 缓存和实例都结束使用之后调用。不能刚 Instantiate 就释放 prefab 的依赖包，也不能在界面仍显示时全量卸载。
- 音频异步完成晚于 Unload/复用时，generation 或其他失效机制防止旧结果写入；每个旧 handle 最终都能释放。
- UI 关闭时 pending load 失效，不晚到打开已关闭窗口；销毁和重新加载 Main 不遗留旧窗口或重复 EventSystem。
- 热更清单替换、package 销毁或全局 YooAssets.Destroy 是独立生命周期操作；没有相关需求不为了修复单个资源失误执行全局清空。

## 资源构建与内置

- 使用安装版本的 `YooAsset.Editor` 参数与构建入口；本项目是 `ScriptableBuildParameters` + `ScriptableBuildPipeline.Run`，不要假设示例里的工厂类在项目存在。
- 目标必须是 Android；报告中的 package、version、BuildTarget、AssetBundle 类型和加密服务与运行时一致。不能只靠目录叫 Android 判断平台。
- 构建报告非空，BundleInfos 有内容。版本文件、binary manifest、hash 文件、BuildinCatalog 和资源文件共同组成离线产物；不能只检查有个文件夹。
- 同一内置版本对应同一份构建报告；检查文件存在、非空且大小与报告一致。必要时进一步核对 manifest 与 bundle 哈希、catalog 内容和依赖，不能把大小一致说成内容校验通过。
- `YooAssetSettingsData` 生成文件名，`AssetBundleBuilderHelper` 取得内置根；尊重配置前缀，不硬编码另一套文件命名。
- 调用现有 `YooAssetPrebuildCheck.CheckCurrent()` 时说明范围：已覆盖两个已知输出根、版本/平台/加密与文件存在/大小；**未覆盖资源新鲜度、真实哈希、catalog 语义和真机加载**。
- 源资源或采集设置变动后，原报告不能证明新资源已打入包。发布/导出时使用现有工具重新构建；若仅审查旧包，明确报告其版本和时间。
- 只读检查不创建模拟构建来伪装 Android 产物，不复制其他平台包进 StreamingAssets。

## 安卓工程导出

- 复用 `工具 > 构建工程`。确认用户确实要求导出，以及表单里的包名、App 名、导出路径是本次目标；Icon 留空合法，使用 Unity 默认图标。
- 检查 Android Build Support、SDK、JDK；IL2CPP 时检查 NDK。环境缺失时报告具体缺项，不自行安装工具链或改机器设置。
- 当前导出要求独立空目录，拒绝项目根/上级、Assets/Packages/Library 等目录及 YooAsset 构建输出目录；不删除已有目录来绕过校验。
- 平台切换可能脚本重载；复用 pending 状态恢复机制，不能在每次重载时重复发起导出。
- 先构建并内置资源，构建后检查通过，再 BuildPlayer。场景只包含 Main，输出为 Android Gradle 工程，不是 APK/AAB。
- 成功必须结合 BuildReport.summary.result 与目标目录的 `settings.gradle`、`unityLibrary` 等实际文件；按钮返回 executed 只能说明菜单被调用。
- 资源构建成功不等于工程导出成功；工程导出成功不等于 Gradle 编译成功；编辑器 Play 通过不等于设备验证通过。

## 验证与报告

- 改配置路径：核对采集地址、GUID、依赖和生成工具，必要时在 Main 中加载受影响资源。
- 改初始化/加载：测试首次启动、重复请求、失败、离开场景和重新加载，以及取消后无晚到 UI；按实际变更选择，不机械跑所有测试。
- 改资源检查器：使用现有合成文件测试覆盖缺包、未内置、错平台、错版本、缺文件和大小不匹配；结果只能称检查器逻辑通过。
- 改导出器：运行导出自检及编译检查。没有执行实际导出时明确说明；不因缺少用户包名或 SDK 而擅自生成一个“测试正式工程”。
- 日志过滤本轮时间范围并保留完整性信息；历史错误与本轮新错误分开，不能清空日志来制造通过。
- 结论可使用“静态检查通过 / 检查器自检通过 / Editor 模拟运行通过 / Android 资源构建通过 / Gradle 工程导出通过 / 设备运行通过”，只列确有证据的层级。
