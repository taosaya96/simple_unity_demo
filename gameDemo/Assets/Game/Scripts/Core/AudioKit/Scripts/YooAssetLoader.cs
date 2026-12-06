using System;
using UnityEngine;
using YooAsset;

namespace GameDemo
{
public class YooAssetLoaderPool : AbstractAudioLoaderPool
{
    protected override IAudioLoader CreateLoader() => new YooAssetLoader();
}
public class YooAssetLoader : IAudioLoader
{
    private AssetHandle handle;
    private int generation;
    public AudioClip Clip { get; private set; }
    public AudioClip LoadClip(AudioSearchKeys keys)
    {
        Unload();
        handle = YooAssets.LoadAssetSync<AudioClip>(keys.AssetName);
        Clip = handle.AssetObject as AudioClip;
        return Clip;
    }
    public void LoadClipAsync(AudioSearchKeys keys, Action<bool, AudioClip> onLoad)
    {
        Unload();
        var requestGeneration = generation;
        var request = YooAssets.LoadAssetAsync<AudioClip>(keys.AssetName);
        handle = request;
        request.Completed += operation => {
            if (requestGeneration != generation) return;
            Clip = operation.AssetObject as AudioClip;
            onLoad?.Invoke(operation.Status == EOperationStatus.Succeed && Clip != null, Clip);
        };
    }
    public void Unload()
    {
        generation++;
        Clip = null;
        if (handle == null) return;
        handle.Release();
        handle = null;
    }
}


}

