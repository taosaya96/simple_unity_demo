using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.Text.RegularExpressions;
using System;
using UnityEditorInternal;

namespace GameDemo
{
public class PrefabBinderEditor : EditorWindow
{
    private PrefabBinderCodeGenerator m_codeGenerator;
    private GameObject m_prefabslotObj;
    private PrefabBinder m_slot;
    private List<PrefabBinder.Item> m_itemList;
    private List<PrefabBinder.Item> m_searchMatchItemList;
    private List<Component> m_comList;
    private Dictionary<string, string> m_ShortName;

    private UnityEngine.Object m_itemObj;
    private bool m_isSelectAll;
    private bool m_isGenerateButtonClickCode = true;
    private bool m_isGenerateToggleClickCode = true;
    private bool m_isGenerateSliderClickCode = true;
    private string m_componentStr;
    private string m_itemName;
    private string m_itemNameSearch;

    private enum ItemOption
    {
        AddItem,
        RemoveItem,
        RemoveEmptyItems,
        RemoveSelectItems,
        ClearAllItems,
        SearchItems
    }

    private GUIStyle m_labelSytleYellow;
    private GUIStyle m_labelStyleNormal;

    [MenuItem("工具/UI管理/节点绑定", false, 43)]
    public static void SlotWindow()
    {
        var window = GetWindow<PrefabBinderEditor>();
        window.titleContent = new GUIContent("PrefabSlotEditor", AssetPreview.GetMiniTypeThumbnail(typeof(UnityEngine.EventSystems.EventSystem)), "decent");
    }

    private void Awake()
    {
        m_labelStyleNormal = new GUIStyle(EditorStyles.miniButton);
        m_labelStyleNormal.fontSize = 12;
        m_labelStyleNormal.normal.textColor = Color.white;

        m_labelSytleYellow = new GUIStyle(EditorStyles.miniButton);
        m_labelSytleYellow.fontSize = 12;
        m_labelSytleYellow.normal.textColor = Color.yellow;
    }

    private void OnEnable()
    {
        Init();
        EditorApplication.update += Repaint;
    }

    private void OnDisable()
    {
        Selection.selectionChanged -= SelectionChanged;
        if (m_slot != null)
            EditorUtility.SetDirty(m_slot);
        EditorApplication.update -= Repaint;
    }

    private void Init()
    {
        m_codeGenerator = new PrefabBinderCodeGenerator
        {
            ShowNotification = ShowNotification
        };
        m_comList = new List<Component>();
        m_itemList = new List<PrefabBinder.Item>();
        m_searchMatchItemList = new List<PrefabBinder.Item>();
        m_componentStr = string.Empty;
        m_isInSearchMode = true;
        InitShortNameDic();

        Selection.selectionChanged += SelectionChanged;
        RefreshSelectObj();
    }

    private void RefreshSelectObj()
    {
        if (Selection.activeGameObject != null && Selection.activeGameObject.GetComponent<PrefabBinder>())
        {
            m_prefabslotObj = Selection.activeGameObject;
            if (null != m_prefabslotObj)
            {
                m_slot = m_prefabslotObj.GetComponent<PrefabBinder>();
                if (null != m_slot)
                {
                    m_itemList = m_slot.items;
                }
            }
            if (null == m_slot)
            {
                m_itemList.Clear();
                m_comList.Clear();
            }
        }
    }

    private void InitShortNameDic()
    {
        m_ShortName = new Dictionary<string, string>
        {
            { "RectTransform", "RecTrans" },
            { "Transform", "Trans" },
            { "TMPro.TextMeshProUGUI", "TMP" }
        };
    }

    private void SelectionChanged()
    {
        m_componentStr = string.Empty;
        m_itemObj = null;
    }

    private string GetShortName(string componentName)
    {
        if (m_ShortName != null && m_ShortName.ContainsKey(componentName))
            return m_ShortName[componentName];
        else
            return string.Empty;
    }

