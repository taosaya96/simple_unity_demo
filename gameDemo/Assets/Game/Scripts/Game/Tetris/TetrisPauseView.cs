namespace GameDemo
{
    public sealed class TetrisPauseView : UIView
    {
        protected override void OnCreate()
        {
            var binder = GetComponent<PrefabBinder>();
            binder.SetButton("Resume", () => TetrisGame.Instance.Resume());
            binder.SetButton("Settings", () => TetrisGame.Instance.OpenSettings());
            binder.SetButton("Restart", () => TetrisGame.Instance.StartGame());
            binder.SetButton("Menu", () => TetrisGame.Instance.MainMenu());
        }
    }
}
