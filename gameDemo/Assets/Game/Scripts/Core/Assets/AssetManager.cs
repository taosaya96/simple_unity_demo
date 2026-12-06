using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using YooAsset;

namespace GameDemo
{
public class AssetManager : MonoSingleton<AssetManager>
{
    private readonly Dictionary<string, AssetHandle> assets = new Dictionary<string, AssetHandle>();
    private UniTask initialization;
    private bool initializing;
    private bool destroyed;
    public bool IsInitialized { get; private set; }
    public UniTask Init()
    {
        if (!initializing) {
            initializing = true;
            initialization = Initialize().Preserve();
        }
        return initialization;
    }
    private async UniTask Initialize()
    {
        await new AssetInitializer().InitAssets();
        IsInitialized = true;
    }
    // Original semantics: reads the cache only.
    public T LoadAsset<T>(string key) where T : UnityEngine.Object =>
        assets.TryGetValue(key, out var handle) ? handle.AssetObject as T : null;

    public async UniTask<T> LoadAssetAsync<T>(string assetName) where T : UnityEngine.Object
    {
        if (string.IsNullOrWhiteSpace(assetName)) throw new ArgumentException("Asset address is empty.");
        await Init();
        if (destroyed) throw new ObjectDisposedException(nameof(AssetManager));
        if (assets.TryGetValue(assetName, out var cached))
            return cached.AssetObject as T ?? throw new InvalidOperationException("Asset type mismatch: " + assetName);
        var handle = YooAssets.LoadAssetAsync<T>(assetName);
        await handle;
        if (destroyed || handle.Status != EOperationStatus.Succeed || !(handle.AssetObject is T)) {
            var error = handle.LastError;
            handle.Release();
            throw new InvalidOperationException("Asset load failed: " + assetName + " " + error);
        }
        if (assets.TryGetValue(assetName, out cached)) {
            handle.Release();
            return cached.AssetObject as T ?? throw new InvalidOperationException("Asset type mismatch: " + assetName);
        }
        assets.Add(assetName, handle);
        return (T)handle.AssetObject;
    }
    public void LoadAssetAsync<T>(string name, Action<T> callback) where T : UnityEngine.Object =>
        LoadWithCallback(name, callback).Forget();
    private async UniTaskVoid LoadWithCallback<T>(string name, Action<T> callback) where T : UnityEngine.Object
    {
        T asset = null;
        try { asset = await LoadAssetAsync<T>(name); }
        catch (Exception exception) { Debug.LogException(exception); }
        callback?.Invoke(asset);
    }
    public void LoadAssetAsyncByInfos<T>(string tag, Action<List<T>> callback) where T : UnityEngine.Object =>
        LoadTag(tag, callback).Forget();
    private async UniTaskVoid LoadTag<T>(string tag, Action<List<T>> callback) where T : UnityEngine.Object
    {
        var values = new List<T>();
        try {
            await Init();
            foreach (var info in YooAssets.GetAssetInfos(tag))
                values.Add(await LoadAssetAsync<T>(info.Address));
        }
        catch (Exception exception) { Debug.LogException(exception); }
        callback?.Invoke(values);
    }
    // Only release after all consumers, including instantiated prefabs, have finished.
    public void ReleaseAll()
    {
        foreach (var handle in assets.Values) handle.Release();
        assets.Clear();
    }
    protected override void OnDestroy()
    {
        destroyed = true;
        ReleaseAll();
        base.OnDestroy();
    }
}


}

