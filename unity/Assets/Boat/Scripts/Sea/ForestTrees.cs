using System.Collections.Generic;
using UnityEngine;

// The tall forest of the forest island (B150), as numbers from its plan (TallLand) and the world's seed (D2): straight timber trees 25 to 35 m close on the slopes and in the valley, fewer thick resin trees by the stream and at the forest's edge, and a few windfalls lying on the logs' slope above the cove, each log end to end for B152. Each tree's kind, foot and top (or a log's two ends), turn, height, trunk girth and lean; none in the water, on the cliffs or rock, on the beach, the landing, the way from it up the stream, the logs' chute, the stream or round the shrine's ledge and the falls. Plain arithmetic for the island's worker thread; Islands draws them.
public static class ForestTrees
{
    public enum Kind { Timber, Resin, Windfall }

    public const float Cell = 7f, Apart = 5.5f, ValleyApart = 4f, ValleyReach = 40f, ResinApart = 9f, Shortest = 25f, Tallest = 35f, ResinShortest = 14f, ResinTallest = 22f;
    public const float OffGround = 0.6f, Dry = 4f, ShoreClear = 6f, Steepest = 1.2f, MostRock = 0.3f, Sink = 0.3f, WayClear = 3.5f, StreamClear = 3f, LandingClear = 18f, LedgeClear = TallLand.LedgeEased + 2f, FallsClear = 10f, ChuteClear = TallLand.LogEased;
    public const float StreamFrom = 4f, StreamTo = 14f, StreamEvery = 10f, EdgeTo = 24f, EdgeCell = 14f, EdgeShare = 0.4f, StreamShare = 0.85f;
    public const float LogShortest = 12f, LogLongest = 22f, LogAcross = 10f, LogAside = 3.5f, LogsApart = 1.5f;
    public const int FewestLogs = 3, MostLogs = 5, MostTrees = 6000;

    public struct Tree
    {
        public Kind kind;
        public Vector3 foot, tip;
        public float turn, height, girth, lean, leanTurn;

        public Vector2 Local => new Vector2(foot.x, foot.z);
        public Vector3 Middle => (foot + tip) * 0.5f;
        public float Across => girth / Mathf.PI;
    }

    public static List<Tree> Place(IslandPlan plan)
    {
        var trees = new List<Tree>();
        var t = plan.tall;
        if (t == null) return trees;
        int n = plan.GridPoints(out float step);
        var drawn = new Dictionary<int, float>();
        var way = Way(t);
        var near = new Dictionary<long, List<int>>();

        int index = 0;
        for (int k = 0; k < t.stream.Count; k += Mathf.Max(1, Mathf.RoundToInt(StreamEvery / 4f)))
        {
            var at = t.stream[k];
            var down = (k + 1 < t.stream.Count ? t.stream[k + 1] - at : at - t.stream[k - 1]).normalized;
            var across = new Vector2(-down.y, down.x);
            for (int side = -1; side <= 1; side += 2, index++)
            {
                if (U(plan, index, 1) >= StreamShare) continue;
                var xz = at + across * (side * Mathf.Lerp(StreamFrom, StreamTo, U(plan, index, 2))) + down * ((U(plan, index, 3) - 0.5f) * StreamEvery);
                TryResin(plan, t, xz, index, way, near, trees, n, step, drawn);
            }
        }

        float reach = plan.half;
        int cells = Mathf.CeilToInt(reach * 2f / EdgeCell);
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells; cx++, index++)
            {
                var xz = plan.centre + new Vector2(-reach + (cx + U(plan, index, 4)) * EdgeCell, -reach + (cz + U(plan, index, 5)) * EdgeCell);
                plan.Shape(xz, out _, out _, out float ashore);
                if (ashore < ShoreClear || ashore > EdgeTo || t.OnTheWeatherSide(xz) || U(plan, index, 6) >= EdgeShare) continue;
                TryResin(plan, t, xz, index, way, near, trees, n, step, drawn);
            }

