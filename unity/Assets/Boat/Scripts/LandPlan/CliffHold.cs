// What of an island's broken cliffs has fallen for want of a hold (#1660), at one fineness of its skin: the rock as the broken walls leave it, kept as bits a tile of 32 cubes at a time, and what of each tile falls, asked by RockHold of the tile with half a tile round it, and once more where something round it has fallen; the 2 m rock is asked for the whole island at once, over and over until nothing moves (Settle), so that a sheet of rock wider than a tile falls as one. A coarser rock is asked first, the 2 m for all and the 1 m for the finest: a great piece that falls there is gone in the finer too, and it trusts its broad cubes with less, for a neck of stone looks thicker in them than it is. The ground of a way or a site, and the prop under it, never fall. A tile is worked out when it is first asked for, on any thread, and always the same.
using System.Collections.Generic;
using UnityEngine;

public sealed class CliffHold
{
    public const int Side = 32, Round = 16, Wide = Side + 2 * Round;
    public const float Trusted = 0.7f, TrustedFine = 0.9f;
    static readonly uint[] None = new uint[0], Full = new uint[0];

    readonly BrokenCliffs of;
    readonly Dictionary<(int, int, int), uint[]> rock = new(), once = new(), fell = new();
    public readonly float cell;
    readonly int one;
    readonly CliffHold first;

    [System.ThreadStatic] static RockHold asks;
    [System.ThreadStatic] static ulong[] box;
    [System.ThreadStatic] static uint[] mine;

    public CliffHold(BrokenCliffs of, float cell, CliffHold first = null)
    {
        (this.of, this.cell, this.first) = (of, cell, first);
        one = Mathf.RoundToInt(cell * BrokenCliffs.Unit);
    }

    public int Tiles
    {
        get
        {
            lock (rock) return rock.Count;
        }
    }

    public static bool Empty(uint[] tile) => tile == None;

    public static uint Column(uint[] tile, int c) => tile == None ? 0u : tile == Full ? uint.MaxValue : tile[c];

    public uint[] Rock(int x, int y, int z, BrokenCliffs.Seen seen)
    {
        lock (rock)
            if (rock.TryGetValue((x, y, z), out var known)) return known;
        var made = Asked(x, y, z, seen);
        lock (rock) return rock[(x, y, z)] = made;
    }

    uint[] Asked(int x, int y, int z, BrokenCliffs.Seen seen)
    {
        var tile = mine ?? new uint[Side * Side];
        mine = null;
        uint any = 0u, all = uint.MaxValue;
        for (int c = 0; c < tile.Length; c++)
        {
            int gx = x * Side + c % Side, gz = z * Side + c / Side;
            float px = gx * cell, pz = gz * cell, ground = of.Ground(px, pz), top = ground;
            uint bits = 0u;
            float low = y * Side * cell;
            float heap = of.Heap(px, pz);
            top = Mathf.Max(ground, heap);
            if (low < top)
            {
                var spares = of.Spare(px, pz);
                for (int k = 0; k < Side; k++)
                {
                    int gy = y * Side + k;
                    if (gy * cell >= top) break;
                    if (of.At(gx * one, gy * one, gz * one, ground, heap, spares, seen, out _) != RockSide.Air) bits |= 1u << k;
                }
            }
            tile[c] = bits;
            any |= bits;
            all &= bits;
        }
        if (any != 0u && first != null && LetGo(tile, x, y, z, first.first == null ? seen.Broadly : seen))
        {
            any = 0u;
            all = uint.MaxValue;
            foreach (uint bits in tile)
            {
                any |= bits;
                all &= bits;
            }
        }
        if (any != 0u && all != uint.MaxValue) return tile;
        mine = tile;
        return any == 0u ? None : Full;
    }

