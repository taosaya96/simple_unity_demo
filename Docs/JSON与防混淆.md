# 公共 JSON Core 与字段保护

JSON、存档、数据模型统一使用默认 Assembly-CSharp，不再定义 GameCore.Data、GameCore.Json 或 PlayerPrefsUtility 独立程序集。

公共代码在 Assets/Game/Scripts/Core/Json；现有 JsonCore 接口保持不变，存档工具也继续使用这一入口。

```csharp
using GameDemo;
var json = JsonCore.Serialize(value);
var loaded = JsonCore.Deserialize<MyData>(json);
bool success = JsonCore.TryDeserialize<MyData>(json, out var result);
```

数据模型放在所属业务模块即可，不要求专用目录或继承。示例：

```csharp
using Newtonsoft.Json;
[JsonObject(MemberSerialization.OptIn)]
public sealed class MyData
{
    [JsonProperty("level")]
    public int Level { get; set; } = 1;
}
```

固定 JSON 字段名防止 C# 成员重命名改变数据格式。工具 → JSON与防混淆 → 检查数据模型，扫描公共程序集内带 JsonObject 标记的模型，检查显式字段名称，并更新 Core/Protection/link.xml 中按类型组织的防裁剪清单。构建前也会执行。

link.xml 不控制名称混淆。项目目前没有混淆插件；接入后需要按具体模型/成员配置排除规则，或确认支持标准 System.Reflection.ObfuscationAttribute。不要对整个 Assembly-CSharp 禁用混淆，也不需要拆分程序集。

Deserialize 对空字符串和错误 JSON 抛异常，TryDeserialize 对空输入、格式/转换错误返回 false。引用或可空类型支持 JSON null。支持原存档 x/y/z/w 向量格式、字典、对象和枚举数值；不启用 CLR 类型名称解析。

JSON 自检入口仍在“工具/JSON与防混淆/运行JSON自检”，不修改玩家存档。此前独立程序集版本的 JSON 行为自检通过；改回公共程序集后需要重新编译和运行自检。实际 IL2CPP/混淆包验证需另行完成。

