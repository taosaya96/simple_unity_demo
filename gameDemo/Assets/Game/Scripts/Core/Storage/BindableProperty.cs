using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

#region TypeEventSystem

namespace GameDemo
{
public interface IUnRegister
{
    void UnRegister();
}

public struct CustomUnRegister : IUnRegister
{
    private Action mOnUnRegister { get; set; }

    public CustomUnRegister(Action onUnRegister) => mOnUnRegister = onUnRegister;

    public void UnRegister()
    {
        mOnUnRegister.Invoke();
        mOnUnRegister = null;
    }
}

#if UNITY_5_6_OR_NEWER

public abstract class UnRegisterTrigger : UnityEngine.MonoBehaviour
{
    public bool awakeCalled = false;
    private bool called = false;

    private readonly HashSet<IUnRegister> mUnRegisters = new HashSet<IUnRegister>();

    protected virtual void Awake()
    {
        awakeCalled = true;
    }

    protected virtual void OnDestroy()
    {
        called = true;
    }

    public IUnRegister AddUnRegister(IUnRegister unRegister)
    {
        mUnRegisters.Add(unRegister);
        return unRegister;
    }

    public void RemoveUnRegister(IUnRegister unRegister) => mUnRegisters.Remove(unRegister);

    public void UnRegister()
    {
        foreach (var unRegister in mUnRegisters)
        {
            unRegister.UnRegister();
        }

        mUnRegisters.Clear();
    }


    public struct AwakeMonitor
    {
        readonly UnRegisterTrigger trigger;

        public AwakeMonitor(UnRegisterTrigger trigger)
        {
            this.trigger = trigger;
        }

        public bool MoveNext()
        {
            if (trigger.called || trigger.awakeCalled) return false;
            if (trigger == null)
            {
                trigger.OnDestroy();
                return false;
            }
            return true;
        }
    }
}

public class UnRegisterOnDestroyTrigger : UnRegisterTrigger
{
    protected override void Awake()
    {
        base.Awake();
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        UnRegister();
    }
}

public class UnRegisterOnDisableTrigger : UnRegisterTrigger
{
    private void OnDisable()
    {
        UnRegister();
    }
}

public class UnRegisterCurrentSceneUnloadedTrigger : UnRegisterTrigger
{
    private static UnRegisterCurrentSceneUnloadedTrigger mDefault;

    public static UnRegisterCurrentSceneUnloadedTrigger Get
    {
        get
        {
            if (!mDefault)
            {
                mDefault = new GameObject("UnRegisterCurrentSceneUnloadedTrigger")
                    .AddComponent<UnRegisterCurrentSceneUnloadedTrigger>();
            }

            return mDefault;
        }
    }


    protected override void Awake()
    {
        DontDestroyOnLoad(this);
        hideFlags = HideFlags.HideInHierarchy;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    protected override void OnDestroy() => SceneManager.sceneUnloaded -= OnSceneUnloaded;

    private void OnSceneUnloaded(Scene scene) => UnRegister();
}
#endif

public static class UnRegisterExtension
{
#if UNITY_5_6_OR_NEWER

    private static T GetOrAddComponent<T>(GameObject gameObject) where T : UnRegisterTrigger
    {
        var trigger = gameObject.GetComponent<T>();

        if (!trigger)
        {
            trigger = gameObject.AddComponent<T>();
        }
        UnRegisterHelper.Instance.AddMonitor(trigger);
        return trigger;
    }

    public static IUnRegister UnregisterOnDestroy(this IUnRegister unRegister,
        UnityEngine.GameObject gameObject) =>
        GetOrAddComponent<UnRegisterOnDestroyTrigger>(gameObject)
            .AddUnRegister(unRegister);

    public static IUnRegister UnregisterOnDestroy<T>(this IUnRegister self, T component)
        where T : UnityEngine.Component =>
        self.UnregisterOnDestroy(component.gameObject);

    public static IUnRegister UnRegisterOnDisabled<T>(this IUnRegister self, T component)
        where T : UnityEngine.Component =>
        self.UnRegisterOnDisabled(component.gameObject);

