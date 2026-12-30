// What of an island's broken cliffs has fallen for want of a hold (#1660), at one fineness of its skin: the rock as the broken walls leave it, kept as bits a tile of 32 cubes at a time, and what of each tile falls, asked by RockHold of the tile with the 26 round it, for a shelf may hang on a neck two dozen metres from its tip, and told which columns have rock under them all the way to the ground (Footed), for a wall may be undercut by the sea far below the tile, and twice more where something in any of the 26 has fallen since, for a stone lies across tiles and what one lets go another's stone may have hung on; the 2 m rock is asked for the whole island at once, over and over until nothing moves (Settle), so that a sheet of rock wider than a tile falls as one. A coarser rock is asked first, the 2 m for all and the 1 m for the finest: a great piece that falls there is gone in the finer too, and it trusts its broad cubes with less, for a neck of stone looks thicker in them than it is. The ground of a way or a site, and the prop under it, never fall. A tile is worked out when it is first asked for, on any thread, and always the same.
using System.Collections.Generic;
using UnityEngine;

public sealed class CliffHold
{
    public const int Side = 32, Wide = 3 * Side, Tall = 128;
    public const float Trusted = 0.7f, TrustedFine = 0.8f;
    static readonly uint[] None = new uint[0], Full = new uint[0];

    readonly BrokenCliffs of;
    readonly KnownTiles<uint[]> rock = new(), footings = new(), fell = new();
    readonly KnownTiles<uint[]>[] after;
    public readonly float cell;
    readonly int one;
    readonly CliffHold first;

    static readonly Stack<Asking> resting = new();
    [System.ThreadStatic] static uint[] mine;

    sealed class Asking
    {
        public readonly RockHold hold = new(Wide, Tall, Wide);
        public readonly ulong[] box = new ulong[Wide * Wide * 2];
        public readonly bool[] hangs = new bool[Wide * Wide];

        public void Fill(int a, int b, uint[] foot, uint[] low, uint[] middle, uint[] high, uint[] lost, uint[] less, uint[] least)
        {
            for (int c = 0; c < Side * Side; c++)
            {
                int o = (b * Side + c / Side) * Wide + a * Side + c % Side;
                hangs[o] = (Column(foot, c / Side) >> c % Side & 1u) == 0u;
                box[2 * o] = Column(low, c) & ~Column(lost, c) | (ulong)(Column(middle, c) & ~Column(less, c)) << 32;
                box[2 * o + 1] = Column(high, c) & ~Column(least, c);
            }
        }

        public uint Left(int c) => (uint)(box[2 * ((c / Side + Side) * Wide + c % Side + Side)] >> 32);
    }

    static Asking Taken()
    {
        lock (resting)
            if (resting.Count > 0) return resting.Pop();
        return new Asking();
    }

    static void Rests(Asking one)
    {
        lock (resting) resting.Push(one);
    }

    public static void LetRestingGo()
    {
        lock (resting)
        {
            resting.Clear();
            resting.TrimExcess();
        }
    }

    public CliffHold(BrokenCliffs of, float cell, CliffHold first = null)
    {
        (this.of, this.cell, this.first) = (of, cell, first);
        one = Mathf.RoundToInt(cell * BrokenCliffs.Unit);
        after = new[] { new KnownTiles<uint[]>(), new KnownTiles<uint[]>(), fell };
    }

    int asked;

    public int Tiles => asked;

    public CliffHold But(ICollection<(int x, int z)> changed)
    {
        var again = new CliffHold(of, cell, first);
        bool Near(int x, int z, int by)
        {
            for (int j = -by; j <= by; j++)
                for (int i = -by; i <= by; i++)
                    if (changed.Contains((x + i, z + j))) return true;
            return false;
        }
        void Copy<T>(KnownTiles<T> from, KnownTiles<T> to, int by)
        {
            foreach (var (at, known) in from.All) if (!Near(at.x, at.z, by)) to.Put(at.x, at.y, at.z, known);
        }
        Copy(rock, again.rock, 0);
        Copy(footings, again.footings, 0);
        for (int turn = 0; turn < after.Length; turn++) Copy(after[turn], again.after[turn], turn + 1);
        return again;
    }

    public static uint Tidied(uint own, uint a, uint b, uint c, uint d, uint e, uint f)
    {
        uint low = a ^ b ^ c, lowTwos = a & b | c & (a ^ b), high = d ^ e ^ f, highTwos = d & e | f & (d ^ e);
        uint ones = low ^ high, both = low & high, twos = lowTwos ^ highTwos ^ both, fours = lowTwos & highTwos | both & (lowTwos ^ highTwos);
        return own & (twos | fours) | fours & (ones | twos);
    }

