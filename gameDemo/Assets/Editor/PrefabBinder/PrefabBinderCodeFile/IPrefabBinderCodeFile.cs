using UnityEditor;
using UnityEngine;

namespace GameDemo
{
public interface IPrefabBinderCodeFile
{
    public PrefabBinderCodeFileRes GenerateCodeFileRes(MonoScript monoScript);
    public bool TryGetMonoScript(PrefabBinder prefabBinder, out MonoScript monoScript);
}

public struct PrefabBinderCodeFileRes
{
    public bool isUseable;
    public string className;
    public string scriptPath;
}
}

