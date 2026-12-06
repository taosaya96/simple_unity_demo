using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace GameDemo
{
    [FilePath("UserSettings/AndroidProjectExport.asset", FilePathAttribute.Location.ProjectFolder)]
    public sealed class AndroidProjectExportSettings : ScriptableSingleton<AndroidProjectExportSettings>
    {
        public string packageName, appName, outputPath, iconGuid;
        public bool initialized, pending;
        public string status;
        public void Persist() => Save(true);
        public Texture2D Icon => string.IsNullOrEmpty(iconGuid) ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(iconGuid));
        public void Initialize()
        {
            if (initialized) return;
            initialized = true;
            packageName = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
            appName = PlayerSettings.productName;
            outputPath = Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/AndroidProject"));
            Persist();
        }
    }

    public sealed class AndroidProjectExportWindow : EditorWindow
    {
        private Vector2 scroll;
        private YooAssetPrebuildResult resourceCheck;
        [MenuItem("工具/构建工程",false,10)]
        public static void Open()
        {
            var window = GetWindow<AndroidProjectExportWindow>("构建安卓工程");
            window.minSize = new Vector2(440,490); window.Show();
        }
        private void OnEnable() => AndroidProjectExportSettings.instance.Initialize();
        private void OnInspectorUpdate() => Repaint();
        private void OnGUI()
        {
            var settings = AndroidProjectExportSettings.instance;
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.Space(12);
            EditorGUILayout.LabelField("导出安卓工程",EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("导出 Android Studio 可打开的 Gradle 工程。先构建并内置 YooAsset 离线资源，游戏入口使用 Main 场景。",MessageType.Info);
            EditorGUILayout.Space(8);
            using (new EditorGUI.DisabledScope(settings.pending || BuildPipeline.isBuildingPlayer))
            {
                EditorGUI.BeginChangeCheck();
                settings.packageName = EditorGUILayout.TextField(new GUIContent("包名","例如 com.company.blockgame"),settings.packageName);
                settings.appName = EditorGUILayout.TextField("App 名称",settings.appName);
                EditorGUILayout.BeginHorizontal();
                settings.outputPath = EditorGUILayout.TextField("工程导出路径",settings.outputPath);
                if (GUILayout.Button("选择",GUILayout.Width(54)))
                {
                    var folder = EditorUtility.OpenFolderPanel("选择安卓工程导出目录",Directory.Exists(settings.outputPath) ? settings.outputPath : Path.GetDirectoryName(Application.dataPath),"");
                    if (!string.IsNullOrEmpty(folder)) { settings.outputPath = folder; GUI.changed = true; }
                }
                EditorGUILayout.EndHorizontal();
                var icon = (Texture2D)EditorGUILayout.ObjectField(new GUIContent("应用 Icon（可选）","留空使用 Unity 默认图标；自定义图片须为正方形，建议 1024×1024。"),settings.Icon,typeof(Texture2D),false);
                if (icon != settings.Icon) settings.iconGuid = icon == null ? "" : AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(icon));
                if (EditorGUI.EndChangeCheck()) settings.Persist();
                if (icon != null)
                {
                    var preview = GUILayoutUtility.GetRect(88,88,GUILayout.ExpandWidth(false));
                    EditorGUI.DrawPreviewTexture(preview,icon,null,ScaleMode.ScaleToFit);
                    if (icon.width < 512) EditorGUILayout.HelpBox("图标尺寸较小，建议使用 1024×1024 图片以保持清晰。",MessageType.Info);
                }
                else EditorGUILayout.HelpBox("未选择 Icon，将使用 Unity 默认图标。",MessageType.Info);
                var problem = AndroidProjectExporter.ValidateFields(settings.appName,settings.packageName,settings.outputPath,icon);
                var environment = AndroidProjectExporter.EnvironmentProblem();
                if (problem != null) EditorGUILayout.HelpBox(problem,MessageType.Warning);
                if (environment != null)
                {
                    EditorGUILayout.HelpBox(environment,MessageType.Warning);
                    if (GUILayout.Button("打开 Android 环境设置")) SettingsService.OpenUserPreferences("Preferences/External Tools");
                }
                if (EditorApplication.isPlayingOrWillChangePlaymode) EditorGUILayout.HelpBox("请先停止 Play，再导出工程。",MessageType.Info);
                EditorGUILayout.Space(12);
                if (GUILayout.Button("包配置检查与补齐",GUILayout.Height(28))) CorePackageCheckWindow.Open();
                using (new EditorGUI.DisabledScope(EditorApplication.isCompiling))
                    if (GUILayout.Button("构建前检查（YooAsset）",GUILayout.Height(30))) resourceCheck = YooAssetPrebuildCheck.CheckCurrent();
                if (resourceCheck == null) EditorGUILayout.HelpBox("点击上方按钮检查 Android YooAsset 是否已构建，以及离线资源是否已完整内置。",MessageType.Info);
                else
                {
                    EditorGUILayout.HelpBox(resourceCheck.Description,resourceCheck.Ready ? MessageType.Info : MessageType.Warning);
                    if (!string.IsNullOrEmpty(resourceCheck.OutputDirectory)) EditorGUILayout.SelectableLabel("资源构建目录："+resourceCheck.OutputDirectory,EditorStyles.wordWrappedMiniLabel,GUILayout.Height(36));
                }
                EditorGUILayout.Space(6);
                using (new EditorGUI.DisabledScope(problem != null || environment != null || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling))
                    if (GUILayout.Button("构建资源并导出安卓工程",GUILayout.Height(38))) AndroidProjectExporter.RequestExport();
            }
            if (settings.pending)
            {
                EditorGUILayout.HelpBox(settings.status ?? "等待 Android 平台准备完成…",MessageType.Info);
                if (GUILayout.Button("取消等待导出")) { settings.pending = false; settings.status = "已取消等待导出。"; settings.Persist(); }
            }
            else if (!string.IsNullOrEmpty(settings.status)) EditorGUILayout.HelpBox(settings.status,MessageType.None);
            if (Directory.Exists(settings.outputPath) && GUILayout.Button("打开导出目录")) EditorUtility.RevealInFinder(settings.outputPath);
            EditorGUILayout.EndScrollView();
        }
    }
}
