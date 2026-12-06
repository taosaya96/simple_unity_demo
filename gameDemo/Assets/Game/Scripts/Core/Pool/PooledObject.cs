using System;
using UnityEngine;

namespace GameDemo
{
    [AddComponentMenu("")]
    [DisallowMultipleComponent]
    public sealed class PooledObject : MonoBehaviour
    {
        internal PoolManager Owner;
        internal int PrefabId;
        internal bool IsSpawned;
        internal bool Transitioning;
        private MonoBehaviour[] callbacks;

        internal void Initialize(PoolManager owner, int prefabId)
        {
            Owner = owner;
            PrefabId = prefabId;
            callbacks = GetComponentsInChildren<MonoBehaviour>(true);
        }

        internal void Notify(bool spawning)
        {
            foreach (var component in callbacks)
            {
                if (component == null || !(component is IPoolable callback)) continue;
                try
                {
                    if (spawning) callback.OnSpawn();
                    else callback.OnDespawn();
                }
                catch (Exception exception) { Debug.LogException(exception, component); }
            }
        }

        private void OnDestroy()
        {
            if (Owner != null) Owner.NotifyDestroyed(this);
        }
    }
}