        cells = Mathf.CeilToInt(reach * 2f / Cell);
        index = 5000000;
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells && trees.Count < MostTrees; cx++, index++)
            {
                var xz = plan.centre + new Vector2(-reach + (cx + U(plan, index, 7)) * Cell, -reach + (cz + U(plan, index, 8)) * Cell);
                if (!CanStand(plan, t, xz, way, out float h, out float slope)) continue;
                float high = h / Mathf.Max(t.highest, 1f);
                bool valley = FromPolyline(xz, t.stream) < ValleyReach;
                float lee = valley ? 1.1f : t.OnTheWeatherSide(xz) ? 0.7f : 0.9f;
                float fill = Mathf.Lerp(0.92f, 0.45f, Mathf.Clamp01((high - 0.6f) / 0.35f)) * lee;
                if (U(plan, index, 9) >= fill) continue;
                var foot = xz - plan.centre;
                if (Crowded(near, trees, foot, valley ? ValleyApart : Apart)) continue;
                float shelter = 1f - Mathf.Clamp01((high - 0.3f) / 0.6f);
                float height = Mathf.Lerp(Shortest, Tallest, Mathf.Clamp01(U(plan, index, 10) * 0.7f + shelter * 0.3f));
                float girth = height * Mathf.Lerp(0.085f, 0.12f, U(plan, index, 11));
                float lean = Mathf.Lerp(0f, 1.5f, U(plan, index, 12)) + slope * 1.5f;
                Add(plan, t, Kind.Timber, xz, height, girth, lean, index, near, trees, n, step, drawn);
            }

        AddWindfalls(plan, t, trees, n, step, drawn);
        return trees;
    }

    public static List<Tree> Windfalls(IslandPlan plan)
    {
        var trees = new List<Tree>();
        if (plan == null || plan.tall == null) return trees;
        int n = plan.GridPoints(out float step);
        AddWindfalls(plan, plan.tall, trees, n, step, new Dictionary<int, float>());
        return trees;
    }

    public static bool CanStand(IslandPlan plan, TallLand t, Vector2 xz, List<Vector2> way, out float h, out float slope)
    {
        slope = 0f;
        h = plan.Shape(xz, out _, out float rock, out float ashore);
        if (h < Dry || ashore < ShoreClear || rock > MostRock) return false;
        if (InTheWay(t, xz, way)) return false;
        float dx = plan.Height(xz + new Vector2(1.5f, 0f)) - plan.Height(xz - new Vector2(1.5f, 0f));
        float dz = plan.Height(xz + new Vector2(0f, 1.5f)) - plan.Height(xz - new Vector2(0f, 1.5f));
        slope = Mathf.Sqrt(dx * dx + dz * dz) / 3f;
        return slope <= Steepest;
    }

    public static List<Vector2> Way(TallLand t)
    {
        var way = new List<Vector2> { t.landing, t.streamMouth };
        for (int k = t.stream.Count - 1; k >= 0; k--)
        {
            var at = t.stream[k];
            if ((at - t.streamMouth).magnitude < 1f) continue;
            way.Add(at);
            if ((at - t.waterfallFoot).magnitude < 4f) break;
        }
        way.Add(t.waterfallFoot);
        way.Add(t.shrineLedge);
        return way;
    }

    public static bool InTheWay(TallLand t, Vector2 xz, List<Vector2> way)
    {
        if ((xz - t.landing).magnitude < LandingClear) return true;
        if ((xz - t.shrineLedge).magnitude < LedgeClear) return true;
        if (FromLine(xz, t.waterfallFoot, t.waterfallTop) < FallsClear) return true;
        if (FromLine(xz, t.logFoot, t.logTop) < ChuteClear) return true;
        if (FromPolyline(xz, way) < WayClear) return true;
        return FromPolyline(xz, t.stream) < StreamClear;
    }

    public static float FromPolyline(Vector2 xz, List<Vector2> line)
    {
        float d = float.MaxValue;
        for (int k = 1; k < line.Count; k++) d = Mathf.Min(d, FromLine(xz, line[k - 1], line[k]));
        return d;
    }

    public static float FromLine(Vector2 xz, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float s = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(xz - a, ab) / ab.sqrMagnitude) : 0f;
        return (xz - (a + ab * s)).magnitude;
    }

    static void TryResin(IslandPlan plan, TallLand t, Vector2 xz, int index, List<Vector2> way, Dictionary<long, List<int>> near, List<Tree> trees, int n, float step, Dictionary<int, float> drawn)
    {
        if (!CanStand(plan, t, xz, way, out _, out float slope)) return;
        if (Crowded(near, trees, xz - plan.centre, ResinApart)) return;
        float height = Mathf.Lerp(ResinShortest, ResinTallest, U(plan, index, 20));
        float girth = Mathf.Lerp(3.5f, 6f, U(plan, index, 21));
        float lean = Mathf.Lerp(3f, 10f, U(plan, index, 22)) + slope * 3f;
        Add(plan, t, Kind.Resin, xz, height, girth, lean, index, near, trees, n, step, drawn);
    }

    static void Add(IslandPlan plan, TallLand t, Kind kind, Vector2 xz, float height, float girth, float lean, int index, Dictionary<long, List<int>> near, List<Tree> trees, int n, float step, Dictionary<int, float> drawn)
    {
        var downhill = new Vector2(plan.Height(xz - new Vector2(2f, 0f)) - plan.Height(xz + new Vector2(2f, 0f)), plan.Height(xz - new Vector2(0f, 2f)) - plan.Height(xz + new Vector2(0f, 2f)));
        float any = U(plan, index, 30) * 360f;
        float leanTurn = downhill.sqrMagnitude > 1e-4f ? Mathf.Repeat(Mathf.Atan2(downhill.x, downhill.y) * Mathf.Rad2Deg + (U(plan, index, 31) - 0.5f) * 80f, 360f) : any;
        var foot = xz - plan.centre;
        float ground = plan.DrawnAt(xz, n, step, drawn);
        if (Mathf.Abs(plan.Height(xz) - ground) > OffGround) return;
        float y = ground - Sink;
        float r = lean * Mathf.Deg2Rad, a = leanTurn * Mathf.Deg2Rad;
        var tip = new Vector3(foot.x + Mathf.Sin(a) * Mathf.Sin(r) * height, y + Mathf.Cos(r) * height, foot.y + Mathf.Cos(a) * Mathf.Sin(r) * height);
        int at = trees.Count;
        trees.Add(new Tree { kind = kind, foot = new Vector3(foot.x, y, foot.y), tip = tip, turn = any, height = height, girth = girth, lean = lean, leanTurn = leanTurn });
        long key = Key(foot);
        if (!near.TryGetValue(key, out var list)) near[key] = list = new List<int>();
        list.Add(at);
    }

    static long Key(Vector2 foot) => Key(Mathf.FloorToInt(foot.x / ResinApart), Mathf.FloorToInt(foot.y / ResinApart));

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    static bool Crowded(Dictionary<long, List<int>> near, List<Tree> trees, Vector2 foot, float apart)
    {
        int ci = Mathf.FloorToInt(foot.x / ResinApart), cj = Mathf.FloorToInt(foot.y / ResinApart);
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                if (!near.TryGetValue(Key(ci + di, cj + dj), out var list)) continue;
                foreach (int k in list)
                {
                    var o = trees[k];
                    float d = o.kind == Kind.Resin ? Mathf.Max(apart, ResinApart) : apart;
                    if ((o.Local - foot).sqrMagnitude < d * d) return true;
                }
            }
        return false;
    }

    static void AddWindfalls(IslandPlan plan, TallLand t, List<Tree> trees, int n, float step, Dictionary<int, float> drawn)
    {
        var up = t.logTop - t.logFoot;
        float run = up.magnitude;
        if (run < 1f) return;
        up /= run;
        var across = new Vector2(-up.y, up.x);
        int want = FewestLogs + Mathf.Min(MostLogs - FewestLogs, Mathf.FloorToInt(U(plan, 9000000, 40) * (MostLogs - FewestLogs + 1)));
        var logs = new List<(Vector2 a, Vector2 b, float r)>();
        for (int k = 0, tries = 0; logs.Count < want && tries < want * 40; tries++, k++)
        {
            int index = 9000000 + k;
            float length = Mathf.Lerp(LogShortest, LogLongest, U(plan, index, 41));
            float girth = length * Mathf.Lerp(0.1f, 0.13f, U(plan, index, 42));
            float r = girth / Mathf.PI * 0.5f;
            float off = (U(plan, index, 43) - 0.5f) * 2f * LogAcross * Mathf.Deg2Rad;
            var along = up * Mathf.Cos(off) + across * Mathf.Sin(off);
            float lo = length * 0.5f + 4f, hi = run - length * 0.5f - 2f;
            if (hi < lo) hi = lo;
            var mid = t.logFoot + up * Mathf.Lerp(lo, hi, U(plan, index, 44)) + across * ((U(plan, index, 45) - 0.5f) * 2f * LogAside);
            float flat = length;
            Vector2 a = mid, b = mid;
            for (int pass = 0; pass < 3; pass++)
            {
                a = mid - along * (flat * 0.5f);
                b = mid + along * (flat * 0.5f);
                float rise = plan.DrawnAt(b, n, step, drawn) - plan.DrawnAt(a, n, step, drawn);
                flat = Mathf.Sqrt(Mathf.Max(length * length - rise * rise, length * length * 0.25f));
            }
            bool clear = true;
            foreach (var o in logs)
                if (SegmentsApart(a, b, o.a, o.b) < r + o.r + LogsApart) clear = false;
            if (!clear) continue;
            logs.Add((a, b, r));
            var foot = new Vector3(a.x - plan.centre.x, plan.DrawnAt(a, n, step, drawn) + r, a.y - plan.centre.y);
            var tip = new Vector3(b.x - plan.centre.x, plan.DrawnAt(b, n, step, drawn) + r, b.y - plan.centre.y);
            float turn = Mathf.Repeat(Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, 360f);
            trees.Add(new Tree { kind = Kind.Windfall, foot = foot, tip = tip, turn = turn, height = length, girth = girth, lean = 90f, leanTurn = turn });
        }
    }

    public static float SegmentsApart(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        float best = Mathf.Min(Mathf.Min(FromLine(a, c, d), FromLine(b, c, d)), Mathf.Min(FromLine(c, a, b), FromLine(d, a, b)));
        float den = (b.x - a.x) * (d.y - c.y) - (b.y - a.y) * (d.x - c.x);
        if (Mathf.Abs(den) > 1e-6f)
        {
            float s = ((c.x - a.x) * (d.y - c.y) - (c.y - a.y) * (d.x - c.x)) / den;
            float u = ((c.x - a.x) * (b.y - a.y) - (c.y - a.y) * (b.x - a.x)) / den;
            if (s >= 0f && s <= 1f && u >= 0f && u <= 1f) return 0f;
        }
        return best;
    }

    static float U(IslandPlan plan, int index, int salt) => Seeded.Unit(plan.seed * 47 + salt * 15485863, 7300000 + index);
}