    public uint[] Tidied(int x, int y, int z, BrokenCliffs.Seen seen)
    {
        uint[] own = Rock(x, y, z, seen), under = Rock(x, y - 1, z, seen), over = Rock(x, y + 1, z, seen);
        if (own == under && own == over && (own == None || own == Full)) return own;
        uint[] west = Rock(x - 1, y, z, seen), east = Rock(x + 1, y, z, seen), south = Rock(x, y, z - 1, seen), north = Rock(x, y, z + 1, seen);
        var tidy = new uint[Side * Side];
        for (int c = 0; c < tidy.Length; c++)
        {
            int i = c % Side, j = c / Side;
            uint bits = Column(own, c);
            uint a = bits << 1 | Column(under, c) >> 31, b = bits >> 1 | Column(over, c) << 31;
            uint d = i > 0 ? Column(own, c - 1) : Column(west, c + Side - 1), e = i < Side - 1 ? Column(own, c + 1) : Column(east, c - Side + 1);
            uint f = j > 0 ? Column(own, c - Side) : Column(south, c + Side * (Side - 1)), g = j < Side - 1 ? Column(own, c + Side) : Column(north, c - Side * (Side - 1));
            tidy[c] = Tidied(bits, a, b, d, e, f, g);
        }
        return tidy;
    }

    public static bool Empty(uint[] tile) => tile == None;

    public static uint Column(uint[] tile, int c) => tile == None ? 0u : tile == Full ? uint.MaxValue : tile[c];

    public uint[] Rock(int x, int y, int z, BrokenCliffs.Seen seen)
    {
        return rock.Has(x, y, z, out var known) ? known : rock.Put(x, y, z, (y + 1) * Side * cell < of.WholeBelow(x * Side * cell, z * Side * cell, Side * cell) ? Full : Asked(x, y, z, seen));
    }

