using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace GameDemo
{
    public static class GamePreviewTools
    {
        private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        [MenuItem("工具/Game 预览/添加手机预览设置", false, 50)]
        public static void AddMobilePreviewPresets()
        {
            try
            {
                EnsureMobilePresets();
                EditorUtility.DisplayDialog("Game 预览设置", "手机（750:1334 比例）\n全面屏手机（1080×2340 固定分辨率）\n\n已添加或已存在，不会重复添加。", "确定");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog("Game 预览设置", "添加失败：" + exception.GetBaseException().Message, "确定");
            }
        }

        // Unity exposes Game View sizes through internal editor APIs. Keep the adapter isolated here.
        // Returns the number added across platform groups; does not change build target or selected size.
        public static int EnsureMobilePresets()
        {
            var assembly = typeof(Editor).Assembly;
            var sizesType = RequiredType(assembly, "UnityEditor.GameViewSizes");
            var groupType = RequiredType(assembly, "UnityEditor.GameViewSizeGroupType");
            var sizeType = RequiredType(assembly, "UnityEditor.GameViewSize");
            var sizeModeType = RequiredType(assembly, "UnityEditor.GameViewSizeType");
            var instance = sizesType.BaseType.GetProperty("instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            if (instance == null) throw new NotSupportedException("无法读取 Game View 分辨率设置。");
            var getGroup = sizesType.GetMethod("GetGroup", Members, null, new[] { groupType }, null);
            var save = sizesType.GetMethod("SaveToHDD", Members, null, Type.EmptyTypes, null);
            if (getGroup == null || save == null) throw new NotSupportedException("当前 Unity 的 Game View 设置接口不兼容。");
            var aspect = Enum.Parse(sizeModeType, "AspectRatio");
            var fixedResolution = Enum.Parse(sizeModeType, "FixedResolution");
            var added = 0;
            foreach (var name in new[] { "Standalone", "Android", "iOS" })
            {
                if (!Enum.IsDefined(groupType, name)) continue;
                var group = getGroup.Invoke(instance, new[] { Enum.Parse(groupType, name) });
                added += EnsureSize(group, sizeType, aspect, 750, 1334, "手机");
                added += EnsureSize(group, sizeType, fixedResolution, 1080, 2340, "全面屏手机");
            }
            save.Invoke(instance, null);
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            Debug.Log("Game 预览设置已就绪：手机 750:1334（比例）、全面屏手机 1080×2340（固定分辨率）。");
            return added;
        }

        private static int EnsureSize(object group, Type sizeType, object mode, int width, int height, string label)
        {
            var type = group.GetType();
            var countMethod = type.GetMethod("GetTotalCount", Members, null, Type.EmptyTypes, null);
            var getSize = type.GetMethod("GetGameViewSize", Members, null, new[] { typeof(int) }, null);
            var addSize = type.GetMethod("AddCustomSize", Members, null, new[] { sizeType }, null);
            var widthProperty = sizeType.GetProperty("width", Members);
            var heightProperty = sizeType.GetProperty("height", Members);
            var modeProperty = sizeType.GetProperty("sizeType", Members);
            if (countMethod == null || getSize == null || addSize == null || widthProperty == null || heightProperty == null || modeProperty == null)
                throw new NotSupportedException("无法访问 Game View 分辨率列表。");
            var count = (int)countMethod.Invoke(group, null);
            for (var index = 0; index < count; index++)
            {
                var item = getSize.Invoke(group, new object[] { index });
                if ((int)widthProperty.GetValue(item) == width && (int)heightProperty.GetValue(item) == height && modeProperty.GetValue(item).Equals(mode))
                    return 0;
            }
            var size = Activator.CreateInstance(sizeType, Members, null, new object[] { mode, width, height, label }, null);
            addSize.Invoke(group, new[] { size });
            return 1;
        }

        private static Type RequiredType(Assembly assembly, string name) =>
            assembly.GetType(name) ?? throw new NotSupportedException("当前 Unity 缺少编辑器类型：" + name);
    }
}
