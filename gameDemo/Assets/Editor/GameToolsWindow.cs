using UnityEditor;
using UnityEngine;

namespace GameDemo
{
public sealed class GameToolsWindow : EditorWindow
{
    [MenuItem("工具/项目工具", false, 0)]
    private static void Open()
    {
        var window = GetWindow<GameToolsWindow>("项目工具");
        window.minSize = new Vector2(280, 350);
        window.Show();
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField("项目工具", EditorStyles.boldLabel);
        EditorGUILayout.Space(8);

        if (GUILayout.Button("新建 UI", GUILayout.Height(28))) UICreationWindow.Open();

        if (GUILayout.Button("构建工程 / 导出 Android", GUILayout.Height(28))) AndroidProjectExportWindow.Open();

        if (GUILayout.Button("包配置检查与补齐", GUILayout.Height(28))) CorePackageCheckWindow.Open();

        if (GUILayout.Button("添加手机 Game 预览", GUILayout.Height(28))) GamePreviewTools.AddMobilePreviewPresets();

        if (GUILayout.Button("PlayerPrefs 管理", GUILayout.Height(28)))
            Sabresaurus.PlayerPrefsEditor.PlayerPrefsEditor.Open();

        if (GUILayout.Button("YooAsset 资源采集", GUILayout.Height(28)))
            EditorApplication.ExecuteMenuItem("YooAsset/AssetBundle Collector");

        if (GUILayout.Button("YooAsset 资源构建", GUILayout.Height(28)))
            EditorApplication.ExecuteMenuItem("YooAsset/AssetBundle Builder");

        if (GUILayout.Button("定位游戏资源目录", GUILayout.Height(28)))
        {
            var folder = AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/Game/Res");
            Selection.activeObject = folder;
            EditorGUIUtility.PingObject(folder);
        }

        if (GUILayout.Button("打开持久化数据目录", GUILayout.Height(28)))
            EditorUtility.RevealInFinder(Application.persistentDataPath);

        EditorGUILayout.Space(8);
        EditorGUILayout.HelpBox("PlayerPrefs 存档由 Unity 管理，不保存在持久化数据目录中。", MessageType.Info);
    }
}

}

