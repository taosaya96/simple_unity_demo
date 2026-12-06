using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// PrefabBinder 代码生成器
/// 用于自动生成UI组件的绑定代码和事件处理方法
/// </summary>
namespace GameDemo
{
public class PrefabBinderCodeGenerator
{
    public Action<GUIContent> ShowNotification;

    #region 常量定义
    /// <summary>
    /// 代码生成常量
    /// </summary>
    private static class CodeConstants
    {
        public const string ON_CLICK_SUFFIX = "OnClick";
        public const string BINDER_FIELD_NAME = "binder";
        public const string INIT_METHOD_NAME = "InitComponent";
        public const string TAB = "    ";

        // 区域标记
        public const string REGION_COMPONENT_DEFINE = "#region 组件定义代码";
        public const string REGION_COMPONENT_INIT = "#region 组件初始化代码";
        public const string REGION_COMPONENT_EVENTS = "#region 组件事件";
        public const string ENDREGION = "#endregion";

        // 组件类型
        public const string BUTTON_TYPE = "Button";
        public const string TOGGLE_TYPE = "Toggle";
        public const string SLIDER_TYPE = "Slider";
        
        // 生成代码区域标识
        public const string GENERATED_CODE_REGION_START = "#region PrefabBinder Auto Generated Code";
        public const string GENERATED_CODE_REGION_END = "#endregion PrefabBinder Auto Generated Code";
    }

    /// <summary>
    /// 组件绑定配置
    /// </summary>
    private class ComponentBindingConfig
    {
        public string ComponentType { get; set; }
        public string MethodName { get; set; }
        public string ParameterType { get; set; }
        public bool HasEventHandler { get; set; }
    }

    /// <summary>
    /// 代码生成配置参数
    /// </summary>
    public class CodeGenerationOptions
    {
        /// <summary>
        /// 是否选择全部
        /// </summary>
        public bool IsSelectAll { get; set; } = true;

        /// <summary>
        /// 是否生成按钮点击事件代码
        /// </summary>
        public bool IsGenerateButtonClickCode { get; set; } = false;

        /// <summary>
        /// 是否生成开关事件代码
        /// </summary>
        public bool IsGenerateToggleClickCode { get; set; } = false;

        /// <summary>
        /// 是否生成滑动条事件代码
        /// </summary>
        public bool IsGenerateSliderClickCode { get; set; } = false;

        /// <summary>
        /// 是否为视图模式
        /// </summary>
        public bool IsView { get; set; } = false;

        /// <summary>
        /// 是否强制包含所有项目
        /// </summary>
        public bool IsForceAll { get; set; } = false;

        /// <summary>
        /// 创建默认配置
        /// </summary>
        /// <returns>默认配置实例</returns>
        public static CodeGenerationOptions Default => new CodeGenerationOptions();

        /// <summary>
        /// 创建复制代码的配置（不强制全部）
        /// </summary>
        /// <returns>复制代码配置实例</returns>
        public static CodeGenerationOptions ForCopy(bool isSelectAll = true, bool isGenerateButtonClickCode = false,
            bool isGenerateToggleClickCode = false, bool isGenerateSliderClickCode = false, bool isView = false)
        {
            return new CodeGenerationOptions
            {
                IsSelectAll = isSelectAll,
                IsGenerateButtonClickCode = isGenerateButtonClickCode,
                IsGenerateToggleClickCode = isGenerateToggleClickCode,
                IsGenerateSliderClickCode = isGenerateSliderClickCode,
                IsView = isView,
                IsForceAll = false
            };
        }

        /// <summary>
        /// 创建强制全部的配置
        /// </summary>
        /// <returns>强制全部配置实例</returns>
        public static CodeGenerationOptions ForceAll(bool isView = false)
        {
            return new CodeGenerationOptions
            {
                IsSelectAll = true,
                IsGenerateButtonClickCode = true,
                IsGenerateToggleClickCode = true,
                IsGenerateSliderClickCode = true,
                IsView = isView,
                IsForceAll = true
            };
        }
    }
    #endregion

    #region 辅助方法
    /// <summary>
    /// 获取简化的类型名称，移除Unity命名空间前缀
    /// </summary>
    /// <param name="type">类型</param>
    /// <returns>简化后的类型名称</returns>
    private string GetSimpleTypeName(Type type)
    {
        return type.ToString()
            .Replace("UnityEngine.UI.", "")
            .Replace("UnityEngine.", "");
    }

