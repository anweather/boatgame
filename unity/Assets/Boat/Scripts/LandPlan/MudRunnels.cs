using System;
using System.Collections.Generic;
using UnityEngine;

// The runnels the ebb and the rain cut in an island's open mud (#1819, -dirt-stays): from where the mud meets the water the ground is climbed in metres, always the lowest place next, so every place of the mud drains to the one it was reached from; what drains through a place says whether a runnel runs there and how broad it is. So one begins thin, takes others in, widens toward the water, ends in it, and none can close in a ring; a side branch that does not get clear of the others, or is only a spur, is left out. Kept as small squares of ground, only where there is mud, each dot saying how far off and which way the nearest runnel lies and how broad it is there; Runs answers as the shader reads it (Land/Shaders/WaterLeft.hlsl), lines are the runnels themselves.
public sealed class MudRunnels
{
    public const int Dots = 32, Side = Dots + 2, Across = 8, Cells = 16;
    public const float Tile = 16f, Dot = Tile / Dots, Reach = 1.6f, Slack = 0.26f, MostHalf = 0.5f, Thinnest = 0.02f, Widens = 0.024f, Broadest = 0.42f;
    public const float Open = 0.12f, Water = -0.03f, Drowned = -0.6f, BarredAt = 0.6f, Begins = 10f, Wanders = 0.06f, WandersOver = 6.5f, Climbs = 0.006f, Eased = 0.7f, Clear = 1.7f, Shortest = 3.5f, Strays = 4f, JoinsApart = 3f, Bends = 1.3f, BendsOver = 4.2f;
    const int Eases = 9;

    public struct Run
    {
        public Vector2 from, to;
        public float half, toHalf;
        public int next;
    }

    public Vector2 corner;
    public int wide, deep, rows;
    public byte[] at, dots;
    public readonly List<Run> lines = new();

    readonly Dictionary<long, int> cells = new();
    readonly List<(int x, int y)> places = new();
    readonly List<float> heights = new();

    public static MudRunnels Of(Vector2 corner, float side, Func<Vector2, float> mud, Func<Vector2, float> height, Func<Vector2, float> bare, int seed)
    {
        var made = new MudRunnels { corner = corner, wide = Mathf.CeilToInt(side / Tile), deep = Mathf.CeilToInt(side / Tile) };
        made.Muddy(mud, height, seed);
        if (made.places.Count == 0) return null;
        made.Traced(made.Climbed(height, bare), seed);
        made.Laid();
        return made;
    }

    public static MudRunnels On(ILeftByWater left, float[] heights, int n, float step, float half, int seed)
        => left is not { Left: true } ? null : Of(-Vector2.one * half, half * 2f, left.OpenMud, p => IslandRocks.GroundAt(heights, n, step, half, p), left.KeptBare, seed);

    static long Key(int x, int y) => ((long)y << 32) | (uint)x;

    Vector2 Middle(int c) => corner + new Vector2(places[c].x + 0.5f, places[c].y + 0.5f);

    bool[] MuddyAtAll(Func<Vector2, float> mud, int n, int coarse)
    {
        var muddy = new bool[n * n];
        GridRows.Each(n, row =>
        {
            for (int k = row * n; k < (row + 1) * n; k++) muddy[k] = MostMud(mud, k % n * coarse, row * coarse) > Open;
        });
        return muddy;
    }

    float MostMud(Func<Vector2, float> mud, int x, int y)
    {
        float most = 0f;
        for (int o = 0; o < 5; o++) most = Mathf.Max(most, mud(corner + new Vector2(x + (o == 4 ? 2 : o % 2 * 4), y + (o == 4 ? 2 : o / 2 * 4))));
        return most;
    }

    void Muddy(Func<Vector2, float> mud, Func<Vector2, float> height, int seed)
    {
        const int Coarse = 4;
        int n = wide * Cells / Coarse;
        var muddy = MuddyAtAll(mud, n, Coarse);
        for (int k = 0; k < n * n; k++)
        {
            if (!muddy[k]) continue;
            int x = k % n * Coarse, y = k / n * Coarse;
            for (int o = 0; o < Coarse * Coarse; o++)
            {
                (int x, int y) at = (x + o % Coarse, y + o / Coarse);
                var p = corner + new Vector2(at.x + 0.5f, at.y + 0.5f);
                float h = height(p);
                if (mud(p) <= Open || h < Drowned) continue;
                cells[Key(at.x, at.y)] = places.Count;
                places.Add(at);
                heights.Add(h + (PlantFields.At(seed, 97, p, WandersOver) - 0.5f) * 2f * Wanders);
            }
        }
    }

