using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameDemo
{
    [RequireComponent(typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster))]
    public sealed class UIRoot : MonoBehaviour
    {
        [SerializeField] private RectTransform normal;
        [SerializeField] private RectTransform popup;
        [SerializeField] private RectTransform top;

        internal static UIRoot Create(Transform parent)
        {
            var root = new GameObject("UIRoot", typeof(RectTransform), typeof(UIRoot)).GetComponent<UIRoot>();
            root.transform.SetParent(parent, false);
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(root.transform, false);
            }
            return root;
        }

        public RectTransform GetLayer(UILayer layer)
        {
            if (normal == null) normal = CreateLayer("Normal");
            if (popup == null) popup = CreateLayer("Popup");
            if (top == null) top = CreateLayer("Top");
            // Sorting lives in this Canvas; no image, mask, blocker or CanvasGroup is added.
            normal.SetAsLastSibling();
            popup.SetAsLastSibling();
            top.SetAsLastSibling();
            switch (layer)
            {
                case UILayer.Normal: return normal;
                case UILayer.Popup: return popup;
                case UILayer.Top: return top;
                default: throw new System.ArgumentOutOfRangeException(nameof(layer));
            }
        }

        private RectTransform CreateLayer(string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }
    }
}
