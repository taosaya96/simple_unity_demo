# 项目约定

- 所有层级的 Docs 目录仅在本地保存文档、报告和截图，不纳入 Git，也不上传；已有跟踪应取消，保留本地文件。

目录、文件命名、代码归属、UI 制作和构建前，读取 `.agents/rules/project-conventions.mdc` 中的详细项目规则；修改约定时与本文件及相关 Skill 保持一致。

- 项目公共代码统一放在 Core，使用默认 Assembly-CSharp；不要为了 JSON、存档或数据模型另建独立 asmdef。第三方插件保留原有程序集结构。
- JSON 序列化、解析统一使用 GameDemo.JsonCore，业务层不直接调用 JsonConvert/JsonUtility。
- JSON 数据模型可以放在所属业务模块，不要求独立 Data 目录或继承基类。
- 模型标注 [JsonObject(MemberSerialization.OptIn)]，序列化成员显式标注 [JsonProperty("固定字段名")]，不保存的成员用 [JsonIgnore]。重命名 C# 成员时保留 JSON 字段名。
- 运行“工具/JSON与防混淆/检查数据模型”更新 Core/Protection/link.xml；构建前也会自动检查并按类型更新。不要整体保留或排除 Assembly-CSharp。
- link.xml 仅防裁剪。第三方混淆器接入后，按具体数据类型和序列化成员配置名称保护；支持标准 ObfuscationAttribute 的工具可对具体模型使用该标记。不要为此拆分独立程序集，也不要未经构建验证就宣称混淆安全。
- 修改 JSON 后运行“工具/JSON与防混淆/运行JSON自检”。

- 项目自有运行时与编辑器代码统一使用 namespace GameDemo，不创建其他业务命名空间。第三方插件保留原命名空间。
- 游戏业务代码放在 Assets/Game/Scripts/Game 下，按玩法建子目录；Core 只放通用框架代码。
- 游戏 UI 文本统一使用 TextMeshPro（TMP_Text / TextMeshProUGUI），不要使用 UnityEngine.UI.Text。中文字体与 TMP 字体资产随项目提供。
- 游戏入口只使用 Main 场景；具体游戏打成预制体，由 Main 在资源系统初始化后加载并实例化，不为游戏另建场景。
- Assets/Game/Res 下按资源类型分类（UI、Prefabs、Fonts、Audio 等），不在 Res 下为 Tetris 或其他玩法单独建总目录。资源迁移保留 GUID，并同步生成工具和路径引用。
- 检查或维护 YooAsset 的采集分包、初始化、加载释放、资源构建或安卓工程导出时，先读取项目 Skill：.agents/skills/gamedemo-yooasset/SKILL.md；按当前源码和实际验证证据执行。

- UI 遮罩由界面预制体自己制作，UIManager 不创建遮罩或自动背景点击阻挡层。UI 管理统一使用 Core/UI 中的 UIManager、UIView，动画由预制体可选的 UITransition 组件负责。
- 新建 UI 工具默认在预制体内生成 MASK（Image + UIInputBlocker）和 Content，MASK 放在 Content 前面的兄弟层级；UIManager 运行时仍不额外创建遮罩。节点绑定沿用 Arrow3DEarnCash 的 PrefabBinder 工具，统一适配 GameDemo.UIView。
- 窗口动画只能修改 UIView.Content 子节点，不得修改 UIView 根节点、遮罩或其他兄弟节点；缺少 Content 时跳过动画，不能回退到根节点。新建 UI 工具应自动生成并绑定 Content。
- 编辑器属性汉化只针对 UIFX，uGUI 按钮和原生组件/布局菜单保留原文。

