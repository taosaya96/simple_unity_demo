using UnityEngine;

namespace GameDemo
{
    /// <summary>Fixed design coordinates fitted inside the device safe area.</summary>
    [ExecuteAlways]
    public sealed class TetrisLayout : MonoBehaviour
    {
        public RectTransform design;
        private void LateUpdate()
        {
            if (design == null || Screen.width == 0 || Screen.height == 0) return;
            var rect = (RectTransform)transform;
            var safe = Screen.safeArea;
            // The Editor's device simulator may retain a different device's safe-area pixels
            // after switching Game View sizes. Never let that enlarge or offset the UI off-screen.
            if (safe.width <= 0 || safe.height <= 0 || safe.xMin < 0 || safe.yMin < 0 ||
                safe.xMax > Screen.width + 1 || safe.yMax > Screen.height + 1)
                safe = new Rect(0,0,Screen.width,Screen.height);
            rect.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            rect.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var available = rect.rect.size;
            design.localScale = Vector3.one * Mathf.Min(available.x / 1080f, available.y / 1920f);
        }
    }
}
