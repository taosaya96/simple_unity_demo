using System;
using UnityEditor;
using UnityEngine;

namespace GameDemo
{
    public sealed class CorePackageCheckWindow : EditorWindow
    {
        private CorePackageCheckResult report;
        private string error;
        [SerializeField] private string status;
        private Vector2 scroll;
        [MenuItem("工具/包配置检查与补齐",false,11)]
        public static void Open()
        {
            var window=GetWindow<CorePackageCheckWindow>("包配置检查与补齐");
            window.minSize=new Vector2(480,480); window.RefreshReport(); window.Show();
        }
        private void OnEnable() => RefreshReport();
        private void RefreshReport()
        {
            try { report=CorePackageChecker.CheckCurrent(); error=null; }
            catch(Exception e) { report=null; error=e.Message; }
            Repaint();
        }
        private void OnGUI()
        {
            scroll=EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.Space(10);
            EditorGUILayout.HelpBox("检查 UnitySkills、UIParticle、UniTask、YooAsset 及 scopedRegistries。只补缺失项，保留已有版本、Git 来源和其他包配置。",MessageType.Info);
            if(error!=null) EditorGUILayout.HelpBox(error,MessageType.Error);
            if(report!=null)
            {
                foreach(var item in report.Packages)
                {
                    EditorGUILayout.Space(6);
                    EditorGUILayout.LabelField(item.Requirement.Label,EditorStyles.boldLabel);
                    EditorGUILayout.LabelField(item.Requirement.Name,EditorStyles.miniLabel);
                    EditorGUILayout.HelpBox(item.Status,item.Duplicate||item.Missing?MessageType.Warning:MessageType.Info);
                    var source=item.Embedded ? "Assets/Plugins/UniTask" : item.DeclaredSource ?? item.Requirement.Source;
                    EditorGUILayout.SelectableLabel("来源："+source,EditorStyles.wordWrappedMiniLabel,GUILayout.Height(32));
                    if(item.DeclaredSource!=null&&item.DeclaredSource!=item.Requirement.Source)
                        EditorGUILayout.LabelField("与基准来源/版本不同，补齐时保留现有值。",EditorStyles.wordWrappedMiniLabel);
                }
                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField("YooAsset scopedRegistries",EditorStyles.boldLabel);
                EditorGUILayout.HelpBox(report.YooRegistryDescription,report.MissingYooRegistry?MessageType.Warning:MessageType.Info);
                if(report.DuplicateCount>0) EditorGUILayout.HelpBox("UniTask 同时存在 UPM 与 Assets/Plugins 两份安装。请选定保留一种；本工具不会自动删除任何一份。",MessageType.Warning);
                EditorGUILayout.Space(8);
                EditorGUILayout.LabelField($"缺失包：{report.MissingCount}    重复安装：{report.DuplicateCount}    注册表：{(report.MissingYooRegistry?"待补齐":"已满足")}",EditorStyles.boldLabel);
            }
            if(GUILayout.Button("重新检查",GUILayout.Height(28))) RefreshReport();
            using(new EditorGUI.DisabledScope(report==null||!report.NeedsChanges||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||BuildPipeline.isBuildingPlayer))
                if(GUILayout.Button("添加缺失包 / scopedRegistries 并解析",GUILayout.Height(34)))
                {
                    try { status=CorePackageChecker.AddMissingToProject(); }
                    catch(Exception e) { status="补齐失败："+e.Message; Debug.LogException(e); }
                    RefreshReport();
                }
            if(!string.IsNullOrEmpty(status)) EditorGUILayout.HelpBox(status,MessageType.Info);
            EditorGUILayout.EndScrollView();
        }
    }
}
