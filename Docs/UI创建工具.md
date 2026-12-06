# 新建 UI 工具

入口：工具 → 新建 UI；项目工具窗口也有同名按钮。

1. 输入 UI 类名，例如 SettingsUI。名称同时用于脚本、类和预制体。
2. 选择代码目录和预制体目录。默认是 Assets/Game/Scripts/UI 与 Assets/Game/Res/UI。
3. 选择 Normal/Popup/Top 层级，并从 Content 窗口动画下拉框选择预置；默认无动画。
4. 点击“生成代码与预制体”，等待 Unity 编译。编译完成后自动创建预制体、挂好对应 UIView 子类，并选中预制体。

生成脚本使用 GameDemo 命名空间，包含 OnCreate、OnOpen、OnRefresh、OnClose 和统一内容刷新方法。根节点使用全屏拉伸 RectTransform，挂载 UIView 子类和 PrefabBinder。默认先生成 MASK（全屏 Image、黑色半透明、raycastTarget 开启、UIInputBlocker），再生成 Content。窗口内容放在 Content 内，遮罩保持在 Content 外；动画仅作用于 Content。UIManager 不会再额外生成遮罩。

节点绑定沿用 Arrow3DEarnCash 的 PrefabBinder，已适配为 GameDemo 公共代码和 UIView。默认注册 MASK_Image、Content_RecTrans，自动绑定当前脚本；生成的 OnCreate 调用 InitComponent 取得这些引用。选中根节点，在 PrefabBinder 检视面板点击“打开PrefabSlot编辑器”，或使用“工具 → UI管理 → 节点绑定”，登记其他节点/组件并更新绑定代码。按钮事件代码更新时保留已存在的方法体。

默认预制体目录在 YooAsset 当前采集根目录下，可按同名地址通过 UIManager.Instance.OpenAsync<SettingsUI>() 打开。选择其他目录时，需要自行设置资源采集规则。

工具不会覆盖已有脚本或预制体，会检查类名、同名类型、Editor 目录和独立程序集目录。播放模式下按钮显示为“退出播放模式并生成”，点击后自动停止播放并继续创建；编译期间会显示等待提示。

创建分两步执行：先写脚本，编译完成并取得实际类型后再保存预制体，避免生成 Missing Script。待处理记录按项目保存在 EditorPrefs，可跨脚本重载/编辑器重启继续。如果项目有编译错误，先修复，再点击“重试完成绑定”；也可取消待处理任务，已经生成的脚本会保留。

已在 Unity 2022.3.62f3 完整验证代码生成、两轮编译重载、预制体保存与脚本精确绑定，详见《UI创建工具验证结果.md》。

