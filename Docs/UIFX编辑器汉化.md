# UIFX 编辑器中文标签

已将 UIFX 与 UIFX-TMP 编辑器的按钮、属性名称、常用枚举选项、菜单分类和常用提示接入集中中文词表。例如 Add UIFX → 添加 UIFX、Outline → 描边、Distance → 距离、Glow → 发光。

汉化范围只限 UIFX。Add uGUI 按钮、uGUI 原生组件/布局菜单及对应开关提示保留原文，不接入汉化适配器。

词表与显示适配器位于 Assets/3rd/ChocDino/UIFX/Editor/Scripts/Common/UIFXLocalization.cs。只修改编辑器显示，第三方命名空间、运行时组件、序列化字段名、菜单执行路径和枚举值保持原样。

普通枚举按原索引显示中文。Flags、多对象混合值和嵌套特殊属性沿用 Unity 原有绘制，避免改变编辑语义；没有词条的文本保留英文。后续需要补充标签时，在 Words 中新增对应项。

验证：UIFX Editor 与 UIFX TMP Editor 编译通过。已在当前 Unity 编辑器读取真实 Add UIFX 按钮与 Outline 的 Distance 标签，确认显示“添加 UIFX”和“距离”；菜单路径显示“特效/发光”。GUIContent 数组翻译不修改原始对象。Console 0 条 error，已刷新编辑器界面。

插件升级可能覆盖编辑器接入点，升级时需保留词表并合并 UIFXLocalization 的调用。
