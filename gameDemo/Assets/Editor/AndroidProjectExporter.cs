using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using YooAsset.Editor;

namespace GameDemo
{
    [InitializeOnLoad]
    public static class AndroidProjectExporter
    {
        private const string MainScene = "Assets/Scenes/Main.unity";
        private static bool scheduled;
        static AndroidProjectExporter() { EditorApplication.update += ContinueAfterPlatformSwitch; }

        public static string ValidateFields(string appName,string packageName,string outputPath,Texture2D icon)
        {
            if (string.IsNullOrWhiteSpace(appName) || appName.Any(char.IsControl)) return "请填写 App 名称，不能包含换行或控制字符。";
            if (string.IsNullOrWhiteSpace(packageName) || !Regex.IsMatch(packageName.Trim(),@"^[A-Za-z][A-Za-z0-9_]*(\.[A-Za-z][A-Za-z0-9_]*)+$"))
                return "包名至少两段，以点分隔；每段以英文字母开头，仅包含字母、数字和下划线，例如 com.company.blockgame。";
            const string keywords = " abstract assert boolean break byte case catch char class const continue default do double else enum extends final finally float for goto if implements import instanceof int interface long native new package private protected public return short static strictfp super switch synchronized this throw throws transient try void volatile while true false null _ ";
            if (packageName.Trim().Split('.').Any(segment => keywords.Contains(" "+segment+" "))) return "包名不能包含 Java 保留字，例如 class、int 或 package。";
            if (icon != null && icon.width != icon.height) return "应用 Icon 必须为正方形图片。";
            if (string.IsNullOrWhiteSpace(outputPath)) return "请选择工程导出路径。";
            try
            {
                var path = Path.GetFullPath(outputPath.Trim());
                if (path.IndexOfAny(new[]{'*','?','"','<','>','|'}) >= 0) return "导出路径包含无效字符。";
                var project = Path.GetFullPath(Path.Combine(Application.dataPath,".."));
                if (Within(project,path)) return "导出路径不能是 Unity 项目根目录或其上级目录。";
                foreach (var folder in new[]{"Assets","Packages","Library","ProjectSettings","UserSettings","Temp","Logs",".git"})
                    if (Within(path,Path.Combine(project,folder))) return "不能导出到项目的 "+folder+" 目录内，请使用独立的空文件夹。";
                if (Within(path,Path.Combine(project,"Builds/YooAsset"))) return "工程导出目录不能与 YooAsset 资源构建目录重合。";
                if (File.Exists(path)) return "导出路径是文件，请选择文件夹。";
                if (Directory.Exists(path))
                {
                    if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) return "请使用实际文件夹，不要使用链接或联接目录。";
                    if (Directory.EnumerateFileSystemEntries(path).Any()) return "导出目录必须为空，请选择新的空文件夹，以保留已有工程。";
                }
            }
            catch (Exception e) when (e is ArgumentException || e is IOException || e is UnauthorizedAccessException || e is NotSupportedException)
            { return "导出路径无效或无法访问："+e.Message; }
            return null;
        }
        private static bool Within(string candidate,string parent)
        {
            candidate = Path.GetFullPath(candidate).TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar);
            parent = Path.GetFullPath(parent).TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar);
            return candidate.Equals(parent,StringComparison.OrdinalIgnoreCase) || candidate.StartsWith(parent+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
        }
        public static string EnvironmentProblem()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android)) return "当前 Unity 没有安装 Android Build Support。请在 Unity Hub 为该版本安装 Android 模块、SDK/NDK 与 OpenJDK。";
            var type = Type.GetType("UnityEditor.Android.AndroidExternalToolsSettings, UnityEditor.Android.Extensions");
            if (type == null) return null;
            foreach (var item in new[]{new[]{"sdkRootPath","Android SDK"},new[]{"jdkRootPath","JDK"},new[]{"ndkRootPath","Android NDK"}})
            {
                if (item[0] == "ndkRootPath" && PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP) continue;
                var path = type.GetProperty(item[0],BindingFlags.Public|BindingFlags.Static)?.GetValue(null) as string;
                if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) return item[1]+" 路径未配置或不存在。请在 Unity Preferences > External Tools 中配置。";
            }
            return null;
        }
        public static void RequestExport()
        {
            var s = AndroidProjectExportSettings.instance;
            var error = ValidateFields(s.appName,s.packageName,s.outputPath,s.Icon) ?? EnvironmentProblem();
            if (error != null) { EditorUtility.DisplayDialog("无法导出安卓工程",error,"确定"); return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || BuildPipeline.isBuildingPlayer || s.pending) return;
            if (!File.Exists(MainScene)) { EditorUtility.DisplayDialog("无法导出安卓工程","没有找到 Main 场景。","确定"); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            s.appName = s.appName.Trim(); s.packageName = s.packageName.Trim(); s.outputPath = Path.GetFullPath(s.outputPath.Trim());
            s.pending = true; s.status = "正在准备 Android 平台…"; s.Persist();
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android && !EditorUserBuildSettings.SwitchActiveBuildTargetAsync(BuildTargetGroup.Android,BuildTarget.Android))
            { s.pending = false; s.status = "无法切换到 Android 平台，请检查构建环境。"; s.Persist(); }
        }
        private static void ContinueAfterPlatformSwitch()
        {
            if (scheduled || !AndroidProjectExportSettings.instance.pending || EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android ||
                EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer) return;
            scheduled = true;
            EditorApplication.delayCall += () => { scheduled = false; if (AndroidProjectExportSettings.instance.pending) Export(); };
        }
        private static void Export()
        {
            var s = AndroidProjectExportSettings.instance;
            s.pending = false; s.status = "正在构建资源并导出安卓工程…"; s.Persist();
            var previousExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
            var previousBundle = EditorUserBuildSettings.buildAppBundle;
            try
            {
                var error = ValidateFields(s.appName,s.packageName,s.outputPath,s.Icon) ?? EnvironmentProblem();
                if (error != null) throw new BuildFailedException(error);
                PlayerSettings.productName = s.appName;
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,s.packageName);
                ApplyIcon(s.Icon);
                AssetDatabase.SaveAssets();
                EditorUtility.DisplayProgressBar("导出安卓工程","构建 YooAsset 离线资源…",.1f);
                BuildOfflineResources();
                var resources = YooAssetPrebuildCheck.CheckCurrent();
                if (!resources.Ready) throw new BuildFailedException(resources.Description);
                EditorUtility.ClearProgressBar();
                EditorUserBuildSettings.exportAsGoogleAndroidProject = true;
                EditorUserBuildSettings.buildAppBundle = false;
                var report = BuildPipeline.BuildPlayer(CreatePlayerOptions(s.outputPath));
                if (report == null || report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                    throw new BuildFailedException("安卓工程导出失败，请查看 Console 与 Build Report。" + (report == null ? "" : $" 错误数：{report.summary.totalErrors}"));
                if (!File.Exists(Path.Combine(s.outputPath,"settings.gradle")) || !Directory.Exists(Path.Combine(s.outputPath,"unityLibrary")))
                    throw new BuildFailedException("构建返回成功，但未找到完整的 Gradle 工程文件。");
                s.status = "安卓工程已导出："+s.outputPath;
                Debug.Log(s.status);
                EditorUtility.RevealInFinder(s.outputPath);
                EditorUtility.DisplayDialog("导出成功",s.status,"确定");
            }
            catch (Exception e)
            {
                s.status = "导出失败："+e.Message; Debug.LogException(e);
                EditorUtility.DisplayDialog("导出失败",s.status,"确定");
            }
            finally
            {
                EditorUserBuildSettings.exportAsGoogleAndroidProject = previousExport;
                EditorUserBuildSettings.buildAppBundle = previousBundle;
                EditorUtility.ClearProgressBar(); s.Persist();
            }
        }
        internal static BuildPlayerOptions CreatePlayerOptions(string output) => new BuildPlayerOptions
        {
            scenes = new[]{MainScene}, target = BuildTarget.Android, locationPathName = output,
            options = BuildOptions.AcceptExternalModificationsToPlayer
        };
        internal static void ApplyIcon(Texture2D source)
        {
            if (source == null)
            {
                // Clear the default icon as well as Android overrides, so an earlier custom
                // export cannot silently become the fallback for an empty Icon field.
                var defaults = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Unknown,IconKind.Any);
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new Texture2D[defaults.Length],IconKind.Any);
            }
            var sizes = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Android,IconKind.Application);
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android,sizes.Select(_ => source).ToArray(),IconKind.Application);
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
            {
                var icons = PlayerSettings.GetPlatformIcons(BuildTargetGroup.Android,kind);
                foreach (var icon in icons)
                    icon.SetTextures(Enumerable.Repeat(source,icon.minLayerCount).ToArray());
                PlayerSettings.SetPlatformIcons(BuildTargetGroup.Android,kind,icons);
            }
        }
        private static void BuildOfflineResources()
        {
            var result = new YooAsset.Editor.ScriptableBuildPipeline().Run(CreateResourceParameters(),true);
            if (!result.Success) throw new BuildFailedException("YooAsset 离线资源构建失败："+result.ErrorInfo);
            AssetDatabase.Refresh();
        }
        internal static ScriptableBuildParameters CreateResourceParameters()
        {
            return new ScriptableBuildParameters
            {
                BuildOutputRoot = Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/YooAsset")),
                BuildinFileRoot = AssetBundleBuilderHelper.GetStreamingAssetsRoot(),
                BuildPipeline = EBuildPipeline.ScriptableBuildPipeline.ToString(),
                BuildBundleType = (int)YooAsset.EBuildBundleType.AssetBundle,
                BuildTarget = BuildTarget.Android, PackageName = AssetInitializer.PackageName,
                PackageVersion = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"),
                CompressOption = ECompressOption.LZ4, EncryptionServices = new AesFileEncryption(),
                BuildinFileCopyOption = EBuildinFileCopyOption.ClearAndCopyAll,
                VerifyBuildingResult = true
            };
        }
    }
}