    uint[] Asked(int x, int y, int z, BrokenCliffs.Seen seen)
    {
        System.Threading.Interlocked.Increment(ref asked);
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
        if (fell.Has(x, y, z, out var known)) return known;
        if (settled || !Juts(x, y, z, x0, x1, z0, z1, asked, seen)) return None;
        return After(after.Length - 1, x, y, z, seen);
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
                    var (x, y, z) = some[k];
                    if (fell.Has(x, y, z, out var had))
                        for (int c = 0; c < had.Length; c++) made[k][c] |= had[c];
                    fell.Put(x, y, z, made[k]);
                }
            }
        }
        settled = true;
    }

    public void Tell(RockWorked into)
    {
        var tiles = new List<((int x, int y, int z) at, uint[] fell)>(fell.All);
        tiles.RemoveAll(t => t.fell == None);
        tiles.Sort((a, b) => a.at.CompareTo(b.at));
        into.fellAt = new int[tiles.Count * 3];
        into.fell = new uint[tiles.Count * Side * Side];
        for (int k = 0; k < tiles.Count; k++)
        {
            (into.fellAt[3 * k], into.fellAt[3 * k + 1], into.fellAt[3 * k + 2]) = tiles[k].at;
            tiles[k].fell.CopyTo(into.fell, k * Side * Side);
        }
    }

    public void Settled(RockWorked from)
    {
        for (int k = 0; 3 * k < from.fellAt.Length; k++)
        {
            var tile = new uint[Side * Side];
            System.Array.Copy(from.fell, k * Side * Side, tile, 0, tile.Length);
            fell.Put(from.fellAt[3 * k], from.fellAt[3 * k + 1], from.fellAt[3 * k + 2], tile);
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
        for (int t = 0; t < gone.Length; t++) gone[t] = fell.Has(x + t % 3 - 1, y + t / 9 - 1, z + t / 3 % 3 - 1, out var had) ? had : None;
        return gone;
    }

    bool Juts(int x, int y, int z, int x0, int x1, int z0, int z1, uint asked, BrokenCliffs.Seen seen)
    {
        var own = Rock(x, y, z, seen);
        if (own == None) return false;
        if (own == Full && Rock(x, y - 1, z, seen) == Full) return false;
        var footed = Footed(x, y, z, seen);
        for (int k = z0; k < z1; k++)
            for (int i = x0; i < x1; i++)
            {
                int c = k * Side + i;
                uint bits = Column(own, c);
                if ((bits & asked) == 0u) continue;
                uint stands = (Column(footed, k) >> i & 1u) == 0u ? 0u : bits == uint.MaxValue ? bits : bits & ~(bits + 1u);
                if ((bits & asked & ~stands) != 0u) return true;
            }
        return false;
    }

    uint[] Footed(int x, int y, int z, BrokenCliffs.Seen seen)
    {
        if (footings.Has(x, y, z, out var known)) return known;
        var low = Rock(x, y - 1, z, seen);
        if (low == Full || low == None) return footings.Put(x, y, z, low);
        var under = Footed(x, y - 1, z, seen);
        var footed = new uint[Side];
        for (int c = 0; c < Side * Side; c++)
            if (Column(low, c) == uint.MaxValue) footed[c / Side] |= Column(under, c / Side) & 1u << c % Side;
        return footings.Put(x, y, z, footed);
    }

    uint[] After(int turn, int x, int y, int z, BrokenCliffs.Seen seen)
    {
        if (turn < 0) return None;
        if (after[turn].Has(x, y, z, out var known)) return known;
        return after[turn].Put(x, y, z, !Juts(x, y, z, 0, Side, 0, Side, uint.MaxValue, seen) ? None : turn == 0 ? Falls(x, y, z, null, seen) : Again(turn, x, y, z, seen));
    }

    uint[] Again(int turn, int x, int y, int z, BrokenCliffs.Seen seen)
    {
        var gone = new uint[27][];
        bool moved = false;
        for (int t = 0; t < gone.Length; t++)
        {
            int a = x + t % 3 - 1, b = y + t / 9 - 1, c = z + t / 3 % 3 - 1;
            gone[t] = After(turn - 1, a, b, c, seen);
            moved |= gone[t] != After(turn - 2, a, b, c, seen);
        }
        return moved ? With(x, y, z, gone, seen) : gone[13];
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
        var foot = new uint[9][];
        for (int t = 0; t < foot.Length; t++) foot[t] = Footed(x + t % 3 - 1, y - 1, z + t / 3 - 1, seen);
        var on = Taken();
        try
        {
            uint[] Lost(int t) => gone?[t] ?? None;
            for (int t = 0; t < 9; t++) on.Fill(t % 3, t / 3, foot[t], near[t], near[t + 9], near[t + 18], Lost(t), Lost(t + 9), Lost(t + 18));
            if (on.hold.Fall(on.box, cell, cell < 1f ? TrustedFine : Trusted, on.hangs) == 0) return None;
            return Went(x, y, z, own, gone?[13] ?? None, on);
        }
        finally { Rests(on); }
    }

    uint[] Went(int x, int y, int z, uint[] own, uint[] lost, Asking on)
    {
        uint[] went = null;
        for (int c = 0; c < Side * Side; c++)
        {
            uint lets = Column(own, c) & ~Column(lost, c) & ~on.Left(c);
            if (lets != 0u && (lets = NotPropped(lets, x * Side + c % Side, y * Side, z * Side + c / Side)) != 0u) (went ??= new uint[Side * Side])[c] = lets;
        }
        return went ?? None;
    }

    public bool Gone(int gx, int gy, int gz, BrokenCliffs.Seen seen) => (Column(Fell(gx >> 5, gy >> 5, gz >> 5, gx & 31, (gx & 31) + 1, gz & 31, (gz & 31) + 1, 1u << (gy & 31), seen), (gz & 31) * Side + (gx & 31)) >> (gy & 31) & 1u) != 0u;

    public bool Stands(int gx, int gy, int gz, BrokenCliffs.Seen seen) => (Column(Rock(gx >> 5, gy >> 5, gz >> 5, seen), (gz & 31) * Side + (gx & 31)) >> (gy & 31) & 1u) != 0u && !Gone(gx, gy, gz, seen);

    const int Near = 24, Below = 40, Above = 10;

    [System.ThreadStatic] static RockHold asksNear;

    public static bool Stands(BrokenCliffs of, Vector3 at, BrokenCliffs.Seen seen)
    {
        const float Cell = RockCubes.Cell;
        int x0 = Mathf.RoundToInt(at.x / Cell) - Near / 2, y0 = Mathf.RoundToInt(at.y / Cell) - Below, z0 = Mathf.RoundToInt(at.z / Cell) - Near / 2;
        var bits = new ulong[Near * Near];
        var columns = of.Columns(seen);
        for (int c = 0; c < bits.Length; c++) bits[c] = columns.From(x0 + c % Near, y0, z0 + c / Near, Below + Above, seen);
        asksNear ??= new RockHold(Near, 64, Near);
        asksNear.Fall(bits, Cell, TrustedFine);
        return (bits[Near / 2 * Near + Near / 2] >> Below & 1UL) != 0UL;
    }
}
