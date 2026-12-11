using System.Collections.Generic;
using UnityEngine;

// The tundra herders' and sealers' village on the tundra test ground (C145, the user 2026-12-10): plain data the PC draws later, every building on a pad (a footprint and its wanted floor, chosen from the ground) that earthwork (C144) cuts and fills to; the lanes as centre lines with widths, the plots and what bounds them, the buildings (footprint, eaves, roof, use, age, state), the yards, the works (corral, racks, landing, peat bank, midden, spring) and the clutter, each a fixed place, never a seed. Metres on the ground, x east and z north.
public enum TundraUse { House, Cottage, Store, FishShed, Smokehouse, Shelter }

public enum TundraRoof { Gable, LeanTo }

public enum TundraCovering { Turf, Plank, Hide }

public enum TundraWalling { Turf, TurfOnStone, Plank, Driftwood }

public enum TundraState { Kept, Worn, Patched, Sagging }

public enum TundraEdge { TurfDyke, StoneWall, Driftwood, Open, Water }

public enum TundraWay { Track, Path, Shore, Steps }

public enum TundraSurface { WornMoss, Gravel, Shingle, TroddenEarth, Flags }

public enum TundraPadKind { Building, Posts }

public enum TundraWorkKind { Corral, Midden, PeatBank, PeatStack, Spring, Landing, DryingRack, SkinFrame, MeatCache, Hearth }

public enum TundraStanding { Better, Middling, Poor, Shared }

public enum TundraClutterKind
{
    PeatStack, Driftwood, Sledge, Antlers, Barrel, Bucket, Tub, Basket, NetHeap, Oars, Harpoons, SkinFrame, DryingRack, Bench, ChoppingBlock,
    Stones, Bones, Pot, Trough, Hurdles, Kayak, Boat, UpturnedBoat, Ladder, Logs,
}