    private void OnGUI()
    {
        float width = Screen.width / 3f;

        BeginBox(new Rect(0, 0, width, Screen.height));
        DrawSearchBtn();
        DrawSelectBtn();
        if (reorderableList != null)
        {
            reorderableList.DoLayoutList();
        }
        EndBox();

        BeginBox(new Rect(width, 0, width, Screen.height));
        EditorGUILayout.HelpBox("组件列表", MessageType.Info);
        DrawComponentList();
        EndBox();

        BeginBox(new Rect(width * 2, 0, width, Screen.height));
        DrawPrefabSlotField();
        GUILayout.Space(2);
        DrawNameBtn();
        GUILayout.Space(2);
        DrawGenerateBtns();
        EndBox();
    }

    #region GUI
    private void DrawSearchBtn()
    {
        GUILayout.BeginHorizontal();
        string before = m_itemNameSearch;
        string after = EditorGUILayout.TextField("", before, "SearchTextField");
        if (before != after) m_itemNameSearch = after;

        if (GUILayout.Button("", "SearchCancelButton"))
        {
            m_itemNameSearch = "";
            GUIUtility.keyboardControl = 0;
        }
        ComponentOperation(m_slot, ItemOption.SearchItems, after);
        GUILayout.EndHorizontal();
    }

    private void DrawSelectBtn()
    {
        GUILayout.BeginHorizontal();
        bool isSelectAll = true;
        foreach (var item in m_searchMatchItemList)
        {
            if (!item.select)
            {
                isSelectAll = false;
                break;
            }
        }
        m_isSelectAll = isSelectAll;
        if (GUILayout.Button("全选"))
        {
            m_isSelectAll = true;
            foreach (var item in m_searchMatchItemList)
            {
                item.select = m_isSelectAll;
            }
        }
        if (GUILayout.Button("清空选择"))
        {
            m_isSelectAll = false;
            foreach (var item in m_searchMatchItemList)
            {
                item.select = m_isSelectAll;
            }
        }
        GUILayout.EndHorizontal();
        if (GUILayout.Button("移除失效"))
        {
            ComponentOperation(m_slot, ItemOption.RemoveEmptyItems);
        }

        if (GUILayout.Button("移除选中"))
        {
            if (EditorUtility.DisplayDialog("确认移除", "你确定要移除选中的项吗？", "确定", "取消"))
            {
                ComponentOperation(m_slot, ItemOption.RemoveSelectItems);
            }
        }
        if (GUILayout.Button("清空"))
        {
            if (EditorUtility.DisplayDialog("确认清除", "你确定要清空吗？", "确定", "取消"))
            {
                ComponentOperation(m_slot, ItemOption.ClearAllItems);
            }
        }
    }

    private ReorderableList reorderableList;
    private PrefabBinder.Item curRandomItemConfig;
    private bool m_isInSearchMode = true;
    private void InitReorderableList()
    {
        bool isSearching = m_itemNameSearch != null && !m_itemNameSearch.Equals(string.Empty);
        if (m_isInSearchMode == isSearching)
        {
            return;
        }
        m_isInSearchMode = isSearching;
        List<PrefabBinder.Item> list = isSearching ? m_searchMatchItemList : m_itemList;
        reorderableList = SetupReorderableList("当前绑定组件", list, ref curRandomItemConfig, (rect, item) =>
        {
            // 开始水平布局
            EditorGUILayout.BeginHorizontal();

            // 设置每个控件的固定宽度
            float toggleWidth = 20f;
            float nameWidth = 150f;
            float objWidth = rect.width - toggleWidth - nameWidth;

            // 使用固定宽度的布局选项
            item.select = EditorGUI.Toggle(new Rect(rect.x, rect.y, toggleWidth, rect.height), item.select);
            item.name = EditorGUI.DelayedTextField(new Rect(rect.x + toggleWidth, rect.y, nameWidth, rect.height), item.name);
            item.obj = EditorGUI.ObjectField(new Rect(rect.x + toggleWidth + nameWidth, rect.y, objWidth, rect.height),
                item.obj, typeof(GameObject), true);
            EditorGUILayout.EndHorizontal();
        },
        (x) =>
        {
            curRandomItemConfig = x;
        },
        null,
        (x) =>
        {
            curRandomItemConfig = null;
        },
        () =>
        {
            EditorUtility.SetDirty(m_slot);
        });
    }

