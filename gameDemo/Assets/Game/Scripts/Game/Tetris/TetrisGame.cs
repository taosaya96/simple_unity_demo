using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameDemo
{
    public enum TetrisState { Menu, Playing, Paused, GameOver }

    public sealed class TetrisGame : MonoBehaviour
    {
        public static TetrisGame Instance { get; private set; }
        public UIRoot uiRoot;
        public GameObject menuPrefab, hudPrefab, settingsPrefab, pausePrefab, gameOverPrefab;
        public TetrisModel Model { get; private set; }
        public TetrisState State { get; private set; }
        public bool SettingsOpen { get; private set; }
        public bool Busy { get; private set; }
        public bool CanControl => State == TetrisState.Playing && !Busy && !SettingsOpen;
        public event Action Changed;
        public event Action<int> PieceLocked;
        private float fallTime, lockTime, keyTime;
        private int lockResets, heldDirection;
        private UIManager manager;

        private void Awake() { Instance = this; Model = new TetrisModel(); }
        private void Start()
        {
            manager = UIManager.Instance;
            manager.SetRoot(uiRoot);
            Run(() => UIManager.Instance.OpenAsync<TetrisMenuView>(menuPrefab).AsUniTask());
        }
        private void OnDestroy()
        {
            if (manager != null)
            {
                manager.DestroyUI<TetrisMenuView>(); manager.DestroyUI<TetrisHUDView>();
                manager.DestroyUI<TetrisPauseView>(); manager.DestroyUI<TetrisSettingsView>(); manager.DestroyUI<TetrisGameOverView>();
            }
            if (Instance == this) Instance = null;
        }
        public void Refresh() => Changed?.Invoke();
        private void Run(Func<UniTask> action)
        {
            if (!Busy) RunAsync(action).Forget();
        }
        private async UniTaskVoid RunAsync(Func<UniTask> action)
        {
            Busy = true;
            try { await action(); }
            catch (OperationCanceledException) { }
            catch (Exception error) { Debug.LogException(error); }
            finally { Busy = false; }
        }
        public void StartGame() => Run(async () =>
        {
            TetrisPreferences.Record(Model.Score);
            await UIManager.Instance.CloseAllAsync();
            Model.Reset(); ResetTimers(); SettingsOpen = false; State = TetrisState.Playing;
            await UIManager.Instance.OpenAsync<TetrisHUDView>(hudPrefab);
            Refresh();
        });
        public void MainMenu() => Run(async () =>
        {
            TetrisPreferences.Record(Model.Score);
            State = TetrisState.Menu; SettingsOpen = false;
            await UIManager.Instance.CloseAllAsync();
            await UIManager.Instance.OpenAsync<TetrisMenuView>(menuPrefab);
        });
        public void Pause()
        {
            if (!CanControl) return;
            State = TetrisState.Paused; heldDirection = 0;
            Run(() => UIManager.Instance.OpenAsync<TetrisPauseView>(pausePrefab).AsUniTask());
        }
        public void Resume() => Run(async () =>
        {
            if (State != TetrisState.Paused || SettingsOpen) return;
            await UIManager.Instance.CloseAsync<TetrisPauseView>();
            State = TetrisState.Playing; heldDirection = 0;
        });
        public void OpenSettings() => Run(async () =>
        {
            if (State == TetrisState.Playing || SettingsOpen) return;
            SettingsOpen = true;
            await UIManager.Instance.OpenAsync<TetrisSettingsView>(settingsPrefab);
        });
        public void CloseSettings() => Run(async () =>
        {
            await UIManager.Instance.CloseAsync<TetrisSettingsView>();
            SettingsOpen = false; ArchiveManager.Save(); Refresh();
        });
        private void ResetTimers() { fallTime = lockTime = 0; lockResets = 0; heldDirection = 0; }
        public void Move(int direction)
        {
            if (!CanControl) return;
            var grounded = Model.Grounded;
            if (Model.Move(direction)) { ResetLock(grounded); Refresh(); }
        }
        public void Rotate(int direction = 1)
        {
            if (!CanControl) return;
            var grounded = Model.Grounded;
            if (Model.Rotate(direction)) { ResetLock(grounded); Refresh(); }
        }
        private void ResetLock(bool grounded)
        {
            if (grounded && lockResets < 15) { lockResets++; lockTime = 0; }
        }
        public void SoftDrop()
        {
            if (!CanControl || !Model.StepDown(true)) return;
            fallTime = 0; Refresh();
        }
        public void HardDrop()
        {
            if (!CanControl) return;
            var distance = Model.GhostDistance();
            Model.HardDrop(); AfterLock(distance);
        }
        private void AfterLock(int dropDistance = 0)
        {
            PieceLocked?.Invoke(dropDistance);
            ResetTimers(); TetrisPreferences.Record(Model.Score); Refresh();
            if (!Model.GameOver) return;
            State = TetrisState.GameOver;
            Run(() => UIManager.Instance.OpenAsync<TetrisGameOverView>(gameOverPrefab).AsUniTask());
        }
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (SettingsOpen) CloseSettings();
                else if (State == TetrisState.Playing) Pause();
                else if (State == TetrisState.Paused) Resume();
            }
            if (!CanControl) return;
            var direction = Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) ? -1 :
                Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) ? 1 : 0;
            if (direction != heldDirection) { heldDirection = direction; keyTime = .18f; if (direction != 0) Move(direction); }
            else if (direction != 0 && (keyTime -= Time.unscaledDeltaTime) <= 0) { Move(direction); keyTime = .07f; }
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.X)) Rotate();
            if (Input.GetKeyDown(KeyCode.Z)) Rotate(-1);
            if (Input.GetKeyDown(KeyCode.Space)) { HardDrop(); return; }
            var soft = Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);
            fallTime += Time.unscaledDeltaTime;
            if (fallTime >= (soft ? .045f : Model.FallInterval))
            {
                fallTime = 0;
                if (Model.StepDown(soft)) Refresh();
            }
            if (Model.Grounded)
            {
                lockTime += Time.unscaledDeltaTime;
                if (lockTime >= .45f) { Model.Lock(); AfterLock(); }
            }
        }
        private void OnApplicationPause(bool paused)
        {
            if (paused) { Pause(); TetrisPreferences.Record(Model.Score); ArchiveManager.Save(); }
        }
        private void OnApplicationFocus(bool focused) { if (!focused) Pause(); }
        private void OnApplicationQuit() { TetrisPreferences.Record(Model.Score); ArchiveManager.Save(); }

    }
}
