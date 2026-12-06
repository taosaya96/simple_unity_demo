using UnityEngine;

namespace GameDemo
{
    public enum UIWindowAnimationPreset
    {
        [InspectorName("无动画")] None,
        [InspectorName("淡入淡出")] Fade,
        [InspectorName("缩放弹出")] Scale,
        [InspectorName("淡入＋缩放")] FadeScale,
        [InspectorName("从下方滑入")] SlideFromBottom,
        [InspectorName("从上方滑入")] SlideFromTop,
        [InspectorName("从左侧滑入")] SlideFromLeft,
        [InspectorName("从右侧滑入")] SlideFromRight
    }
}