    /// <summary>
    /// 验证输入参数
    /// </summary>
    /// <param name="itemList">组件列表</param>
    /// <param name="errorMessage">错误信息</param>
    /// <returns>验证是否通过</returns>
    private bool ValidateInputs(List<PrefabBinder.Item> itemList, out string errorMessage)
    {
        errorMessage = string.Empty;

        if (itemList == null)
        {
            errorMessage = "组件列表不能为空";
            return false;
        }

        if (itemList.Count == 0)
        {
            errorMessage = "组件列表为空";
            return false;
        }

        // 检查空名称的项目
        var emptyNameItems = itemList
            .Where((item, index) => string.IsNullOrWhiteSpace(item.name))
            .ToList();

        if (emptyNameItems.Any())
        {
            errorMessage = "发现名称为空的组件项目";
            return false;
        }

        // 检查组件对象为空的项目
        var nullObjectItems = itemList
            .Where((item, index) => item.obj == null)
            .Select((item, index) => item.name)
            .ToList();

        if (nullObjectItems.Any())
        {
            errorMessage = $"发现组件对象为空的项目: {string.Join(", ", nullObjectItems)}";
            return false;
        }

        // 检查重复名称
        var duplicateNames = itemList
            .Where(item => !string.IsNullOrWhiteSpace(item.name)) // 过滤掉空名称（前面已经检查过）
            .GroupBy(x => x.name)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateNames.Any())
        {
            errorMessage = $"发现重复的组件名称: {string.Join(", ", duplicateNames)}";
            return false;
        }

        return true;
    }

    /// <summary>
    /// 获取组件绑定配置
    /// </summary>
    /// <param name="componentType">组件类型</param>
    /// <param name="options">代码生成选项</param>
    /// <returns>绑定配置</returns>
    private ComponentBindingConfig GetComponentBindingConfig(string componentType, CodeGenerationOptions options)
    {
        var config = new ComponentBindingConfig();

        switch (componentType)
        {
            case CodeConstants.BUTTON_TYPE when options.IsGenerateButtonClickCode:
                config.MethodName = "SetButton";
                config.ParameterType = "";
                config.HasEventHandler = true;
                break;
            case CodeConstants.TOGGLE_TYPE when options.IsGenerateToggleClickCode:
                config.MethodName = "SetToggle";
                config.ParameterType = "bool arg";
                config.HasEventHandler = true;
                break;
            case CodeConstants.SLIDER_TYPE when options.IsGenerateSliderClickCode:
                config.MethodName = "SetSlider";
                config.ParameterType = "float arg";
                config.HasEventHandler = true;
                break;
            default:
                config.MethodName = "GetObj";
                config.HasEventHandler = false;
                break;
        }

        return config;
    }
    #endregion

    #region 代码生成
    /// <summary>
    /// 生成完整的绑定代码，包括组件定义和初始化代码
    /// </summary>
    /// <param name="itemList">组件项目列表</param>
    /// <param name="options">代码生成选项</param>
    /// <returns>生成的完整代码字符串</returns>
    public string GenerateAllCode(List<PrefabBinder.Item> itemList, CodeGenerationOptions options)
    {
        if (!ValidateInputs(itemList, out string errorMessage))
        {
            Debug.LogError($"代码生成失败: {errorMessage}");
            return string.Empty;
        }

        string defineCode = GenerateDefineCode(itemList, options);
        string initCode = GenerateInitCode(itemList, options);
        return defineCode + initCode;
    }

    /// <summary>
    /// 生成组件定义代码
    /// </summary>
    /// <param name="itemList">组件项目列表</param>
    /// <param name="options">代码生成选项</param>
    /// <returns>生成的定义代码字符串</returns>
    public string GenerateDefineCode(List<PrefabBinder.Item> itemList, CodeGenerationOptions options)
    {
        var selectedItems = itemList.Where(item => item.select || options.IsForceAll).ToList();
        var content = new StringBuilder();

        if (options.IsSelectAll)
        {
            content.AppendLine(CodeConstants.REGION_COMPONENT_DEFINE);
            content.AppendLine($"private PrefabBinder {CodeConstants.BINDER_FIELD_NAME};");
        }

        foreach (var item in selectedItems)
        {
            var componentType = GetSimpleTypeName(item.obj.GetType());
            content.AppendLine($"public {componentType} {item.name} {{ get; private set; }}");
        }

        if (options.IsSelectAll)
        {
            content.AppendLine(CodeConstants.ENDREGION);
        }

        content.AppendLine();
        return content.ToString();
    }