    public static IUnRegister UnRegisterOnDisabled(this IUnRegister unRegister,
        UnityEngine.GameObject gameObject) =>
        GetOrAddComponent<UnRegisterOnDisableTrigger>(gameObject)
            .AddUnRegister(unRegister);

    public static IUnRegister UnRegisterOnSceneUnloaded(this IUnRegister self) =>
        UnRegisterCurrentSceneUnloadedTrigger.Get.AddUnRegister(self);

#endif


    private class UnRegisterHelper : MonoSingleton<UnRegisterHelper>
    {
        private readonly List<UnRegisterTrigger.AwakeMonitor> mMonitors = new();

        public override void OnSingletonInit()
        {
            base.OnSingletonInit();
        }

        public void AddMonitor(UnRegisterTrigger trigger)
        {
            if (trigger.awakeCalled) return;
            UnRegisterTrigger.AwakeMonitor awakeMonitor = new(trigger);
            mMonitors.Add(awakeMonitor);
        }

        private void Update()
        {
            Check();
        }

        private void Check()
        {
            if (mMonitors.Count == 0) return;
            for (int i = mMonitors.Count - 1; i >= 0; i--)
            {
                var monitor = mMonitors[i];
                if (!monitor.MoveNext())
                {
                    mMonitors.RemoveAt(i);
                }
            }
        }
    }
}

#endregion

#region BindableProperty

public interface IBindableProperty<T> : IReadonlyBindableProperty<T>
{
    new T Value { get; set; }

    void SetValueWithoutEvent(T newValue);
}

public interface IReadonlyBindableProperty<T> : IEasyEvent
{
    T Value { get; }

    IUnRegister RegisterWithACall(Action<T> action);

    void UnRegister(Action<T> onValueChanged);

    IUnRegister Register(Action<T> onValueChanged);
}

public class BindableProperty<T> : IBindableProperty<T>
{
    public BindableProperty(T defaultValue = default) => mValue = defaultValue;

    protected T mValue;

    public static Func<T, T, bool> Comparer { get; set; } = (a, b) => EqualityComparer<T>.Default.Equals(a, b);

    public BindableProperty<T> WithComparer(Func<T, T, bool> comparer)
    {
        Comparer = comparer;
        return this;
    }

    public T Value
    {
        get => GetValue();
        set
        {
            if (value == null && mValue == null) return;
            if (value != null && Comparer(value, mValue)) return;

            SetValue(value);
            mOnValueChanged?.Invoke(value);
        }
    }

    protected virtual void SetValue(T newValue) => mValue = newValue;

    protected virtual T GetValue() => mValue;

    public void SetValueWithoutEvent(T newValue) => mValue = newValue;

    private Action<T> mOnValueChanged = (v) => { };

    public void ForceEvent() => mOnValueChanged?.Invoke(mValue);

    public IUnRegister Register(Action<T> onValueChanged)
    {
        mOnValueChanged += onValueChanged;
        return new BindablePropertyUnRegister<T>(this, onValueChanged);
    }

    public IUnRegister RegisterWithACall(Action<T> onValueChanged)
    {
        onValueChanged(mValue);
        return Register(onValueChanged);
    }

    public void UnRegister(Action<T> onValueChanged) => mOnValueChanged -= onValueChanged;

    IUnRegister IEasyEvent.Register(Action onEvent)
    {
        return Register(Action);
        void Action(T _) => onEvent();
    }