    private void DrawComponentList()
    {
        var go = Selection.activeObject as GameObject; //获取选中对象
        if (go)
        {
            Component[] components = go.GetComponents<Component>();
            m_comList.Clear();
            m_comList.AddRange(components);
        }

        if (go == null)
        {
            m_comList.Clear();
        }

        if (go && GUILayout.Button("GameObject", "GameObject" == m_componentStr ? m_labelSytleYellow : m_labelStyleNormal))
        {
            m_itemObj = go;
            m_componentStr = "GameObject";
        }
        foreach (var com in m_comList)
        {
            GUILayout.Space(2);
            if (com == null) continue;
            var comType = com.GetType().ToString();
            comType = comType.Replace("UnityEngine.UI.", "");
            comType = comType.Replace("UnityEngine.", "");
            if (GUILayout.Button(comType, comType == m_componentStr ? m_labelSytleYellow : m_labelStyleNormal))
            {
                m_itemObj = com;
                m_componentStr = comType;
            }
        }
    }

    private void DrawPrefabSlotField()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
        GUILayout.Label("当前");
        var oldObj = m_prefabslotObj;
        m_prefabslotObj = EditorGUILayout.ObjectField(m_prefabslotObj, typeof(GameObject), true) as GameObject;
        if (GUILayout.Button("刷新"))
        {
            Init();
        }
        EditorGUILayout.EndHorizontal();
        if (!m_prefabslotObj)
        {
            EditorGUILayout.HelpBox("Select a PrefabSlot Object", MessageType.Warning);
        }
        else if (oldObj != m_prefabslotObj)
        {
            m_slot = m_prefabslotObj.GetComponent<PrefabBinder>();
        }
    }

    private void DrawNameBtn()
    {
        ItemTip();
        m_itemName = EditorGUILayout.TextField(m_itemName);

        if (GUILayout.Button(new GUIContent("自定义命名", "添加item"), GUILayout.Height(60)))
        {
            ComponentOperation(m_slot, ItemOption.AddItem);
        }

        string shortName = GetShortName(m_componentStr);
        shortName = shortName == string.Empty ? m_componentStr : shortName;
        string SelectionObjectName = Selection.activeGameObject == null ? string.Empty : Regex.Replace(Selection.activeGameObject.name, @"\s", "");

        string autoName = shortName + "_" + SelectionObjectName;
        GUILayout.Label(string.IsNullOrEmpty(m_componentStr) ? "null" : autoName);
        if (GUILayout.Button(new GUIContent("组件 + 物体命名", "添加item"), GUILayout.Height(60)))
        {
            m_itemName = autoName;
            ComponentOperation(m_slot, ItemOption.AddItem);
        }

        GUILayout.Label(string.IsNullOrEmpty(SelectionObjectName) ? "null" : SelectionObjectName);
        if (GUILayout.Button(new GUIContent("物体命名", "添加item"), GUILayout.Height(60)))
        {
            m_itemName = SelectionObjectName;
            ComponentOperation(m_slot, ItemOption.AddItem);
        }

        GUILayout.Label(string.IsNullOrEmpty(m_componentStr) ? "null" : shortName);
        if (GUILayout.Button(new GUIContent("组件命名", "添加item"), GUILayout.Height(60)))
        {
            m_itemName = m_componentStr;
            ComponentOperation(m_slot, ItemOption.AddItem);
        }
    }

    private void DrawGenerateBtns()
    {
        EditorGUILayout.BeginHorizontal();
        m_isGenerateButtonClickCode = GUILayout.Toggle(m_isGenerateButtonClickCode, "生成按钮点击代码");
        m_isGenerateToggleClickCode = GUILayout.Toggle(m_isGenerateToggleClickCode, "生成Toggle点击代码");
        m_isGenerateSliderClickCode = GUILayout.Toggle(m_isGenerateSliderClickCode, "生成Slider点击代码");
        EditorGUILayout.EndHorizontal();

        GUILayout.Space(2);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button(new GUIContent("生成选中项的定义代码"), GUILayout.Height(60)))
        {
            var options = new PrefabBinderCodeGenerator.CodeGenerationOptions
            {
                IsSelectAll = m_isSelectAll,
                IsForceAll = false
            };
            m_codeGenerator.CopyDefineCode(m_itemList, options);
        }