    /// <summary>
    /// 生成组件初始化代码
    /// </summary>
    /// <param name="itemList">组件项目列表</param>
    /// <param name="options">代码生成选项</param>
    /// <returns>生成的初始化代码字符串</returns>
    public string GenerateInitCode(List<PrefabBinder.Item> itemList, CodeGenerationOptions options)
    {
        // 输入验证
        if (!ValidateInputs(itemList, out string errorMessage))
        {
            Debug.LogError($"初始化代码生成失败: {errorMessage}");
            return string.Empty;
        }

        var selectedItems = itemList.Where(item => item.select || options.IsForceAll).ToList();
        var eventHandlers = new Dictionary<string, List<string>>
        {
            [CodeConstants.BUTTON_TYPE] = new List<string>(),
            [CodeConstants.TOGGLE_TYPE] = new List<string>(),
            [CodeConstants.SLIDER_TYPE] = new List<string>()
        };

        var content = new StringBuilder();
        content.AppendLine();

        // 生成初始化方法头部
        if (options.IsSelectAll)
        {
            content.AppendLine(CodeConstants.REGION_COMPONENT_INIT);
            content.AppendLine($"private void {CodeConstants.INIT_METHOD_NAME}()");
            content.AppendLine("{");

            if (options.IsView)
                content.AppendLine($"{CodeConstants.TAB}{CodeConstants.BINDER_FIELD_NAME} = GetComponent<PrefabBinder>();");
            else
                content.AppendLine($"{CodeConstants.TAB}{CodeConstants.BINDER_FIELD_NAME} = GetComponent<PrefabBinder>();");

            content.AppendLine($"{CodeConstants.TAB}{CodeConstants.BINDER_FIELD_NAME}.Init();");
        }

        // 生成组件绑定代码
        foreach (var item in selectedItems)
        {
            var componentType = GetSimpleTypeName(item.obj.GetType());
            var config = GetComponentBindingConfig(componentType, options);

            if (config.HasEventHandler)
            {
                var eventHandlerName = $"{item.name}{CodeConstants.ON_CLICK_SUFFIX}";
                content.AppendLine($"{CodeConstants.TAB}{item.name} = {CodeConstants.BINDER_FIELD_NAME}.{config.MethodName}(\"{item.name}\", {eventHandlerName});");
                eventHandlers[componentType].Add(eventHandlerName);
            }
            else
            {
                content.AppendLine($"{CodeConstants.TAB}{item.name} = {CodeConstants.BINDER_FIELD_NAME}.{config.MethodName}<{componentType}>(\"{item.name}\");");
            }
        }

        // 结束初始化方法
        if (options.IsSelectAll)
        {
            content.AppendLine("}");
            content.AppendLine(CodeConstants.ENDREGION);
        }

        content.AppendLine();

        // 生成事件处理方法
        GenerateEventHandlers(content, eventHandlers, options.IsSelectAll);

        return content.ToString();
    }

    /// <summary>
    /// 生成事件处理方法
    /// </summary>
    /// <param name="content">字符串构建器</param>
    /// <param name="eventHandlers">事件处理器字典</param>
    /// <param name="isSelectAll">是否选择全部</param>
    private void GenerateEventHandlers(StringBuilder content, Dictionary<string, List<string>> eventHandlers, bool isSelectAll)
    {
        var totalEventCount = eventHandlers.Values.Sum(list => list.Count);

        if (isSelectAll && totalEventCount > 0)
        {
            content.AppendLine(CodeConstants.REGION_COMPONENT_EVENTS);
        }

        // 生成按钮事件处理方法
        foreach (var handler in eventHandlers[CodeConstants.BUTTON_TYPE])
        {
            content.AppendLine($"private void {handler}()");
            content.AppendLine("{");
            content.AppendLine();
            content.AppendLine("}");
            content.AppendLine();
        }

        // 生成开关事件处理方法
        foreach (var handler in eventHandlers[CodeConstants.TOGGLE_TYPE])
        {
            content.AppendLine($"private void {handler}(bool isOn)");
            content.AppendLine("{");
            content.AppendLine();
            content.AppendLine("}");
            content.AppendLine();
        }

        // 生成滑动条事件处理方法
        foreach (var handler in eventHandlers[CodeConstants.SLIDER_TYPE])
        {
            content.AppendLine($"private void {handler}(float value)");
            content.AppendLine("{");
            content.AppendLine();
            content.AppendLine("}");
            content.AppendLine();
        }

        if (isSelectAll && totalEventCount > 0)
        {
            content.AppendLine(CodeConstants.ENDREGION);
        }
    }

    /// <summary>
    /// 复制初始化代码到剪贴板
    /// </summary>
    /// <param name="itemList">组件项目列表</param>
    /// <param name="options">代码生成选项</param>
    public void CopyInitCode(List<PrefabBinder.Item> itemList, CodeGenerationOptions options)
    {
        TextEditor text = new TextEditor
        {
            text = GenerateInitCode(itemList, options)
        };
        text.SelectAll();
        text.Copy();
        ShowNotification(new GUIContent("初始化代码已复制至剪贴板"));
    }

    /// <summary>
    /// 复制定义代码到剪贴板
    /// </summary>
    /// <param name="itemList">组件项目列表</param>
    /// <param name="options">代码生成选项</param>
    public void CopyDefineCode(List<PrefabBinder.Item> itemList, CodeGenerationOptions options)
    {
        TextEditor text = new TextEditor
        {
            text = GenerateDefineCode(itemList, options)
        };
        text.SelectAll();
        text.Copy();
        ShowNotification(new GUIContent("定义代码已复制至剪贴板"));
    }

