using System.Collections.Generic;
using UnityEngine;

// The forest island's trees laid one after another (B150, B213), each where the ones before it leave room: resin trees along the stream and the shore's edge, the timber, pine, spruce and aspen close over the slopes with their tops varied as a wood's are, the windfalls across the log chute, then the ferns, bushes and saplings where the canopy lets light in. What it asked of the ground is counted (ForestTrees.Tally).
sealed class ForestLaying
{
    const float PineShortest = 22f, PineTallest = 30f, SpruceShortest = 14f, SpruceTallest = 24f, AspenShortest = 11f, AspenTallest = 18f;
    const float UnderCell = 4f, UnderApart = 1.6f, CanopyNear = 7f, UnderSpruce = 4.5f;
    const float Cell = 7f, Apart = 5.5f, ValleyApart = 4f, ResinApart = 9f, ResinShortest = 14f, ResinTallest = 22f;
    const float OffGround = 0.6f;
    const float StreamFrom = 4f, EdgeCell = 14f, EdgeShare = 0.4f, StreamShare = 0.85f;
    const float LogShortest = 12f, LogLongest = 22f, LogAcross = 10f, LogAside = 3.5f, LogsApart = 1.5f;
    const float HollowFull = 4f;
    const float EmergentShare = 0.02f, EmergentLeast = 1.3f;
    const int MostUnder = 24000;
    const int MostTrees = 6000;
    static readonly Vector2[] Round = { new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(-1f, 0f), new Vector2(0f, -1f) };

    readonly IslandPlan plan;
    readonly TallLand t;
    readonly ForestTrees.Tally c;
    readonly int n;
    readonly float step;
    readonly Dictionary<int, float> drawn = new();
    readonly List<Vector2> way;
    readonly Dictionary<long, List<int>> near = new();
    readonly List<ForestTrees.Tree> trees = new();
    readonly WindGrown blown;

    public ForestLaying(IslandPlan plan, ForestTrees.Tally c)
    {
        this.plan = plan;
        this.c = c;
        t = plan.tall;
        n = plan.GridPoints(out step);
        way = ForestTrees.Way(t);
        blown = WindGrown.Over(p => plan.Height(plan.centre + p), plan.wind);
    }

    public List<ForestTrees.Tree> All()
    {
        int index = ByTheStream();
        AlongTheEdge(index);
        OverTheSlopes();
        AddWindfalls();
        AddUndergrowth();
        blown?.ShapeWood(trees);
        c.groundSquares = drawn.Count;
        return trees;
    }

    public List<ForestTrees.Tree> WindfallsAlone()
    {
        AddWindfalls();
        return trees;
    }

    int ByTheStream()
    {
        int index = 0;
        for (int k = 0; k < t.stream.Count; k += Mathf.Max(1, Mathf.RoundToInt(ForestTrees.StreamEvery / 4f)))
        {
            var at = t.stream[k];
            var down = (k + 1 < t.stream.Count ? t.stream[k + 1] - at : at - t.stream[k - 1]).normalized;
            var across = new Vector2(-down.y, down.x);
            for (int side = -1; side <= 1; side += 2, index++)
            {
                c.placesTried++;
                if (U(index, 1) >= StreamShare) continue;
                var xz = at + across * (side * Mathf.Lerp(StreamFrom, ForestTrees.StreamTo, U(index, 2))) + down * ((U(index, 3) - 0.5f) * ForestTrees.StreamEvery);
                TryResin(xz, index);
            }
        }
        return index;
    }

