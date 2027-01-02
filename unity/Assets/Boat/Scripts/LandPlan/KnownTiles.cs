// What an island's broken cliffs have worked out once, a tile or a square at a time (#1708), read by every worker at once with no lock: a lock round a plain dictionary costs little in .NET but is most of the ground's time in Unity's runtime, where each worker that waits for it is put to sleep and woken again.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

public sealed class KnownTiles<T>
{
    const int Off = 1 << 20;

    readonly ConcurrentDictionary<long, T> all;

    public KnownTiles() => all = new();

    public KnownTiles(KnownTiles<T> before) => all = new(before.all);

    public void Forget(Predicate<(int x, int y, int z)> which)
    {
        foreach (var (at, _) in All)
            if (which(at)) all.TryRemove(Key(at.x, at.y, at.z), out _);
    }

    static long Key(int x, int y, int z) => ((long)(x + Off) << 42) | ((long)(y + Off) << 21) | (long)(z + Off);

    const int Mask = 2 * Off - 1;

    public int Count => all.Count;

    public bool Has(int x, int y, int z, out T known) => all.TryGetValue(Key(x, y, z), out known);

    public T Put(int x, int y, int z, T made) => all[Key(x, y, z)] = made;

    public IEnumerable<((int x, int y, int z) at, T known)> All
    {
        get
        {
            foreach (var one in all) yield return (((int)(one.Key >> 42) - Off, (int)(one.Key >> 21 & Mask) - Off, (int)(one.Key & Mask) - Off), one.Value);
        }
    }
}
