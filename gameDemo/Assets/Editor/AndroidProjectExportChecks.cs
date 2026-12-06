using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using YooAsset.Editor;

namespace GameDemo
{
    public static class AndroidProjectExportChecks
    {
        [MenuItem("工具/构建检查/安卓工程导出自检")]
        public static void Run()
        {
            var passed = new List<string>();
            var square = new Texture2D(512,512); var rectangular = new Texture2D(256,128);
            try
            {
                var project = Path.GetFullPath(Path.Combine(Application.dataPath,".."));
                var output = Path.Combine(project,"Builds/AndroidCheck_"+Guid.NewGuid().ToString("N"));
                Action<bool,string> check = (valid,description) => { if (!valid) throw new Exception(description); passed.Add("PASS "+description); };
                Func<string,string,string,Texture2D,string> validate = AndroidProjectExporter.ValidateFields;
                check(validate("方块不打烊","com.example.blockgame",output,square) == null,"中文 App 名与合法包名、空目录通过校验");
                foreach (var package in new[]{"game","com..game","com.123game","com.game-name","com.class.game","com.测试"})
                    check(validate("游戏",package,output,square) != null,"拒绝非法包名 "+package);
                check(validate("","com.example.game",output,square) != null,"拒绝空 App 名");
                check(validate("游戏\n标题","com.example.game",output,square) != null,"拒绝换行 App 名");
                check(validate("游戏","com.example.game",output,null) == null,"Icon 留空通过校验，使用 Unity 默认图标");
                check(validate("游戏","com.example.game",output,rectangular) != null,"拒绝非正方形 Icon");
                foreach (var path in new[]{project,Path.GetDirectoryName(project),Application.dataPath,Path.Combine(project,"Library/Android"),Path.Combine(project,"Packages/Android"),Path.Combine(project,"Builds/YooAsset/Game"),output+"?bad"})
                    check(validate("游戏","com.example.game",path,square) != null,"拒绝危险或无效导出目录 "+path);
                check(validate("游戏","com.example.game",Path.Combine(project,"Docs"),square) != null,"拒绝覆盖非空目录");
                var options = AndroidProjectExporter.CreatePlayerOptions(output);
                check(options.target == BuildTarget.Android && options.scenes.Length == 1 && options.scenes[0] == "Assets/Scenes/Main.unity","安卓构建只包含 Main 场景");
                check(options.options.HasFlag(BuildOptions.AcceptExternalModificationsToPlayer),"构建参数设置为导出工程");
                var resources = AndroidProjectExporter.CreateResourceParameters();
                resources.CheckBuildParameters();
                check(resources.BuildTarget == BuildTarget.Android && resources.PackageName == AssetInitializer.PackageName,"构建 Android DefaultPackage 离线资源");
                check(resources.EncryptionServices is AesFileEncryption && resources.BuildinFileCopyOption == EBuildinFileCopyOption.ClearAndCopyAll,"资源加密与运行时 AES 解密一致，内置全部资源");
                check(resources.BuildinFileRoot == AssetBundleBuilderHelper.GetStreamingAssetsRoot(),"内置资源目录使用 YooAsset 配置");
                CheckResourceFiles(passed);
                passed.Add("ENVIRONMENT "+(AndroidProjectExporter.EnvironmentProblem() ?? "Android 环境检查通过"));
                passed.Add("未执行实际工程导出；不会修改包名、App 名、Icon 或切换构建平台。");
                Directory.CreateDirectory("Docs/AndroidExport"); File.WriteAllLines("Docs/AndroidExport/validation.txt",passed);
                Debug.Log("ANDROID_EXPORT_CHECKS_PASS: "+(passed.Count-2)+" checks; "+passed[passed.Count-2]);
            }
            finally { UnityEngine.Object.DestroyImmediate(square); UnityEngine.Object.DestroyImmediate(rectangular); }
        }
        private static void CheckResourceFiles(List<string> passed)
        {
            var parent = Path.GetFullPath(Path.Combine(Application.dataPath,"../Library/YooAssetPrebuildChecks"));
            var root = Path.Combine(parent,Guid.NewGuid().ToString("N"));
            var builtin = Path.Combine(root,"builtin"); var output = Path.Combine(root,"Android",AssetInitializer.PackageName);
            const string version = "test_1";
            var directory = Path.Combine(output,version); var package = AssetInitializer.PackageName;
            Action<bool,string> check = (ok,message) => { if (!ok) throw new Exception(message); passed.Add("PASS "+message); };
            Func<YooAssetPrebuildResult> inspect = () => YooAssetPrebuildCheck.Check(package,builtin,new[]{output});
            try
            {
                check(!inspect().Ready,"未构建 YooAsset 时检查不通过");
                Directory.CreateDirectory(directory); Directory.CreateDirectory(builtin);
                var report = new YooAsset.Editor.BuildReport();
                report.Summary.BuildTarget = BuildTarget.Android; report.Summary.BuildPackageName = package;
                report.Summary.BuildPackageVersion = version; report.Summary.BuildPipeline = EBuildPipeline.ScriptableBuildPipeline.ToString();
                report.Summary.BuildBundleType = (int)YooAsset.EBuildBundleType.AssetBundle;
                report.Summary.EncryptionServicesClassName = typeof(AesFileEncryption).FullName;
                report.BundleInfos.Add(new ReportBundleInfo { FileName="sample.bundle",FileSize=3 });
                var reportPath = Path.Combine(directory,YooAsset.YooAssetSettingsData.GetBuildReportFileName(package,version));
                Action save = () => File.WriteAllText(reportPath,JsonCore.Serialize(report)); save();
                check(!inspect().Ready,"已构建但未内置资源时检查不通过");
                var versionPath = Path.Combine(builtin,YooAsset.YooAssetSettingsData.GetPackageVersionFileName(package));
                File.WriteAllText(versionPath,version);
                foreach (var file in new[]{YooAsset.YooAssetSettingsData.GetManifestBinaryFileName(package,version),YooAsset.YooAssetSettingsData.GetPackageHashFileName(package,version),"BuildinCatalog.bytes"})
                    File.WriteAllText(Path.Combine(builtin,file),"fixture");
                var bundle = Path.Combine(builtin,"sample.bundle"); File.WriteAllBytes(bundle,new byte[]{1,2,3});
                check(inspect().Ready && inspect().BundleCount == 1,"模拟完整的 Android 内置文件集通过存在及大小检查");
                File.Delete(bundle); check(!inspect().Ready,"缺失内置资源文件时检查不通过");
                File.WriteAllBytes(bundle,new byte[]{1}); check(!inspect().Ready,"内置资源大小不匹配时检查不通过");
                File.WriteAllBytes(bundle,new byte[]{1,2,3});
                report.Summary.BuildTarget = BuildTarget.StandaloneWindows64; save(); check(!inspect().Ready,"其他平台产物不能冒充 Android 资源");
                report.Summary.BuildTarget = BuildTarget.Android; report.Summary.EncryptionServicesClassName = "null"; save();
                check(!inspect().Ready,"加密方式与运行时不符时检查不通过");
                report.Summary.EncryptionServicesClassName = typeof(AesFileEncryption).FullName; save();
                File.WriteAllText(versionPath,"another_version"); check(!inspect().Ready,"内置版本与构建产物不一致时检查不通过");
                File.WriteAllText(versionPath,version); File.Delete(Path.Combine(builtin,"BuildinCatalog.bytes"));
                check(!inspect().Ready,"缺少内置 Catalog 时检查不通过");
            }
            finally
            {
                var absolute = Path.GetFullPath(root);
                if (Directory.Exists(absolute) && absolute.StartsWith(parent+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)) Directory.Delete(absolute,true);
            }
        }
    }
}
