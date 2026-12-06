using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using YooAsset;
using YooAsset.Editor;

namespace GameDemo
{
    public sealed class YooAssetPrebuildResult
    {
        public bool Ready => Problems.Count == 0;
        public readonly List<string> Problems = new List<string>();
        public string Version, OutputDirectory, BuiltinDirectory;
        public int BundleCount;
        public string Description => Ready
            ? $"YooAsset 检查通过：Android / {AssetInitializer.PackageName}\n版本：{Version}\n已内置 {BundleCount} 个资源文件（存在且大小与构建报告一致）。\n检查时间：{DateTime.Now:HH:mm:ss}"
            : "YooAsset 尚未准备完成：\n" + string.Join("\n",Problems.Select(item => "• "+item)) +
              "\n点击“构建资源并导出安卓工程”会重新构建并内置 Android 资源，然后再次检查。";
    }

    public static class YooAssetPrebuildCheck
    {
        public static YooAssetPrebuildResult CheckCurrent()
        {
            var parameters = AndroidProjectExporter.CreateResourceParameters();
            var standard = Path.Combine(AssetBundleBuilderHelper.GetDefaultBuildOutputRoot(),"Android",parameters.PackageName);
            return Check(parameters.PackageName,parameters.GetBuildinRootDirectory(),new[]{parameters.GetPackageRootDirectory(),standard});
        }
        internal static YooAssetPrebuildResult Check(string package,string builtin,string[] outputRoots)
        {
            var result = new YooAssetPrebuildResult { BuiltinDirectory = builtin };
            try
            {
                var versionFile = Path.Combine(builtin,YooAssetSettingsData.GetPackageVersionFileName(package));
                if (File.Exists(versionFile)) result.Version = File.ReadAllText(versionFile).Trim();
                if (string.IsNullOrEmpty(result.Version)) result.Problems.Add("未找到内置版本文件，Android 离线资源尚未构建或未复制到 StreamingAssets。");
                var candidates = new List<string>();
                foreach (var root in outputRoots.Distinct())
                    if (Directory.Exists(root))
                        foreach (var directory in Directory.GetDirectories(root))
                        {
                            var version = Path.GetFileName(directory);
                            if (!string.IsNullOrEmpty(result.Version) && version != result.Version) continue;
                            var report = Path.Combine(directory,YooAssetSettingsData.GetBuildReportFileName(package,version));
                            if (File.Exists(report)) candidates.Add(report);
                        }
                YooAsset.Editor.BuildReport found = null;
                foreach (var path in candidates.OrderByDescending(File.GetLastWriteTimeUtc))
                {
                    if (!JsonCore.TryDeserialize(File.ReadAllText(path),out YooAsset.Editor.BuildReport report) || report?.Summary == null) continue;
                    if (report.Summary.BuildTarget != BuildTarget.Android || report.Summary.BuildPackageName != package ||
                        report.Summary.BuildPackageVersion != Path.GetFileName(Path.GetDirectoryName(path))) continue;
                    found = report; result.OutputDirectory = Path.GetDirectoryName(path); break;
                }
                if (found == null)
                {
                    result.Problems.Add("未找到对应版本的 Android 构建报告；编辑器模拟资源不算 Android 资源。请先构建 DefaultPackage。");
                    return result;
                }
                if (string.IsNullOrEmpty(result.Version)) result.Problems.Add("已找到 Android 构建版本 "+found.Summary.BuildPackageVersion+"，但该版本尚未内置。");
                else if (found.Summary.BuildPackageVersion != result.Version) result.Problems.Add("构建版本与内置版本不一致，请重新构建并内置。");
                var versionToCheck = found.Summary.BuildPackageVersion;
                if (found.Summary.BuildBundleType != (int)EBuildBundleType.AssetBundle || found.Summary.BuildPipeline == EBuildPipeline.EditorSimulateBuildPipeline.ToString())
                    result.Problems.Add("该构建不是可运行的 Android AssetBundle 资源包，请重新构建。");
                if (string.IsNullOrWhiteSpace(found.Summary.EncryptionServicesClassName) ||
                    !found.Summary.EncryptionServicesClassName.EndsWith(nameof(AesFileEncryption),StringComparison.Ordinal))
                    result.Problems.Add("资源没有使用当前运行时匹配的 AES 加密方式，请重新构建 Android 资源。");
                foreach (var filename in new[]{YooAssetSettingsData.GetManifestBinaryFileName(package,versionToCheck),YooAssetSettingsData.GetPackageHashFileName(package,versionToCheck),"BuildinCatalog.bytes"})
                    if (!File.Exists(Path.Combine(builtin,filename)) || new FileInfo(Path.Combine(builtin,filename)).Length == 0)
                        result.Problems.Add("缺少或为空的内置文件："+filename);
                if (found.BundleInfos == null || found.BundleInfos.Count == 0)
                    result.Problems.Add("构建报告没有资源文件，不能用于启动游戏。");
                else
                {
                    result.BundleCount = found.BundleInfos.Count;
                    var bad = new List<string>();
                    foreach (var bundle in found.BundleInfos)
                    {
                        var filename = bundle?.FileName;
                        if (string.IsNullOrWhiteSpace(filename) || Path.GetFileName(filename) != filename || filename.Contains('\\')) { bad.Add("无效资源文件名"); continue; }
                        var file = new FileInfo(Path.Combine(builtin,filename));
                        if (!file.Exists || file.Length <= 0 || file.Length != bundle.FileSize) bad.Add(filename);
                    }
                    if (bad.Count > 0) result.Problems.Add($"缺失或大小不匹配的内置资源：{bad.Count} / {result.BundleCount}。"+string.Join("、",bad.Take(3)));
                }
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException || e is NotSupportedException)
            { result.Problems.Add("无法读取构建文件："+e.Message); }
            return result;
        }
    }
}
