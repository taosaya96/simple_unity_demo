using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GameDemo
{
    [CustomEditor(typeof(UIView), true), CanEditMultipleObjects]
    public sealed class UIViewInspector : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("窗口动画（仅 Content）", EditorStyles.boldLabel);
            var view = (UIView)target;
            var transition = view.GetComponent<UITransition>();
            var window = transition as UIWindowTransition;
            if (transition != null && window == null)
            {
                EditorGUILayout.HelpBox("该 UI 正在使用自定义 UITransition，预置不会覆盖它。请先移除自定义组件，再选择窗口动画。", MessageType.Info);
                return;
            }
            var preset = window != null ? window.Preset : UIWindowAnimationPreset.None;
            var mixed = false;
            var custom = false;
            foreach (UIView selected in targets)
            {
                var other = selected.GetComponent<UITransition>();
                var otherWindow = other as UIWindowTransition;
                custom |= other != null && otherWindow == null;
                mixed |= (otherWindow != null ? otherWindow.Preset : UIWindowAnimationPreset.None) != preset;
            }
            var playing = EditorApplication.isPlayingOrWillChangePlaymode;
            if (playing) EditorGUILayout.HelpBox("请退出播放模式后修改窗口动画预置。", MessageType.Info);
            if (custom) EditorGUILayout.HelpBox("选中的 UI 包含自定义动画，请单独选择该 UI 编辑。", MessageType.Info);
            using (new EditorGUI.DisabledScope(playing || custom))
            {
                EditorGUI.showMixedValue = mixed;
                EditorGUI.BeginChangeCheck();
                var selectedPreset = (UIWindowAnimationPreset)EditorGUILayout.EnumPopup("窗口动画", preset);
                var changed = EditorGUI.EndChangeCheck();
                EditorGUI.showMixedValue = false;
                if (changed)
                {
                    foreach (UIView selected in targets) ApplyPreset(selected, selectedPreset);
                    GUIUtility.ExitGUI(); // Component creation / prefab reimport can rebuild this Inspector.
                }
                if (targets.Length == 1 && window != null)
                {
                    var settings = new SerializedObject(window);
                    settings.Update();
                    if (preset != UIWindowAnimationPreset.None)
                        EditorGUILayout.PropertyField(settings.FindProperty("duration"), new GUIContent("动画时长"));
                    if (preset == UIWindowAnimationPreset.Scale || preset == UIWindowAnimationPreset.FadeScale)
                        EditorGUILayout.PropertyField(settings.FindProperty("hiddenScale"), new GUIContent("起始缩放"));
                    if (preset >= UIWindowAnimationPreset.SlideFromBottom)
                        EditorGUILayout.PropertyField(settings.FindProperty("slideDistance"), new GUIContent("滑动距离"));
                    settings.ApplyModifiedProperties();
                }
            }
            if (view.Content == null && preset != UIWindowAnimationPreset.None)
                EditorGUILayout.HelpBox("请为 UIView 指定 Content 子节点，窗口动画不会作用于根节点或 MASK。", MessageType.Warning);
        }

        public static void ApplyPreset(UIView view, UIWindowAnimationPreset preset)
        {
            if (view == null) throw new ArgumentNullException(nameof(view));
            if (!Enum.IsDefined(typeof(UIWindowAnimationPreset), preset)) throw new ArgumentException("无效窗口动画预置。");
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("请退出播放模式后修改动画预置。");
            if (EditorUtility.IsPersistent(view))
            {
                var path = AssetDatabase.GetAssetPath(view);
                var assetRoot = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var relative = AnimationUtility.CalculateTransformPath(view.transform, assetRoot.transform);
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var node = string.IsNullOrEmpty(relative) ? root.transform : root.transform.Find(relative);
                    if (node == null) throw new InvalidOperationException("找不到预制体中的 UI 节点。");
                    Configure((UIView)node.GetComponent(view.GetType()), preset, false);
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            else Configure(view, preset, true);
        }

        private static void Configure(UIView view, UIWindowAnimationPreset preset, bool undo)
        {
            var transition = view.GetComponent<UITransition>();
            if (transition != null && !(transition is UIWindowTransition))
                throw new InvalidOperationException("该 UI 使用自定义动画，不能自动覆盖。");
            var window = transition as UIWindowTransition;
            if (window == null && preset == UIWindowAnimationPreset.None) return;
            if (window == null) window = undo ? Undo.AddComponent<UIWindowTransition>(view.gameObject) : view.gameObject.AddComponent<UIWindowTransition>();
            var settings = new SerializedObject(window);
            settings.FindProperty("preset").enumValueIndex = (int)preset;
            settings.FindProperty("m_Enabled").boolValue = true;
            settings.ApplyModifiedProperties();
            EditorUtility.SetDirty(window);
            if (PrefabUtility.IsPartOfPrefabInstance(window)) PrefabUtility.RecordPrefabInstancePropertyModifications(window);
            if (undo && view.gameObject.scene.IsValid()) EditorSceneManager.MarkSceneDirty(view.gameObject.scene);
        }
    }
}