    /// <summary>
    /// 复制完整代码到剪贴板
    /// </summary>
    /// <param name="itemList">组件项目列表</param>
    /// <param name="options">代码生成选项</param>
    public void CopyCode(List<PrefabBinder.Item> itemList, CodeGenerationOptions options)
    {
        TextEditor text = new TextEditor
        {
            text = GenerateAllCode(itemList, options)
        };
        text.SelectAll();
        text.Copy();
        ShowNotification(new GUIContent("代码已复制至剪贴板"));
    }
    #endregion


    #region 代码文件生成
    public List<IPrefabBinderCodeFile> prefabBinderCodeFiles = new List<IPrefabBinderCodeFile>()
    {
        new UIPrefabBinderCodeFile(),
        new MonoBinderCodeFile()
    };

    /// <summary>
    /// 更新绑定组件的代码文件，修改为partial类并在其上方创建对应的Binder部分类
    /// </summary>
    public void UpdateBindComponentCode(PrefabBinder prefabBinder)
    {
        if (prefabBinder == null)
        {
            ShowNotification(new GUIContent("PrefabBinder 组件未找到，请先选择一个 PrefabSlot 对象"));
            return;
        }
        // 获取绑定组件的脚本路径
        var component = prefabBinder.BindScript;
        if (component == null)
        {
            ShowNotification(new GUIContent("绑定组件为空，请先选择一个组件"));
            return;
        }

        PrefabBinderCodeFileRes res = new();
        IPrefabBinderCodeFile prefabBinderCodeFile = null;
        foreach (var binder in prefabBinderCodeFiles)
        {
            res = binder.GenerateCodeFileRes(component);
            if (res.isUseable)
            {
                prefabBinderCodeFile = binder;
                break; // 找到可用的代码生成器
            }
        }

        if (res.isUseable == false)
        {
            ShowNotification(new GUIContent("无法找到组件对应的脚本"));
            return;
        }

        // 读取原始脚本内容
        string originalContent = System.IO.File.ReadAllText(res.scriptPath);
        string className = res.className;
        
        // 提取命名空间
        string nameSpace = string.Empty;
        Match namespaceMatch = Regex.Match(originalContent, @"namespace\s+([\w.]+)\s*\{?");
        if (namespaceMatch.Success)
        {
            nameSpace = namespaceMatch.Groups[1].Value;
        }

        // 修改原始类为partial并在其下方插入Binder部分类
        string modifiedContent = InsertCodeToTargetClass(
            originalContent, 
            className, 
            nameSpace, 
            prefabBinder, 
            prefabBinderCodeFile is UIPrefabBinderCodeFile);

        if (string.IsNullOrEmpty(modifiedContent))
        {
            ShowNotification(new GUIContent("代码生成失败，请检查类定义是否正确"));
            return;
        }

        // UIView is a component (unlike the source framework's BaseUI controller).
        // Existing views also need to invoke the generated binding method once.
        if (component.GetClass() != null && typeof(UIView).IsAssignableFrom(component.GetClass()))
        {
            var onCreate = Regex.Match(modifiedContent, @"protected\s+override\s+void\s+OnCreate\s*\(\s*\)\s*\{");
            if (onCreate.Success && !Regex.IsMatch(modifiedContent.Substring(onCreate.Index, modifiedContent.IndexOf('}', onCreate.Index) - onCreate.Index), @"\bInitComponent\s*\("))
                modifiedContent = modifiedContent.Insert(onCreate.Index + onCreate.Length, "\n            InitComponent();");
            else if (!onCreate.Success)
            {
                var body = Regex.Match(modifiedContent, $@"class\s+{Regex.Escape(className)}\b[^{{]*\{{");
                modifiedContent = modifiedContent.Insert(body.Index + body.Length, "\n        protected override void OnCreate() { InitComponent(); }\n");
            }
        }

        // 写入修改后的内容
        System.IO.File.WriteAllText(res.scriptPath, modifiedContent);

        // 刷新资源
        AssetDatabase.Refresh();
        
        ShowNotification(new GUIContent($"已更新类文件: {res.scriptPath}"));
    }

