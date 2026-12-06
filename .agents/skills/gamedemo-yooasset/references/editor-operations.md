# 操作当前 Unity Editor

这是项目内工具的调用指引，不要求安装新连接或切换到另一个应用。优先使用当前已连接、能完成相应操作的 Unity 工具；用户已指定 UnitySkills REST 时使用该服务。

## 定位与发现

用户此前使用 `http://localhost:8090/`。每次新任务先确认实际服务与项目，不能把端口或旧 instanceId 当永久身份。读取 `/health`，核对项目与本地 Unity 项目；对写请求附上本轮核对过的 `expectInstance`。如果服务重载，重试同一实例，不换到另一个项目。

需要的工具名/参数先通过服务 schema 查询；常用入口：

```text
GET /skills/schema?names=editor_get_state,editor_execute_menu,asset_refresh,console_get_logs,component_invoke_method&wire=v2
```

如果已安装的 UnitySkills 文档可读，先读 `unity-skills~/SKILL.md`，遇到特殊操作读其相关模块。不要把本页当作绕过服务策略的替代说明。

## 与权限对应的动作

- 审查配置与代码可用文件读取；运行现有检查器可用当前服务提供的只读查询或方法调用接口。
- 调用 `YooAssetPrebuildCheck.CheckCurrent()` 是文件检查，不运行实际资源构建、不切换平台、不启动 Play。
- 菜单自检会写 Docs 结果并使用 Library 合成测试文件；明确区分它和实际构建。
- 打开导出窗口只是打开表单，不代表已导出。
- 按安装版本协议使用 dryRun，检查 authorization。服务返回 MODE_FORBIDDEN、SURFACE_EXCLUDED 等限制时保留边界并说明缺少的操作；不改服务配置或用 CLI/另一 Editor 执行同一被拒动作。

## 常用菜单

精确菜单字符串以对应 C# 的 MenuItem 为准：

```text
工具/构建工程
工具/包配置检查与补齐
工具/构建检查/包配置自检
工具/构建检查/安卓工程导出自检
```

游戏专用菜单已移除。需要实际运行验证时，可以通过服务的方法调用接口执行 `GameDemo.TetrisValidation.RunEditor()`；只读审查不调用它。打开包配置窗口只做检查，添加缺失包由用户明确要求后触发。不要调用 `TetrisProjectBuilder.Build()` 来“修复”加载失败，它会覆盖示例资产。

## PowerShell 请求示例

以下变量中的实例值来自本轮项目核对，不填写固定旧 ID：

```powershell
$service = 'http://localhost:8090'
$identity = Invoke-RestMethod "$service/health"
# 先确认 identity 对应当前项目，再用其 instanceId；不要仅凭名称相同就写入。
$expected = [uri]::EscapeDataString($identity.instanceId)
$request = @{ menuPath = '工具/构建检查/安卓工程导出自检' } | ConvertTo-Json -Compress
# 在已授权执行自检、且 schema/服务策略允许后调用。
Invoke-RestMethod "$service/skill/editor_execute_menu?expectInstance=$expected" `
    -Method Post -ContentType 'application/json; charset=utf-8' `
    -Body ([Text.Encoding]::UTF8.GetBytes($request))
```

编辑 `.cs` 后调用 `asset_refresh`。若返回 compileTriggered 和 waitUrl，使用已返回的 pinned waitUrl 等待编译与重载结果；编译错误先修复，不能继续把旧程序集执行结果当新代码结果。

方法调用若返回 jobId，读取该 job 的最终状态、resultData 和错误。不要用阻塞主线程的 job_wait 等待依赖 Editor update/Play 帧的任务；按服务文档轮询状态。发生 503/重载先恢复同一实例，发生超时先确认动作是否已执行，避免重复构建。

验证以实际读回和产物为准，完整保留本轮结果与局限；不能用菜单 receipt 的 success 代替资源构建、Play 测试或导出结果。
