using System.Collections.Generic;
using UnityEngine;

// The mountain hamlet's plan on the mountain test ground (C145, the user 2026-12-09): plain data the PC draws later, every building on a pad (a footprint and its wanted floor, chosen from the ground) that earthwork (C144) cuts and fills to; the lanes as centre lines with widths, the plots and what bounds them, the buildings (footprint, eaves, roof, use, age, state), the yards, the works (mill, leat, quarry, spoil) and the clutter, each a fixed place, never a seed. Metres on the ground, x east and z north.
public enum MountainUse { House, BankBarn, FieldBarn, Byre, Cottage, Mill, MillerHouse, Bakehouse, SplittingShed, Woodshed, Chapel }

public enum MountainRoof { Gable, LeanTo }

public enum MountainCovering { Slate, Shingle, Turf }

public enum MountainWalling { Rubble, RubbleAndLog, Log }

public enum MountainState { Kept, Worn, Patched, Sagging }

public enum MountainEdge { DryStoneWall, RetainingWall, PostAndRail, Hedge, Wattle, Open, Stream }

public enum MountainWay { Track, MuleTrack, Path, Steps, Footbridge }

public enum MountainSurface { TroddenEarth, Cobbles, Flags, Grass, Spoil, Beds }

public enum MountainPadKind { Building, Yard, Terrace, QuarryFloor }

public enum MountainWorkKind { Leat, Flume, Wheel, Tailrace, Weir, QuarryFace, SpoilHeap, SlateBank, Spring }

public enum MountainStanding { Better, Middling, Poor, Shared }

public enum MountainClutterKind
{
    Woodpile, HayRick, HaySledge, Cart, Barrel, Trough, Midden, SlateStack, WashLine, Bench, Grindstone, Skep, Churns, Logs, ChoppingBlock,
    Millstone, Ladder, WaysideShrine, Gate, Stile, Sacks, Wheelbarrow, Hurdles, DryingRack, Bucket,
}

public readonly struct MountainRect
{
    public readonly Vector2 centre;
    public readonly float length, depth, turn;

    public MountainRect(float x, float z, float length, float depth, float turn)
    {
        centre = new Vector2(x, z);
        this.length = length;
        this.depth = depth;
        this.turn = turn;
    }

    public Vector2 Along => new(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));
    public Vector2 Across => new(-Along.y, Along.x);

    public Vector2[] Corners
    {
        get
        {
            Vector2 a = Along * (length * 0.5f), b = Across * (depth * 0.5f);
            return new[] { centre - a - b, centre + a - b, centre + a + b, centre - a + b };
        }
    }

    public Vector2 Local(Vector2 p)
    {
        var d = p - centre;
        return new Vector2(Vector2.Dot(d, Along), Vector2.Dot(d, Across));
    }

    public bool Holds(Vector2 p, float margin = 0f)
    {
        var l = Local(p);
        return Mathf.Abs(l.x) <= length * 0.5f + margin && Mathf.Abs(l.y) <= depth * 0.5f + margin;
    }

    public IEnumerable<Vector2> Points(float step)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(length / step)), m = Mathf.Max(1, Mathf.CeilToInt(depth / step));
        for (int i = 0; i <= n; i++)
            for (int j = 0; j <= m; j++)
                yield return centre + Along * ((i / (float)n - 0.5f) * length) + Across * ((j / (float)m - 0.5f) * depth);
    }
}

public sealed class MountainPad
{
    public readonly string name;
    public readonly MountainPadKind kind;
    public readonly MountainRect rect;
    readonly ISettlementGround ground;
    public readonly float share;

    public MountainPad(string name, MountainPadKind kind, MountainRect rect, float share, ISettlementGround ground = null)
    {
        this.ground = ground;
        this.name = name;
        this.kind = kind;
        this.rect = rect;
        this.share = share;
    }

    public MountainPad On(ISettlementGround on) => new(name, kind, rect, share, on);

    public float Lowest => Ground(true);
    public float Highest => Ground(false);
    public float Floor => Mathf.Round(Mathf.Lerp(Lowest, Highest, share) * 20f) / 20f;
    public float Cut => Highest - Floor;
    public float Fill => Floor - Lowest;

