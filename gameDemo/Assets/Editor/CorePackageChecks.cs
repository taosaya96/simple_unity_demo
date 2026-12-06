using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace GameDemo
{
    public static class CorePackageChecks
    {
        [MenuItem("工具/构建检查/包配置自检")]
        public static void Run()
        {
            var lines=new List<string>();
            Action<bool,string> check=(ok,label)=>{if(!ok)throw new Exception(label);lines.Add("PASS "+label);};
            var manifestPath=Path.GetFullPath(Path.Combine(Application.dataPath,"../Packages/manifest.json"));
            var original=File.ReadAllText(manifestPath);
            var empty=JsonCore.Deserialize<JObject>("{\"dependencies\":{}}");
            check(CorePackageChecker.AddMissing(empty,false)==5,"缺少指定包时补齐四包和 YooAsset 注册表");
            check(((JObject)empty["dependencies"]).Count==4 && empty["dependencies"]["com.besty.unity-skills"]!=null && empty["dependencies"]["com.coffee.ui-particle"]!=null,
                "补齐白名单包含 UnitySkills、UIParticle、UniTask、YooAsset，不添加其他包");
            var saved=empty.DeepClone();
            check(CorePackageChecker.AddMissing(empty,false)==0 && JToken.DeepEquals(empty,saved),"重复补齐不改写清单、不重复添加注册表");
            var custom=JsonCore.Deserialize<JObject>("{\"dependencies\":{\"com.tuyoogame.yooasset\":\"2.3.18\",\"com.unity.nuget.newtonsoft-json\":\"3.1.0\",\"com.example.other\":\"file:../Other\"},\"testables\":[\"com.example.other\"],\"custom\":{\"value\":7},\"scopedRegistries\":[{\"name\":\"Other\",\"url\":\"https://example.test\",\"scopes\":[\"com.example\"]}]}");
            CorePackageChecker.AddMissing(custom,false);
            check((string)custom["dependencies"]["com.tuyoogame.yooasset"]=="2.3.18","保留已有指定包版本");
            check((string)custom["dependencies"]["com.example.other"]=="file:../Other" && (string)custom["dependencies"]["com.unity.nuget.newtonsoft-json"]=="3.1.0" && (int)custom["custom"]["value"]==7 && custom["testables"].Count()==1,"保留白名单外的包和未知顶层字段");
            check((string)custom["scopedRegistries"][0]["url"]=="https://example.test","保留其他注册表配置");
            var embedded=JsonCore.Deserialize<JObject>("{\"dependencies\":{}}"); CorePackageChecker.AddMissing(embedded,true);
            check(embedded["dependencies"]["com.cysharp.unitask"]==null,"UniTask 已内嵌时不追加 UPM 副本");
            var resolved=new Dictionary<string,string>();
            var report=CorePackageChecker.Inspect(empty,true,resolved);
            check(report.DuplicateCount==1 && report.MissingCount==0,"同时存在 UPM 与内嵌 UniTask 时提示重复安装");
            var openUpm=JsonCore.Deserialize<JObject>("{\"dependencies\":{},\"scopedRegistries\":[{\"name\":\"OpenUPM\",\"url\":\"https://package.openupm.com/\",\"scopes\":[\"com.other\"]}]}");
            CorePackageChecker.AddMissing(openUpm,false);
            check(openUpm["scopedRegistries"].Count()==1 && openUpm["scopedRegistries"][0]["scopes"].Count()==2,"复用现有 OpenUPM 注册表并保留原 scopes");
            check(CorePackageChecker.AddMissing(openUpm,false)==0,"已补充的 scope 不会重复追加");
            var git=(JObject)empty.DeepClone(); git["dependencies"]["com.tuyoogame.yooasset"]="https://example.test/yoo.git#pinned"; git.Remove("scopedRegistries");
            check(!CorePackageChecker.Inspect(git,false,resolved).MissingYooRegistry,"YooAsset 使用 Git 来源时不强加注册表");
            var invalid=JsonCore.Deserialize<JObject>("{\"dependencies\":[]}"); var rejected=false;
            try{CorePackageChecker.AddMissing(invalid,false);}catch(InvalidDataException){rejected=true;}
            check(rejected,"无效 manifest 结构拒绝自动覆盖");
            check(File.ReadAllText(manifestPath)==original,"自检未修改真实 manifest.json，未请求 UPM 解析");
            var current=CorePackageChecker.CheckCurrent();
            lines.Add($"CURRENT 缺失指定包：{current.MissingCount}；重复安装：{current.DuplicateCount}；缺少 YooAsset 注册表：{current.MissingYooRegistry}");
            Directory.CreateDirectory("Docs/Packages"); File.WriteAllLines("Docs/Packages/validation.txt",lines);
            Debug.Log("CORE_PACKAGE_CHECKS_PASS: "+(lines.Count-1)+" checks; "+lines.Last());
        }
    }
}
