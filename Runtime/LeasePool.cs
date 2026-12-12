using System;
using System.Collections.Generic;

namespace Avinir.LeasePool
{
    public sealed class LeasePool<T> where T : class
    {
        public readonly struct Lease : IDisposable
        {
            private readonly LeasePool<T> pool;
            private readonly int slot;
            private readonly ulong generation;

            internal Lease(LeasePool<T> pool, int slot, ulong generation)
            {
                this.pool = pool;
                this.slot = slot;
                this.generation = generation;
            }

            public bool Active => pool != null && pool.versions[slot] == generation;
            public T Value => Active ? pool.items[slot] : throw new ObjectDisposedException(nameof(Lease));
            public void Dispose()
            {
                if (!Active) return;
                pool.versions[slot]++;
                pool.free.Push(slot);
            }
        }

        private readonly T[] items;
        private readonly ulong[] versions;
        private readonly Stack<int> free;
        public int Available => free.Count;

        public LeasePool(int size, Func<T> factory)
        {
            if (size <= 0) throw new ArgumentOutOfRangeException(nameof(size));
            if (factory == null) throw new ArgumentNullException(nameof(factory));
            items = new T[size];
            versions = new ulong[size];
            free = new Stack<int>(size);
            for (int i = 0; i < size; i++)
            {
                items[i] = factory() ?? throw new InvalidOperationException("Factory returned null");
                free.Push(i);
            }
        }

        public bool TryRent(out Lease lease)
        {
            lease = default;
            if (free.Count == 0) return false;
            int slot = free.Pop();
            lease = new Lease(this, slot, ++versions[slot]);
            return true;
        }
    }
}