    public Vector2 Downhill
    {
        get
        {
            Vector2 c = rect.centre;
            float dx = ground.Height(c.x + 2f, c.y) - ground.Height(c.x - 2f, c.y);
            float dz = ground.Height(c.x, c.y + 2f) - ground.Height(c.x, c.y - 2f);
            var d = new Vector2(-dx, -dz);
            return d.sqrMagnitude < 1e-6f ? Vector2.zero : d.normalized;
        }
    }

    public IEnumerable<(Vector2 from, Vector2 to, float high)> Retaining(float least = 0.3f) => Edges(false, least);

    public IEnumerable<(Vector2 from, Vector2 to, float high)> Scars(float least = 0.3f) => Edges(true, least);

    IEnumerable<(Vector2 from, Vector2 to, float high)> Edges(bool cut, float least)
    {
        var c = rect.Corners;
        float floor = Floor;
        for (int k = 0; k < 4; k++)
        {
            Vector2 a = c[k], b = c[(k + 1) % 4];
            float high = 0f, sum = 0f;
            for (int s = 0; s <= 8; s++)
            {
                var p = Vector2.Lerp(a, b, s / 8f);
                float over = ground.Height(p.x, p.y) - floor;
                sum += over;
                high = Mathf.Max(high, cut ? over : -over);
            }
            if ((sum > 0f) == cut && high >= least) yield return (a, b, high);
        }
    }

    float Ground(bool lowest)
    {
        float best = lowest ? float.MaxValue : float.MinValue;
        foreach (var p in rect.Points(1f))
        {
            float h = ground.Height(p.x, p.y);
            best = lowest ? Mathf.Min(best, h) : Mathf.Max(best, h);
        }
        return best;
    }
}

public sealed class MountainBuilding
{
    public readonly string name, pad, plot;
    public readonly MountainUse use;
    public readonly MountainRect footprint;
    public readonly float eaves, pitch;
    public readonly MountainRoof roof;
    public readonly MountainCovering covering;
    public readonly MountainWalling walling;
    public readonly int age;
    public readonly MountainState state;
    public readonly bool enteredFromUphill;

    public MountainBuilding(string name, MountainUse use, string pad, string plot, MountainRect footprint, float eaves, MountainRoof roof, float pitch, MountainCovering covering, MountainWalling walling, int age, MountainState state, bool enteredFromUphill = false)
    {
        this.name = name;
        this.use = use;
        this.pad = pad;
        this.plot = plot;
        this.footprint = footprint;
        this.eaves = eaves;
        this.roof = roof;
        this.pitch = pitch;
        this.covering = covering;
        this.walling = walling;
        this.age = age;
        this.state = state;
        this.enteredFromUphill = enteredFromUphill;
    }

    public float Rise => roof == MountainRoof.Gable ? footprint.depth * 0.5f * Mathf.Tan(pitch * Mathf.Deg2Rad) : footprint.depth * Mathf.Tan(pitch * Mathf.Deg2Rad);
}

public sealed class MountainLane
{
    public readonly string name;
    public readonly MountainWay way;
    public readonly float width;
    public readonly MountainSurface surface;
    public readonly Vector2[] points;

    public MountainLane(string name, MountainWay way, float width, MountainSurface surface, params Vector2[] points)
    {
        this.name = name;
        this.way = way;
        this.width = width;
        this.surface = surface;
        this.points = points;
    }

    public float Length
    {
        get
        {
            float l = 0f;
            for (int i = 1; i < points.Length; i++) l += Vector2.Distance(points[i - 1], points[i]);
            return l;
        }
    }

    public IEnumerable<Vector2> Along(float step)
    {
        for (int i = 1; i < points.Length; i++)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(points[i - 1], points[i]) / step));
            for (int k = i == 1 ? 0 : 1; k <= n; k++) yield return Vector2.Lerp(points[i - 1], points[i], k / (float)n);
        }
    }

    public float Distance(Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 1; i < points.Length; i++) best = Mathf.Min(best, MountainVillage.ToSegment(p, points[i - 1], points[i]));
        return best;
    }
}