    void AlongTheEdge(int index)
    {
        float reach = plan.half;
        int cells = Mathf.CeilToInt(reach * 2f / EdgeCell);
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells; cx++, index++)
            {
                c.placesTried++;
                var xz = plan.centre + new Vector2(-reach + (cx + U(index, 4)) * EdgeCell, -reach + (cz + U(index, 5)) * EdgeCell);
                ForestTrees.Ground(plan, xz, out _, out float ashore, c);
                if (ashore < ForestTrees.ShoreClear || ashore > ForestTrees.EdgeTo || t.OnTheWeatherSide(xz) || U(index, 6) >= EdgeShare) continue;
                TryResin(xz, index);
            }
    }

    void OverTheSlopes()
    {
        float reach = plan.half;
        int cells = Mathf.CeilToInt(reach * 2f / Cell), index = 5000000;
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells && trees.Count < MostTrees; cx++, index++)
            {
                c.placesTried++;
                var xz = plan.centre + new Vector2(-reach + (cx + U(index, 7)) * Cell, -reach + (cz + U(index, 8)) * Cell);
                if (!ForestTrees.CanStand(plan, t, xz, way, out float h, out float slope, c)) continue;
                float high = h / Mathf.Max(t.highest, 1f);
                bool valley = ForestTrees.FromPolyline(xz, t.stream, c) < ForestTrees.ValleyReach;
                float lee = valley ? 1.1f : t.OnTheWeatherSide(xz) ? 0.7f : 0.9f;
                float fill = Mathf.Lerp(0.92f, 0.45f, Mathf.Clamp01((high - 0.6f) / 0.35f)) * lee;
                if (U(index, 9) >= fill) continue;
                var foot = xz - plan.centre;
                if (ForestTrees.InAGap(plan, xz)) continue;
                if (Crowded(foot, valley ? ValleyApart : Apart)) continue;
                float shelter = 1f - Mathf.Clamp01((high - 0.3f) / 0.6f);
                var kind = ForestTrees.Habitat(plan, t, xz, high, valley, U(index, 13), c);
                float grow = Mathf.Clamp01(U(index, 10) * 0.7f + shelter * 0.3f);
                float height = kind switch
                {
                    ForestTrees.Kind.Pine => Mathf.Lerp(PineShortest, PineTallest, grow),
                    ForestTrees.Kind.Spruce => Mathf.Lerp(SpruceShortest, SpruceTallest, grow),
                    ForestTrees.Kind.Aspen => Mathf.Lerp(AspenShortest, AspenTallest, grow),
                    _ => Mathf.Lerp(ForestTrees.Shortest, ForestTrees.Tallest, grow),
                } * Tops(xz, h, index, kind);
                float girth = height * Mathf.Lerp(0.085f, 0.12f, U(index, 11)) * (kind == ForestTrees.Kind.Aspen ? 0.6f : kind == ForestTrees.Kind.Spruce ? 0.8f : 1f);
                if (blown != null && t.OnTheWeatherSide(xz)) height /= ForestTrees.WeatherSideTops;
                float lean = Mathf.Lerp(0f, 1.5f, U(index, 12)) + slope * 1.5f;
                Add(kind, xz, height, girth, lean, index);
            }
    }

    float Tops(Vector2 xz, float here, int index, ForestTrees.Kind kind)
    {
        float round = 0f;
        for (int k = 0; k < Round.Length; k++) round += Ground(xz + Round[k] * ForestTrees.HollowAcross);
        float hollow = Mathf.Clamp((round / Round.Length - here) / HollowFull, -1f, 1f);
        float tops = (1f + hollow * ForestTrees.HollowGrows) * Mathf.Lerp(ForestTrees.StandLowest, ForestTrees.StandHighest, ForestTrees.Stands(plan, xz));
        if (t.OnTheWeatherSide(xz)) tops *= ForestTrees.WeatherSideTops;
        if ((kind == ForestTrees.Kind.Timber || kind == ForestTrees.Kind.Pine) && U(index, 60) < EmergentShare)
            tops = Mathf.Max(tops, 1f) * Mathf.Lerp(EmergentLeast, ForestTrees.EmergentMost, U(index, 61));
        return tops;
    }

    void AddUndergrowth()
    {
        float reach = plan.half;
        int cells = Mathf.CeilToInt(reach * 2f / UnderCell), index = 9000000, added = 0;
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells && added < MostUnder; cx++, index++)
            {
                c.placesTried++;
                var xz = plan.centre + new Vector2(-reach + (cx + U(index, 40)) * UnderCell, -reach + (cz + U(index, 41)) * UnderCell);
                var foot = xz - plan.centre;
                float roll = U(index, 42);
                if (roll >= 0.72f) continue;
                int canopy = 0;
                bool spruce = false, trunk = false;
                Around(foot, CanopyNear, (k, d) =>
                {
                    var o = trees[k];
                    if (!ForestTrees.Standing(o.kind)) return;
                    canopy++;
                    if (o.kind == ForestTrees.Kind.Spruce && d < UnderSpruce) spruce = true;
                    if (d < ForestTrees.UnderClear + o.Across * 0.5f) trunk = true;
                });
                if (trunk || canopy == 0 && Ground(xz) < ForestTrees.Dry) continue;
                float open = 1f - Mathf.Clamp01(canopy / 4f);
                float chance = (0.12f + 0.6f * open) * (spruce ? 0.15f : 1f);
                if (roll >= chance) continue;
                if (Crowded(foot, UnderApart)) continue;
                if (!ForestTrees.CanStand(plan, t, xz, way, out _, out _, c)) continue;
                bool valley = ForestTrees.FromPolyline(xz, t.stream, c) < ForestTrees.ValleyReach;
                float pick = U(index, 43);
                var kind = pick < (valley ? 0.6f : 0.4f) ? ForestTrees.Kind.Fern : pick < 0.82f ? ForestTrees.Kind.Bush : ForestTrees.Kind.Sapling;
                float grow = U(index, 44);
                float height = kind == ForestTrees.Kind.Fern ? Mathf.Lerp(0.55f, 1.1f, grow) : kind == ForestTrees.Kind.Bush ? Mathf.Lerp(0.8f, 1.9f, grow) : Mathf.Lerp(2f, 5.5f, grow);
                Add(kind, xz, height, height * 0.1f, Mathf.Lerp(0f, 4f, U(index, 45)), index);
                added++;
            }
    }

    void Around(Vector2 foot, float within, System.Action<int, float> each)
    {
        int ci = Mathf.FloorToInt(foot.x / ResinApart), cj = Mathf.FloorToInt(foot.y / ResinApart);
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                c.squaresVisited++;
                if (!near.TryGetValue(Key(ci + di, cj + dj), out var list)) continue;
                c.treesCompared += list.Count;
                foreach (int k in list)
                {
                    float d = (trees[k].Local - foot).magnitude;
                    if (d < within) each(k, d);
                }
            }
    }

    void TryResin(Vector2 xz, int index)
    {
        if (!ForestTrees.CanStand(plan, t, xz, way, out _, out float slope, c)) return;
        if (Crowded(xz - plan.centre, ResinApart)) return;
        float height = Mathf.Lerp(ResinShortest, ResinTallest, U(index, 20));
        float girth = Mathf.Lerp(3.5f, 6f, U(index, 21));
        float lean = Mathf.Lerp(3f, 10f, U(index, 22)) + slope * 3f;
        Add(ForestTrees.Kind.Resin, xz, height, girth, lean, index);
    }

    void Add(ForestTrees.Kind kind, Vector2 xz, float height, float girth, float lean, int index)
    {
        var downhill = new Vector2(Ground(xz - new Vector2(2f, 0f)) - Ground(xz + new Vector2(2f, 0f)), Ground(xz - new Vector2(0f, 2f)) - Ground(xz + new Vector2(0f, 2f)));
        float any = U(index, 30) * 360f;
        float leanTurn = downhill.sqrMagnitude > 1e-4f ? Mathf.Repeat(Mathf.Atan2(downhill.x, downhill.y) * Mathf.Rad2Deg + (U(index, 31) - 0.5f) * 80f, 360f) : any;
        var foot = xz - plan.centre;
        float ground = Drawn(xz);
        if (Mathf.Abs(Ground(xz) - ground) > OffGround) return;
        float y = ground - ForestTrees.Sink;
        float r = lean * Mathf.Deg2Rad, a = leanTurn * Mathf.Deg2Rad;
        var tip = new Vector3(foot.x + Mathf.Sin(a) * Mathf.Sin(r) * height, y + Mathf.Cos(r) * height, foot.y + Mathf.Cos(a) * Mathf.Sin(r) * height);
        int at = trees.Count;
        trees.Add(new ForestTrees.Tree { kind = kind, foot = new Vector3(foot.x, y, foot.y), tip = tip, turn = any, height = height, girth = girth, lean = lean, leanTurn = leanTurn });
        long key = Key(foot);
        if (!near.TryGetValue(key, out var list)) near[key] = list = new List<int>();
        list.Add(at);
    }

    static long Key(Vector2 foot) => Key(Mathf.FloorToInt(foot.x / ResinApart), Mathf.FloorToInt(foot.y / ResinApart));

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    bool Crowded(Vector2 foot, float apart)
    {
        int ci = Mathf.FloorToInt(foot.x / ResinApart), cj = Mathf.FloorToInt(foot.y / ResinApart);
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                c.squaresVisited++;
                if (!near.TryGetValue(Key(ci + di, cj + dj), out var list)) continue;
                foreach (int k in list)
                {
                    c.treesCompared++;
                    var o = trees[k];
                    float d = o.kind == ForestTrees.Kind.Resin ? Mathf.Max(apart, ResinApart) : apart;
                    if ((o.Local - foot).sqrMagnitude < d * d) return true;
                }
            }
        return false;
    }

    void AddWindfalls()
    {
        var up = t.logTop - t.logFoot;
        float run = up.magnitude;
        if (run < 1f) return;
        up /= run;
        var across = new Vector2(-up.y, up.x);
        int want = ForestTrees.FewestLogs + Mathf.Min(ForestTrees.MostLogs - ForestTrees.FewestLogs, Mathf.FloorToInt(U(9000000, 40) * (ForestTrees.MostLogs - ForestTrees.FewestLogs + 1)));
        var logs = new List<(Vector2 a, Vector2 b, float r)>();
        for (int k = 0, tries = 0; logs.Count < want && tries < want * 40; tries++, k++)
        {
            c.placesTried++;
            int index = 9000000 + k;
            float length = Mathf.Lerp(LogShortest, LogLongest, U(index, 41));
            float girth = length * Mathf.Lerp(0.1f, 0.13f, U(index, 42));
            float r = girth / Mathf.PI * 0.5f;
            float off = (U(index, 43) - 0.5f) * 2f * LogAcross * Mathf.Deg2Rad;
            var along = up * Mathf.Cos(off) + across * Mathf.Sin(off);
            float lo = length * 0.5f + 4f, hi = run - length * 0.5f - 2f;
            if (hi < lo) hi = lo;
            var mid = t.logFoot + up * Mathf.Lerp(lo, hi, U(index, 44)) + across * ((U(index, 45) - 0.5f) * 2f * LogAside);
            float flat = length;
            Vector2 a = mid, b = mid;
            for (int pass = 0; pass < 3; pass++)
            {
                a = mid - along * (flat * 0.5f);
                b = mid + along * (flat * 0.5f);
                float rise = Drawn(b) - Drawn(a);
                flat = Mathf.Sqrt(Mathf.Max(length * length - rise * rise, length * length * 0.25f));
            }
            bool clear = true;
            c.segmentsMeasured += logs.Count * 4;
            foreach (var o in logs)
                if (ForestTrees.SegmentsApart(a, b, o.a, o.b) < r + o.r + LogsApart) clear = false;
            if (!clear) continue;
            logs.Add((a, b, r));
            var foot = new Vector3(a.x - plan.centre.x, Drawn(a) + r, a.y - plan.centre.y);
            var tip = new Vector3(b.x - plan.centre.x, Drawn(b) + r, b.y - plan.centre.y);
            float turn = Mathf.Repeat(Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, 360f);
            trees.Add(new ForestTrees.Tree { kind = ForestTrees.Kind.Windfall, foot = foot, tip = tip, turn = turn, height = length, girth = girth, lean = 90f, leanTurn = turn });
        }
    }

    float Ground(Vector2 xz) => ForestTrees.Ground(plan, xz, c);

    float Drawn(Vector2 xz)
    {
        c.drawnSamples++;
        return plan.DrawnAt(xz, n, step, drawn);
    }

    float U(int index, int salt) => Seeded.Unit(plan.seed * 47 + salt * 15485863, 7300000 + index);
}
