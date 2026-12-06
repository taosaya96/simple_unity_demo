using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameDemo
{
    public partial class PoolManager
    {
        public async UniTask<GameObject> SpawnAsync(string address, Transform parent = null, CancellationToken cancellationToken = default)
        {
            var prefab = await LoadPrefab(address, cancellationToken);
            return Spawn(prefab, parent);
        }

        public async UniTask<GameObject> SpawnAsync(string address, Vector3 position, Quaternion rotation,
            Transform parent = null, CancellationToken cancellationToken = default)
        {
            var prefab = await LoadPrefab(address, cancellationToken);
            return Spawn(prefab, position, rotation, parent);
        }

        public async UniTask PrewarmAsync(string address, int count, CancellationToken cancellationToken = default)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            var prefab = await LoadPrefab(address, cancellationToken);
            Prewarm(prefab, count);
        }

        private async UniTask<GameObject> LoadPrefab(string address, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (disposed || this == null) throw new ObjectDisposedException(nameof(PoolManager));
            var requestGeneration = generation;
            var prefab = await AssetManager.Instance.LoadAssetAsync<GameObject>(address).AttachExternalCancellation(token);
            token.ThrowIfCancellationRequested();
            if (disposed || this == null) throw new ObjectDisposedException(nameof(PoolManager));
            if (requestGeneration != generation) throw new OperationCanceledException("Pool was cleared while loading a prefab.");
            return prefab;
        }
    }
}
