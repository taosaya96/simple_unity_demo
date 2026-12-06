# Content 窗口动画验证

日期：2026-12-06。Unity 2022.3.62f3。

UI_CONTENT_ANIM_PASS：全部预置、Content 原始状态恢复、动画反向连续性、根节点和遮罩不变、停用动画、缺失 Content 检查通过。

UI_CREATOR_PLAY_PASS: play request queued, play mode stopped, request survived reload, code compiled, prefab generated and bound in edit mode.

隔离 Unity 真实播放模式验证全部八种预置（含无动画）、非默认 Content 位置/缩放/透明度恢复、打开关闭中途反向的连续性、根节点位置/缩放/CanvasGroup 透明度及遮罩 Image 透明度保持不变、停用组件、缺少 Content 时不回退根节点。原 UI 管理自检也通过。

编辑器生成工具验证播放模式请求退出、脚本编译、预制体与脚本绑定、Content 自动生成与字段绑定、Content 上 CanvasGroup、根节点没有 CanvasGroup、FadeScale 预置保存。未修改用户现有预制体或场景。

验证源码 SHA256：

- UIFadeTransition.cs: E64ECC4F879456C6B1BDF19DEBC67F745A133C23A201C894C9EE47D9D69F1EAF
- UILayer.cs: 1D9B02C8E18B22137A36DEA02D24ECD545105346A83916E3A793336B490AF65C
- UIManager.cs: 9135742E740147C34BC69FCA833848C519D5241859A97C9DF84ACA4737B9023A
- UIRoot.cs: 5B793F5C9C14C392C840E88978F5E15E4F311697C647C260569B2D115D510F6A
- UITransition.cs: 8CFB77493DF89C7E87DBA92FC85CE0759D4E6D3B787CBD6781DB965061376CCB
- UIView.cs: E42B71D5970CFFDDD062A7CDED19C553B1AE9938D7474EBA92244AAB54B29FA2
- UIWindowAnimationPreset.cs: E013DF421B3A6263DCFF8874101F198B36C928A35E8765B581E85340C61BC969
- UIWindowTransition.cs: BB654DFCC9412930F96881D4ACD3714EDE03D10B4F63B6B0E4872BC80ACE94CD

## UIView 组件动画选择（2026-12-06）

新增 UIView 及其子类的 Inspector 动画面板；直接从 UI 脚本组件选择窗口预置、配置参数，自动复用/补齐过渡组件。

UI_VIEW_INSPECTOR_PASS: UIView subclass Inspector, scene presets, auto-add, no duplicate transition, None, persistent prefab save, Content/MASK preserved.

Unity 2022.3.62f3 隔离编辑器验证：自定义 Inspector 匹配 UIView 子类、场景对象选择预置、首次自动添加、重复选择不重复添加、无动画选项、持久化预制体保存、Content 与 MASK 保持不变。

UIViewInspector.cs SHA256: 
1E8423BF0CDD1964C3316D7BB460653732C91F35AE70FCFD83C1563D979DB71B
