# UI 创建工具验证

日期：2026-12-06。Unity 2022.3.62f3。

隔离 Unity 批处理工程中完成两轮实际代码生成与编译重载。分别生成默认目录的 Popup UI，以及自选目录、Top 层、带可选淡入淡出的 UI。

UI_CREATOR_CHECK_PASS: compile/reload, default/custom folders, namespace, UIView inheritance, persisted script binding, layers, optional fade, no masks, input validation, overwrite protection, clean scene.

验证：脚本命名空间 GameDemo、继承 UIView、MonoScript 精确绑定、保存后的预制体组件、层级、RectTransform 拉伸布局、可选淡入淡出、没有 Image/遮罩、非法名称与路径拦截、防覆盖、编辑场景未变脏。

使用短路径隔离工程验证，避免长临时项目路径下的脚本类型关联异常；当前用户工程的 UIView 脚本已通过编辑器工具确认能正确识别为 GameDemo.UIView。未向用户工程创建测试 UI 资产。

源码 SHA256：

- UICreationService.cs: 5D058D5629EA2B73D4AA8340C36774E4B5ED7F811301F18B26D70B726B95FFF4
- UICreationWindow.cs: 285D190C1CB4D7EFE5822D567D9A9848CC7A67E74B912F4EFC3BC8E0025E1D9F

## 播放模式按钮修复（2026-12-06）

实机编辑器状态确认：playing=true、compiling=false、名称和目录校验通过。旧窗口由于播放模式禁用按钮，却未提示原因。

修复：播放模式显示可点击的“退出播放模式并生成”，先保存请求，再退出播放，编辑模式下继续生成脚本和绑定预制体。编译期间显示明确等待原因。请求记录沿用 EditorPrefs，跨播放模式切换和脚本重载。

UI_CREATOR_PLAY_PASS: play request queued, play mode stopped, request survived reload, code compiled, prefab generated and bound in edit mode.