    int Beside(int c, int k) => cells.TryGetValue(Key(places[c].x + (k % 3) - 1, places[c].y + k / 3 - 1), out int o) ? o : -1;

    (int[] drains, List<int> order) Climbed(Func<Vector2, float> height, Func<Vector2, float> bare)
    {
        var drains = new int[places.Count];
        var reached = new bool[places.Count];
        var order = new List<int>(places.Count);
        var next = new SortedSet<(float key, int c)>();
        void Mouth(int c)
        {
            reached[c] = true;
            drains[c] = -1;
            next.Add((heights[c], c));
        }
        for (int c = 0; c < places.Count; c++)
            if (height(Middle(c)) < Water || bare(Middle(c)) > BarredAt && height(Middle(c)) > 1f) Mouth(c);
        var lowest = new List<int>();
        for (int c = 0; c < places.Count; c++) lowest.Add(c);
        lowest.Sort((a, b) => heights[a] != heights[b] ? heights[a].CompareTo(heights[b]) : a.CompareTo(b));
        foreach (int first in lowest)
        {
            Climb(drains, reached, order, next);
            if (!reached[first]) Mouth(first);
        }
        Climb(drains, reached, order, next);
        return (drains, order);
    }

    void Climb(int[] drains, bool[] reached, List<int> order, SortedSet<(float key, int c)> next)
    {
        while (next.Count > 0)
        {
            var (key, c) = next.Min;
            next.Remove((key, c));
            order.Add(c);
            for (int k = 0; k < 9; k++)
            {
                int o = Beside(c, k);
                if (o < 0 || reached[o]) continue;
                reached[o] = true;
                drains[o] = c;
                next.Add((Mathf.Max(key, heights[o]) + Climbs * (k % 2 == 0 ? 1.414f : 1f), o));
            }
        }
    }

    public static float HalfOf(float drained) => drained < Begins ? 0f : Mathf.Min(Broadest, Thinnest + Widens * Mathf.Sqrt(drained - Begins));

    void Traced((int[] drains, List<int> order) way, int seed)
    {
        var (drains, order) = way;
        var area = new float[drains.Length];
        var main = new int[drains.Length];
        var at = new Vector2[drains.Length];
        Array.Fill(main, -1);
        for (int k = order.Count - 1; k >= 0; k--)
        {
            int c = order[k], to = drains[c];
            area[c] += 1f;
            at[c] = Middle(c) + new Vector2(Seeded.Grain(seed + 98, places[c].x, places[c].y) - 0.5f, Seeded.Grain(seed + 99, places[c].x, places[c].y) - 0.5f) * 0.6f;
            if (to < 0) continue;
            area[to] += area[c];
            if (main[to] < 0 || area[c] > area[main[to]]) main[to] = c;
        }
        for (int pass = 0; pass < Eases; pass++)
        {
            var was = (Vector2[])at.Clone();
            for (int c = 0; c < at.Length; c++)
                if (drains[c] >= 0 && main[c] >= 0) at[c] = Vector2.Lerp(was[c], (was[drains[c]] + was[main[c]]) * 0.5f, Eased);
        }
        for (int c = 0; c < at.Length; c++) at[c] = Bent(at[c], seed);
        Branched(drains, order, area, main, at);
    }

    static Vector2 Bent(Vector2 p, int seed)
    {
        float On(int salt, float over) => PlantFields.At(seed, salt, p, over) - 0.5f;
        return p + new Vector2(On(101, BendsOver), On(102, BendsOver)) * (2f * Bends) + new Vector2(On(103, BendsOver * 0.36f), On(104, BendsOver * 0.36f)) * (0.6f * Bends);
    }

    struct Foot
    {
        public Vector2 at;
        public float drained;
        public int line;
    }

