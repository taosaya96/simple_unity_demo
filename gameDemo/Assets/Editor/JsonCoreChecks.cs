using System;
using System.Collections.Generic;
using GameDemo;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace GameDemo
{
public static class JsonCoreChecks
{
    [JsonObject(MemberSerialization.OptIn)]
    private sealed class Probe
    {
        [JsonProperty("stable_name")]
        public int RenamedMember { get; set; }
    }

    [MenuItem("工具/JSON与防混淆/运行JSON自检", false, 22)]
    public static void Run()
    {
        var data = new Dictionary<string, Vector3> { { "position", new Vector3(1.25f, -2f, 3.5f) } };
        var json = JsonCore.Serialize(data);
        Require(JsonCore.Deserialize<Dictionary<string, Vector3>>(json)["position"] == data["position"], "Vector dictionary roundtrip");
        const string legacy = "{\"position\":{\"x\":1.25,\"y\":-2,\"z\":3.5}}";
        Require(JsonCore.Deserialize<Dictionary<string, Vector3>>(legacy)["position"] == data["position"], "Legacy save format");
        Require(!JsonCore.TryDeserialize<int>("invalid-json", out _), "Malformed input");
        Require(!JsonCore.TryDeserialize<int>(" ", out _), "Empty input");
        Require(JsonCore.TryDeserialize<string>("null", out var empty) && empty == null, "JSON null");
        Require(JsonCore.Deserialize<Vector3Int>("{\"x\":1,\"y\":-2,\"z\":3}") == new Vector3Int(1, -2, 3), "Integer vector");
        Require(JsonCore.Deserialize<Vector4>("{\"x\":1,\"y\":2,\"z\":3,\"w\":4}").w == 4, "Vector4");
        var stable = JsonCore.Serialize(new Probe { RenamedMember = 7 });
        Require(stable == "{\"stable_name\":7}" && JsonCore.Deserialize<Probe>(stable).RenamedMember == 7, "Fixed property name");
        Require(!json.Contains("$type"), "No CLR type metadata");
        Debug.Log("JsonCore 自检通过：向量、字典、旧存档格式、错误输入、null、固定字段名。未修改任何玩家存档。");
    }

    private static void Require(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException("JsonCore check failed: " + name);
    }
}

}

