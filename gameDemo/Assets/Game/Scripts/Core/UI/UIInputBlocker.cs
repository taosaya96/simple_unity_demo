using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameDemo
{
    // Lives on MASK. The Image wins raycasts; handlers consume pointer/drag/scroll events.
    [DisallowMultipleComponent, RequireComponent(typeof(Image))]
    public sealed class UIInputBlocker : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
        IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
    {
        private void Awake() => GetComponent<Image>().raycastTarget = true;
        public void OnPointerDown(PointerEventData data) { data.Use(); }
        public void OnPointerUp(PointerEventData data) { data.Use(); }
        public void OnPointerClick(PointerEventData data) { data.Use(); }
        public void OnBeginDrag(PointerEventData data) { data.Use(); }
        public void OnDrag(PointerEventData data) { data.Use(); }
        public void OnEndDrag(PointerEventData data) { data.Use(); }
        public void OnScroll(PointerEventData data) { data.Use(); }
    }
}
