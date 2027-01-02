// The way out of a crater (brief 708): wherever an island's ground closes round a deep basin in broken rock, a volcano's crater most of all, and the player's own measures say that whoever is in it is held, fallen rock lies along the inner wall from the water, or the floor, up to the lowest easy place on the rim: one ledge, wide enough to walk, never steeper than a stair, that one sees from below. It is laid as wedged stones, before the second look goes over what is left, and walked by itself at once (LedgeWalk): one that cannot be walked foot by foot is taken away again and a wider one tried, and the first that can is the crater's only one. Stone laid higher than any block of rock had been there makes new blocks (BlocksSinceStonesFell), which the island must list, or nobody sees them nor stands on them (brief 716).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class BrokenCliffs
{
    const float CraterDeep = 6f, CraterRound = 24f, CraterColumns = 0.5f, CraterFrom = 150f, WayHalf = 1.6f, WayWidens = 0.6f, FromTheWater = 0.75f, SameLedge = 0.75f, OutsideFrom = 0.5f, EasySlope = 0.8f, EasyJumps = 1f;
    const int CraterTries = 4;

    readonly List<List<Vector3>> waysOut = new();
    Dictionary<(int x, int z), float> shelved = new();

    public IReadOnlyList<List<Vector3>> WaysOut => waysOut;

    public static BrokenCliffs In(IBrokenRock rock) => ((rock as JoinedRock)?.cliffs ?? rock) is IslandCliffs island ? island.cliffs : null;

    internal void WedgedInto(Dictionary<(int x, int z), (float lo, float hi)> spans, float size)
    {
        if (wedged == null || layers?.masses == null) return;
        foreach (var (x, z, high) in wedged.Highs())
        {
            foreach (var at in BlocksBy(x, z, size))
                if (spans.TryGetValue(at, out var had) && had.hi < high) spans[at] = (had.lo, high);
        }
    }

    const float StoneReaches = 1f;

    static IEnumerable<(int x, int z)> BlocksBy(int x, int z, float size)
    {
        float reach = StoneReaches + size / BrokenSkin.Cells;
        for (int j = Mathf.FloorToInt((z - reach) / size); j <= Mathf.FloorToInt((z + reach) / size); j++)
            for (int i = Mathf.FloorToInt((x - reach) / size); i <= Mathf.FloorToInt((x + reach) / size); i++) yield return (i, j);
    }

    public List<CliffKey> BlocksSinceStonesFell(RockChunks listed)
    {
        var more = new List<CliffKey>();
        for (int level = CliffKey.Coarsest; wedged != null && layers?.masses != null && level < CliffKey.Levels; level++) OverTheTops(listed.At(level), level, more);
        return more;
    }

    void OverTheTops(IReadOnlyList<CliffKey> listed, int level, List<CliffKey> more)
    {
        float cell = CliffKey.CellOf(level), size = BrokenSkin.Size(cell);
        var tops = listed.GroupBy(key => (key.x, key.z)).ToDictionary(column => column.Key, column => column.Max(key => key.y));
        foreach (var (x, z, high) in wedged.Highs())
            foreach (var at in BlocksBy(x, z, size))
                for (int y = tops.TryGetValue(at, out int top) ? top + 1 : int.MaxValue; y <= Mathf.FloorToInt((high + cell) / size); y++) more.Add(new CliffKey(level, at.x, tops[at] = y, at.z));
    }

    sealed class Basin
    {
        public Vector2 lo, hi;
        public float low;
        public int side;
        public int[] sides;
    }

    void LayWaysOutOfCraters(Func<Vector3, bool> surely, Dictionary<(int x, int z), List<WalkedColumns.Solid>> kept)
    {
        foreach (var basin in Basins())
            for (int again = 0; again < CraterTries && StillShut(basin, WayHalf + again * WayWidens, surely, kept); again++) { }
    }

    List<Basin> Basins()
    {
        var found = new List<Basin>();
        var spills = Spills();
        var outside = new bool[n * n];
        for (int k = 0; k < outside.Length; k++) outside[k] = spills[k] - Mathf.Max(0f, heights[k]) < OutsideFrom;
        var easy = Easy(outside);
        var sides = new int[n * n];
        var seen = new bool[n * n];
        int least = Mathf.CeilToInt(CraterFrom / (step * step));
        for (int from = 0; from < seen.Length; from++)
        {
            if (seen[from] || !Deep(from)) continue;
            var some = Together(from, seen, Deep);
            float low = Mathf.Max(0f, some.Min(k => heights[k]));
            if (some.Count < least || some.Exists(k => easy[k] && heights[k] < low + FromTheWater)) continue;
            var lo = new Vector2(some.Min(k => k % n), some.Min(k => k / n)) * step - Vector2.one * (half + CraterRound);
            var hi = new Vector2(some.Max(k => k % n), some.Max(k => k / n)) * step - Vector2.one * (half - CraterRound);
            found.Add(new Basin { lo = lo, hi = hi, low = low, side = found.Count + 1, sides = sides });
            foreach (int k in some) sides[k] = found.Count;
        }
        if (found.Count > 0) Shed(sides);
        return found;

        bool Deep(int k) => spills[k] - Mathf.Max(0f, heights[k]) > CraterDeep;
    }

    List<int> Together(int from, bool[] seen, Func<int, bool> deep)
    {
        var some = new List<int> { from };
        seen[from] = true;
        for (int at = 0; at < some.Count; at++)
            foreach (int o in OnTheGridBy(some[at]))
            {
                if (seen[o] || !deep(o)) continue;
                seen[o] = true;
                some.Add(o);
            }
        return some;
    }

    void Shed(int[] sides)
    {
        var todo = new LeastFirst();
        var known = new bool[n * n];
        for (int k = 0; k < known.Length; k++)
            if (sides[k] > 0 || k % n == 0 || k % n == n - 1 || k < n || k >= n * (n - 1))
            {
                known[k] = true;
                todo.Add(heights[k], k);
            }
        while (todo.Take(out float high, out int k))
            foreach (int o in OnTheGridBy(k))
            {
                if (known[o]) continue;
                (known[o], sides[o]) = (true, sides[k]);
                todo.Add(Mathf.Max(high, heights[o]), o);
            }
    }

    bool[] Easy(bool[] outside)
    {
        var easy = new bool[n * n];
        var todo = new Queue<int>();
        for (int k = 0; k < easy.Length; k++)
            if (outside[k] && !Cut(k)) todo.Enqueue(k);
        while (todo.Count > 0)
        {
            int k = todo.Dequeue();
            if (easy[k]) continue;
            easy[k] = true;
            foreach (int o in OnTheGridBy(k))
                if (!easy[o] && (Mathf.Max(heights[k], heights[o]) <= 0f || !Cut(o) && Mathf.Abs(Mathf.Max(0f, heights[k]) - Mathf.Max(0f, heights[o])) <= EasySlope * step)) todo.Enqueue(o);
        }
        return easy;

        bool Cut(int k) => heights[k] > 0f && InHole(k % n * step - half, k / n * step - half);
    }

    IEnumerable<int> OnTheGridBy(int k)
    {
        int i = k % n, j = k / n;
        if (i > 0) yield return k - 1;
        if (i < n - 1) yield return k + 1;
        if (j > 0) yield return k - n;
        if (j < n - 1) yield return k + n;
    }

    float[] Spills()
    {
        var spills = new float[n * n];
        Array.Fill(spills, float.MaxValue);
        var todo = new LeastFirst();
        for (int k = 0; k < spills.Length; k++)
            if (k % n == 0 || k % n == n - 1 || k < n || k >= n * (n - 1)) todo.Add(spills[k] = Mathf.Max(0f, heights[k]), k);
        while (todo.Take(out float high, out int k))
        {
            if (high > spills[k]) continue;
            foreach (int o in OnTheGridBy(k))
            {
                float over = Mathf.Max(high, Mathf.Max(0f, heights[o]));
                if (over < spills[o]) todo.Add(spills[o] = over, o);
            }
        }
        return spills;
    }

    bool StillShut(Basin basin, float wide, Func<Vector3, bool> surely, Dictionary<(int x, int z), List<WalkedColumns.Solid>> kept)
    {
        var look = new Look(basin.lo + Vector2.one * LookRound, basin.hi - Vector2.one * LookRound, 0, 0);
        look.OnWholeMetres();
        var skins = WholeSkinsOver(new List<Look> { look }, kept);
        WalkedColumns walked = null;
        bool holds = wide <= WayHalf;
        for (int way = 0; way < EveryWay && (walked == null || !holds); way++)
        {
            walked = Walked(look, skins, surely, Beginning(way) * (CraterColumns / WalksBy), CraterColumns, EasyJumps);
            holds |= walked.Places().Exists(h => h.area > CraterFrom && !CutOff(look, h));
        }
        if (!holds) return false;
        var up = WayUp(look, walked, basin);
        if (up.Count == 0) return false;
        return !Laid(up, wide, kept);
    }

    bool Laid(List<Vector3> up, float wide, Dictionary<(int x, int z), List<WalkedColumns.Solid>> kept)
    {
        var (before, shelvedBefore) = (wedged, new Dictionary<(int x, int z), float>(shelved));
        var more = new WedgedStones(wedged);
        var touched = new HashSet<(int x, int z)>();
        foreach (var at in up) Shelve(at, wide, more, touched);
        Lies(more);
        bool walks = OneWalks(up, kept);
        if (walks && touched.Count > 0) waysOut.Add(up);
        if (!walks)
        {
            shelved = shelvedBefore;
            Lies(before);
        }
        return walks;

        void Lies(WedgedStones stones)
        {
            wedged = stones;
            Changed(touched);
            foreach (var (x, z) in touched)
                for (int c = 0; c < 9; c++) kept.Remove((x + c % 3 - 1, z + c / 3 - 1));
        }
    }

    bool OneWalks(List<Vector3> way, Dictionary<(int x, int z), List<WalkedColumns.Solid>> kept)
    {
        var look = new Look(new Vector2(way.Min(p => p.x), way.Min(p => p.z)), new Vector2(way.Max(p => p.x), way.Max(p => p.z)), 0, 0);
        look.OnWholeMetres();
        var skins = WholeSkinsOver(new List<Look> { look }, kept);
        var here = new WalkedColumns.Asked { ground = (x, z) => InHole(x, z) ? float.NaN : Drawn(x, z) };
        foreach (var at in ChunksUnder(look, 0f))
            if (skins.TryGetValue(at, out var column)) here.solids.AddRange(column);
        return LedgeWalk.Walked(here, way);
    }

    bool Outside(Basin basin, int x, int z)
    {
        int i = Mathf.RoundToInt((x + half) / step), j = Mathf.RoundToInt((z + half) / step);
        return i < 0 || j < 0 || i >= n || j >= n || basin.sides[j * n + i] != basin.side;
    }

    List<Vector3> WayUp(Look look, WalkedColumns walked, Basin basin)
    {
        int x0 = Mathf.RoundToInt(look.lo.x), z0 = Mathf.RoundToInt(look.lo.y), wide = Mathf.RoundToInt(look.hi.x) - x0 + 1, deep = Mathf.RoundToInt(look.hi.y) - z0 + 1;
        var top = new float[wide * deep];
        LowWork.For(0, deep, j =>
        {
            for (int i = 0; i < wide; i++) top[j * wide + i] = Mathf.Max(TopAt(x0 + i, z0 + j), -FromTheWater);
        });
        var up = Over(CraterWay.Fills);
        return up.Count > 0 ? up : Over(CraterWay.FillsMost);

        List<Vector3> Over(float fills) => new CraterWay(x0, z0, wide, top, fills)
        {
            stoneMayLie = InHole,
            starts = (x, z, high) => high <= basin.low + FromTheWater && !Outside(basin, x, z),
            ends = (x, z, high) => Outside(basin, x, z) && walked.Left(new Vector3(x, high, z), SameLedge),
        }.Way();
    }

    const float EdgeFills = 60f, SlabsUneven = 0.3f, SlabThick = 2.6f;

    void Shelve(Vector3 at, float wide, WedgedStones more, HashSet<(int x, int z)> touched)
    {
        int x = Mathf.RoundToInt(at.x), z = Mathf.RoundToInt(at.z), round = Mathf.CeilToInt(wide);
        for (int j = z - round; j <= z + round; j++)
            for (int i = x - round; i <= x + round; i++)
            {
                float far = (i - at.x) * (i - at.x) + (j - at.z) * (j - at.z), low = TopAt(i, j);
                if (far > wide * wide || !InHole(i, j)) continue;
                float to = at.y - (far > 0.5f ? SlabsUneven * Seeded.Unit(seed, i >> 1, j >> 1, Salt + 70) : 0f);
                shelved[(i, j)] = shelved.TryGetValue((i, j), out float had) ? Mathf.Max(had, to) : to;
                if (to <= low + 0.1f || to > low + EdgeFills || !more.Wedge(i, j, Mathf.Max(low - UnderFloor, to - SlabThick - SlabsUneven * 4f * Seeded.Unit(seed, i >> 2, j >> 2, Salt + 71)), to)) continue;
                touched.Add((i >> 5, j >> 5));
            }
    }
}
