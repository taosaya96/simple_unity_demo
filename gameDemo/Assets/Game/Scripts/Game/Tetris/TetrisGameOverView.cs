using TMPro;

namespace GameDemo
{
    public sealed class TetrisGameOverView : UIView
    {
        private PrefabBinder binder;
        protected override void OnCreate()
        {
            binder = GetComponent<PrefabBinder>();
            binder.SetButton("Retry", () => TetrisGame.Instance.StartGame());
            binder.SetButton("Menu", () => TetrisGame.Instance.MainMenu());
        }
        protected override void OnOpen(object data)
        {
            var model = TetrisGame.Instance.Model;
            binder.GetObj<TMP_Text>("Score").text = model.Score.ToString("N0");
            binder.GetObj<TMP_Text>("Result").text = $"消除 {model.Lines} 行   /   等级 {model.Level:00}";
            binder.GetObj<TMP_Text>("Best").text = $"最高纪录  {TetrisPreferences.BestScore:N0}";
        }
    }
}