    public override string ToString() => Value.ToString();
}

public class SaveIntBindableProperty : BindableProperty<int>
{
    public SaveIntBindableProperty(string key, int defaultValue = 0)
    {
        var initValue = PlayerPrefsUtility.GetEncryptedInt(key, defaultValue);
        mValue = initValue;
        Register((v) => PlayerPrefsUtility.SetEncryptedInt(key, mValue));
    }
}

public class SaveFloatBindableProperty : BindableProperty<float>
{
    public SaveFloatBindableProperty(string key, float defaultValue = 0)
    {
        var initValue = PlayerPrefsUtility.GetEncryptedFloat(key, defaultValue);
        mValue = initValue;
        Register((v) => PlayerPrefsUtility.SetEncryptedFloat(key, mValue));
    }
}

public class SaveBoolBindableProperty : BindableProperty<bool>
{
    public SaveBoolBindableProperty(string key, bool defaultValue = false)
    {
        var initValue = PlayerPrefsUtility.GetEncryptedBool(key, defaultValue);
        mValue = initValue;
        Register((v) => PlayerPrefsUtility.SetEncryptedBool(key, mValue));
    }
}

public class SaveEnumBindableProperty<T> : BindableProperty<T> where T : Enum
{
    public SaveEnumBindableProperty(string key, T defaultValue = default)
    {
        var initValue = PlayerPrefsUtility.GetEncryptedEnum(key, defaultValue);
        mValue = initValue;
        Register((v) => PlayerPrefsUtility.SetEncryptedEnum(key, mValue));
    }
}
public class SaveDateTimeBindableProperty : BindableProperty<DateTime>
{
    public SaveDateTimeBindableProperty(string key, DateTime defaultValue = default)
    {
        var value = PlayerPrefsUtility.GetEncryptedDateTime(key, defaultValue);
        mValue = value;
        Register((v) => PlayerPrefsUtility.SetEncryptedDateTime(key, mValue));
    }
}

public class SaveObjectBindableProperty<T> : BindableProperty<T> where T : class
{
    public SaveObjectBindableProperty(string key, T defaultValue = null)
    {
        var initValue = PlayerPrefsUtility.GetEncryptedObject(key, defaultValue);
        mValue = initValue;
        Register((v) => PlayerPrefsUtility.SetEncryptedObject(key, mValue));
    }
}

internal class ComparerAutoRegister
{
#if UNITY_5_6_OR_NEWER

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void AutoRegister()
    {
        BindableProperty<int>.Comparer = (a, b) => a == b;
        BindableProperty<float>.Comparer = (a, b) => a == b;
        BindableProperty<double>.Comparer = (a, b) => a == b;
        BindableProperty<string>.Comparer = (a, b) => a == b;
        BindableProperty<long>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.Vector2>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.Vector3>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.Vector4>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.Color>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.Color32>.Comparer = (a, b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
        BindableProperty<UnityEngine.Bounds>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.Rect>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.Quaternion>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.Vector2Int>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.Vector3Int>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.BoundsInt>.Comparer = (a, b) => a == b;
        BindableProperty<UnityEngine.RangeInt>.Comparer = (a, b) => a.start == b.start && a.length == b.length;
        BindableProperty<UnityEngine.RectInt>.Comparer = (a, b) => a.Equals(b);
    }

#endif
}

public class BindablePropertyUnRegister<T> : IUnRegister
{
    public BindablePropertyUnRegister(BindableProperty<T> bindableProperty, Action<T> onValueChanged)
    {
        BindableProperty = bindableProperty;
        OnValueChanged = onValueChanged;
    }

    public BindableProperty<T> BindableProperty { get; set; }

    public Action<T> OnValueChanged { get; set; }

    public void UnRegister()
    {
        BindableProperty.UnRegister(OnValueChanged);
        BindableProperty = null;
        OnValueChanged = null;
    }
}

#endregion

#region EasyEvent

public interface IEasyEvent
{
    IUnRegister Register(Action onEvent);
}

public class EasyEvent : IEasyEvent
{
    private Action mOnEvent = () => { };

    public IUnRegister Register(Action onEvent)
    {
        mOnEvent += onEvent;
        return new CustomUnRegister(() => { UnRegister(onEvent); });
    }

    public IUnRegister RegisterWithACall(Action onEvent)
    {
        onEvent.Invoke();
        return Register(onEvent);
    }

    public void UnRegister(Action onEvent) => mOnEvent -= onEvent;

    public void Trigger() => mOnEvent?.Invoke();
}

public class EasyEvent<T> : IEasyEvent
{
    private Action<T> mOnEvent = e => { };

    public IUnRegister Register(Action<T> onEvent)
    {
        mOnEvent += onEvent;
        return new CustomUnRegister(() => { UnRegister(onEvent); });
    }

