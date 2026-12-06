using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameDemo
{
    [RequireComponent(typeof(RectTransform)), DisallowMultipleComponent]
    public abstract class UIView : MonoBehaviour
    {
        [SerializeField] private UILayer layer = UILayer.Normal;
        [SerializeField, Tooltip("窗口动画只修改此子节点；遮罩应放在它外面。留空时查找直接子节点 Content。")] private RectTransform content;
        public UILayer Layer => layer;
        public RectTransform Content
        {
            get
            {
                if (content == null) content = transform.Find("Content") as RectTransform;
                return content != null && content != transform && content.IsChildOf(transform) ? content : null;
            }
        }
        public UIState State { get; internal set; }
        public bool IsVisible => State != UIState.Closed;
        internal UIManager Manager;
        private UITransition transition;
        private bool created;

        protected virtual void OnCreate() { }
        protected virtual void OnOpen(object data) { }
        protected virtual void OnRefresh(object data) { }
        protected virtual void OnClose() { }

        internal void Initialize(UIManager manager)
        {
            Manager = manager;
            transition = GetComponent<UITransition>();
            State = UIState.Closed;
            if (transition != null && transition.enabled) transition.ResetHidden();
        }

        internal void OpenData(object data, bool refresh)
        {
            if (!created) { created = true; OnCreate(); }
            if (refresh) OnRefresh(data);
            else OnOpen(data);
        }
        internal void Closed() => OnClose();
        internal UniTask ShowAsync(CancellationToken token) => transition != null && transition.enabled
            ? transition.ShowAsync(token) : UniTask.CompletedTask;
        internal UniTask HideAsync(CancellationToken token) => transition != null && transition.enabled
            ? transition.HideAsync(token) : UniTask.CompletedTask;
        internal void ResetHidden() { if (transition != null && transition.enabled) transition.ResetHidden(); }

        public UniTask CloseAsync() => Manager != null ? Manager.CloseAsync(this) : UniTask.CompletedTask;

        protected virtual void OnDestroy()
        {
            if (Manager != null) Manager.NotifyDestroyed(this);
        }
    }
}