    bool LetGo(uint[] tile, int x, int y, int z, BrokenCliffs.Seen seen)
    {
        float by = cell / first.cell;
        bool any = false;
        int from = Mathf.RoundToInt(y * Side * by), to = Mathf.RoundToInt((y * Side + Side - 1) * by);
        for (int c = 0; c < tile.Length; c++)
        {
            if (tile[c] == 0u) continue;
            int gx = Mathf.RoundToInt((x * Side + c % Side) * by), gz = Mathf.RoundToInt((z * Side + c / Side) * by);
            for (int ty = from >> 5; ty <= to >> 5; ty++)
            {
                uint went = Column(first.Fell(gx >> 5, ty, gz >> 5, seen), (gz & 31) * Side + (gx & 31));
                if (went == 0u) continue;
                uint lets = 0u;
                for (int k = 0; k < Side; k++)
                {
                    int gy = Mathf.RoundToInt((y * Side + k) * by);
                    if (gy >> 5 == ty && (went >> (gy & 31) & 1u) != 0u) lets |= tile[c] & 1u << k;
                }
                if (lets == 0u || (lets = NotPropped(lets, x * Side + c % Side, y * Side, z * Side + c / Side)) == 0u) continue;
                tile[c] &= ~lets;
                any = true;
            }
        }
        return any;
    }

    public uint[] Fell(int x, int y, int z, BrokenCliffs.Seen seen) => Fell(x, y, z, 0, Side, 0, Side, uint.MaxValue, seen);

    public uint[] Fell(int x, int y, int z, int x0, int x1, int z0, int z1, uint asked, BrokenCliffs.Seen seen)
    {
        lock (fell)
            if (fell.TryGetValue((x, y, z), out var known)) return known;
        if (settled || !Juts(x, y, z, x0, x1, z0, z1, asked, seen)) return None;
        var made = Again(x, y, z, seen);
        lock (fell) return fell[(x, y, z)] = made;
    }

    const int MostPasses = 16;
    bool settled;

    public void Settle(IReadOnlyList<(int x, int y, int z)> tiles)
    {
        var turns = new List<(int x, int y, int z)>[8];
        for (int t = 0; t < turns.Length; t++) turns[t] = new List<(int, int, int)>();
        foreach (var (x, y, z) in tiles) turns[(x & 1) + 2 * (y & 1) + 4 * (z & 1)].Add((x, y, z));
        HashSet<(int, int, int)> moved = null;
        for (int pass = 0; pass < MostPasses && (moved == null || moved.Count > 0); pass++)
        {
            var before = moved;
            moved = new HashSet<(int, int, int)>();
            foreach (var turn in turns)
            {
                var some = before == null ? turn : turn.FindAll(t => Beside(before, t) || Beside(moved, t));
                var made = new uint[some.Count][];
                LowWork.For(0, some.Count, k =>
                {
                    var (x, y, z) = some[k];
                    var seen = new BrokenCliffs.Seen(cell >= 2f);
                    if (Juts(x, y, z, 0, Side, 0, Side, uint.MaxValue, seen)) made[k] = Falls(x, y, z, GoneRound(x, y, z), seen);
                });
                for (int k = 0; k < some.Count; k++)
                {
                    if (made[k] == null || made[k] == None) continue;
                    moved.Add(some[k]);
                    if (fell.TryGetValue(some[k], out var had))
                        for (int c = 0; c < had.Length; c++) made[k][c] |= had[c];
                    fell[some[k]] = made[k];
                }
            }
        }
        settled = true;
    }

    public void Tell(RockWorked into)
    {
        var tiles = new List<(int x, int y, int z)>(fell.Keys);
        tiles.RemoveAll(t => fell[t] == None);
        tiles.Sort();
        into.fellAt = new int[tiles.Count * 3];
        into.fell = new uint[tiles.Count * Side * Side];
        for (int k = 0; k < tiles.Count; k++)
        {
            (into.fellAt[3 * k], into.fellAt[3 * k + 1], into.fellAt[3 * k + 2]) = tiles[k];
            fell[tiles[k]].CopyTo(into.fell, k * Side * Side);
        }
    }

