using System;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using System.IO;
using GameDemo;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameDemo
{
public sealed class JsonDataProtection : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;
    public void OnPreprocessBuild(BuildReport report)
    {
        var error = ValidateModels();
        if (error != null) throw new BuildFailedException(error);
        UpdatePreservation();
    }

    [MenuItem("工具/JSON与防混淆/检查数据模型", false, 20)]
    private static void Check()
    {
        var error = ValidateModels();
        if (error == null)
        {
            UpdatePreservation();
            Debug.Log("JSON 数据模型检查通过，已更新公共类型保留清单。");
        }
        else Debug.LogError(error);
    }

    [MenuItem("工具/JSON与防混淆/定位数据模型目录", false, 21)]
    private static void Locate()
    {
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/Game/Scripts/Core/Json");
        EditorGUIUtility.PingObject(Selection.activeObject);
    }

    private static string ValidateModels()
    {
        foreach (var type in ModelTypes())
        {
            if (!type.IsClass || type.IsAbstract || type.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), false)) continue;
            var contract = type.GetCustomAttribute<JsonObjectAttribute>(true);
            if (contract == null || contract.MemberSerialization != MemberSerialization.OptIn)
                return type.FullName + " 需要 [JsonObject(MemberSerialization.OptIn)]。";
            foreach (var member in type.GetMembers(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                var field = member as FieldInfo;
                var property = member as PropertyInfo;
                if (field == null && property == null) continue;
                if (member.IsDefined(typeof(JsonIgnoreAttribute), true)) continue;
                var attribute = member.GetCustomAttribute<JsonPropertyAttribute>(true);
                var publicData = field != null ? field.IsPublic && !field.IsNotSerialized : property.GetIndexParameters().Length == 0 && property.GetGetMethod() != null && property.GetSetMethod(true) != null;
                if ((publicData || attribute != null) && (attribute == null || string.IsNullOrWhiteSpace(attribute.PropertyName)))
                    return type.FullName + "." + member.Name + " 需要显式的 [JsonProperty(\"固定字段名\")] 或 [JsonIgnore]。";
            }
        }
        return null;
    }

    private static Type[] ModelTypes() => typeof(JsonCore).Assembly.GetTypes()
        .Where(t => t.IsDefined(typeof(JsonObjectAttribute), true)).ToArray();

    private static void UpdatePreservation()
    {
        var types = ModelTypes().Concat(new[] { typeof(JsonCore), typeof(VectorConverter) }).Distinct();
        var root = new XElement("linker");
        foreach (var group in types.GroupBy(t => t.Assembly.GetName().Name))
            root.Add(new XElement("assembly", new XAttribute("fullname", group.Key),
                group.OrderBy(t => t.FullName).Select(t => new XElement("type",
                    new XAttribute("fullname", t.FullName.Replace('+', '/')), new XAttribute("preserve", "all")))));
        const string path = "Assets/Game/Scripts/Core/Protection/link.xml";
        var content = root.ToString();
        if (!File.Exists(path) || File.ReadAllText(path) != content)
            File.WriteAllText(path, content);
    }
}

}

