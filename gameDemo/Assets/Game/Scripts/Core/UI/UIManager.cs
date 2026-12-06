using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameDemo
{
    /// <summary>One cached instance per concrete UIView type. Main thread only.</summary>
    public sealed class UIManager : MonoSingleton<UIManager>
    {
        private sealed class Entry
        {
            internal GameObject Prefab;
            internal UIView View;
            internal CancellationTokenSource Cancellation;
            internal int Version;
            internal UniTask Operation;
        }
        private readonly Dictionary<Type, Entry> entries = new Dictionary<Type, Entry>();
        private readonly Dictionary<Type, int> epochs = new Dictionary<Type, int>();
        private UIRoot root;
        private Transform staging;
        private int generation;
        private bool disposed;
        private bool clearing;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { mInstance = null; mOnApplicationQuit = false; }

        public void SetRoot(UIRoot uiRoot)
        {
            if (uiRoot == null) throw new ArgumentNullException(nameof(uiRoot));
            if (entries.Count != 0) throw new InvalidOperationException("Destroy cached views before changing the UI root.");
            root = uiRoot;
        }

        public UniTask<T> OpenAsync<T>(object data = null, CancellationToken cancellationToken = default) where T : UIView =>
            OpenAsync<T>(typeof(T).Name, data, cancellationToken);

        public async UniTask<T> OpenAsync<T>(string address, object data = null, CancellationToken cancellationToken = default) where T : UIView
        {
            EnsureAvailable();
            cancellationToken.ThrowIfCancellationRequested();
            var epoch = Epoch(typeof(T));
            var requestGeneration = generation;
            var prefab = await AssetManager.Instance.LoadAssetAsync<GameObject>(address).AttachExternalCancellation(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            EnsureAvailable();
            if (epoch != Epoch(typeof(T)) || requestGeneration != generation)
                throw new OperationCanceledException("UI request was closed or destroyed while loading.");
            return await OpenAsync<T>(prefab, data, cancellationToken);
        }

        public async UniTask<T> OpenAsync<T>(GameObject prefab, object data = null, CancellationToken cancellationToken = default) where T : UIView
        {
            EnsureAvailable();
            cancellationToken.ThrowIfCancellationRequested();
            var entry = GetEntry<T>(prefab);
            var view = entry.View;
            view.transform.SetAsLastSibling();
            if (view.State == UIState.Open)
            {
                view.OpenData(data, true);
                return (T)view;
            }
            if (view.State == UIState.Opening)
            {
                var currentOperation = entry.Operation;
                view.OpenData(data, true);
                await currentOperation.AttachExternalCancellation(cancellationToken);
                return (T)view;
            }
            var refresh = view.State != UIState.Closed;
            var token = Begin(entry);
            var version = entry.Version;
            view.State = UIState.Opening;
            var completion = new UniTaskCompletionSource();
            var operation = completion.Task.Preserve();
            entry.Operation = operation;
            RunOpen(entry, data, refresh, version, token, completion).Forget();
            await operation.AttachExternalCancellation(cancellationToken);
            return (T)view;
        }

        private async UniTaskVoid RunOpen(Entry entry, object data, bool refresh, int version, CancellationToken token, UniTaskCompletionSource completion)
        {
            try
            {
                entry.View.gameObject.SetActive(true);
                token.ThrowIfCancellationRequested();
                entry.View.OpenData(data, refresh);
                token.ThrowIfCancellationRequested();
                await entry.View.ShowAsync(token);
                token.ThrowIfCancellationRequested();
                entry.View.State = UIState.Open;
                completion.TrySetResult();
            }
            catch (OperationCanceledException)
            {
                if (entry.Version == version) HideImmediately(entry);
                completion.TrySetCanceled(token);
            }
            catch (Exception exception)
            {
                if (entry.Version == version) HideImmediately(entry);
                completion.TrySetException(exception);
            }
        }

        public UniTask CloseAsync<T>() where T : UIView
        {
            epochs[typeof(T)] = Epoch(typeof(T)) + 1;
            return entries.TryGetValue(typeof(T), out var entry) ? CloseEntry(entry) : UniTask.CompletedTask;
        }

        public UniTask CloseAsync(UIView view)
        {
            if (view == null || view.Manager != this) return UniTask.CompletedTask;
            epochs[view.GetType()] = Epoch(view.GetType()) + 1;
            return entries.TryGetValue(view.GetType(), out var entry) ? CloseEntry(entry) : UniTask.CompletedTask;
        }

        private UniTask CloseEntry(Entry entry)
        {
            if (entry.View == null || entry.View.State == UIState.Closed) return UniTask.CompletedTask;
            if (entry.View.State == UIState.Closing) return entry.Operation;
            var token = Begin(entry);
            var version = entry.Version;
            entry.View.State = UIState.Closing;
            var completion = new UniTaskCompletionSource();
            var operation = completion.Task.Preserve();
            entry.Operation = operation;
            RunClose(entry, version, token, completion).Forget();
            return operation;
        }

        private async UniTaskVoid RunClose(Entry entry, int version, CancellationToken token, UniTaskCompletionSource completion)
        {
            try
            {
                await entry.View.HideAsync(token);
                token.ThrowIfCancellationRequested();
                HideImmediately(entry);
                completion.TrySetResult();
            }
            catch (OperationCanceledException) { completion.TrySetCanceled(token); }
            catch (Exception exception)
            {
                if (entry.Version == version) HideImmediately(entry);
                completion.TrySetException(exception);
            }
        }

        private static CancellationToken Begin(Entry entry)
        {
            entry.Version++;
            entry.Cancellation?.Cancel();
            entry.Cancellation?.Dispose();
            entry.Cancellation = new CancellationTokenSource();
            return entry.Cancellation.Token;
        }

        private void HideImmediately(Entry entry)
        {
            var view = entry.View;
            if (view == null || view.State == UIState.Closed) return;
            view.State = UIState.Closed;
            view.gameObject.SetActive(false);
            if (view == null) return;
            try { view.ResetHidden(); }
            catch (Exception exception) { Debug.LogException(exception, view); }
            try { view.Closed(); }
            catch (Exception exception) { Debug.LogException(exception, view); }
        }

        public T Get<T>() where T : UIView => entries.TryGetValue(typeof(T), out var entry) ? entry.View as T : null;

        public async UniTask CloseAllAsync()
        {
            generation++;
            var operations = new List<UniTask>();
            foreach (var entry in new List<Entry>(entries.Values)) operations.Add(CloseEntry(entry));
            await UniTask.WhenAll(operations);
        }

        public void DestroyUI<T>() where T : UIView
        {
            epochs[typeof(T)] = Epoch(typeof(T)) + 1;
            if (entries.TryGetValue(typeof(T), out var entry)) DestroyEntry(typeof(T), entry);
        }

        public void DestroyAll()
        {
            generation++;
            if (clearing) return;
            clearing = true;
            try
            {
                foreach (var pair in new List<KeyValuePair<Type, Entry>>(entries)) DestroyEntry(pair.Key, pair.Value);
            }
            finally { clearing = false; }
        }

        private void DestroyEntry(Type type, Entry entry)
        {
            entries.Remove(type);
            entry.Version++;
            entry.Cancellation?.Cancel();
            entry.Cancellation?.Dispose();
            entry.Cancellation = null;
            HideImmediately(entry);
            if (entry.View != null)
            {
                entry.View.Manager = null;
                Destroy(entry.View.gameObject);
            }
        }

        internal void NotifyDestroyed(UIView view)
        {
            if (!entries.TryGetValue(view.GetType(), out var entry) || entry.View != view) return;
            entries.Remove(view.GetType());
            entry.Version++;
            entry.Cancellation?.Cancel();
            entry.Cancellation?.Dispose();
            if (view.State != UIState.Closed)
            {
                view.State = UIState.Closed;
                try { view.Closed(); }
                catch (Exception exception) { Debug.LogException(exception, view); }
            }
        }

        private Entry GetEntry<T>(GameObject prefab) where T : UIView
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            if (entries.TryGetValue(typeof(T), out var entry) && entry.View != null)
            {
                if (entry.Prefab != prefab) throw new InvalidOperationException("One prefab per UIView type. Destroy the cached view before changing it.");
                return entry;
            }
            var component = prefab.GetComponent<T>();
            if (component == null || component.GetType() != typeof(T))
                throw new ArgumentException("The prefab root must have the exact requested UIView component.", nameof(prefab));
            if (component.Manager != null) throw new ArgumentException("Pass a prefab, not a managed UI instance.", nameof(prefab));
            if (root == null) root = UIRoot.Create(transform);
            if (staging == null)
            {
                var hidden = new GameObject("Inactive UI Staging");
                hidden.transform.SetParent(transform, false);
                hidden.SetActive(false);
                staging = hidden.transform;
            }
            var instance = Instantiate(prefab, staging, false);
            instance.SetActive(false);
            var view = instance.GetComponent<T>();
            try
            {
                view.transform.SetParent(root.GetLayer(view.Layer), false);
                view.Initialize(this);
                entry = new Entry { Prefab = prefab, View = view };
                entries[typeof(T)] = entry;
                return entry;
            }
            catch { Destroy(instance); throw; }
        }

        private int Epoch(Type type) => epochs.TryGetValue(type, out var value) ? value : 0;
        private void EnsureAvailable()
        {
            if (disposed || this == null) throw new ObjectDisposedException(nameof(UIManager));
            if (clearing) throw new InvalidOperationException("Cannot open UI while destroying all cached views.");
        }
        protected override void OnDestroy()
        {
            disposed = true;
            DestroyAll();
            base.OnDestroy();
        }
    }
}
