using System.Collections.Generic;
using UnityEngine;

// The tall forest of the forest island (B150, B213), as numbers from its plan (TallLand) and the world's seed (D2): straight timber trees 25 to 35 m close on the slopes and in the valley, their tops varied as a wood's are (L18: taller in the hollows, lower on the ridges and the weather side, in stands that rise and fall together, a few emergent trees and gaps where one fell), each where it would grow made a pine (on the dry ridges and the sea cliffs' tops), a spruce (in the damp valley by the stream) or an aspen (in stands, off the ridges) by its place, the same list order as before so B152's resin trees keep their numbers; under them bushes, ferns and young spruces, thicker where the canopy is open and thin under the spruces; fewer thick resin trees by the stream and at the forest's edge, and a few windfalls lying on the logs' slope above the cove, each log end to end for B152. Each tree's kind, foot and top (or a log's two ends), turn, height, trunk girth and lean; none in the water, on the cliffs or rock, on the beach, the landing, the way from it up the stream, the logs' chute, the stream or round the shrine's ledge and the falls. Plain arithmetic for the island's worker thread; Islands draws them.
public static class ForestTrees
{
    public enum Kind { Timber, Resin, Windfall, Pine, Spruce, Aspen, Bush, Fern, Sapling }

    public const float PineShortest = 22f, PineTallest = 30f, SpruceShortest = 14f, SpruceTallest = 24f, AspenShortest = 11f, AspenTallest = 18f;
    public const float RidgeFrom = 0.55f, CliffTop = 60f, AspenStands = 0.68f, SpruceShare = 0.6f, PineShare = 0.65f, AspenShare = 0.8f;
    public const float UnderCell = 4f, UnderClear = 1.3f, UnderApart = 1.6f, CanopyNear = 7f, UnderSpruce = 4.5f;
    public const int MostUnder = 24000;

    public static bool Low(Kind k) => k == Kind.Bush || k == Kind.Fern || k == Kind.Sapling;

    public static bool Standing(Kind k) => k != Kind.Windfall && !Low(k);

    public const float Cell = 7f, Apart = 5.5f, ValleyApart = 4f, ValleyReach = 40f, ResinApart = 9f, Shortest = 25f, Tallest = 35f, ResinShortest = 14f, ResinTallest = 22f;
    public const float OffGround = 0.6f, Dry = 4f, ShoreClear = 6f, Steepest = 1.2f, MostRock = 0.3f, Sink = 0.3f, WayClear = 3.5f, StreamClear = 3f, LandingClear = 18f, LedgeClear = TallLand.LedgeEased + 2f, FallsClear = 10f, ChuteClear = TallLand.LogEased;
    public const float StreamFrom = 4f, StreamTo = 14f, StreamEvery = 10f, EdgeTo = 24f, EdgeCell = 14f, EdgeShare = 0.4f, StreamShare = 0.85f;
    public const float LogShortest = 12f, LogLongest = 22f, LogAcross = 10f, LogAside = 3.5f, LogsApart = 1.5f;
    public const int FewestLogs = 3, MostLogs = 5, MostTrees = 6000;
    public const float HollowAcross = 16f, HollowFull = 4f, HollowGrows = 0.18f, WeatherSideTops = 0.86f, StandsAcross = 45f, StandLowest = 0.78f, StandHighest = 1.14f;
    public const float EmergentShare = 0.02f, EmergentLeast = 1.3f, EmergentMost = 1.45f, GapCell = 55f, GapShare = 0.3f, GapSmallest = 6f, GapLargest = 11f;
    public const float LowestTop = StandLowest * (1f - HollowGrows) * WeatherSideTops, HighestTop = StandHighest * (1f + HollowGrows) * EmergentMost;
    static readonly Vector2[] Round = { new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(-1f, 0f), new Vector2(0f, -1f) };

    public struct Tree
    {
        public Kind kind;
        public Vector3 foot, tip;
        public float turn, height, girth, lean, leanTurn;

        public Vector2 Local => new Vector2(foot.x, foot.z);
        public Vector3 Middle => (foot + tip) * 0.5f;
        public float Across => girth / Mathf.PI;
    }