    public IUnRegister RegisterWithACall(Action<T> onEvent, T value)
    {
        onEvent.Invoke(value);
        return Register(onEvent);
    }

    public void UnRegister(Action<T> onEvent) => mOnEvent -= onEvent;

    public void Trigger(T t) => mOnEvent?.Invoke(t);

    IUnRegister IEasyEvent.Register(Action onEvent)
    {
        return Register(Action);
        void Action(T _) => onEvent();
    }
}

public class EasyEvent<T, K> : IEasyEvent
{
    private Action<T, K> mOnEvent = (t, k) => { };

    public IUnRegister Register(Action<T, K> onEvent)
    {
        mOnEvent += onEvent;
        return new CustomUnRegister(() => { UnRegister(onEvent); });
    }

    public IUnRegister RegisterWithACall(Action<T, K> onEvent, T value1, K value2)
    {
        onEvent.Invoke(value1, value2);
        return Register(onEvent);
    }

    public void UnRegister(Action<T, K> onEvent) => mOnEvent -= onEvent;

    public void Trigger(T t, K k) => mOnEvent?.Invoke(t, k);

    IUnRegister IEasyEvent.Register(Action onEvent)
    {
        return Register(Action);
        void Action(T _, K __) => onEvent();
    }
}

public class EasyEvent<T, K, S> : IEasyEvent
{
    private Action<T, K, S> mOnEvent = (t, k, s) => { };

    public IUnRegister Register(Action<T, K, S> onEvent)
    {
        mOnEvent += onEvent;
        return new CustomUnRegister(() => { UnRegister(onEvent); });
    }

    public IUnRegister RegisterWithACall(Action<T, K, S> onEvent, T value1, K value2, S value3)
    {
        onEvent.Invoke(value1, value2, value3);
        return Register(onEvent);
    }

    public void UnRegister(Action<T, K, S> onEvent) => mOnEvent -= onEvent;

    public void Trigger(T t, K k, S s) => mOnEvent?.Invoke(t, k, s);

    IUnRegister IEasyEvent.Register(Action onEvent)
    {
        return Register(Action);
        void Action(T _, K __, S ___) => onEvent();
    }
}

public class EasyEvent<T, K, S, J> : IEasyEvent
{
    private Action<T, K, S, J> mOnEvent = (t, k, s, j) => { };

    public IUnRegister Register(Action<T, K, S, J> onEvent)
    {
        mOnEvent += onEvent;
        return new CustomUnRegister(() => { UnRegister(onEvent); });
    }

    public IUnRegister RegisterWithACall(Action<T, K, S, J> onEvent, T value1, K value2, S value3, J value4)
    {
        onEvent.Invoke(value1, value2, value3, value4);
        return Register(onEvent);
    }

    public void UnRegister(Action<T, K, S, J> onEvent) => mOnEvent -= onEvent;

    public void Trigger(T t, K k, S s, J j) => mOnEvent?.Invoke(t, k, s, j);

    IUnRegister IEasyEvent.Register(Action onEvent)
    {
        return Register(Action);
        void Action(T _, K __, S ___, J ____) => onEvent();
    }
}

public class EasyEvent<T, K, S, J, L> : IEasyEvent
{
    private Action<T, K, S, J, L> mOnEvent = (t, k, s, j, l) => { };

    public IUnRegister Register(Action<T, K, S, J, L> onEvent)
    {
        mOnEvent += onEvent;
        return new CustomUnRegister(() => { UnRegister(onEvent); });
    }

    public IUnRegister RegisterWithACall(Action<T, K, S, J, L> onEvent, T value1, K value2, S value3, J value4, L value5)
    {
        onEvent.Invoke(value1, value2, value3, value4, value5);
        return Register(onEvent);
    }

    public void UnRegister(Action<T, K, S, J, L> onEvent) => mOnEvent -= onEvent;

    public void Trigger(T t, K k, S s, J j, L l) => mOnEvent?.Invoke(t, k, s, j, l);

    IUnRegister IEasyEvent.Register(Action onEvent)
    {
        return Register(Action);
        void Action(T _, K __, S ___, J ____, L _____) => onEvent();
    }
}

#endregion







}

