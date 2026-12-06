namespace GameDemo
{
    public readonly struct PoolStats
    {
        public int TotalCount { get; }
        public int ActiveCount { get; }
        public int InactiveCount => TotalCount - ActiveCount;
        public int Capacity { get; }

        internal PoolStats(int total, int active, int capacity)
        {
            TotalCount = total;
            ActiveCount = active;
            Capacity = capacity;
        }
    }
}
