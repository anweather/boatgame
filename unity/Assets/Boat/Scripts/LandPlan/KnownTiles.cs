// What an island's broken cliffs have worked out once, a tile or a square at a time (#1708), read by every worker at once with no lock: a lock round a plain dictionary costs little in .NET but is most of the ground's time in Unity's runtime, where each worker that waits for it is put to sleep and woken again.
using System.Collections.Concurrent;
using System.Collections.Generic;

public sealed class KnownTiles<T>
{
    const int Off = 1 << 20;

    readonly ConcurrentDictionary<long, T> all = new();

    static long Key(int x, int y, int z) => ((long)(x + Off) << 42) | ((long)(y + Off) << 21) | (long)(z + Off);

    public int Count => all.Count;

    public bool Has(int x, int y, int z, out T known) => all.TryGetValue(Key(x, y, z), out known);

    public T Put(int x, int y, int z, T made) => all[Key(x, y, z)] = made;

    static int Part(long key, int shift) => (int)(key >> shift & 2 * Off - 1) - Off;

    public IEnumerable<((int x, int y, int z) at, T known)> All()
    {
        foreach (var one in all) yield return ((Part(one.Key, 42), Part(one.Key, 21), Part(one.Key, 0)), one.Value);
    }
}
