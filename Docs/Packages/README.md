# 包配置检查与补齐

打开「工具 > 包配置检查与补齐」。项目工具和构建工程窗口也有入口。

按用户指定，只自动补齐以下四个包：

- UnitySkills：`com.besty.unity-skills` / `https://github.com/Besty0728/Unity-Skills.git?path=/SkillsForUnity`。
- UIParticle：`com.coffee.ui-particle` / `https://github.com/mob-sakai/ParticleEffectForUGUI.git`。
- UniTask：缺失时添加当前项目使用的 Git 来源；若 `Assets/Plugins/UniTask` 已内嵌安装，则不再添加 UPM。
- YooAsset：缺失时添加 `com.tuyoogame.yooasset` / `2.3.19`。

窗口区分缺失、已声明、已解析、内嵌安装和重复安装。已有版本或 Git 来源不同于基准时保留原值；TMP、uGUI、Newtonsoft.Json 和其他已有依赖不删除、不覆盖，也不纳入本次自动补齐白名单。不自动删除重复的 UniTask。

窗口单独展示 YooAsset 的 `scopedRegistries` URL 与 scopes。版本号来源缺少注册表时，补齐 `https://package.openupm.com` 和 scope `com.tuyoogame.yooasset`；已有 OpenUPM 注册表则合并 scope，其他注册表和 scopes 保留。Git/file 来源不强加注册表。

点击「添加缺失包 / scopedRegistries 并解析」才修改配置：只追加缺失依赖和必要的 YooAsset OpenUPM scope，保留现有注册表、其他依赖和未知字段；写入前备份到 `UserSettings/PackageManifestBackups`，再请求 Unity Package Manager 解析。解析完成后点击「重新检查」。声明写入成功不代表远程下载或解析成功。

工具使用项目 JsonCore。首次打开工程若核心依赖缺失已导致整个 Editor 程序集不能编译，菜单可能尚不可用；此时通过 Unity Package Manager 或按项目 Skill 修复 manifest，再等待编译，不重复安装内嵌 UniTask。

「工具 > 构建检查 > 包配置自检」只用内存中的清单测试补齐、幂等、保留字段、注册表合并和重复依赖判断，不修改真实 manifest 或触发解析。
