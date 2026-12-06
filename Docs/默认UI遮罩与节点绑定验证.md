# 默认遮罩与 PrefabBinder 验证

日期：2026-12-06。Unity 2022.3.62f3。

绑定工具迁自 game-unity-Arrow3DEarnCash/Arrow3DEarnCash/Assets/App/Scripts/Tool/PrefabBinder。保留命名绑定、节点编辑器、引用与按钮/Toggle/Slider 代码生成工作流，适配 GameDemo 命名空间、UIView、sealed 视图、OnCreate 初始化和编辑器引用条件编译。未迁入原游戏业务模块。

在隔离 Unity 工程中完成代码生成、编译和预制体绑定，随后添加按钮、重复生成代码并验证用户事件方法体保留。重新编译后进入真实播放模式，验证 MASK/Content/按钮引用、回调执行、窗口复用后没有重复监听，以及真实 EventSystem/GraphicRaycaster 射线被 MASK 拦截，关闭窗口后底层按钮恢复响应。

UI_BINDER_MASK_PASS: generated MASK/blocker/Content, Arrow PrefabBinder references, sealed UIView code generation, user event preservation, compiled generated bindings, runtime callbacks, no duplicate events, actual raycast blocking and restoration after close.

隔离工程的音效播放使用测试替身，本次未重复验证真实音效或 YooAsset I/O。UIInputBlocker 处理 UGUI 事件，不拦截玩法代码自行读取的原始 Input/物理射线。

源码 SHA256：

- PrefabBinderCodeGenerator.cs: 946C6BAD76E0C86515E7B4559CD9874F1CBB37A64A81124856ED9CB2C40802A0
- PrefabBinderEditor.cs: 00D4BE7D940DEC69CC2691FCEEFDE03D2037B4E304B0014CFC64792FCE6A99C5
- PrefabBinderInspector.cs: 31F590106E3F30D526652A7A374068155A5867CE14AA61725D9B264B9EF34188
- IPrefabBinderCodeFile.cs: E2B6A9BC110152459C136223A7E95BDE967891C5D7053F3B22A1E0A4962272E4
- MonoBinderCodeFile.cs: 57FB09D89975922C97265FB09FB5E85A3B4DE2D3A027AAE1D58403E283B7E82F
- UIPrefabBinderCodeFile.cs: 281ED6E646FDEFF75C8639206931D56154E68EB66D5D47A5D027A135204491D4
- PrefabBinder.cs: 78BA7F419957596657EB52C48C2C6CA51DED50C8F29ED9DBCF134D4EA79BE25A
- UIInputBlocker.cs: F8CE2B26DD2EFB3B056981D6C64081739EAD3E3B0CBD0A34F2A727CE33F66D54
- UICreationService.cs: 3AA0C0174F222BB2F5CB3AB470EAD7D0C2BFFFC196DDF4E12B20EEC05FD15E47
