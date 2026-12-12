<picture>
  <source media="(max-width: 650px)" srcset="Docs~/cover-mobile.svg">
  <img src="Docs~/cover.svg" width="100%" alt="Lease pool">
</picture>

Bounded, prewarmed C# object pool with stale-handle protection and constant-time checkout.

[![Core checks](https://github.com/avinir-nikolaev/unity-object-pooling/actions/workflows/checks.yml/badge.svg)](https://github.com/avinir-nikolaev/unity-object-pooling/actions/workflows/checks.yml)

### Reuse one slot

![A stale return cannot release the new lease.](Docs~/motion.svg)

A stale return cannot release the new lease.

### Try it

Add the following Git URL in Unity 6 → Window → Package Manager → Install package from git URL.

`https://github.com/avinir-nikolaev/unity-object-pooling.git#v1.0.0`

```csharp
using Avinir.LeasePool;

var pool = new LeasePool<float[]>(8, () => new float[256]);
if (pool.TryRent(out var buffer))
{
    using (buffer) System.Array.Clear(buffer.Value, 0, buffer.Value.Length);
}
```

### The delayed callback problem

A particle effect finishes after its slot has already been reused. Returning by object reference could release the new effect. Each checkout carries a generation number. Disposing a copied, expired lease does nothing.

Use on one thread. Supply a distinct object per factory call, reset its state before reuse and avoid storing the raw reference beyond the lease. This pool never expands. For cosmetic effects, skip a spawn when exhausted.

### Verify

Run `dotnet run --project Checks~` with the .NET 10 SDK from a checkout. The [checks](Checks~/Program.cs) compile the same [source](Runtime/LeasePool.cs) as the Unity assembly. Unity skips folders ending in `~`.

[More Unity projects](https://github.com/avinir-nikolaev)