public sealed class MountainPlot
{
    public readonly string name;
    public readonly MountainStanding standing;
    public readonly Vector2[] boundary;
    public readonly MountainEdge[] edges;

    public MountainPlot(string name, MountainStanding standing, Vector2[] boundary, MountainEdge[] edges)
    {
        this.name = name;
        this.standing = standing;
        this.boundary = boundary;
        this.edges = edges;
    }

    public bool Holds(Vector2 p) => MountainVillage.Inside(boundary, p);

    public float Area
    {
        get
        {
            float a = 0f;
            for (int i = 0; i < boundary.Length; i++)
            {
                Vector2 p = boundary[i], q = boundary[(i + 1) % boundary.Length];
                a += p.x * q.y - q.x * p.y;
            }
            return Mathf.Abs(a) * 0.5f;
        }
    }
}

public sealed class MountainYard
{
    public readonly string name, plot;
    public readonly MountainSurface surface;
    public readonly Vector2[] boundary;

    public MountainYard(string name, string plot, MountainSurface surface, params Vector2[] boundary)
    {
        this.name = name;
        this.plot = plot;
        this.surface = surface;
        this.boundary = boundary;
    }
}

public sealed class MountainWork
{
    public readonly string name;
    public readonly MountainWorkKind kind;
    public readonly float size;
    public readonly Vector2[] points;

    public MountainWork(string name, MountainWorkKind kind, float size, params Vector2[] points)
    {
        this.name = name;
        this.kind = kind;
        this.size = size;
        this.points = points;
    }
}

public readonly struct MountainClutter
{
    public readonly MountainClutterKind kind;
    public readonly Vector2 at;
    public readonly float turn;

    public MountainClutter(MountainClutterKind kind, float x, float z, float turn = 0f)
    {
        this.kind = kind;
        at = new Vector2(x, z);
        this.turn = turn;
    }
}

public static partial class MountainVillage
{
    public const float West = 296f, East = 440f, South = 484f, North = 640f;

    public static MountainPad[] PadsOn(ISettlementGround ground) => System.Array.ConvertAll(PadPlan, p => p.On(ground));

    public static MountainPad Pad(IReadOnlyList<MountainPad> pads, string name)
    {
        foreach (var p in pads)
            if (p.name == name) return p;
        return null;
    }

    public static MountainPlot Plot(string name)
    {
        foreach (var p in Plots)
            if (p.name == name) return p;
        return null;
    }

    public static float Grade(ISettlementGround ground, MountainLane lane, float run = 8f) => Steepest(ground, lane, run).grade;

    public static (float grade, Vector2 at) Steepest(ISettlementGround ground, MountainLane lane, float run = 8f)
    {
        var pts = new List<Vector2>(lane.Along(run));
        float most = 0f;
        var at = pts[0];
        for (int i = 1; i < pts.Count; i++)
        {
            float d = Vector2.Distance(pts[i - 1], pts[i]);
            if (d < 0.5f) continue;
            float g = Mathf.Abs(Smoothed(ground, pts[i]) - Smoothed(ground, pts[i - 1])) / d;
            if (g <= most) continue;
            most = g;
            at = (pts[i - 1] + pts[i]) * 0.5f;
        }
        return (most, at);
    }