    void Branched(int[] drains, List<int> order, float[] area, int[] main, Vector2[] at)
    {
        var sides = new List<int>[drains.Length];
        var next = new SortedSet<(float drained, int c)>();
        var feet = new Dictionary<int, Foot>();
        foreach (int c in order)
        {
            if (HalfOf(area[c]) <= 0f) continue;
            int to = drains[c];
            if (to < 0)
            {
                feet[c] = new Foot { at = at[c], drained = area[c], line = -1 };
                next.Add((-area[c], c));
            }
            else if (main[to] != c) (sides[to] ??= new()).Add(c);
        }
        while (next.Count > 0)
        {
            var one = next.Min;
            next.Remove(one);
            Branch(one.c, feet[one.c], area, main, at, sides, (c, foot) =>
            {
                feet[c] = foot;
                next.Add((-area[c], c));
            });
        }
    }

    readonly Dictionary<long, List<Vector2>> laid = new();
    readonly List<Vector2> joins = new();

    void Branch(int first, Foot foot, float[] area, int[] main, Vector2[] at, List<int>[] sides, Action<int, Foot> begins)
    {
        var stands = new List<(int c, Vector2 at)>();
        float length = 0f;
        var last = foot.at;
        for (int c = first; c >= 0 && HalfOf(area[c]) > 0f; c = main[c])
        {
            float apart = Apart(at[c]);
            if (apart < Clear && stands.Count > 0) break;
            if (apart < Clear || (at[c] - last).sqrMagnitude < 0.01f) continue;
            length += (at[c] - last).magnitude;
            last = at[c];
            stands.Add((c, at[c]));
        }
        if (length < Shortest || stands.Count > 0 && (stands[0].at - foot.at).magnitude > Strays) return;
        if (foot.line >= 0 && joins.Exists(j => (j - foot.at).sqrMagnitude < JoinsApart * JoinsApart)) return;
        if (foot.line >= 0) joins.Add(foot.at);
        foreach (var (c, p) in stands)
        {
            lines.Add(new Run { from = p, to = foot.at, half = HalfOf(area[c]), toHalf = HalfOf(Mathf.Max(area[c], Mathf.Min(foot.drained, area[c] * 1.5f))), next = foot.line });
            foot = new Foot { at = p, drained = area[c], line = lines.Count - 1 };
            if (sides[c] == null) continue;
            foreach (int side in sides[c]) begins(side, foot);
        }
        foreach (var (_, p) in stands)
        {
            long key = Key(Mathf.FloorToInt(p.x / Clear), Mathf.FloorToInt(p.y / Clear));
            if (!laid.TryGetValue(key, out var there)) laid[key] = there = new();
            there.Add(p);
        }
    }

    float Apart(Vector2 p)
    {
        float least = float.MaxValue;
        for (int k = 0; k < 9; k++)
            if (laid.TryGetValue(Key(Mathf.FloorToInt(p.x / Clear) + k % 3 - 1, Mathf.FloorToInt(p.y / Clear) + k / 3 - 1), out var there))
                foreach (var q in there) least = Mathf.Min(least, (q - p).magnitude);
        return least;
    }

    sealed class Drawn
    {
        public readonly float[] off = new float[Side * Side], half = new float[Side * Side];
        public readonly Vector2[] way = new Vector2[Side * Side];

        public Drawn() => Array.Fill(off, float.MaxValue);
    }