    /// <summary>
    /// 在目标类内部插入自动生成的代码
    /// </summary>
    /// <param name="content">原始文件内容</param>
    /// <param name="className">类名</param>
    /// <param name="nameSpace">命名空间</param>
    /// <param name="binder">PrefabBinder实例</param>
    /// <param name="isView">是否为视图模式</param>
    /// <returns>修改后的内容</returns>
    private string InsertCodeToTargetClass(string content, string className, string nameSpace, PrefabBinder binder, bool isView)
    {
        // 检查并添加缺失的 using 命名空间
        content = EnsureUsingStatements(content);

        // 判断是否在命名空间内
        bool hasNameSpace = !string.IsNullOrEmpty(nameSpace);
        string baseIndent = hasNameSpace ? CodeConstants.TAB : "";
        string codeIndent = baseIndent + CodeConstants.TAB; // 类内代码的缩进

        // 查找目标类的位置
        string classPattern = $@"(public\s+(?:(?:sealed|partial|abstract)\s+)*class\s+{Regex.Escape(className)})(\s*:\s*[^{{]+)?(\s*{{)";
        Match classMatch = Regex.Match(content, classPattern);
        
        if (!classMatch.Success)
        {
            Debug.LogError($"未找到类定义: {className}");
            return string.Empty;
        }

        // 找到类的开始位置（左大括号之后）
        int classBodyStartIndex = classMatch.Index + classMatch.Length;

        // 提取旧的生成代码区域中已存在的事件方法
        var existingMethods = ExtractExistingEventMethods(content, classBodyStartIndex);

        // 先删除旧的自动生成代码区域（如果存在）
        content = RemoveOldGeneratedCodeRegion(content, classBodyStartIndex);
        
        // 重新查找类的位置（因为内容可能已改变）
        classMatch = Regex.Match(content, classPattern);
        if (!classMatch.Success)
        {
            Debug.LogError($"删除旧代码后未找到类定义: {className}");
            return string.Empty;
        }
        classBodyStartIndex = classMatch.Index + classMatch.Length;

        // 生成绑定代码（传入已存在的方法列表）
        var options = CodeGenerationOptions.ForceAll(isView);
        string generatedCode = GenerateAllCodeWithExistingMethods(binder.items, options, existingMethods);
        if (string.IsNullOrEmpty(generatedCode))
        {
            Debug.LogError("生成的代码内容为空，请检查组件绑定设置");
            return string.Empty;
        }

        // 构建要插入的代码块（带 region 标识）
        StringBuilder insertCode = new StringBuilder();
        insertCode.AppendLine();
        insertCode.AppendLine($"{codeIndent}{CodeConstants.GENERATED_CODE_REGION_START}");

        // 添加生成的代码，每行前面加正确的缩进
        string[] lines = generatedCode.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        foreach (string line in lines)
        {
            if (!string.IsNullOrEmpty(line.Trim()))
            {
                insertCode.AppendLine($"{codeIndent}{line}");
            }
            else
            {
                insertCode.AppendLine();
            }
        }
        
        insertCode.AppendLine($"{codeIndent}{CodeConstants.GENERATED_CODE_REGION_END}");

        // 在类体开始处插入代码
        return content.Insert(classBodyStartIndex, insertCode.ToString());
    }

    /// <summary>
    /// 提取已存在的事件处理方法
    /// </summary>
    /// <param name="content">文件内容</param>
    /// <param name="searchStartIndex">搜索起始位置</param>
    /// <returns>已存在的方法字典，key为方法名，value为方法完整代码</returns>
    private Dictionary<string, string> ExtractExistingEventMethods(string content, int searchStartIndex)
    {
        var existingMethods = new Dictionary<string, string>();
        
        // 先找到生成代码区域
        string escapedStart = Regex.Escape(CodeConstants.GENERATED_CODE_REGION_START);
        string escapedEnd = Regex.Escape(CodeConstants.GENERATED_CODE_REGION_END);
        string pattern = $@"{escapedStart}(.*?){escapedEnd}";
        
        string searchContent = content.Substring(searchStartIndex);
        Match regionMatch = Regex.Match(searchContent, pattern, RegexOptions.Singleline);
        
        if (!regionMatch.Success)
        {
            return existingMethods; // 没有找到旧的生成区域
        }

        string regionContent = regionMatch.Groups[1].Value;
        
        // 在生成区域中查找所有事件方法（带有 OnClick, Toggle, Slider 后缀的方法）
        // 匹配方法模式：/// <summary> ... private void MethodName(...) { ... }
        string methodPattern = @"private\s+void\s+(\w+(?:OnClick|OnToggle|OnSlider))\s*\([^)]*\)\s*\{(?:[^{}]|\{(?:[^{}]|\{[^{}]*\})*\})*\}";
        
        MatchCollection methodMatches = Regex.Matches(regionContent, methodPattern, RegexOptions.Singleline);
        
        foreach (Match methodMatch in methodMatches)
        {
            string methodName = methodMatch.Groups[1].Value;
            string methodCode = methodMatch.Value;
            
            // 检查方法是否有实际内容（不是空方法）
            if (HasMethodImplementation(methodCode))
            {
                existingMethods[methodName] = methodCode;
                Debug.Log($"保留已存在的事件方法: {methodName}");
            }
        }
        
        return existingMethods;
    }