    public void Settled(RockWorked from)
    {
        for (int k = 0; 3 * k < from.fellAt.Length; k++)
        {
            var tile = new uint[Side * Side];
            System.Array.Copy(from.fell, k * Side * Side, tile, 0, tile.Length);
            fell[(from.fellAt[3 * k], from.fellAt[3 * k + 1], from.fellAt[3 * k + 2])] = tile;
        }
        settled = true;
    }

    static bool Beside(HashSet<(int, int, int)> moved, (int x, int y, int z) t)
    {
        for (int k = 0; k < 27; k++)
            if (moved.Contains((t.x + k % 3 - 1, t.y + k / 9 - 1, t.z + k / 3 % 3 - 1))) return true;
        return false;
    }

    uint[][] GoneRound(int x, int y, int z)
    {
        var gone = new uint[27][];
        for (int t = 0; t < gone.Length; t++) gone[t] = fell.TryGetValue((x + t % 3 - 1, y + t / 9 - 1, z + t / 3 % 3 - 1), out var had) ? had : None;
        return gone;
    }

    bool Juts(int x, int y, int z, int x0, int x1, int z0, int z1, uint asked, BrokenCliffs.Seen seen)
    {
        var own = Rock(x, y, z, seen);
        if (own == None) return false;
        var low = Rock(x, y - 1, z, seen);
        if (own == Full && low == Full) return false;
        for (int k = z0; k < z1; k++)
            for (int i = x0; i < x1; i++)
            {
                int c = k * Side + i;
                uint bits = Column(own, c);
                if ((bits & asked) == 0u) continue;
                uint stands = Column(low, c) >> 16 == 0xffffu ? bits == uint.MaxValue ? bits : bits & ~(bits + 1u) : 0u;
                if ((bits & asked & ~stands) != 0u) return true;
            }
        return false;
    }

    uint[] Once(int x, int y, int z, BrokenCliffs.Seen seen)
    {
        lock (once)
            if (once.TryGetValue((x, y, z), out var known)) return known;
        var made = Juts(x, y, z, 0, Side, 0, Side, uint.MaxValue, seen) ? Falls(x, y, z, null, seen) : None;
        lock (once) return once[(x, y, z)] = made;
    }

    uint[] Again(int x, int y, int z, BrokenCliffs.Seen seen)
    {
        var gone = new uint[27][];
        bool any = false;
        for (int t = 0; t < gone.Length; t++)
        {
            int a = t % 3 - 1, b = t / 9 - 1, c = t / 3 % 3 - 1;
            gone[t] = a * a + b * b + c * c > 1 ? None : Once(x + a, y + b, z + c, seen);
            any |= gone[t] != None;
        }
        return any ? With(x, y, z, gone, seen) : None;
    }

    uint[] With(int x, int y, int z, uint[][] gone, BrokenCliffs.Seen seen)
    {
        uint[] own = gone[13], more = Falls(x, y, z, gone, seen);
        if (more == None || own == None) return more == None ? own : more;
        for (int c = 0; c < more.Length; c++) more[c] |= own[c];
        return more;
    }

    uint NotPropped(uint lets, int gx, int gy, int gz)
    {
        float px = gx * cell, pz = gz * cell;
        var spares = of.Spare(px, pz);
        if (!spares.Any) return lets;
        float ground = of.Drawn(px, pz);
        for (int k = 0; k < Side; k++)
            if ((lets >> k & 1u) != 0u && spares.Propped(ground, (gy + k) * cell)) lets &= ~(1u << k);
        return lets;
    }

