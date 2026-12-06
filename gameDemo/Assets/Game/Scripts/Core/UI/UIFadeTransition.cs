namespace GameDemo
{
    // Compatibility for existing prefabs: now fades Content only, never the UIView root.
    public sealed class UIFadeTransition : UIWindowTransition
    {
        public UIFadeTransition() { preset = UIWindowAnimationPreset.Fade; }
    }
}