    /// <summary>
    /// 检查方法是否有实际实现（不是空方法）
    /// </summary>
    /// <param name="methodCode">方法代码</param>
    /// <returns>是否有实现</returns>
    private bool HasMethodImplementation(string methodCode)
    {
        // 提取方法体内容
        int bodyStart = methodCode.IndexOf('{');
        int bodyEnd = methodCode.LastIndexOf('}');
        
        if (bodyStart == -1 || bodyEnd == -1 || bodyEnd <= bodyStart)
        {
            return false;
        }
        
        string methodBody = methodCode.Substring(bodyStart + 1, bodyEnd - bodyStart - 1);
        
        // 去掉空白字符，检查是否有实际代码
        string trimmedBody = Regex.Replace(methodBody, @"\s+", "");
        
        return !string.IsNullOrEmpty(trimmedBody);
    }

    /// <summary>
    /// 生成完整的绑定代码（包含已存在的方法）
    /// </summary>
    /// <param name="itemList">组件项目列表</param>
    /// <param name="options">代码生成选项</param>
    /// <param name="existingMethods">已存在的方法字典</param>
    /// <returns>生成的完整代码字符串</returns>
    private string GenerateAllCodeWithExistingMethods(List<PrefabBinder.Item> itemList, CodeGenerationOptions options, Dictionary<string, string> existingMethods)
    {
        if (!ValidateInputs(itemList, out string errorMessage))
        {
            Debug.LogError($"代码生成失败: {errorMessage}");
            return string.Empty;
        }

        string defineCode = GenerateDefineCode(itemList, options);
        string initCode = GenerateInitCodeWithExistingMethods(itemList, options, existingMethods);
        return defineCode + initCode;
    }

    /// <summary>
    /// 生成组件初始化代码（保留已存在的事件方法）
    /// </summary>
    /// <param name="itemList">组件项目列表</param>
    /// <param name="options">代码生成选项</param>
    /// <param name="existingMethods">已存在的方法字典</param>
    /// <returns>生成的初始化代码字符串</returns>
    private string GenerateInitCodeWithExistingMethods(List<PrefabBinder.Item> itemList, CodeGenerationOptions options, Dictionary<string, string> existingMethods)
    {
        // 输入验证
        if (!ValidateInputs(itemList, out string errorMessage))
        {
            Debug.LogError($"初始化代码生成失败: {errorMessage}");
            return string.Empty;
        }

        var selectedItems = itemList.Where(item => item.select || options.IsForceAll).ToList();
        var eventHandlers = new Dictionary<string, List<string>>
        {
            [CodeConstants.BUTTON_TYPE] = new List<string>(),
            [CodeConstants.TOGGLE_TYPE] = new List<string>(),
            [CodeConstants.SLIDER_TYPE] = new List<string>()
        };

        var content = new StringBuilder();
        content.AppendLine();

        // 生成初始化方法头部
        if (options.IsSelectAll)
        {
            content.AppendLine(CodeConstants.REGION_COMPONENT_INIT);
            content.AppendLine($"private void {CodeConstants.INIT_METHOD_NAME}()");
            content.AppendLine("{");

            if (options.IsView)
                content.AppendLine($"{CodeConstants.TAB}{CodeConstants.BINDER_FIELD_NAME} = GetComponent<PrefabBinder>();");
            else
                content.AppendLine($"{CodeConstants.TAB}{CodeConstants.BINDER_FIELD_NAME} = GetComponent<PrefabBinder>();");

            content.AppendLine($"{CodeConstants.TAB}{CodeConstants.BINDER_FIELD_NAME}.Init();");
        }

        // 生成组件绑定代码
        foreach (var item in selectedItems)
        {
            var componentType = GetSimpleTypeName(item.obj.GetType());
            var config = GetComponentBindingConfig(componentType, options);

            if (config.HasEventHandler)
            {
                var eventHandlerName = $"{item.name}{CodeConstants.ON_CLICK_SUFFIX}";
                content.AppendLine($"{CodeConstants.TAB}{item.name} = {CodeConstants.BINDER_FIELD_NAME}.{config.MethodName}(\"{item.name}\", {eventHandlerName});");
                eventHandlers[componentType].Add(eventHandlerName);
            }
            else
            {
                content.AppendLine($"{CodeConstants.TAB}{item.name} = {CodeConstants.BINDER_FIELD_NAME}.{config.MethodName}<{componentType}>(\"{item.name}\");");
            }
        }

        // 结束初始化方法
        if (options.IsSelectAll)
        {
            content.AppendLine("}");
            content.AppendLine(CodeConstants.ENDREGION);
        }

        content.AppendLine();

        // 生成事件处理方法（保留已存在的方法，不添加额外缩进）
        GenerateEventHandlersWithExisting(content, eventHandlers, options.IsSelectAll, existingMethods);

        return content.ToString();
    }

