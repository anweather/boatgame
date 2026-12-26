using System.Collections.Generic;
using UnityEngine;

// The tall forest of the forest island (B150, B213), as numbers from its plan (TallLand) and the world's seed (D2): straight timber trees 25 to 35 m close on the slopes and in the valley, their tops varied as a wood's are (L18: taller in the hollows, lower on the ridges and the weather side, in stands that rise and fall together, a few emergent trees and gaps where one fell), each where it would grow made a pine (on the dry ridges and the sea cliffs' tops), a spruce (in the damp valley by the stream) or an aspen (in stands, off the ridges) by its place, the same list order as before so B152's resin trees keep their numbers; under them bushes, ferns and young spruces, thicker where the canopy is open and thin under the spruces; fewer thick resin trees by the stream and at the forest's edge, and a few windfalls lying on the logs' slope above the cove, each log end to end for B152. Each tree's kind, foot and top (or a log's two ends), turn, height, trunk girth and lean; none in the water, on the cliffs or rock, on the beach, the landing, the way from it up the stream, the logs' chute, the stream or round the shrine's ledge and the falls. Plain arithmetic for the island's worker thread; Islands draws them.
public static class ForestTrees
{
    public enum Kind { Timber, Resin, Windfall, Pine, Spruce, Aspen, Bush, Fern, Sapling }

    public const float RidgeFrom = 0.55f, CliffTop = 60f, AspenStands = 0.68f, SpruceShare = 0.6f, PineShare = 0.65f, AspenShare = 0.8f;
    public const float UnderClear = 1.3f;

    public static bool Low(Kind k) => k == Kind.Bush || k == Kind.Fern || k == Kind.Sapling;

    public static bool Standing(Kind k) => k != Kind.Windfall && !Low(k);

    public const float ValleyReach = 40f, Shortest = 25f, Tallest = 35f;
    public const float Dry = 4f, ShoreClear = 6f, Steepest = 1.2f, MostRock = 0.3f, Sink = 0.3f, WayClear = 3.5f, StreamClear = 3f, LandingClear = 18f, LedgeClear = TallLand.LedgeEased + 2f, FallsClear = 10f, ChuteClear = TallLand.LogEased;
    public const float StreamTo = 14f, StreamEvery = 10f, EdgeTo = 24f;
    public const int FewestLogs = 3, MostLogs = 5;
    public const float HollowAcross = 16f, HollowGrows = 0.18f, WeatherSideTops = 0.86f, StandsAcross = 45f, StandLowest = 0.78f, StandHighest = 1.14f;
    public const float EmergentMost = 1.45f, GapCell = 55f, GapShare = 0.3f, GapSmallest = 6f, GapLargest = 11f;
    public const float LowestTop = StandLowest * (1f - HollowGrows) * WeatherSideTops, HighestTop = StandHighest * (1f + HollowGrows) * EmergentMost;

    public struct Tree
    {
        public Kind kind;
        public Vector3 foot, tip;
        public float turn, height, girth, lean, leanTurn, blown, kept, sunk, broad;
        public Vector2 tilt;
        public bool roofed;

        public Vector2 Local => new Vector2(foot.x, foot.z);
        public Vector3 Middle => (foot + tip) * 0.5f;
        public float Across => girth / Mathf.PI;
    }

    public sealed class Tally
    {
        public int placesTried, groundSamples, drawnSamples, groundSquares, noiseSamples, segmentsMeasured, squaresVisited, treesCompared;
    }

    public static List<Tree> Place(IslandPlan plan) => Place(plan, new Tally());

    public static List<Tree> Place(IslandPlan plan, Tally c) => plan.tall == null ? new List<Tree>() : new ForestLaying(plan, c).All();

    public static List<Tree> Windfalls(IslandPlan plan) => plan == null || plan.tall == null ? new List<Tree>() : new ForestLaying(plan, new Tally()).WindfallsAlone();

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

    internal static Kind Habitat(IslandPlan plan, TallLand t, Vector2 xz, float high, bool valley, float roll, Tally c)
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

    public static bool CanStand(IslandPlan plan, TallLand t, Vector2 xz, List<Vector2> way, out float h, out float slope) => CanStand(plan, t, xz, way, out h, out slope, new Tally());

    internal static bool CanStand(IslandPlan plan, TallLand t, Vector2 xz, List<Vector2> way, out float h, out float slope, Tally c)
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

    internal static float FromPolyline(Vector2 xz, List<Vector2> line, Tally c)
    {
        c.segmentsMeasured += Mathf.Max(0, line.Count - 1);
        return FromPolyline(xz, line);
    }

    internal static float Ground(IslandPlan plan, Vector2 xz, Tally c)
    {
        c.groundSamples++;
        return plan.Height(xz);
    }

    internal static float Ground(IslandPlan plan, Vector2 xz, out float rock, out float ashore, Tally c)
    {
        c.groundSamples++;
        return plan.Shape(xz, out _, out rock, out ashore);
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
}
