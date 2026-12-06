using TMPro;

namespace GameDemo
{
    public sealed class TetrisMenuView : UIView
    {
        private PrefabBinder binder;
        protected override void OnCreate()
        {
            binder = GetComponent<PrefabBinder>();
            binder.SetButton("Start", () => TetrisGame.Instance.StartGame());
            binder.SetButton("Settings", () => TetrisGame.Instance.OpenSettings());
        }
        protected override void OnOpen(object data) => binder.GetObj<TMP_Text>("Best").text = TetrisPreferences.BestScore.ToString("N0");
    }
}