public readonly struct TundraRect
{
    public readonly Vector2 centre;
    public readonly float length, depth, turn;

    public TundraRect(float x, float z, float length, float depth, float turn)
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

public sealed class TundraPad
{
    public readonly string name;
    public readonly TundraPadKind kind;
    public readonly TundraRect rect;
    readonly ISettlementGround ground;
    public readonly float share, sunk;

    public TundraPad(string name, TundraPadKind kind, TundraRect rect, float share, float sunk = 0f, ISettlementGround ground = null)
    {
        this.ground = ground;
        this.name = name;
        this.kind = kind;
        this.rect = rect;
        this.share = share;
        this.sunk = sunk;
    }

    public TundraPad On(ISettlementGround on) => new(name, kind, rect, share, sunk, on);

    public float Lowest => Ground(true);
    public float Highest => Ground(false);
    public float Floor => Mathf.Round((Mathf.Lerp(Lowest, Highest, share) - sunk) * 20f) / 20f;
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

    public Vector2 Front
    {
        get
        {
            var back = Vector2.zero;
            foreach (var (a, b, high) in Scars()) back += ((a + b) * 0.5f - rect.centre).normalized * high * Vector2.Distance(a, b);
            return back.sqrMagnitude < 1e-6f ? Downhill : -back.normalized;
        }
    }

    public IEnumerable<(Vector2 from, Vector2 to, float high)> Retaining(float least = 0.3f) => Edges(false, least);

    public IEnumerable<(Vector2 from, Vector2 to, float high)> Scars(float least = 0.3f) => Edges(true, least);

    IEnumerable<(Vector2 from, Vector2 to, float high)> Edges(bool cut, float least)
    {
        if (kind == TundraPadKind.Posts) yield break;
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

public sealed class TundraBuilding
{
    public readonly string name, pad, plot;
    public readonly TundraUse use;
    public readonly TundraRect footprint;
    public readonly float eaves, pitch;
    public readonly TundraRoof roof;
    public readonly TundraCovering covering;
    public readonly TundraWalling walling;
    public readonly int age;
    public readonly TundraState state;
    public readonly bool enteredFromUphill;

    public TundraBuilding(string name, TundraUse use, string pad, string plot, TundraRect footprint, float eaves, TundraRoof roof, float pitch, TundraCovering covering, TundraWalling walling, int age, TundraState state, bool enteredFromUphill = false)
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

    public float Rise => roof == TundraRoof.Gable ? footprint.depth * 0.5f * Mathf.Tan(pitch * Mathf.Deg2Rad) : footprint.depth * Mathf.Tan(pitch * Mathf.Deg2Rad);
}

public sealed class TundraLane
{
    public readonly string name;
    public readonly TundraWay way;
    public readonly float width;
    public readonly TundraSurface surface;
    public readonly Vector2[] points;

    public TundraLane(string name, TundraWay way, float width, TundraSurface surface, params Vector2[] points)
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
        for (int i = 1; i < points.Length; i++) best = Mathf.Min(best, TundraVillage.ToSegment(p, points[i - 1], points[i]));
        return best;
    }
}

public sealed class TundraPlot
{
    public readonly string name;
    public readonly TundraStanding standing;
    public readonly Vector2[] boundary;
    public readonly TundraEdge[] edges;

    public TundraPlot(string name, TundraStanding standing, Vector2[] boundary, TundraEdge[] edges)
    {
        this.name = name;
        this.standing = standing;
        this.boundary = boundary;
        this.edges = edges;
    }

    public bool Holds(Vector2 p) => TundraVillage.Inside(boundary, p);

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

public sealed class TundraYard
{
    public readonly string name, plot;
    public readonly TundraSurface surface;
    public readonly Vector2[] boundary;

    public TundraYard(string name, string plot, TundraSurface surface, params Vector2[] boundary)
    {
        this.name = name;
        this.plot = plot;
        this.surface = surface;
        this.boundary = boundary;
    }
}

public sealed class TundraWork
{
    public readonly string name;
    public readonly TundraWorkKind kind;
    public readonly float size;
    public readonly Vector2[] points;

    public TundraWork(string name, TundraWorkKind kind, float size, params Vector2[] points)
    {
        this.name = name;
        this.kind = kind;
        this.size = size;
        this.points = points;
    }
}

public readonly struct TundraClutter
{
    public readonly TundraClutterKind kind;
    public readonly Vector2 at;
    public readonly float turn;

    public TundraClutter(TundraClutterKind kind, float x, float z, float turn = 0f)
    {
        this.kind = kind;
        at = new Vector2(x, z);
        this.turn = turn;
    }
}

public static partial class TundraVillage
{
    public const float West = 70f, East = 250f, South = 120f, North = 270f;
    public const string CorralPlot = "corral";

    public static TundraPad[] PadsOn(ISettlementGround ground) => System.Array.ConvertAll(PadPlan, p => p.On(ground));

    public static TundraPad Pad(IReadOnlyList<TundraPad> pads, string name)
    {
        foreach (var p in pads)
            if (p.name == name) return p;
        return null;
    }

    public static TundraWork Work(string name)
    {
        foreach (var w in Works)
            if (w.name == name) return w;
        return null;
    }

    public static TundraPlot Plot(string name)
    {
        foreach (var p in Plots)
            if (p.name == name) return p;
        return null;
    }

    public static float Grade(ISettlementGround ground, TundraLane lane, float run = 8f) => Steepest(ground, lane, run).grade;

    public static (float grade, Vector2 at) Steepest(ISettlementGround ground, TundraLane lane, float run = 8f)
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

    public static bool Overlap(TundraRect a, TundraRect b, float gap = 0f)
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

    public static bool Wet(ISettlementGround ground, Vector2 p) => ground.Wet(p.x, p.y);

    static Vector2 P(float x, float z) => new(x, z);

    public const string Key = "tundra-village";

    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(PadsOn(ground));

    public static SettlementPlan Settlement(IReadOnlyList<TundraPad> pads)
    {
        var v = new SettlementPlan(Key);
        foreach (var pad in pads)
            if (pad.kind != TundraPadKind.Posts) v.pads.Add(new EarthPad(pad.rect.centre, pad.rect.length, pad.rect.depth, -pad.rect.turn, pad.Floor, 0.6f));
        int n = 0;
        foreach (var b in Buildings)
        {
            n++;
            var pad = Pad(pads, b.pad);
            var down = pad.Front;
            if (down.sqrMagnitude < 1e-6f) down = Vector2.down;
            var r = b.footprint;
            bool endOn = Mathf.Abs(Vector2.Dot(down, r.Along)) > Mathf.Abs(Vector2.Dot(down, r.Across));
            var front = endOn ? r.Along * Mathf.Sign(Vector2.Dot(down, r.Along) + 1e-4f) : r.Across * Mathf.Sign(Vector2.Dot(down, r.Across) + 1e-4f);
            if (b.enteredFromUphill) front = -front;
            float wide = endOn ? r.depth : r.length, deep = endOn ? r.length : r.depth;
            v.buildings.Add(new SettlementBuilding(r.centre, front, wide, deep, pad.Floor, b.eaves, b.Rise, WallOf(b.walling), RoofOf(b.covering), b.roof == TundraRoof.LeanTo, Lived(b.use), 11003 + n * 37, HouseholdOf(b), WallingOf(b.walling)));
        }
        foreach (var plot in Plots)
        {
            if (plot.name == CorralPlot) continue;
            for (int i = 0; i < plot.boundary.Length && i < plot.edges.Length; i++)
            {
                var kind = plot.edges[i];
                if (kind is TundraEdge.Open or TundraEdge.Water) continue;
                var line = new[] { plot.boundary[i], plot.boundary[(i + 1) % plot.boundary.Length] };
                v.bounds.Add((line, BoundOf(kind)));
            }
        }
        foreach (var lane in Lanes) v.ways.Add((lane.points, lane.width * 0.5f));
        foreach (var w in Works)
            switch (w.kind)
            {
                case TundraWorkKind.Corral:
                    for (int i = 1; i < w.points.Length; i++) v.bounds.Add((new[] { w.points[i - 1], w.points[i] }, VillageBound.DryStone));
                    break;
                case TundraWorkKind.DryingRack:
                case TundraWorkKind.SkinFrame:
                    v.racks.Add((w.points[0], w.points[^1]));
                    break;
                case TundraWorkKind.Midden:
                    v.heaps.Add((w.points, w.size));
                    break;
                case TundraWorkKind.PeatStack:
                    v.things.Add((QuarterThing.Woodpile, w.points[0], 0f));
                    break;
                case TundraWorkKind.MeatCache:
                case TundraWorkKind.Hearth:
                    v.things.Add((QuarterThing.Crate, w.points[0], 0f));
                    break;
            }
        foreach (var c in Clutter)
            switch (c.kind)
            {
                case TundraClutterKind.Boat:
                case TundraClutterKind.Kayak:
                case TundraClutterKind.UpturnedBoat:
                    v.boats.Add((c.at, c.turn, c.kind != TundraClutterKind.Boat));
                    break;
                case TundraClutterKind.DryingRack:
                case TundraClutterKind.SkinFrame:
                    v.racks.Add((c.at - Facing(c.turn) * 0.8f, c.at + Facing(c.turn) * 0.8f));
                    break;
                case TundraClutterKind.PeatStack:
                    v.things.Add((QuarterThing.Woodpile, c.at, c.turn));
                    break;
                default:
                    v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.turn));
                    break;
            }
        return v.JoinEaves().Gated();
    }

    static SettlementHousehold HouseholdOf(TundraBuilding b)
    {
        var (lived, trade, standing) = b.use switch
        {
            TundraUse.House => (true, CottageTrade.Farmer, Plot(b.plot).standing == TundraStanding.Better ? Standing.Middle : Standing.Low),
            TundraUse.Cottage => (true, CottageTrade.Fisher, Standing.Low),
            _ => (false, CottageTrade.Fisher, Standing.Low),
        };
        return new SettlementHousehold(b.use.ToString(), b.name, lived, trade, standing);
    }

    static Vector2 Facing(float turn) => new(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));

    static string WallOf(TundraWalling w) => w switch
    {
        TundraWalling.Turf => CityLooks.Turf,
        TundraWalling.TurfOnStone => CityLooks.Rubble,
        _ => CityLooks.WornPlank,
    };

    static VillageWalling WallingOf(TundraWalling w) => w is TundraWalling.Plank or TundraWalling.Driftwood ? VillageWalling.Plank : VillageWalling.Rubble;

    static string RoofOf(TundraCovering covering) => covering switch
    {
        TundraCovering.Turf => CityLooks.Turf,
        TundraCovering.Hide => CityLooks.Cloth,
        _ => CityLooks.WornPlank,
    };

    static VillageBound BoundOf(TundraEdge e) => e switch
    {
        TundraEdge.StoneWall => VillageBound.DryStone,
        TundraEdge.TurfDyke => VillageBound.HedgeBank,
        _ => VillageBound.Paling,
    };

    static bool Lived(TundraUse use) => use is TundraUse.House or TundraUse.Cottage;
}
