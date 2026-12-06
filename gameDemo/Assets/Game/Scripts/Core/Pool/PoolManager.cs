using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameDemo
{
    /// <summary>Main-thread-only prefab pools. Instances are returned explicitly, never by OnDisable.</summary>
    public partial class PoolManager : MonoSingleton<PoolManager>
    {
        private sealed class Bucket
        {
            internal GameObject Prefab;
            internal int PrefabId;
            internal Vector3 Position;
            internal Quaternion Rotation;
            internal Vector3 Scale;
            internal int Capacity = 64;
            internal int ActiveCount;
            internal readonly HashSet<PooledObject> Items = new HashSet<PooledObject>();
            internal readonly Stack<PooledObject> Idle = new Stack<PooledObject>();
        }

        private readonly Dictionary<int, Bucket> buckets = new Dictionary<int, Bucket>();
        private Transform inactiveRoot;
        private bool disposed;
        private bool clearing;
        private int generation;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            mInstance = null;
            mOnApplicationQuit = false;
        }

        public GameObject Spawn(GameObject prefab, Transform parent = null) =>
            SpawnInternal(prefab, parent, false, default, Quaternion.identity);

        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null) =>
            SpawnInternal(prefab, parent, true, position, rotation);

        private GameObject SpawnInternal(GameObject prefab, Transform parent, bool worldPose, Vector3 position, Quaternion rotation)
        {
            var bucket = GetBucket(prefab);
            PooledObject item = null;
            while (bucket.Idle.Count > 0 && item == null) item = bucket.Idle.Pop();
            if (item == null) item = Create(bucket);
            item.Transitioning = true;
            item.IsSpawned = true;
            bucket.ActiveCount++;
            var instance = item.gameObject;
            try
            {
                instance.transform.SetParent(parent, false);
                instance.transform.localScale = bucket.Scale;
                if (worldPose) instance.transform.SetPositionAndRotation(position, rotation);
                else
                {
                    instance.transform.localPosition = bucket.Position;
                    instance.transform.localRotation = bucket.Rotation;
                }
                instance.SetActive(true);
                if (item != null) item.Notify(true);
            }
            finally { if (item != null) item.Transitioning = false; }
            return instance;
        }

        public bool Despawn(GameObject instance)
        {
            if (disposed || clearing || instance == null) return false;
            var item = instance.GetComponent<PooledObject>();
            if (item == null || item.Owner != this || !item.IsSpawned || item.Transitioning) return false;
            if (!buckets.TryGetValue(item.PrefabId, out var bucket)) return false;
            item.Transitioning = true;
            try
            {
                item.Notify(false);
                if (item == null) return true;
                instance.SetActive(false);
                if (item == null) return true;
                item.IsSpawned = false;
                bucket.ActiveCount--;
                if (bucket.Items.Count - bucket.ActiveCount > bucket.Capacity)
                    DestroyItem(bucket, item, false);
                else
                {
                    instance.transform.SetParent(GetInactiveRoot(), false);
                    bucket.Idle.Push(item);
                }
                return true;
            }
            finally { if (item != null) item.Transitioning = false; }
        }

        /// <summary>Fill the idle cache to count, capped by its capacity. Does not run IPoolable callbacks.</summary>
        public void Prewarm(GameObject prefab, int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            var bucket = GetBucket(prefab);
            var target = Math.Min(count, bucket.Capacity);
            while (bucket.Items.Count - bucket.ActiveCount < target) bucket.Idle.Push(Create(bucket));
        }

        public void SetCapacity(GameObject prefab, int capacity)
        {
            if (capacity < 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            var bucket = GetBucket(prefab);
            bucket.Capacity = capacity;
            while (bucket.Items.Count - bucket.ActiveCount > capacity && bucket.Idle.Count > 0)
            {
                var item = bucket.Idle.Pop();
                if (item != null) DestroyItem(bucket, item, false);
            }
        }

        public PoolStats GetStats(GameObject prefab)
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            return buckets.TryGetValue(prefab.GetInstanceID(), out var bucket)
                ? new PoolStats(bucket.Items.Count, bucket.ActiveCount, bucket.Capacity)
                : new PoolStats(0, 0, 64);
        }

        /// <summary>By default only clears idle items. Active items can still be returned later.</summary>
        public void Clear(GameObject prefab, bool destroyActive = false)
        {
            if (prefab == null || clearing) return;
            EnsureCanClear();
            clearing = true;
            try
            {
                if (buckets.TryGetValue(prefab.GetInstanceID(), out var bucket)) ClearBucket(bucket, destroyActive);
            }
            finally { clearing = false; }
        }

        public void ClearAll(bool destroyActive = false)
        {
            if (clearing) return;
            EnsureCanClear();
            clearing = true;
            try
            {
                generation++; // Pending address-based requests cannot repopulate cleared pools.
                foreach (var bucket in new List<Bucket>(buckets.Values)) ClearBucket(bucket, destroyActive);
            }
            finally { clearing = false; }
        }

        private void EnsureCanClear()
        {
            if (disposed) return;
            foreach (var bucket in buckets.Values)
                foreach (var item in bucket.Items)
                    if (item != null && item.Transitioning)
                        throw new InvalidOperationException("Do not clear pools from inside spawn/despawn lifecycle callbacks.");
        }

        private void ClearBucket(Bucket bucket, bool destroyActive)
        {
            foreach (var item in new List<PooledObject>(bucket.Items))
                if (item != null && (!item.Transitioning || disposed) && (destroyActive || !item.IsSpawned))
                    DestroyItem(bucket, item, item.IsSpawned && !item.Transitioning);
            bucket.Idle.Clear();
            // Do not retain prefab references after a full clear.
            if (bucket.Items.Count == 0) buckets.Remove(bucket.PrefabId);
        }

        private Bucket GetBucket(GameObject prefab)
        {
            if (disposed) throw new ObjectDisposedException(nameof(PoolManager));
            if (clearing) throw new InvalidOperationException("Cannot spawn or configure objects while pools are being cleared.");
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            var marker = prefab.GetComponent<PooledObject>();
            if (marker != null && marker.Owner != null)
                throw new ArgumentException("Pass the original prefab, not a pooled instance.", nameof(prefab));
            var key = prefab.GetInstanceID();
            if (!buckets.TryGetValue(key, out var bucket))
            {
                bucket = new Bucket
                {
                    Prefab = prefab,
                    PrefabId = key,
                    Position = prefab.transform.localPosition,
                    Rotation = prefab.transform.localRotation,
                    Scale = prefab.transform.localScale
                };
                buckets.Add(key, bucket);
            }
            return bucket;
        }

        private Transform GetInactiveRoot()
        {
            if (inactiveRoot == null)
            {
                var root = new GameObject("Inactive Pool Objects");
                root.transform.SetParent(transform, false);
                root.SetActive(false);
                inactiveRoot = root.transform;
            }
            return inactiveRoot;
        }

        private PooledObject Create(Bucket bucket)
        {
            // Instantiate under an inactive parent so OnEnable never sees an unconfigured pose.
            var instance = Instantiate(bucket.Prefab, GetInactiveRoot(), false);
            instance.SetActive(false);
            var item = instance.GetComponent<PooledObject>() ?? instance.AddComponent<PooledObject>();
            item.Initialize(this, bucket.Prefab.GetInstanceID());
            bucket.Items.Add(item);
            return item;
        }

        private void DestroyItem(Bucket bucket, PooledObject item, bool notify)
        {
            item.Transitioning = true;
            if (notify) item.Notify(false);
            if (item == null) return;
            if (bucket.Items.Remove(item) && item.IsSpawned) bucket.ActiveCount--;
            item.Owner = null;
            item.IsSpawned = false;
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }

        internal void NotifyDestroyed(PooledObject item)
        {
            if (buckets.TryGetValue(item.PrefabId, out var bucket) && bucket.Items.Remove(item) && item.IsSpawned)
                bucket.ActiveCount--;
        }

        protected override void OnDestroy()
        {
            disposed = true;
            ClearAll(true);
            buckets.Clear();
            base.OnDestroy();
        }
    }
}
