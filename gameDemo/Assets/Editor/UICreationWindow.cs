using System.IO;
using UnityEditor;
using UnityEngine;

namespace GameDemo
{
    public sealed class UICreationWindow : EditorWindow
    {
        [SerializeField] private string uiName = "";
        [SerializeField] private string codeFolder = "Assets/Game/Scripts/UI";
        [SerializeField] private string prefabFolder = "Assets/Game/Res/UI";
        [SerializeField] private UILayer layer;
        [SerializeField] private UIWindowAnimationPreset animation;

        [MenuItem("工具/新建 UI", false, 5)]
        public static void Open()
        {
            var window = GetWindow<UICreationWindow>("新建 UI");
            window.minSize = new Vector2(480, 300);
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(8);
            uiName = EditorGUILayout.TextField("UI 名称 / 类名", uiName);
            FolderField("代码目录", ref codeFolder);
            FolderField("预制体目录", ref prefabFolder);
            layer = (UILayer)EditorGUILayout.EnumPopup("界面层级", layer);
            animation = (UIWindowAnimationPreset)EditorGUILayout.EnumPopup("Content 窗口动画", animation);
            EditorGUILayout.HelpBox("窗口动画只作用于 Content；根节点和预制体自带遮罩不参与动画。", MessageType.None);
            EditorGUILayout.HelpBox("生成 UIView 脚本及同名预制体，默认包含 MASK、防点击穿透组件、Content 和 PrefabBinder 节点绑定。", MessageType.Info);
            if (!prefabFolder.Replace('\\', '/').StartsWith("Assets/Game/Res/"))
                EditorGUILayout.HelpBox("所选预制体目录不在默认 YooAsset 采集根目录内，请自行配置采集规则。", MessageType.Info);
            if (UICreationService.HasPending)
            {
                EditorGUILayout.HelpBox(UICreationService.Status ?? "上次创建仍在等待编译，完成后会继续绑定预制体。", MessageType.Info);
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("重试完成绑定")) UICreationService.TryComplete();
                    if (GUILayout.Button("取消待处理任务")) UICreationService.CancelPending();
                }
            }
            else
            {
                var error = UICreationService.Validate(uiName.Trim(), codeFolder, prefabFolder);
                if (!string.IsNullOrWhiteSpace(uiName) && error != null) EditorGUILayout.HelpBox(error, MessageType.Warning);
                if (EditorApplication.isCompiling)
                    EditorGUILayout.HelpBox("Unity 正在编译脚本，编译完成后即可生成。", MessageType.Info);
                else if (EditorApplication.isPlayingOrWillChangePlaymode)
                    EditorGUILayout.HelpBox("当前处于播放模式。点击下方按钮将先退出播放，再自动生成并绑定 UI。", MessageType.Info);
                using (new EditorGUI.DisabledScope(error != null || EditorApplication.isCompiling))
                    if (GUILayout.Button(EditorApplication.isPlayingOrWillChangePlaymode ? "退出播放模式并生成" : "生成代码与预制体", GUILayout.Height(32)))
                    {
                        try { UICreationService.CreateAfterStoppingPlayMode(uiName, codeFolder, prefabFolder, layer, animation); }
                        catch (System.Exception exception) { EditorUtility.DisplayDialog("新建 UI", exception.Message, "确定"); }
                    }
                if (!string.IsNullOrEmpty(UICreationService.Status)) EditorGUILayout.HelpBox(UICreationService.Status, MessageType.Info);
            }
        }

        private static void FolderField(string label, ref string value)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                value = EditorGUILayout.TextField(label, value);
                if (GUILayout.Button("选择", GUILayout.Width(48)))
                {
                    var selected = EditorUtility.OpenFolderPanel(label, Directory.Exists(value) ? Path.GetFullPath(value) : Application.dataPath, "");
                    if (string.IsNullOrEmpty(selected)) return;
                    var relative = FileUtil.GetProjectRelativePath(selected);
                    if (relative == "Assets" || relative.StartsWith("Assets/")) value = relative;
                    else EditorUtility.DisplayDialog("目录无效", "请选择当前项目 Assets 内的目录。", "确定");
                }
            }
        }

        private void OnInspectorUpdate() => Repaint();
    }
}
