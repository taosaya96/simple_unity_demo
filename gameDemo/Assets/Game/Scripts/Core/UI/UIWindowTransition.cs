using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameDemo
{
    [RequireComponent(typeof(UIView)), AddComponentMenu("GameDemo/UI/窗口动画（Content）")]
    public class UIWindowTransition : UITransition
    {
        [SerializeField] protected UIWindowAnimationPreset preset = UIWindowAnimationPreset.FadeScale;
        [SerializeField, Min(0)] private float duration = 0.2f;
        [SerializeField, Range(0.01f, 1)] private float hiddenScale = 0.85f;
        [SerializeField, Min(0)] private float slideDistance = 160;
        private RectTransform content;
        private CanvasGroup group;
        private Vector3 shownPosition;
        private Vector3 shownScale;
        private float shownAlpha;
        private bool originalInteractable;
        private bool originalBlocks;
        private bool initialized;
        private bool warned;
        private float progress = 1;

        public UIWindowAnimationPreset Preset => preset;

        private bool Prepare()
        {
            if (initialized) return content != null && group != null;
            var view = GetComponent<UIView>();
            content = view != null ? view.Content : null;
            if (content == null)
            {
                if (!warned) Debug.LogWarning("窗口动画需要 UIView 的 Content 子节点，已跳过动画；不会改动根节点或遮罩。", this);
                warned = true;
                return false;
            }
            group = content.GetComponent<CanvasGroup>();
            if (group == null) group = content.gameObject.AddComponent<CanvasGroup>();
            shownPosition = content.anchoredPosition3D;
            shownScale = content.localScale;
            shownAlpha = group.alpha;
            originalInteractable = group.interactable;
            originalBlocks = group.blocksRaycasts;
            initialized = true;
            return true;
        }

        public override UniTask ShowAsync(CancellationToken token) => Animate(1, token);
        public override UniTask HideAsync(CancellationToken token) => Animate(0, token);
        public override void ResetHidden()
        {
            if (!Prepare()) return;
            progress = 0;
            Apply();
            group.interactable = false;
            group.blocksRaycasts = false;
        }

        private async UniTask Animate(float target, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (!Prepare()) return;
            group.interactable = false;
            group.blocksRaycasts = originalBlocks;
            var start = progress;
            var seconds = preset == UIWindowAnimationPreset.None ? 0 : duration * Mathf.Abs(target - start);
            var elapsed = 0f;
            while (elapsed < seconds)
            {
                token.ThrowIfCancellationRequested();
                if (content == null || group == null) return;
                progress = Mathf.Lerp(start, target, Mathf.SmoothStep(0, 1, elapsed / seconds));
                Apply();
                await UniTask.Yield(PlayerLoopTiming.Update, token);
                elapsed += Time.unscaledDeltaTime;
            }
            token.ThrowIfCancellationRequested();
            if (content == null || group == null) return;
            progress = target;
            Apply();
            group.interactable = target > 0 && originalInteractable;
            group.blocksRaycasts = target > 0 && originalBlocks;
        }

        private void Apply()
        {
            if (preset == UIWindowAnimationPreset.Fade || preset == UIWindowAnimationPreset.FadeScale)
                group.alpha = shownAlpha * progress;
            if (preset == UIWindowAnimationPreset.Scale || preset == UIWindowAnimationPreset.FadeScale)
                content.localScale = shownScale * Mathf.Lerp(hiddenScale, 1, progress);
            var offset = Vector3.zero;
            switch (preset)
            {
                case UIWindowAnimationPreset.SlideFromBottom: offset = Vector3.down * slideDistance; break;
                case UIWindowAnimationPreset.SlideFromTop: offset = Vector3.up * slideDistance; break;
                case UIWindowAnimationPreset.SlideFromLeft: offset = Vector3.left * slideDistance; break;
                case UIWindowAnimationPreset.SlideFromRight: offset = Vector3.right * slideDistance; break;
            }
            if (offset != Vector3.zero) content.anchoredPosition3D = shownPosition + offset * (1 - progress);
        }
    }
}
