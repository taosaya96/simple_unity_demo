using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameDemo
{
public class Main : MonoBehaviour
{
    [SerializeField, Tooltip("资源初始化后加载的游戏预制体地址。")] private string gamePrefabAddress = "TetrisGame";
    public GameObject GameRoot { get; private set; }
    private async void Start()
    {
        try {
            var token = this.GetCancellationTokenOnDestroy();
            await AssetManager.Instance.Init().AttachExternalCancellation(token);
            AudioKit.Config.AudioLoaderPool = new YooAssetLoaderPool();
            var prefab = await AssetManager.Instance.LoadAssetAsync<GameObject>(gamePrefabAddress).AttachExternalCancellation(token);
            token.ThrowIfCancellationRequested();
            GameRoot = Instantiate(prefab, transform, false);
            GameRoot.name = prefab.name;
        }
        catch (OperationCanceledException) { }
        catch (Exception exception) { Debug.LogException(exception); }
    }
    private void OnApplicationPause(bool paused) { if (paused) PlayerPrefs.Save(); }
    private void OnApplicationQuit() => PlayerPrefs.Save();
}


}

