using System.Threading;
using UnityEngine;

// The half metre cubes of an island's broken rock as the broken walls leave it, before anything falls (brief 561), kept a column of 32 at a time from when one is first asked for: whether a place bears something is asked of a box of them round it (CliffHold.Stands), and the boxes of stones and ledge plants beside each other are mostly the same cubes. Two workers may work out one column at once; both write the same.
public sealed class RockCubes
{
    public const float Cell = 0.5f;
    const int Side = 32;

    sealed class Tile
    {
        public readonly uint[] rock = new uint[Side * Side];
        public readonly int[] known = new int[Side];
    }

    readonly BrokenCliffs of;
    readonly KnownTiles<Tile> tiles = new();
    readonly int one = Mathf.RoundToInt(Cell * BrokenCliffs.Unit);

    public RockCubes(BrokenCliffs of) => this.of = of;

    public ulong From(int x, int y, int z, int many, BrokenCliffs.Seen seen)
    {
        ulong bits = 0UL;
        for (int t = y >> 5; t <= y + many - 1 >> 5; t++)
        {
            ulong here = In(x, t, z, seen);
            int up = t * Side - y;
            bits |= up >= 0 ? here << up : here >> -up;
        }
        return bits & (1UL << many) - 1UL;
    }

    uint In(int x, int t, int z, BrokenCliffs.Seen seen)
    {
        if (!tiles.Has(x >> 5, t, z >> 5, out var tile)) tile = tiles.Put(x >> 5, t, z >> 5, new Tile());
        int row = z & 31, bit = 1 << (x & 31), at = row * Side + (x & 31);
        if ((Volatile.Read(ref tile.known[row]) & bit) != 0) return tile.rock[at];
        tile.rock[at] = Asked(x, t * Side, z, seen);
        int had;
        do had = tile.known[row];
        while (Interlocked.CompareExchange(ref tile.known[row], had | bit, had) != had);
        return tile.rock[at];
    }

    uint Asked(int x, int y0, int z, BrokenCliffs.Seen seen)
    {
        float ground = of.Ground(x * Cell, z * Cell), heap = of.Heap(x * Cell, z * Cell), top = Mathf.Max(ground, heap);
        if (y0 * Cell >= top) return 0u;
        var spares = of.Spare(x * Cell, z * Cell);
        uint bits = 0u;
        for (int k = 0; k < Side && (y0 + k) * Cell < top; k++)
            if (of.At(x * one, (y0 + k) * one, z * one, ground, heap, spares, seen, out _) != RockSide.Air) bits |= 1u << k;
        return bits;
    }
}
