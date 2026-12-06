using System;
using UnityEditor;
using UnityEngine;
namespace GameDemo
{
public class MonoBinderCodeFile : IPrefabBinderCodeFile
{
    public PrefabBinderCodeFileRes GenerateCodeFileRes(MonoScript monoScript)
    {
        PrefabBinderCodeFileRes res = new();
        if (monoScript == null)
        {
            res.isUseable = false;
            return res;
        }

        bool isMono = IsMonoBehaviourScript(monoScript);
        if (isMono)
        {
            res.scriptPath = AssetDatabase.GetAssetPath(monoScript);
            res.className = monoScript.name;
            res.isUseable = true;
        }
        return res;
    }



    /// <summary>
    /// 判断MonoScript是否继承自MonoBehaviour
    /// </summary>
    /// <param name="monoScript">要检查的MonoScript对象</param>
    /// <returns>如果继承自MonoBehaviour返回true，否则返回false</returns>
    private bool IsMonoBehaviourScript(MonoScript monoScript)
    {
        if (monoScript == null)
            return false;

        try
        {
            // 获取MonoScript对应的类型
            Type scriptType = monoScript.GetClass();

            // 检查类型是否有效且继承自MonoBehaviour
            return scriptType != null &&
                   scriptType.IsSubclassOf(typeof(MonoBehaviour));
        }
        catch (Exception)
        {
            // 如果获取类型失败，回退到字符串检查
            return monoScript.text.Contains("MonoBehaviour");
        }
    }

    public bool TryGetMonoScript(PrefabBinder prefabBinder, out MonoScript monoScript)
    {
        monoScript = null;
        return false;
    }
}
}

