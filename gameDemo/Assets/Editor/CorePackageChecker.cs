using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor.PackageManager;
using UnityEngine;

namespace GameDemo
{
    public sealed class CorePackageRequirement
    {
        public readonly string Name, Label, Source;
        public CorePackageRequirement(string name,string label,string source) { Name=name; Label=label; Source=source; }
    }
    public sealed class CorePackageState
    {
        public CorePackageRequirement Requirement;
        public string DeclaredSource, ResolvedVersion;
        public bool Embedded, Missing, Duplicate;
        public string Status => Duplicate ? "重复安装：UPM 与 Assets/Plugins 同时存在" :
            Embedded ? "已通过 Assets/Plugins 安装，不添加 UPM" : Missing ? "缺少配置，可自动添加" :
            string.IsNullOrEmpty(ResolvedVersion) ? "已声明，尚未确认解析完成" : "已配置 · 已解析 "+ResolvedVersion;
    }
    public sealed class CorePackageCheckResult
    {
        public readonly List<CorePackageState> Packages = new List<CorePackageState>();
        public bool MissingYooRegistry;
        public string YooRegistryDescription;
        public int MissingCount => Packages.Count(item => item.Missing);
        public int DuplicateCount => Packages.Count(item => item.Duplicate);
        public bool NeedsChanges => MissingCount > 0 || MissingYooRegistry;
    }
    public static class CorePackageChecker
    {
        public static readonly CorePackageRequirement[] Requirements =
        {
            new CorePackageRequirement("com.besty.unity-skills","UnitySkills","https://github.com/Besty0728/Unity-Skills.git?path=/SkillsForUnity"),
            new CorePackageRequirement("com.coffee.ui-particle","UIParticle","https://github.com/mob-sakai/ParticleEffectForUGUI.git"),
            new CorePackageRequirement("com.cysharp.unitask","UniTask","https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask"),
            new CorePackageRequirement("com.tuyoogame.yooasset","YooAsset","2.3.19")
        };
        private const string YooName = "com.tuyoogame.yooasset";
        private const string OpenUpm = "https://package.openupm.com";
        private static string Project => Path.GetFullPath(Path.Combine(Application.dataPath,".."));
        private static string ManifestPath => Path.Combine(Project,"Packages/manifest.json");
        public static JObject ReadManifest()
        {
            var root = JsonCore.Deserialize<JObject>(File.ReadAllText(ManifestPath));
            ValidateManifest(root); return root;
        }
        private static void ValidateManifest(JObject root)
        {
            if (root == null || !(root["dependencies"] is JObject)) throw new InvalidDataException("manifest.json 缺少有效的 dependencies 对象，未执行修改。");
            if (root["scopedRegistries"] != null && !(root["scopedRegistries"] is JArray)) throw new InvalidDataException("scopedRegistries 格式错误，未执行修改。");
        }
        public static CorePackageCheckResult CheckCurrent()
        {
            var versions = PackageInfo.GetAllRegisteredPackages().GroupBy(p => p.name).ToDictionary(g => g.Key,g => g.First().version);
            return Inspect(ReadManifest(),HasEmbeddedUniTask(),versions);
        }
        public static bool HasEmbeddedUniTask() => File.Exists(Path.Combine(Application.dataPath,"Plugins/UniTask/Runtime/UniTask.asmdef"));
        internal static CorePackageCheckResult Inspect(JObject root,bool embedded,IReadOnlyDictionary<string,string> resolved)
        {
            ValidateManifest(root);
            var result = new CorePackageCheckResult(); var dependencies = (JObject)root["dependencies"];
            foreach (var requirement in Requirements)
            {
                var declared = dependencies[requirement.Name];
                if (declared != null && (declared.Type != JTokenType.String || string.IsNullOrWhiteSpace(declared.Value<string>())))
                    throw new InvalidDataException(requirement.Name+" 的现有配置无效，请先修正；不会自动覆盖。");
                var isEmbedded = embedded && requirement.Name == "com.cysharp.unitask";
                resolved.TryGetValue(requirement.Name,out var version);
                result.Packages.Add(new CorePackageState
                {
                    Requirement=requirement, DeclaredSource=declared?.Value<string>(), ResolvedVersion=version,
                    Embedded=isEmbedded && declared == null, Missing=declared == null && !isEmbedded,
                    Duplicate=isEmbedded && declared != null
                });
            }
            var yoo = dependencies[YooName]?.Value<string>() ?? Requirements.First(item => item.Name == YooName).Source;
            var registryVersion = char.IsDigit(yoo[0]);
            var registry = FindRegistry(root,YooName);
            result.MissingYooRegistry = registryVersion && registry == null;
            result.YooRegistryDescription = !registryVersion ? "YooAsset 使用 Git/file 来源，无需 scopedRegistry。" :
                registry == null ? "待补齐："+OpenUpm+"\nscopes："+YooName :
                "当前注册表："+(string)registry["url"]+"\nscopes："+string.Join(", ",((JArray)registry["scopes"]).Values<string>());
            return result;
        }
        private static JObject FindRegistry(JObject root,string name)
        {
            var registries = root["scopedRegistries"] as JArray;
            if (registries == null) return null;
            return registries.OfType<JObject>().FirstOrDefault(registry => !string.IsNullOrWhiteSpace((string)registry["url"]) &&
                registry["scopes"] is JArray scopes && scopes.Values<string>().Any(scope => !string.IsNullOrEmpty(scope) &&
                    (name == scope || name.StartsWith(scope+".",StringComparison.Ordinal))));
        }
        internal static int AddMissing(JObject root,bool embedded)
        {
            var report = Inspect(root,embedded,new Dictionary<string,string>()); var edits=0;
            var dependencies = (JObject)root["dependencies"];
            foreach (var item in report.Packages.Where(item => item.Missing)) { dependencies.Add(item.Requirement.Name,item.Requirement.Source); edits++; }
            if (report.MissingYooRegistry)
            {
                var registries = root["scopedRegistries"] as JArray;
                if (registries == null) { registries = new JArray(); root["scopedRegistries"] = registries; }
                var registry = registries.OfType<JObject>().FirstOrDefault(item => string.Equals(((string)item["url"])?.TrimEnd('/'),OpenUpm,StringComparison.OrdinalIgnoreCase));
                if (registry == null) registries.Add(new JObject { ["name"]="package.openupm.com",["url"]=OpenUpm,["scopes"]=new JArray(YooName) });
                else
                {
                    if (registry["scopes"] != null && !(registry["scopes"] is JArray)) throw new InvalidDataException("现有 OpenUPM scopes 格式错误，未执行写入。");
                    var scopes = registry["scopes"] as JArray ?? new JArray();
                    if (registry["scopes"] == null) registry["scopes"] = scopes;
                    scopes.Add(YooName);
                }
                edits++;
            }
            return edits;
        }
        public static string AddMissingToProject()
        {
            var original = File.ReadAllText(ManifestPath);
            var root = JsonCore.Deserialize<JObject>(original);
            var edits = AddMissing(root,HasEmbeddedUniTask());
            if (edits == 0) return "四个指定包及 YooAsset 注册表均已配置，无需添加；未改动 manifest.json。";
            if (File.ReadAllText(ManifestPath) != original) throw new IOException("manifest.json 已被其他操作修改，请刷新检查后重试。");
            var folder = Path.Combine(Project,"UserSettings/PackageManifestBackups"); Directory.CreateDirectory(folder);
            var backup = Path.Combine(folder,DateTime.Now.ToString("yyyyMMddHHmmssfff")+".json"); File.WriteAllText(backup,original);
            var temporary = ManifestPath+".core-packages.tmp";
            try
            {
                File.WriteAllText(temporary,JsonCore.Serialize(root,true)+Environment.NewLine);
                File.Replace(temporary,ManifestPath,null);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
            Client.Resolve();
            return $"已补齐 {edits} 项包/注册表配置，已请求 Unity Package Manager 解析。等待完成后点击“重新检查”。\n备份：{backup}";
        }
    }
}
