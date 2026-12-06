using TMPro;

namespace GameDemo
{
    public sealed class TetrisHUDView : UIView
    {
        private PrefabBinder binder;
        private TetrisBoardGraphic[] graphics;
        protected override void OnCreate()
        {
            binder = GetComponent<PrefabBinder>();
            graphics = GetComponentsInChildren<TetrisBoardGraphic>(true);
            binder.SetButton("Pause", () => TetrisGame.Instance.Pause());
            binder.SetButton("Rotate", () => TetrisGame.Instance.Rotate());
            binder.SetButton("Drop", () => TetrisGame.Instance.HardDrop());
        }
        protected override void OnOpen(object data)
        {
            foreach (var effect in GetComponentsInChildren<TetrisBoardEffects>(true)) effect.Clear();
            TetrisGame.Instance.Changed += Refresh; Refresh();
        }
        protected override void OnClose() { if (TetrisGame.Instance != null) TetrisGame.Instance.Changed -= Refresh; }
        protected override void OnDestroy() { OnClose(); base.OnDestroy(); }
        private void Refresh()
        {
            var model = TetrisGame.Instance.Model;
            binder.GetObj<TMP_Text>("Score").text = model.Score.ToString("N0");
            binder.GetObj<TMP_Text>("Level").text = model.Level.ToString("00");
            binder.GetObj<TMP_Text>("Lines").text = model.Lines.ToString("N0");
            binder.GetObj<TMP_Text>("Best").text = System.Math.Max(model.Score,TetrisPreferences.BestScore).ToString("N0");
            foreach (var graphic in graphics) graphic.SetVerticesDirty();
        }
    }
}
