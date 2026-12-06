using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace GameDemo
{
[CustomEditor(typeof(PrefabBinder), true)]
public class PrefabBinderInspector : Editor
{
    private List<IPrefabBinderCodeFile> prefabBinderCodeFiles = new List<IPrefabBinderCodeFile>()
    {
        new UIPrefabBinderCodeFile(),
    };
    public override void OnInspectorGUI()
    {
        AutoBind();

        // 使用SerializedObject更新数据
        serializedObject.Update();

        // 创建一个自定义的 GUIStyle
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.normal.textColor = Color.green;
        buttonStyle.fixedHeight = 50;
        if (GUILayout.Button("打开PrefabSlot编辑器", buttonStyle))
        {
            PrefabBinderEditor.SlotWindow();
        }

        GUI.enabled = false;
        // 绘制其他默认字段（除了BindScript）
        DrawPropertiesExcluding(serializedObject, "BindScript");
        GUI.enabled = true;

        // 自定义绘制BindComponent字段
        DrawBindComponentField((PrefabBinder)target);

        // 应用修改
        serializedObject.ApplyModifiedProperties();
    }

    /// <summary>
    /// 自动检查PrefabBinder的BindComponent字段，如果为空则尝试绑定第一个可用的MonoScript
    /// </summary>
    private void AutoBind()
    {
        var prefabBinder = (PrefabBinder)target;
        if (prefabBinder != null && prefabBinder.BindScript == null)
        {
            foreach (var binder in prefabBinderCodeFiles)
            {
                if (binder.TryGetMonoScript(prefabBinder, out MonoScript component))
                {
                    prefabBinder.BindScript = component;
                    break; // 找到第一个可用的MonoScript
                }
            }
        }
    }

    /// <summary>
    /// 自定义绘制BindComponent字段，限制只能选择Component或MonoScript类型
    /// </summary>
    /// <param name="prefabBinder">PrefabBinder实例</param>
    private void DrawBindComponentField(PrefabBinder prefabBinder)
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.PrefixLabel("Bind Script");

        var currentObject = prefabBinder.BindScript;
        var newObject = EditorGUILayout.ObjectField(currentObject, typeof(UnityEngine.Object), true);

        // 验证选择的对象类型
        if (newObject != currentObject)
        {
            if (newObject == null)
            {
                // 用户手动清除了对象
                prefabBinder.BindScript = null;
                EditorUtility.SetDirty(prefabBinder);
            }
            else if (IsValidObjectType(newObject))
            {
                if (newObject is MonoScript monoScript)
                {
                    prefabBinder.BindScript = monoScript;
                }
                else if (newObject is MonoBehaviour component)
                {
                    prefabBinder.BindScript = MonoScript.FromMonoBehaviour(component);
                }
                EditorUtility.SetDirty(prefabBinder);
            }
            else
            {
                // 如果类型不匹配，显示错误信息并保持原值
                if (newObject != null)
                {
                    EditorUtility.DisplayDialog("类型错误",
                        $"BindComponent只能选择Component或MonoScript类型的对象！\n当前选择的是：{newObject.GetType().Name}", "确定");
                }
            }
        }

        EditorGUILayout.EndHorizontal();
    }

    /// <summary>
    /// 验证对象类型是否有效
    /// </summary>
    /// <param name="obj">要验证的对象</param>
    /// <returns>是否为Component或MonoScript类型</returns>
    private bool IsValidObjectType(UnityEngine.Object obj)
    {
        if (obj == null)
            return true; // 允许为null

        return obj is MonoBehaviour || obj is MonoScript;
    }
}

}

