using System;
using Avinir.LeasePool;

var pool = new LeasePool<float[]>(8, () => new float[256]);
if (pool.TryRent(out var buffer))
{
    using (buffer) System.Array.Clear(buffer.Value, 0, buffer.Value.Length);
}

Check(pool.Available == 8, "return on scope exit");
var single = new LeasePool<object>(1, () => new object());
Check(single.TryRent(out var first), "rent");
var copy = first;
Check(!single.TryRent(out var missing) && !missing.Active, "exhaustion");
first.Dispose();
Check(single.TryRent(out var second), "reuse");
copy.Dispose();
Check(second.Active && single.Available == 0, "stale return");
try { _ = copy.Value; throw new Exception("stale read"); }
catch (ObjectDisposedException) { }
second.Dispose();
second.Dispose();
Check(single.Available == 1, "double return");

Console.WriteLine("All checks passed.");

static void Check(bool condition, string scenario)
{
    if (!condition) throw new Exception(scenario);
}
