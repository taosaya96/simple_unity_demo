using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GameDemo
{
    [InitializeOnLoad]
    public static class UICreationService
    {
        [JsonObject(MemberSerialization.OptIn)]
        private sealed class Request
        {
            [JsonProperty("name")] public string Name;
            [JsonProperty("codeFolder")] public string CodeFolder;
            [JsonProperty("prefabFolder")] public string PrefabFolder;
            [JsonProperty("layer")] public UILayer Layer;
            [JsonProperty("fade")] public bool Fade;
            [JsonProperty("animation")] public UIWindowAnimationPreset Animation;
            [JsonProperty("needsCreation")] public bool NeedsCreation;
        }

        private static string Key => "GameDemo.UICreation.Pending." + Application.dataPath;
        public static bool HasPending => EditorPrefs.HasKey(Key);
        public static string Status { get; private set; }
        private static double nextCheck;
        private static bool completing;
        private static readonly string[] Keywords = ("__arglist __makeref __reftype __refvalue abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using virtual void volatile while").Split(' ');

        static UICreationService()
        {
            EditorApplication.update += Update;
            CompilationPipeline.compilationFinished += _ => EditorApplication.delayCall += TryComplete;
            EditorApplication.delayCall += TryComplete;
        }

        public static string Validate(string name, string codeFolder, string prefabFolder)
        {
            if (HasPending) return "上一个 UI 尚未完成，请先等待、重试或取消。";
            if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name, @"^[A-Za-z_][A-Za-z0-9_]*$") || Keywords.Contains(name))
                return "UI 名称须为有效 C# 类名：英文字母或下划线开头，可包含数字，不能使用关键字。";
            try
            {
                codeFolder = NormalizeFolder(codeFolder);
                prefabFolder = NormalizeFolder(prefabFolder);
            }
            catch (ArgumentException exception) { return exception.Message; }
            if (codeFolder.Split('/').Any(p => string.Equals(p, "Editor", StringComparison.OrdinalIgnoreCase)))
                return "UI 脚本不能生成到 Editor 目录。";
            if (prefabFolder.Split('/').Any(p => string.Equals(p, "Editor", StringComparison.OrdinalIgnoreCase)))
                return "UI 预制体不能生成到 Editor 目录。";
            var directory = codeFolder;
            while (true)
            {
                if (Directory.Exists(directory) && (Directory.GetFiles(directory, "*.asmdef").Length > 0 || Directory.GetFiles(directory, "*.asmref").Length > 0))
                    return "请选择公共程序集目录，不要放入独立 asmdef/asmref 管理的目录。";
                if (directory == "Assets") break;
                directory = directory.Substring(0, directory.LastIndexOf('/'));
            }
            if (File.Exists(codeFolder + "/" + name + ".cs") || File.Exists(prefabFolder + "/" + name + ".prefab"))
                return "目标脚本或预制体已存在，不会覆盖。";
            if (AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetType("GameDemo." + name, false) != null))
                return "GameDemo 命名空间中已经存在同名类型。";
            if (AssetDatabase.FindAssets(name + " t:MonoScript").Any(g => string.Equals(Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g)), name, StringComparison.OrdinalIgnoreCase)))
                return "项目中已有同名脚本，请换一个 UI 名称。";
            return null;
        }

        public static void CreateAfterStoppingPlayMode(string name, string codeFolder, string prefabFolder, UILayer layer, bool fade = false)
            => CreateAfterStoppingPlayMode(name, codeFolder, prefabFolder, layer, fade ? UIWindowAnimationPreset.Fade : UIWindowAnimationPreset.None);

        public static void CreateAfterStoppingPlayMode(string name, string codeFolder, string prefabFolder, UILayer layer, UIWindowAnimationPreset animation)
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Create(name, codeFolder, prefabFolder, layer, animation);
                return;
            }
            if (EditorApplication.isCompiling) throw new InvalidOperationException("正在编译，请等待编译完成。");
            name = name?.Trim();
            var error = Validate(name, codeFolder, prefabFolder);
            if (error != null) throw new ArgumentException(error);
            if (!Enum.IsDefined(typeof(UILayer), layer)) throw new ArgumentException("无效 UI 层级。");
            if (!Enum.IsDefined(typeof(UIWindowAnimationPreset), animation)) throw new ArgumentException("无效窗口动画预置。");
            var request = new Request
            {
                Name = name, CodeFolder = NormalizeFolder(codeFolder), PrefabFolder = NormalizeFolder(prefabFolder),
                Layer = layer, Animation = animation, NeedsCreation = true
            };
            EditorPrefs.SetString(Key, JsonCore.Serialize(request));
            nextCheck = 0;
            Status = "正在退出播放模式，退出后会自动生成代码并绑定预制体。";
            EditorApplication.isPlaying = false;
        }

        public static void Create(string name, string codeFolder, string prefabFolder, UILayer layer, bool fade = false)
            => Create(name, codeFolder, prefabFolder, layer, fade ? UIWindowAnimationPreset.Fade : UIWindowAnimationPreset.None);

        public static void Create(string name, string codeFolder, string prefabFolder, UILayer layer, UIWindowAnimationPreset animation)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
                throw new InvalidOperationException("请在编辑模式且编译完成后创建 UI。");
            name = name?.Trim();
            var error = Validate(name, codeFolder, prefabFolder);
            if (error != null) throw new ArgumentException(error);
            if (!Enum.IsDefined(typeof(UILayer), layer)) throw new ArgumentException("无效 UI 层级。");
            if (!Enum.IsDefined(typeof(UIWindowAnimationPreset), animation)) throw new ArgumentException("无效窗口动画预置。");
            var request = new Request { Name = name, CodeFolder = NormalizeFolder(codeFolder), PrefabFolder = NormalizeFolder(prefabFolder), Layer = layer, Animation = animation };
            Directory.CreateDirectory(request.CodeFolder);
            Directory.CreateDirectory(request.PrefabFolder);
            var scriptPath = request.CodeFolder + "/" + name + ".cs";
            // CreateNew also protects against a file appearing after validation.
            using (var stream = new FileStream(scriptPath, FileMode.CreateNew, FileAccess.Write))
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false))) writer.Write(Template(name));
            EditorPrefs.SetString(Key, JsonCore.Serialize(request));
            nextCheck = 0;
            Status = "脚本已生成，正在等待编译，完成后会自动创建并绑定预制体。";
            AssetDatabase.Refresh();
            CompilationPipeline.RequestScriptCompilation();
        }

        public static void CancelPending()
        {
            EditorPrefs.DeleteKey(Key);
            nextCheck = 0;
            Status = "已取消后续预制体生成；已生成的脚本保留。";
        }

        public static void TryComplete()
        {
            if (!HasPending || completing || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!JsonCore.TryDeserialize<Request>(EditorPrefs.GetString(Key), out var request) || request == null)
            {
                Status = "待处理记录无效，请取消后重新创建。";
                return;
            }
            if (request.NeedsCreation)
            {
                var pending = EditorPrefs.GetString(Key);
                EditorPrefs.DeleteKey(Key);
                try { Create(request.Name, request.CodeFolder, request.PrefabFolder, request.Layer, AnimationOf(request)); }
                catch (Exception exception)
                {
                    EditorPrefs.SetString(Key, pending);
                    Status = "自动生成未完成：" + exception.Message + "。可重试或取消。";
                    nextCheck = double.PositiveInfinity;
                    Debug.LogException(exception);
                }
                return;
            }
            var scriptPath = request.CodeFolder + "/" + request.Name + ".cs";
            var script = AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath);
            var type = script != null ? script.GetClass() : null;
            if (type == null) { Status = "等待脚本编译；若长时间未完成，请检查 Console 的编译错误后重试。"; return; }
            if (type.FullName != "GameDemo." + request.Name || !typeof(UIView).IsAssignableFrom(type) || type.IsAbstract)
            {
                Status = "脚本类型与创建请求不一致，请检查脚本后重试或取消。";
                return;
            }
            completing = true;
            var prefabPath = request.PrefabFolder + "/" + request.Name + ".prefab";
            GameObject instance = null;
            Scene preview = default;
            try
            {
                if (File.Exists(prefabPath)) throw new IOException("预制体已存在，已停止创建以避免覆盖：" + prefabPath);
                Directory.CreateDirectory(request.PrefabFolder);
                AssetDatabase.Refresh();
                preview = EditorSceneManager.NewPreviewScene();
                instance = EditorUtility.CreateGameObjectWithHideFlags(request.Name, HideFlags.HideAndDontSave, typeof(RectTransform));
                SceneManager.MoveGameObjectToScene(instance, preview);
                instance.hideFlags = HideFlags.None;
                var rect = instance.GetComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                var mask = new GameObject("MASK", typeof(RectTransform), typeof(Image), typeof(UIInputBlocker));
                var maskRect = mask.GetComponent<RectTransform>();
                maskRect.SetParent(rect, false);
                maskRect.anchorMin = Vector2.zero;
                maskRect.anchorMax = Vector2.one;
                maskRect.offsetMin = maskRect.offsetMax = Vector2.zero;
                var maskImage = mask.GetComponent<Image>();
                maskImage.color = new Color(0, 0, 0, 0.5f);
                maskImage.raycastTarget = true;
                var content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>();
                content.SetParent(rect, false);
                content.anchorMin = Vector2.zero;
                content.anchorMax = Vector2.one;
                content.offsetMin = content.offsetMax = Vector2.zero;
                var binder = instance.AddComponent<PrefabBinder>();
                binder.items.Add(new PrefabBinder.Item { name = "MASK_Image", obj = maskImage });
                binder.items.Add(new PrefabBinder.Item { name = "Content_RecTrans", obj = content });
                binder.BindScript = script;
                var view = instance.AddComponent(type);
                var serialized = new SerializedObject(view);
                serialized.FindProperty("layer").enumValueIndex = (int)request.Layer;
                serialized.FindProperty("content").objectReferenceValue = content;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                var animation = AnimationOf(request);
                if (animation != UIWindowAnimationPreset.None)
                {
                    content.gameObject.AddComponent<CanvasGroup>();
                    var transition = animation == UIWindowAnimationPreset.Fade
                        ? (UIWindowTransition)instance.AddComponent<UIFadeTransition>() : instance.AddComponent<UIWindowTransition>();
                    var settings = new SerializedObject(transition);
                    settings.FindProperty("preset").enumValueIndex = (int)animation;
                    settings.ApplyModifiedPropertiesWithoutUndo();
                }
                var prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath, out var success);
                if (!success || prefab == null || prefab.GetComponent(type) == null)
                    throw new IOException("预制体保存或脚本绑定验证失败：" + prefabPath);
                EditorPrefs.DeleteKey(Key);
                Status = "创建完成：" + prefabPath;
                Selection.activeObject = prefab;
                EditorGUIUtility.PingObject(prefab);
                Debug.Log("UI_CREATE_PASS：" + scriptPath + " → " + prefabPath + "，已绑定 " + type.FullName, prefab);
            }
            catch (Exception exception)
            {
                Status = exception.Message + "。待处理记录已保留，可检查后重试或取消。";
                // Do not silently retry a failed save every editor frame.
                nextCheck = double.PositiveInfinity;
                Debug.LogException(exception);
            }
            finally
            {
                if (instance != null) UnityEngine.Object.DestroyImmediate(instance);
                if (preview.IsValid()) EditorSceneManager.ClosePreviewScene(preview);
                completing = false;
            }
        }

        private static UIWindowAnimationPreset AnimationOf(Request request) => request.Animation != UIWindowAnimationPreset.None
            ? request.Animation : request.Fade ? UIWindowAnimationPreset.Fade : UIWindowAnimationPreset.None;

        private static void Update()
        {
            if (!HasPending || EditorApplication.timeSinceStartup < nextCheck) return;
            nextCheck = EditorApplication.timeSinceStartup + 1;
            TryComplete();
        }

        private static string NormalizeFolder(string folder)
        {
            folder = (folder ?? "").Trim().Replace('\\', '/').TrimEnd('/');
            if (folder != "Assets" && !folder.StartsWith("Assets/", StringComparison.Ordinal)) throw new ArgumentException("目录必须位于本项目 Assets 内。");
            var absolute = Path.GetFullPath(folder);
            var assets = Path.GetFullPath(Application.dataPath).TrimEnd(Path.DirectorySeparatorChar);
            if (!absolute.Equals(assets, StringComparison.OrdinalIgnoreCase) && !absolute.StartsWith(assets + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("目录不能超出本项目 Assets。");
            if (folder.Split('/').Any(p => p == "." || p == ".." || string.IsNullOrWhiteSpace(p))) throw new ArgumentException("请使用规范的 Assets 相对目录。");
            return folder;
        }

        private static string Template(string name) =>
            "using UnityEngine;\nusing UnityEngine.UI;\n\nnamespace GameDemo\n{\n    public sealed class " + name + " : UIView\n    {\n" +
            "        #region PrefabBinder Auto Generated Code\n" +
            "        private PrefabBinder binder;\n        public Image MASK_Image { get; private set; }\n        public RectTransform Content_RecTrans { get; private set; }\n" +
            "        private void InitComponent()\n        {\n            binder = GetComponent<PrefabBinder>();\n            binder.Init();\n            MASK_Image = binder.GetObj<Image>(\"MASK_Image\");\n            Content_RecTrans = binder.GetObj<RectTransform>(\"Content_RecTrans\");\n        }\n" +
            "        #endregion PrefabBinder Auto Generated Code\n\n" +
            "        protected override void OnCreate()\n        {\n            InitComponent();\n            // 绑定一次性按钮事件。\n        }\n\n" +
            "        protected override void OnOpen(object data) => RefreshView(data);\n" +
            "        protected override void OnRefresh(object data) => RefreshView(data);\n\n" +
            "        private void RefreshView(object data)\n        {\n            // 更新界面内容。\n        }\n\n" +
            "        protected override void OnClose()\n        {\n            // 清理本次打开产生的监听和任务。\n        }\n    }\n}\n";
    }
}
