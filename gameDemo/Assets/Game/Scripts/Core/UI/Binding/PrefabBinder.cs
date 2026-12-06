using System;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GameDemo
{
public class PrefabBinder : MonoBehaviour
{
    [Serializable]
    public class Item
    {
        public string name;
        public UnityEngine.Object obj;
        public bool select = true;
    }

    public List<Item> items = new List<Item>(10);

    private Dictionary<string, UnityEngine.Object> itemDic = new Dictionary<string, UnityEngine.Object>();

# if UNITY_EDITOR
    /// <summary>
    /// 绑定的组件
    /// </summary>
    public MonoScript BindScript;
#endif

    private bool isInit = false;

    public void Init()
    {
        if (isInit) return;
        for (int i = 0, cnt = items.Count; i < cnt; i++)
        {
            itemDic.Add(items[i].name, items[i].obj);
        }
        // Keep serialized entries available for inspector editing.
        isInit = true;
    }

    public UnityEngine.Object GetObj(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        Init();
        if (itemDic.ContainsKey(name))
            return itemDic[name];
        return null;
    }

    public T GetObj<T>(string name) where T : UnityEngine.Object
    {
        try
        {
            return (T)GetObj(name);
        }
        catch (Exception e)
        {
            Debug.LogError("PrefabBinder GetObj name = " + name + e.Message);
            return default;
        }
    }

    #region 设置ui接口

    public Text SetText(string name, string textStr)
    {
        var text = GetObj<Text>(name);
        if (null != text)
        {
            text.text = textStr;
        }
        else
        {
            Debug.LogError("PrefabSlot SetText Error, obj is null: " + name);
        }

        return text;
    }

    public Button SetButton(string name, UnityAction onClick)
    {
        var btn = GetObj<Button>(name);
        if (null != btn)
        {
            void OnClick()
            {
                AudioKit.PlaySound("click");
                onClick?.Invoke();
            }

            btn.onClick.AddListener(OnClick);
        }
        else
        {
            Debug.LogError("PrefabSlot SetButton Error, obj is null: " + name);
        }
        return btn;
    }

    public Toggle SetToggle(string name, UnityAction<bool> onClick)
    {
        var tog = GetObj<Toggle>(name);
        if (null != tog)
        {
            tog.onValueChanged.AddListener(onClick);
        }
        else
        {
            Debug.LogError("PrefabSlot SetToggle Error, obj is null: " + name);
        }
        return tog;
    }

    public Slider SetSlider(string name, UnityAction<float> onClick)
    {
        var slider = GetObj<Slider>(name);
        if (null != slider)
        {
            slider.onValueChanged.AddListener(onClick);
        }
        else
        {
            Debug.LogError("PrefabSlot SetSlider Error, obj is null: " + name);
        }
        return slider;
    }

    ///TODO: 其他接口可自行拓展

    #endregion 设置ui接口
}

}