        if (GUILayout.Button(new GUIContent("生成选中项的初始化代码"), GUILayout.Height(60)))
        {
            var options = PrefabBinderCodeGenerator.CodeGenerationOptions.ForCopy(
                m_isSelectAll,
                m_isGenerateButtonClickCode,
                m_isGenerateToggleClickCode,
                m_isGenerateSliderClickCode,
                false);
            m_codeGenerator.CopyInitCode(m_itemList, options);
        }

        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button(new GUIContent("生成选中项的定义 + 初始化代码"), GUILayout.Height(60)))
        {
            var options = PrefabBinderCodeGenerator.CodeGenerationOptions.ForCopy(
                m_isSelectAll,
                m_isGenerateButtonClickCode,
                m_isGenerateToggleClickCode,
                m_isGenerateSliderClickCode,
                false);
            m_codeGenerator.CopyCode(m_itemList, options);
        }

        if (GUILayout.Button(new GUIContent("[View]生成选中项的定义 + 初始化代码"), GUILayout.Height(60)))
        {
            var options = PrefabBinderCodeGenerator.CodeGenerationOptions.ForCopy(
                m_isSelectAll,
                m_isGenerateButtonClickCode,
                m_isGenerateToggleClickCode,
                m_isGenerateSliderClickCode,
                true);
            m_codeGenerator.CopyCode(m_itemList, options);
        }

        if (m_slot != null && m_slot.BindScript != null && GUILayout.Button(new GUIContent("更新代码"), GUILayout.Height(60)))
        {
            m_codeGenerator.UpdateBindComponentCode(m_slot);
        }
    }

    private void BeginBox(Rect rect)
    {
        GUILayout.BeginArea(rect);
        GUILayout.Box("", GUILayout.Width(rect.width), GUILayout.Height(rect.height));
        GUILayout.EndArea();
        GUILayout.BeginArea(rect);
        GUILayout.Space(2);
    }

    private void EndBox()
    {
        GUILayout.EndArea();
    }

    public static ReorderableList SetupReorderableList<T>(
     string headerText, List<T> elements, ref T currentElement,
     Action<Rect, T> drawCallback, Action<T> selectCallback, Action createCallback, Action<T> removeCallback, Action reorderCallback)
    {
        var list = new ReorderableList(elements, typeof(T), true, true, true, true)
        {
            drawHeaderCallback = (Rect rect) => { EditorGUI.LabelField(rect, headerText); },
            drawElementCallback = (Rect rect, int index, bool isActive, bool isFocused) =>
            {
                var element = elements[index];
                drawCallback(rect, element);
            }
        };
        list.onReorderCallback = (a) => reorderCallback();

        list.onSelectCallback = l =>
        {
            var selectedElement = elements[list.index];
            selectCallback(selectedElement);
        };

        if (createCallback != null)
        {
            list.onAddDropdownCallback = (buttonRect, l) =>
            {
                createCallback();
            };
        }

        list.onRemoveCallback = l =>
        {
            var element = elements[l.index];
            removeCallback(element);
            ReorderableList.defaultBehaviours.DoRemoveButton(l);
        };

        return list;
    }

    #endregion

    #region Component Operation
    private void ComponentOperation(PrefabBinder slot, ItemOption option, string name = "")
    {
        if (null == slot) return;
        PrefabBinder.Item item = new PrefabBinder.Item();
        switch (option)
        {
            case ItemOption.AddItem:
                AddItem(item, slot);
                break;

            case ItemOption.RemoveItem:
                RemoveItem(item, slot);
                break;

            case ItemOption.RemoveEmptyItems:
                ClearEmptyItem(item, slot);
                break;

            case ItemOption.ClearAllItems:
                ClearAllItem(item, slot);
                break;

            case ItemOption.RemoveSelectItems:
                ClearSelectItem(item, slot);
                break;

            case ItemOption.SearchItems:
                SearchItem(item, slot, name);
                break;
        }
        slot.items = m_itemList;
    }

    private void AddItem(PrefabBinder.Item item, PrefabBinder Ps)
    {
        item.name = m_itemName;
        item.obj = m_itemObj;
        m_itemList = Ps.items;
        if (!string.IsNullOrEmpty(m_itemName) && m_itemObj != null)
        {
            if (m_itemList.Exists(a => a.name.Equals(m_itemName)))
            {
                ShowNotification(new GUIContent("重复元素"));
            }
            else
            {
                m_itemList.Add(item);
                EditorUtility.SetDirty(Ps);
            }
        }
    }

    private void RemoveItem(PrefabBinder.Item item, PrefabBinder Ps)
    {
        item.name = m_itemName;
        m_itemList = Ps.items;
        for (int i = 0; i < m_itemList.Count; i++)
        {
            if (m_itemList[i].name.Equals(item.name))
            {
                m_itemList.Remove(m_itemList[i]);
                EditorUtility.SetDirty(Ps);
                break;
            }
        }
    }

    private void ClearEmptyItem(PrefabBinder.Item item, PrefabBinder Ps)
    {
        if (Ps == null) return;

        m_itemList = Ps.items;
        // 使用倒序遍历以安全地删除元素
        for (int i = m_itemList.Count - 1; i >= 0; i--)
        {
            var currentItem = m_itemList[i];
            // 检查无效项
            bool isInvalid = currentItem == null || // 检查项本身是否为空
                            currentItem.obj == null || // 检查引用对象是否为空
                            string.IsNullOrEmpty(currentItem.name); // 检查名称是否为空

            if (isInvalid)
            {
                m_itemList.RemoveAt(i);
            }
        }

        EditorUtility.SetDirty(Ps);
    }

    private void ClearSelectItem(PrefabBinder.Item item, PrefabBinder Ps)
    {
        if (Ps == null) return;

        m_itemList = Ps.items;
        // 使用倒序遍历以安全地删除元素
        for (int i = m_itemList.Count - 1; i >= 0; i--)
        {
            var currentItem = m_itemList[i];
            if (!currentItem.select) continue;
            m_itemList.RemoveAt(i);
        }

        EditorUtility.SetDirty(Ps);
    }

    private void ClearAllItem(PrefabBinder.Item item, PrefabBinder Ps)
    {
        if (Ps == null) return;

        m_itemList = Ps.items;
        // 使用倒序遍历以安全地删除元素
        for (int i = m_itemList.Count - 1; i >= 0; i--)
        {
            m_itemList.RemoveAt(i);
        }

        EditorUtility.SetDirty(Ps);
    }

    private void SearchItem(PrefabBinder.Item item, PrefabBinder slot, string name)
    {
        m_itemList = slot.items;
        m_searchMatchItemList.Clear();
        if (m_itemList == null) return;
        foreach (var o in m_itemList)
        {
            if (string.IsNullOrEmpty(name))
            {
                m_searchMatchItemList.Add(o);
            }
            else
            {
                if (o.name.ToLower().Contains(name.ToLower()))
                {
                    m_searchMatchItemList.Add(o);
                }
                else if (null != o.obj)
                {
                    var objName = o.obj.name;
                    if (objName.ToLower().Contains(name.ToLower()))
                    {
                        m_searchMatchItemList.Add(o);
                    }
                }
            }
        }
        InitReorderableList();
    }

    private void ItemTip()
    {
        string msg = string.Empty;
        if (string.IsNullOrEmpty(m_itemName))
        {
            msg = "请输入名称";
        }
        else if (m_itemObj == null)
        {
            msg = "请选择项目组件";
        }
        EditorGUILayout.HelpBox(msg, MessageType.Warning);
        EditorGUILayout.Space();
    }

    #endregion
}

}

