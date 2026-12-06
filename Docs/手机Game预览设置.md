# 手机 Game 预览设置

入口：工具 → Game 预览 → 添加手机预览设置。项目工具窗口也有“添加手机 Game 预览”按钮。

添加两项：

- 手机：750:1334，AspectRatio（宽高比例）。
- 全面屏手机：1080×2340，FixedResolution（固定分辨率）。

会补齐 Standalone、Android、iOS 的 Game View 分组，按类型和宽高判断是否存在；已有同规格项不会重复添加，也不会改名、删除或覆盖其他预设。不会切换构建平台或当前选择的预览尺寸。

设置保存到当前 Unity 编辑器用户的 Game View 配置，不是游戏发布分辨率。代码只位于 Assets/Editor，统一使用 GameDemo 命名空间。

验证：Unity 2022.3.62f3 中核对三组的两种尺寸与模式，重复调用新增数为零、分组条目数保持不变，并确认构建平台未改变。已调用 Unity 保存接口持久化。

GAME_PREVIEW_PASS: 750:1334 AspectRatio, 1080x2340 FixedResolution, groups=Standalone,Android,iOS, added=2, repeated call adds zero, settings saved, build target unchanged.

GamePreviewTools.cs SHA256: 
E6D3A5BB5B34FA04EDC62954267F37F544331DB8C886A384C2620A36F0CB3945
