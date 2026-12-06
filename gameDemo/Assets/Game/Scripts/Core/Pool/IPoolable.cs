namespace GameDemo
{
    /// <summary>Reset transient state here. Awake/Start are not called on every reuse.</summary>
    public interface IPoolable
    {
        void OnSpawn();
        void OnDespawn();
    }
}