    public sealed class Tally
    {
        public int placesTried, groundSamples, drawnSamples, groundSquares, noiseSamples, segmentsMeasured, squaresVisited, treesCompared;
    }

    public static List<Tree> Place(IslandPlan plan) => Place(plan, new Tally());

    public static List<Tree> Place(IslandPlan plan, Tally c)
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
                c.placesTried++;
                if (U(plan, index, 1) >= StreamShare) continue;
                var xz = at + across * (side * Mathf.Lerp(StreamFrom, StreamTo, U(plan, index, 2))) + down * ((U(plan, index, 3) - 0.5f) * StreamEvery);
                TryResin(plan, t, xz, index, way, near, trees, n, step, drawn, c);
            }
        }

        float reach = plan.half;
        int cells = Mathf.CeilToInt(reach * 2f / EdgeCell);
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells; cx++, index++)
            {
                c.placesTried++;
                var xz = plan.centre + new Vector2(-reach + (cx + U(plan, index, 4)) * EdgeCell, -reach + (cz + U(plan, index, 5)) * EdgeCell);
                Ground(plan, xz, out _, out float ashore, c);
                if (ashore < ShoreClear || ashore > EdgeTo || t.OnTheWeatherSide(xz) || U(plan, index, 6) >= EdgeShare) continue;
                TryResin(plan, t, xz, index, way, near, trees, n, step, drawn, c);
            }

        cells = Mathf.CeilToInt(reach * 2f / Cell);
        index = 5000000;
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells && trees.Count < MostTrees; cx++, index++)
            {
                c.placesTried++;
                var xz = plan.centre + new Vector2(-reach + (cx + U(plan, index, 7)) * Cell, -reach + (cz + U(plan, index, 8)) * Cell);
                if (!CanStand(plan, t, xz, way, out float h, out float slope, c)) continue;
                float high = h / Mathf.Max(t.highest, 1f);
                bool valley = FromPolyline(xz, t.stream, c) < ValleyReach;
                float lee = valley ? 1.1f : t.OnTheWeatherSide(xz) ? 0.7f : 0.9f;
                float fill = Mathf.Lerp(0.92f, 0.45f, Mathf.Clamp01((high - 0.6f) / 0.35f)) * lee;
                if (U(plan, index, 9) >= fill) continue;
                var foot = xz - plan.centre;
                if (InAGap(plan, xz)) continue;
                if (Crowded(near, trees, foot, valley ? ValleyApart : Apart, c)) continue;
                float shelter = 1f - Mathf.Clamp01((high - 0.3f) / 0.6f);
                var kind = Habitat(plan, t, xz, high, valley, U(plan, index, 13), c);
                float grow = Mathf.Clamp01(U(plan, index, 10) * 0.7f + shelter * 0.3f);
                float height = kind switch
                {
                    Kind.Pine => Mathf.Lerp(PineShortest, PineTallest, grow),
                    Kind.Spruce => Mathf.Lerp(SpruceShortest, SpruceTallest, grow),
                    Kind.Aspen => Mathf.Lerp(AspenShortest, AspenTallest, grow),
                    _ => Mathf.Lerp(Shortest, Tallest, grow),
                } * Tops(plan, t, xz, h, index, kind, c);
                float girth = height * Mathf.Lerp(0.085f, 0.12f, U(plan, index, 11)) * (kind == Kind.Aspen ? 0.6f : kind == Kind.Spruce ? 0.8f : 1f);
                float lean = Mathf.Lerp(0f, 1.5f, U(plan, index, 12)) + slope * 1.5f;
                Add(plan, t, kind, xz, height, girth, lean, index, near, trees, n, step, drawn, c);
            }

        AddWindfalls(plan, t, trees, n, step, drawn, c);
        AddUndergrowth(plan, t, trees, near, way, n, step, drawn, c);
        c.groundSquares = drawn.Count;
        return trees;
    }

    public static float Tops(IslandPlan plan, TallLand t, Vector2 xz, float here, int index, Kind kind) => Tops(plan, t, xz, here, index, kind, new Tally());

    static float Tops(IslandPlan plan, TallLand t, Vector2 xz, float here, int index, Kind kind, Tally c)
    {
        float round = 0f;
        for (int k = 0; k < Round.Length; k++) round += Ground(plan, xz + Round[k] * HollowAcross, c);
        float hollow = Mathf.Clamp((round / Round.Length - here) / HollowFull, -1f, 1f);
        float tops = (1f + hollow * HollowGrows) * Mathf.Lerp(StandLowest, StandHighest, Stands(plan, xz));
        if (t.OnTheWeatherSide(xz)) tops *= WeatherSideTops;
        if ((kind == Kind.Timber || kind == Kind.Pine) && U(plan, index, 60) < EmergentShare)
            tops = Mathf.Max(tops, 1f) * Mathf.Lerp(EmergentLeast, EmergentMost, U(plan, index, 61));
        return tops;
    }

    public static float Stands(IslandPlan plan, Vector2 xz)
    {
        var at = (xz - plan.centre) / StandsAcross;
        int cx = Mathf.FloorToInt(at.x), cz = Mathf.FloorToInt(at.y);
        float fx = at.x - cx, fz = at.y - cz;
        fx = fx * fx * (3f - 2f * fx);
        fz = fz * fz * (3f - 2f * fz);
        int seed = plan.seed * 59 + 7;
        return Mathf.Lerp(Mathf.Lerp(Seeded.Unit(seed, cx, cz, 62), Seeded.Unit(seed, cx + 1, cz, 62), fx), Mathf.Lerp(Seeded.Unit(seed, cx, cz + 1, 62), Seeded.Unit(seed, cx + 1, cz + 1, 62), fx), fz);
    }

    public static bool InAGap(IslandPlan plan, Vector2 xz)
    {
        var at = (xz - plan.centre) / GapCell;
        int cx = Mathf.FloorToInt(at.x), cz = Mathf.FloorToInt(at.y), seed = plan.seed * 61 + 11;
        for (int j = cz - 1; j <= cz + 1; j++)
            for (int i = cx - 1; i <= cx + 1; i++)
            {
                if (Seeded.Unit(seed, i, j, 63) >= GapShare) continue;
                var middle = plan.centre + new Vector2(i + Seeded.Unit(seed, i, j, 64), j + Seeded.Unit(seed, i, j, 65)) * GapCell;
                float r = Mathf.Lerp(GapSmallest, GapLargest, Seeded.Unit(seed, i, j, 66));
                if ((xz - middle).sqrMagnitude < r * r) return true;
            }
        return false;
    }

    public static Kind Habitat(IslandPlan plan, TallLand t, Vector2 xz, float high, bool valley, float roll) => Habitat(plan, t, xz, high, valley, roll, new Tally());

    static Kind Habitat(IslandPlan plan, TallLand t, Vector2 xz, float high, bool valley, float roll, Tally c)
    {
        Ground(plan, xz, out _, out float ashore, c);
        bool ridge = high > RidgeFrom && !valley;
        bool cliffTop = t.OnTheWeatherSide(xz) && ashore < CliffTop;
        c.noiseSamples++;
        bool aspens = IslandPlan.Noise(xz * 0.012f + new Vector2(311f, 77f)) + 0.5f > AspenStands && !ridge;
        if (valley && roll < SpruceShare) return Kind.Spruce;
        if ((ridge || cliffTop) && roll < PineShare) return Kind.Pine;
        if (aspens && roll < AspenShare) return Kind.Aspen;
        return Kind.Timber;
    }

    static void AddUndergrowth(IslandPlan plan, TallLand t, List<Tree> trees, Dictionary<long, List<int>> near, List<Vector2> way, int n, float step, Dictionary<int, float> drawn, Tally c)
    {
        float reach = plan.half;
        int cells = Mathf.CeilToInt(reach * 2f / UnderCell), index = 9000000, added = 0;
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells && added < MostUnder; cx++, index++)
            {
                c.placesTried++;
                var xz = plan.centre + new Vector2(-reach + (cx + U(plan, index, 40)) * UnderCell, -reach + (cz + U(plan, index, 41)) * UnderCell);
                var foot = xz - plan.centre;
                float roll = U(plan, index, 42);
                if (roll >= 0.72f) continue;
                int canopy = 0;
                bool spruce = false, trunk = false;
                Around(near, foot, CanopyNear, (k, d) =>
                {
                    var o = trees[k];
                    if (!Standing(o.kind)) return;
                    canopy++;
                    if (o.kind == Kind.Spruce && d < UnderSpruce) spruce = true;
                    if (d < UnderClear + o.Across * 0.5f) trunk = true;
                }, trees, c);
                if (trunk || canopy == 0 && Ground(plan, xz, c) < Dry) continue;
                float open = 1f - Mathf.Clamp01(canopy / 4f);
                float chance = (0.12f + 0.6f * open) * (spruce ? 0.15f : 1f);
                if (roll >= chance) continue;
                if (Crowded(near, trees, foot, UnderApart, c)) continue;
                if (!CanStand(plan, t, xz, way, out _, out _, c)) continue;
                bool valley = FromPolyline(xz, t.stream, c) < ValleyReach;
                float pick = U(plan, index, 43);
                var kind = pick < (valley ? 0.6f : 0.4f) ? Kind.Fern : pick < 0.82f ? Kind.Bush : Kind.Sapling;
                float grow = U(plan, index, 44);
                float height = kind == Kind.Fern ? Mathf.Lerp(0.55f, 1.1f, grow) : kind == Kind.Bush ? Mathf.Lerp(0.8f, 1.9f, grow) : Mathf.Lerp(2f, 5.5f, grow);
                Add(plan, t, kind, xz, height, height * 0.1f, Mathf.Lerp(0f, 4f, U(plan, index, 45)), index, near, trees, n, step, drawn, c);
                added++;
            }
    }

    static void Around(Dictionary<long, List<int>> near, Vector2 foot, float within, System.Action<int, float> each, List<Tree> trees, Tally c)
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

    public static List<Tree> Windfalls(IslandPlan plan)
    {
        var trees = new List<Tree>();
        if (plan == null || plan.tall == null) return trees;
        int n = plan.GridPoints(out float step);
        AddWindfalls(plan, plan.tall, trees, n, step, new Dictionary<int, float>(), new Tally());
        return trees;
    }

    public static bool CanStand(IslandPlan plan, TallLand t, Vector2 xz, List<Vector2> way, out float h, out float slope) => CanStand(plan, t, xz, way, out h, out slope, new Tally());

    static bool CanStand(IslandPlan plan, TallLand t, Vector2 xz, List<Vector2> way, out float h, out float slope, Tally c)
    {
        slope = 0f;
        h = Ground(plan, xz, out float rock, out float ashore, c);
        if (h < Dry || ashore < ShoreClear || rock > MostRock) return false;
        if (InTheWay(t, xz, way, c)) return false;
        float dx = Ground(plan, xz + new Vector2(1.5f, 0f), c) - Ground(plan, xz - new Vector2(1.5f, 0f), c);
        float dz = Ground(plan, xz + new Vector2(0f, 1.5f), c) - Ground(plan, xz - new Vector2(0f, 1.5f), c);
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

    public const float ViewLong = 110f, ViewSpread = 0.26f, ViewNear = 4f;

    public static float ViewWide(float along) => ViewNear + along * ViewSpread;

    static bool InTheView(TallLand t, Vector2 xz)
    {
        var d = xz - t.shrineLedge;
        float along = Vector2.Dot(d, t.shrineOutward);
        return along > 0f && along < ViewLong && Mathf.Abs(d.x * t.shrineOutward.y - d.y * t.shrineOutward.x) < ViewWide(along);
    }

    public static bool InTheWay(TallLand t, Vector2 xz, List<Vector2> way) => InTheWay(t, xz, way, new Tally());

    static bool InTheWay(TallLand t, Vector2 xz, List<Vector2> way, Tally c)
    {
        if ((xz - t.landing).magnitude < LandingClear) return true;
        if ((xz - t.shrineLedge).magnitude < LedgeClear) return true;
        if (InTheView(t, xz)) return true;
        c.segmentsMeasured++;
        if (FromLine(xz, t.waterfallFoot, t.waterfallTop) < FallsClear) return true;
        c.segmentsMeasured++;
        if (FromLine(xz, t.logFoot, t.logTop) < ChuteClear) return true;
        if (FromPolyline(xz, way, c) < WayClear) return true;
        return FromPolyline(xz, t.stream, c) < StreamClear;
    }

    static float FromPolyline(Vector2 xz, List<Vector2> line, Tally c)
    {
        c.segmentsMeasured += Mathf.Max(0, line.Count - 1);
        return FromPolyline(xz, line);
    }

    static float Ground(IslandPlan plan, Vector2 xz, Tally c)
    {
        c.groundSamples++;
        return plan.Height(xz);
    }

    static float Ground(IslandPlan plan, Vector2 xz, out float rock, out float ashore, Tally c)
    {
        c.groundSamples++;
        return plan.Shape(xz, out _, out rock, out ashore);
    }

    static float Drawn(IslandPlan plan, Vector2 xz, int n, float step, Dictionary<int, float> drawn, Tally c)
    {
        c.drawnSamples++;
        return plan.DrawnAt(xz, n, step, drawn);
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

    static void TryResin(IslandPlan plan, TallLand t, Vector2 xz, int index, List<Vector2> way, Dictionary<long, List<int>> near, List<Tree> trees, int n, float step, Dictionary<int, float> drawn, Tally c)
    {
        if (!CanStand(plan, t, xz, way, out _, out float slope, c)) return;
        if (Crowded(near, trees, xz - plan.centre, ResinApart, c)) return;
        float height = Mathf.Lerp(ResinShortest, ResinTallest, U(plan, index, 20));
        float girth = Mathf.Lerp(3.5f, 6f, U(plan, index, 21));
        float lean = Mathf.Lerp(3f, 10f, U(plan, index, 22)) + slope * 3f;
        Add(plan, t, Kind.Resin, xz, height, girth, lean, index, near, trees, n, step, drawn, c);
    }

    static void Add(IslandPlan plan, TallLand t, Kind kind, Vector2 xz, float height, float girth, float lean, int index, Dictionary<long, List<int>> near, List<Tree> trees, int n, float step, Dictionary<int, float> drawn, Tally c)
    {
        var downhill = new Vector2(Ground(plan, xz - new Vector2(2f, 0f), c) - Ground(plan, xz + new Vector2(2f, 0f), c), Ground(plan, xz - new Vector2(0f, 2f), c) - Ground(plan, xz + new Vector2(0f, 2f), c));
        float any = U(plan, index, 30) * 360f;
        float leanTurn = downhill.sqrMagnitude > 1e-4f ? Mathf.Repeat(Mathf.Atan2(downhill.x, downhill.y) * Mathf.Rad2Deg + (U(plan, index, 31) - 0.5f) * 80f, 360f) : any;
        var foot = xz - plan.centre;
        float ground = Drawn(plan, xz, n, step, drawn, c);
        if (Mathf.Abs(Ground(plan, xz, c) - ground) > OffGround) return;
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

    static bool Crowded(Dictionary<long, List<int>> near, List<Tree> trees, Vector2 foot, float apart, Tally c)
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
                    float d = o.kind == Kind.Resin ? Mathf.Max(apart, ResinApart) : apart;
                    if ((o.Local - foot).sqrMagnitude < d * d) return true;
                }
            }
        return false;
    }

    static void AddWindfalls(IslandPlan plan, TallLand t, List<Tree> trees, int n, float step, Dictionary<int, float> drawn, Tally c)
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
            c.placesTried++;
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
                float rise = Drawn(plan, b, n, step, drawn, c) - Drawn(plan, a, n, step, drawn, c);
                flat = Mathf.Sqrt(Mathf.Max(length * length - rise * rise, length * length * 0.25f));
            }
            bool clear = true;
            c.segmentsMeasured += logs.Count * 4;
            foreach (var o in logs)
                if (SegmentsApart(a, b, o.a, o.b) < r + o.r + LogsApart) clear = false;
            if (!clear) continue;
            logs.Add((a, b, r));
            var foot = new Vector3(a.x - plan.centre.x, Drawn(plan, a, n, step, drawn, c) + r, a.y - plan.centre.y);
            var tip = new Vector3(b.x - plan.centre.x, Drawn(plan, b, n, step, drawn, c) + r, b.y - plan.centre.y);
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