    uint[] Falls(int x, int y, int z, uint[][] gone, BrokenCliffs.Seen seen)
    {
        var own = Rock(x, y, z, seen);
        if (own == None) return None;
        var near = new uint[27][];
        for (int t = 0; t < near.Length; t++) near[t] = Rock(x + t % 3 - 1, y + t / 9 - 1, z + t / 3 % 3 - 1, seen);
        box ??= new ulong[Wide * Wide];
        System.Array.Clear(box, 0, box.Length);
        for (int b = -1; b <= 1; b++)
            for (int a = -1; a <= 1; a++)
            {
                int t = (b + 1) * 3 + a + 1;
                uint[] low = near[t], middle = near[t + 9], high = near[t + 18], lost = gone?[t] ?? None, less = gone?[t + 9] ?? None, least = gone?[t + 18] ?? None;
                int i0 = a < 0 ? Round : 0, i1 = a > 0 ? Round : Side, k0 = b < 0 ? Round : 0, k1 = b > 0 ? Round : Side;
                for (int k = k0; k < k1; k++)
                    for (int i = i0; i < i1; i++)
                    {
                        int c = k * Side + i;
                        box[(b * Side + k + Round) * Wide + a * Side + i + Round] = (Column(low, c) & ~Column(lost, c)) >> 16 | (ulong)(Column(middle, c) & ~Column(less, c)) << 16 | (ulong)(Column(high, c) & ~Column(least, c) & 0xffffu) << 48;
                    }
            }
        asks ??= new RockHold(Wide, 64, Wide);
        if (asks.Fall(box, cell, cell < 1f ? TrustedFine : Trusted) == 0) return None;
        uint[] went = null;
        for (int k = 0; k < Side; k++)
            for (int i = 0; i < Side; i++)
            {
                uint was = Column(own, k * Side + i) & (gone == null ? uint.MaxValue : ~Column(gone[13], k * Side + i)), lets = was & ~(uint)(box[(k + Round) * Wide + i + Round] >> 16);
                if (lets != 0u && (lets = NotPropped(lets, x * Side + i, y * Side, z * Side + k)) != 0u) (went ??= new uint[Side * Side])[k * Side + i] = lets;
            }
        return went ?? None;
    }

    public bool Gone(int gx, int gy, int gz, BrokenCliffs.Seen seen) => (Column(Fell(gx >> 5, gy >> 5, gz >> 5, gx & 31, (gx & 31) + 1, gz & 31, (gz & 31) + 1, 1u << (gy & 31), seen), (gz & 31) * Side + (gx & 31)) >> (gy & 31) & 1u) != 0u;

    public bool Stands(int gx, int gy, int gz, BrokenCliffs.Seen seen) => (Column(Rock(gx >> 5, gy >> 5, gz >> 5, seen), (gz & 31) * Side + (gx & 31)) >> (gy & 31) & 1u) != 0u && !Gone(gx, gy, gz, seen);

    const int Near = 24, Below = 40, Above = 10;

    [System.ThreadStatic] static RockHold asksNear;

    public static bool Stands(BrokenCliffs of, Vector3 at, BrokenCliffs.Seen seen)
    {
        const float Cell = 0.5f;
        int one = Mathf.RoundToInt(Cell * BrokenCliffs.Unit), x0 = Mathf.RoundToInt(at.x / Cell) - Near / 2, y0 = Mathf.RoundToInt(at.y / Cell) - Below, z0 = Mathf.RoundToInt(at.z / Cell) - Near / 2;
        var bits = new ulong[Near * Near];
        for (int c = 0; c < bits.Length; c++)
        {
            int x = x0 + c % Near, z = z0 + c / Near;
            float ground = of.Ground(x * Cell, z * Cell), heap = of.Heap(x * Cell, z * Cell), top = Mathf.Max(ground, heap);
            var spares = of.Spare(x * Cell, z * Cell);
            for (int k = 0; k < Below + Above && (y0 + k) * Cell < top; k++)
                if (of.At(x * one, (y0 + k) * one, z * one, ground, heap, spares, seen, out _) != RockSide.Air) bits[c] |= 1UL << k;
        }
        asksNear ??= new RockHold(Near, 64, Near);
        asksNear.Fall(bits, Cell);
        return (bits[Near / 2 * Near + Near / 2] >> Below & 1UL) != 0UL;
    }
}