    /// <summary>
    /// 生成事件处理方法（保留已存在的方法实现）
    /// </summary>
    /// <param name="content">字符串构建器</param>
    /// <param name="eventHandlers">事件处理器字典</param>
    /// <param name="isSelectAll">是否选择全部</param>
    /// <param name="existingMethods">已存在的方法字典</param>
    private void GenerateEventHandlersWithExisting(StringBuilder content, Dictionary<string, List<string>> eventHandlers, bool isSelectAll, Dictionary<string, string> existingMethods)
    {
        var totalEventCount = eventHandlers.Values.Sum(list => list.Count);

        if (isSelectAll && totalEventCount > 0)
        {
            content.AppendLine(CodeConstants.REGION_COMPONENT_EVENTS);
        }

        // 生成按钮事件处理方法
        foreach (var handler in eventHandlers[CodeConstants.BUTTON_TYPE])
        {
            // 如果方法已存在且有实现，提取方法体并重新格式化
            if (existingMethods.ContainsKey(handler))
            {
                string methodBody = ExtractMethodBody(existingMethods[handler]);
                content.AppendLine($"private void {handler}()");
                content.AppendLine("{");
                if (!string.IsNullOrWhiteSpace(methodBody))
                {
                    // 添加方法体，每行前面加一个制表符缩进
                    string[] bodyLines = methodBody.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                    foreach (string line in bodyLines)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            content.AppendLine();
                        }
                        else
                        {
                            content.AppendLine($"{CodeConstants.TAB}{line}");
                        }
                    }
                }
                content.AppendLine("}");
                content.AppendLine();
            }
            else
            {
                // 生成新的空方法
                content.AppendLine($"private void {handler}()");
                content.AppendLine("{");
                content.AppendLine();
                content.AppendLine("}");
                content.AppendLine();
            }
        }

        // 生成开关事件处理方法
        foreach (var handler in eventHandlers[CodeConstants.TOGGLE_TYPE])
        {
            if (existingMethods.ContainsKey(handler))
            {
                string methodBody = ExtractMethodBody(existingMethods[handler]);
                content.AppendLine($"private void {handler}(bool isOn)");
                content.AppendLine("{");
                if (!string.IsNullOrWhiteSpace(methodBody))
                {
                    string[] bodyLines = methodBody.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                    foreach (string line in bodyLines)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            content.AppendLine();
                        }
                        else
                        {
                            content.AppendLine($"{CodeConstants.TAB}{line}");
                        }
                    }
                }
                content.AppendLine("}");
                content.AppendLine();
            }
            else
            {
                content.AppendLine($"private void {handler}(bool isOn)");
                content.AppendLine("{");
                content.AppendLine();
                content.AppendLine("}");
                content.AppendLine();
            }
        }

        // 生成滑动条事件处理方法
        foreach (var handler in eventHandlers[CodeConstants.SLIDER_TYPE])
        {
            if (existingMethods.ContainsKey(handler))
            {
                string methodBody = ExtractMethodBody(existingMethods[handler]);
                content.AppendLine($"private void {handler}(float value)");
                content.AppendLine("{");
                if (!string.IsNullOrWhiteSpace(methodBody))
                {
                    string[] bodyLines = methodBody.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                    foreach (string line in bodyLines)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            content.AppendLine();
                        }
                        else
                        {
                            content.AppendLine($"{CodeConstants.TAB}{line}");
                        }
                    }
                }
                content.AppendLine("}");
                content.AppendLine();
            }
            else
            {
                content.AppendLine($"private void {handler}(float value)");
                content.AppendLine("{");
                content.AppendLine();
                content.AppendLine("}");
                content.AppendLine();
            }
        }

        if (isSelectAll && totalEventCount > 0)
        {
            content.AppendLine(CodeConstants.ENDREGION);
        }
    }

    /// <summary>
    /// 从完整的方法代码中提取方法体内容（不包含大括号），并移除前导缩进
    /// </summary>
    /// <param name="methodCode">完整的方法代码</param>
    /// <returns>格式化后的方法体内容</returns>
    private string ExtractMethodBody(string methodCode)
    {
        // 找到方法体的起始和结束位置
        int bodyStart = methodCode.IndexOf('{');
        int bodyEnd = methodCode.LastIndexOf('}');
        
        if (bodyStart == -1 || bodyEnd == -1 || bodyEnd <= bodyStart)
        {
            return string.Empty;
        }
        
        // 提取方法体内容（不包含大括号）
        string methodBody = methodCode.Substring(bodyStart + 1, bodyEnd - bodyStart - 1);
        
        // 分割成行
        string[] lines = methodBody.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        
        // 找到所有非空行的最小公共前导空白
        string minIndent = null;
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }
            
            // 提取该行的前导空白字符串
            int indentLength = 0;
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '\t' || line[i] == ' ')
                {
                    indentLength++;
                }
                else
                {
                    break;
                }
            }
            
            string lineIndent = line.Substring(0, indentLength);
            
            // 第一次或找到更短的缩进
            if (minIndent == null)
            {
                minIndent = lineIndent;
            }
            else if (lineIndent.Length < minIndent.Length)
            {
                minIndent = lineIndent;
            }
        }
        
        // 如果没有找到有效的缩进，返回去除首尾空白的方法体
        if (string.IsNullOrEmpty(minIndent))
        {
            return methodBody.Trim();
        }
        
        // 从每行移除最小公共缩进
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            
            if (string.IsNullOrWhiteSpace(line))
            {
                // 保留空行
                if (i < lines.Length - 1)
                {
                    result.AppendLine();
                }
            }
            else
            {
                // 检查该行是否以最小缩进开头
                if (line.Length >= minIndent.Length && line.Substring(0, minIndent.Length) == minIndent)
                {
                    // 移除最小缩进
                    string processedLine = line.Substring(minIndent.Length);
                    
                    if (i < lines.Length - 1)
                    {
                        result.AppendLine(processedLine);
                    }
                    else
                    {
                        // 最后一行不添加换行符
                        result.Append(processedLine);
                    }
                }
                else
                {
                    // 尽可能移除相同的前缀
                    int matchLength = 0;
                    for (int j = 0; j < Math.Min(minIndent.Length, line.Length); j++)
                    {
                        if (line[j] == minIndent[j])
                        {
                            matchLength++;
                        }
                        else
                        {
                            break;
                        }
                    }
                    
                    string processedLine = line.Substring(matchLength);
                    
                    if (i < lines.Length - 1)
                    {
                        result.AppendLine(processedLine);
                    }
                    else
                    {
                        result.Append(processedLine);
                    }
                }
            }
        }
        
        // 去除首尾空白行
        return result.ToString().Trim('\r', '\n');
    }

    /// <summary>
    /// 删除类内部旧的自动生成代码区域
    /// </summary>
    /// <param name="content">文件内容</param>
    /// <param name="searchStartIndex">从哪个位置开始搜索</param>
    /// <returns>删除旧代码后的文件内容</returns>
    private string RemoveOldGeneratedCodeRegion(string content, int searchStartIndex)
    {
        // 构建匹配旧生成代码区域的正则表达式
        string escapedStart = Regex.Escape(CodeConstants.GENERATED_CODE_REGION_START);
        string escapedEnd = Regex.Escape(CodeConstants.GENERATED_CODE_REGION_END);
        
        // 匹配整个 region 块，包括前后的空行
        string pattern = $@"\r?\n\s*{escapedStart}.*?{escapedEnd}\r?\n?";
        
        // 只在类内部搜索
        string searchContent = content.Substring(searchStartIndex);
        Match match = Regex.Match(searchContent, pattern, RegexOptions.Singleline);
        
        if (match.Success)
        {
            Debug.Log($"检测到旧的生成代码区域，正在替换...");
            // 删除匹配到的区域
            string beforeOldCode = content.Substring(0, searchStartIndex);
            string afterMatch = searchContent.Substring(match.Index + match.Length);
            return beforeOldCode + searchContent.Substring(0, match.Index) + afterMatch;
        }
        
        return content;
    }

    /// <summary>
    /// 确保文件包含必要的 using 命名空间声明
    /// </summary>
    /// <param name="content">文件内容</param>
    /// <returns>添加了必要 using 声明的文件内容</returns>
    private string EnsureUsingStatements(string content)
    {
        bool hasUnityEngine = Regex.IsMatch(content, @"^\s*using\s+UnityEngine\s*;", RegexOptions.Multiline);
        bool hasUnityEngineUI = Regex.IsMatch(content, @"^\s*using\s+UnityEngine\.UI\s*;", RegexOptions.Multiline);

        if (hasUnityEngine && hasUnityEngineUI)
        {
            return content; // 已经包含所有必要的 using 声明
        }

        // 找到最后一个 using 语句的位置
        MatchCollection usingMatches = Regex.Matches(content, @"^\s*using\s+[^;]+;", RegexOptions.Multiline);
        
        StringBuilder newUsings = new StringBuilder();
        if (!hasUnityEngine)
        {
            newUsings.AppendLine("using UnityEngine;");
        }
        if (!hasUnityEngineUI)
        {
            newUsings.AppendLine("using UnityEngine.UI;");
        }

        if (usingMatches.Count > 0)
        {
            // 在最后一个 using 语句后添加
            Match lastUsing = usingMatches[usingMatches.Count - 1];
            int insertPosition = lastUsing.Index + lastUsing.Length;
            
            // 找到换行符位置
            while (insertPosition < content.Length && (content[insertPosition] == '\r' || content[insertPosition] == '\n'))
            {
                insertPosition++;
            }
            
            return content.Insert(insertPosition, newUsings.ToString());
        }
        else
        {
            // 没有 using 语句，在文件开头添加
            return newUsings.ToString() + "\n" + content;
        }
    }

    #endregion
}

}