    void Laid()
    {
        var tiles = new SortedDictionary<int, Drawn>();
        foreach (var run in lines)
        {
            Vector2 lo = Vector2.Min(run.from, run.to) - corner, hi = Vector2.Max(run.from, run.to) - corner;
            float past = Reach + Dot;
            int x0 = Mathf.Max(0, Mathf.FloorToInt((lo.x - past) / Tile)), x1 = Mathf.Min(wide - 1, Mathf.FloorToInt((hi.x + past) / Tile)), y0 = Mathf.Max(0, Mathf.FloorToInt((lo.y - past) / Tile)), y1 = Mathf.Min(deep - 1, Mathf.FloorToInt((hi.y + past) / Tile));
            for (int k = 0; k < (x1 - x0 + 1) * (y1 - y0 + 1); k++)
            {
                int x = x0 + k % (x1 - x0 + 1), y = y0 + k / (x1 - x0 + 1);
                if (!tiles.TryGetValue(y * wide + x, out var tile)) tiles[y * wide + x] = tile = new Drawn();
                Near(tile, corner + new Vector2(x, y) * Tile, run, lo + corner, hi + corner);
            }
        }
        rows = Mathf.CeilToInt((tiles.Count + 1) / (float)Across);
        at = new byte[wide * deep * 4];
        dots = new byte[Across * Side * rows * Side * 4];
        int slot = 0;
        foreach (var (where, tile) in tiles)
        {
            slot++;
            (at[where * 4], at[where * 4 + 1], at[where * 4 + 3]) = ((byte)(slot % Across), (byte)(slot / Across), 255);
            for (int d = 0; d < Side * Side; d++) Say(tile, d, ((slot / Across * Side + d / Side) * Across * Side + slot % Across * Side + d % Side) * 4);
        }
    }

    static void Near(Drawn tile, Vector2 from, Run run, Vector2 lo, Vector2 hi)
    {
        int i0 = Mathf.Max(0, Mathf.FloorToInt((lo.x - Reach - from.x) / Dot)), i1 = Mathf.Min(Side - 1, Mathf.CeilToInt((hi.x + Reach - from.x) / Dot) + 1), j0 = Mathf.Max(0, Mathf.FloorToInt((lo.y - Reach - from.y) / Dot)), j1 = Mathf.Min(Side - 1, Mathf.CeilToInt((hi.y + Reach - from.y) / Dot) + 1);
        var ab = run.to - run.from;
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var p = from + new Vector2(i - 0.5f, j - 0.5f) * Dot;
                float t = Mathf.Clamp01(Vector2.Dot(p - run.from, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), half = Mathf.Lerp(run.half, run.toHalf, t);
                var way = run.from + ab * t - p;
                float off = way.magnitude;
                int d = j * Side + i;
                if (off > Reach || off >= tile.off[d]) continue;
                (tile.off[d], tile.way[d], tile.half[d]) = (off, way, half);
            }
    }

    public Vector4 Rect => new(corner.x, corner.y, 1f / Tile, 0f);

    public Vector4 Size => new(wide, deep, 1f / (Across * Side), 1f / (rows * Side));

    public float Runs(Vector2 p)
    {
        Vector2 on = (p - corner) / Tile, within = new(on.x - Mathf.Floor(on.x), on.y - Mathf.Floor(on.y));
        int x = Mathf.FloorToInt(on.x), y = Mathf.FloorToInt(on.y);
        if (x < 0 || y < 0 || x >= wide || y >= deep || at[(y * wide + x) * 4 + 3] == 0) return 0f;
        float u = at[(y * wide + x) * 4] * Side + 0.5f + within.x * Dots, v = at[(y * wide + x) * 4 + 1] * Side + 0.5f + within.y * Dots;
        int i = (int)u, j = (int)v;
        float Read(int c)
        {
            float On(int a, int b) => dots[((j + b) * Across * Side + i + a) * 4 + c] / 255f;
            return Mathf.Lerp(Mathf.Lerp(On(0, 0), On(1, 0), u - i), Mathf.Lerp(On(0, 1), On(1, 1), u - i), v - j);
        }
        float off = Mathf.Max(new Vector2(Read(0) - 0.5f, Read(1) - 0.5f).magnitude * 2f * Reach, Read(3) * Reach - Slack);
        return Mathf.Clamp01(1f - off / Mathf.Max(Read(2) * MostHalf, 1e-3f));
    }

    static byte Byte(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    void Say(Drawn tile, int d, int o)
    {
        bool none = tile.off[d] > Reach;
        (dots[o], dots[o + 1]) = (Byte(tile.way[d].x / (2f * Reach) + 0.5f), Byte(tile.way[d].y / (2f * Reach) + 0.5f));
        (dots[o + 2], dots[o + 3]) = (none ? (byte)0 : Byte(tile.half[d] / MostHalf), none ? (byte)255 : Byte(tile.off[d] / Reach));
    }
}
