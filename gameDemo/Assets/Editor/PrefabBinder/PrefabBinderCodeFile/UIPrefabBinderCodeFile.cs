using System;

using UnityEditor;
namespace GameDemo
{
public class UIPrefabBinderCodeFile : IPrefabBinderCodeFile
{
    public PrefabBinderCodeFileRes GenerateCodeFileRes(MonoScript monoScript)
    {
        PrefabBinderCodeFileRes res = new();
        if (monoScript == null)
        {
            res.isUseable = false;
            return res;
        }

        bool isBaseUI = IsBaseUIScript(monoScript);
        if (isBaseUI)
        {
            res.scriptPath = AssetDatabase.GetAssetPath(monoScript);
            res.className = monoScript.name;
            res.isUseable = true;
        }
        return res;
    }

    /// <summary>
    /// 判断MonoScript是否继承自BaseUI
    /// </summary>
    /// <param name="monoScript">要检查的MonoScript对象</param>
    /// <returns>如果继承自BaseUI返回true，否则返回false</returns>
    private bool IsBaseUIScript(MonoScript monoScript)
    {
        if (monoScript == null)
            return false;

        try
        {
            // 获取MonoScript对应的类型
            Type scriptType = monoScript.GetClass();

            // 检查类型是否有效且继承自BaseUI
            return scriptType != null &&
                   scriptType.IsSubclassOf(typeof(UIView));
        }
        catch (Exception)
        {
            // 如果获取类型失败，回退到字符串检查
            return monoScript.text.Contains("MonoBehaviour");
        }
    }

    public bool TryGetMonoScript(PrefabBinder prefabBinder, out MonoScript monoScript)
    {
        // 检查PrefabBinder是否绑定了BaseView组件
        if (prefabBinder.TryGetComponent<UIView>(out var view))
        {
            monoScript = MonoScript.FromMonoBehaviour(view);
            return monoScript != null;
        }


        monoScript = null;
        return false;
    }

    /// <summary>
    /// 通过脚本名称查找对应的MonoScript
    /// </summary>
    /// <param name="scriptName">脚本名称（不包含.cs扩展名）</param>
    /// <returns>找到的MonoScript对象，如果未找到则返回null</returns>
    private MonoScript FindMonoScriptByName(string scriptName)
    {
        if (string.IsNullOrEmpty(scriptName))
            return null;

        // 在项目中查找所有MonoScript资源
        string[] guids = AssetDatabase.FindAssets($"t:MonoScript {scriptName}");

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            MonoScript monoScript = AssetDatabase.LoadAssetAtPath<MonoScript>(assetPath);

            if (monoScript != null && monoScript.name == scriptName)
            {
                return monoScript;
            }
        }

        return null;
    }
}
}