    public static float Smoothed(ISettlementGround ground, Vector2 p)
    {
        float sum = 0f;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++) sum += ground.Height(p.x + i * 1.5f, p.y + j * 1.5f);
        return sum / 9f;
    }

    public static float ToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    public static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) inside = !inside;
        }
        return inside;
    }

    public static bool Overlap(MountainRect a, MountainRect b, float gap = 0f)
    {
        foreach (var axis in new[] { a.Along, a.Across, b.Along, b.Across })
        {
            float amin = float.MaxValue, amax = float.MinValue, bmin = float.MaxValue, bmax = float.MinValue;
            foreach (var c in a.Corners)
            {
                float d = Vector2.Dot(c, axis);
                amin = Mathf.Min(amin, d);
                amax = Mathf.Max(amax, d);
            }
            foreach (var c in b.Corners)
            {
                float d = Vector2.Dot(c, axis);
                bmin = Mathf.Min(bmin, d);
                bmax = Mathf.Max(bmax, d);
            }
            if (amax + gap <= bmin || bmax + gap <= amin) return false;
        }
        return true;
    }

    static Vector2 P(float x, float z) => new(x, z);

    public const string Key = "mountain-village";

    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(PadsOn(ground));

    public static SettlementPlan Settlement(IReadOnlyList<MountainPad> pads)
    {
        var v = new SettlementPlan(Key);
        foreach (var pad in pads) v.pads.Add(new EarthPad(pad.rect.centre, pad.rect.length, pad.rect.depth, -pad.rect.turn, pad.Floor, 0.6f));
        int n = 0;
        foreach (var b in Buildings)
        {
            n++;
            var pad = Pad(pads, b.pad);
            var down = pad.Downhill;
            var r = b.footprint;
            bool endOn = Mathf.Abs(Vector2.Dot(down, r.Along)) > Mathf.Abs(Vector2.Dot(down, r.Across));
            var front = endOn ? r.Along * Mathf.Sign(Vector2.Dot(down, r.Along) + 1e-4f) : r.Across * Mathf.Sign(Vector2.Dot(down, r.Across) + 1e-4f);
            if (b.enteredFromUphill) front = -front;
            float wide = endOn ? r.depth : r.length, deep = endOn ? r.length : r.depth;
            var walling = b.walling == MountainWalling.RubbleAndLog ? VillageWalling.RubbleAndLog : (VillageWalling?)null;
            string wall = b.walling == MountainWalling.Log || b.use is MountainUse.Woodshed or MountainUse.SplittingShed or MountainUse.FieldBarn ? CityLooks.Log : CityLooks.Rubble;
            v.buildings.Add(new SettlementBuilding(r.centre, front, wide, deep, pad.Floor, b.eaves, b.Rise, wall, RoofOf(b.covering), b.roof == MountainRoof.LeanTo, Lived(b.use), 9007 + n * 41, HouseholdOf(b), walling));
        }
        foreach (var plot in Plots)
            for (int i = 0; i < plot.boundary.Length && i < plot.edges.Length; i++)
            {
                var kind = plot.edges[i];
                if (kind is MountainEdge.Open or MountainEdge.Stream or MountainEdge.RetainingWall) continue;
                var line = new[] { plot.boundary[i], plot.boundary[(i + 1) % plot.boundary.Length] };
                v.bounds.Add((line, kind switch
                {
                    MountainEdge.DryStoneWall => VillageBound.DryStone,
                    MountainEdge.Hedge => VillageBound.HedgeBank,
                    MountainEdge.PostAndRail => VillageBound.Rails,
                    _ => VillageBound.Wattle,
                }));
            }
        foreach (var lane in Lanes) v.ways.Add((lane.points, lane.width * 0.5f));
        foreach (var w in Works)
            if (w.kind == MountainWorkKind.SpoilHeap) v.heaps.Add((w.points, w.size));
        foreach (var c in Clutter)
        {
            if (c.kind == MountainClutterKind.DryingRack) v.racks.Add((c.at - Facing(c.turn) * 1.5f, c.at + Facing(c.turn) * 1.5f));
            else v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.turn));
        }
        return v.JoinEaves().Gated();
    }

    static SettlementHousehold HouseholdOf(MountainBuilding b)
    {
        var (lived, trade, standing) = b.use switch
        {
            MountainUse.House => (true, CottageTrade.Farmer, Standing.Middle),
            MountainUse.Cottage => (true, CottageTrade.Quarrier, Standing.Low),
            MountainUse.MillerHouse => (true, CottageTrade.Miller, Standing.Middle),
            _ => (false, CottageTrade.Quarrier, Standing.Low),
        };
        return new SettlementHousehold(b.use.ToString(), b.name, lived, trade, standing);
    }

    static Vector2 Facing(float turn) => new(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));

    static string RoofOf(MountainCovering covering) => covering switch
    {
        MountainCovering.Slate => CityLooks.Slate,
        MountainCovering.Turf => CityLooks.Turf,
        _ => CityLooks.WornPlank,
    };

    static bool Lived(MountainUse use) => use is MountainUse.House or MountainUse.Cottage or MountainUse.MillerHouse or MountainUse.Bakehouse;
}
