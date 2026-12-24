// What an island's broken cliffs have worked out once, a tile or a square at a time (#1708), read by every worker at once with no lock: a lock round a plain dictionary costs little in .NET but is most of the ground's time in Unity's runtime, where each worker that waits for it is put to sleep and woken again.
using System.Collections.Concurrent;
using System.Collections.Generic;

public sealed class KnownTiles<T>
{
    const int Off = 1 << 20;

    readonly ConcurrentDictionary<long, T> all = new();

    static long Key(int x, int y, int z) => ((long)(x + Off) << 42) | ((long)(y + Off) << 21) | (long)(z + Off);

    public int Count => all.Count;

    public List<(int x, int y, int z, T known)> InOrder()
    {
        const int Low = (1 << 21) - 1;
        var tiles = new List<(int x, int y, int z, T known)>(all.Count);
        foreach (var one in all) tiles.Add(((int)(one.Key >> 42) - Off, (int)(one.Key >> 21 & Low) - Off, (int)(one.Key & Low) - Off, one.Value));
        tiles.Sort((a, b) => Key(a.x, a.y, a.z).CompareTo(Key(b.x, b.y, b.z)));
        return tiles;
    }

    public bool Has(int x, int y, int z, out T known) => all.TryGetValue(Key(x, y, z), out known);

    public T Put(int x, int y, int z, T made) => all[Key(x, y, z)] = made;
}
