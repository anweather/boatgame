using System.Collections.Generic;
using UnityEngine;

// What the mountain hamlet's plan is made of (MountainVillage): its pads, buildings, lanes, plots, yards, works and clutter, as plain data.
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

public sealed class MountainPad
{
    public readonly string name;
    public readonly MountainPadKind kind;
    public readonly VillageRect rect;
    readonly ISettlementGround ground;
    public readonly float share;

    public MountainPad(string name, MountainPadKind kind, VillageRect rect, float share, ISettlementGround ground = null)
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
    public readonly VillageRect footprint;
    public readonly float eaves, pitch;
    public readonly MountainRoof roof;
    public readonly MountainCovering covering;
    public readonly MountainWalling walling;
    public readonly int age;
    public readonly MountainState state;
    public readonly bool enteredFromUphill;

    public MountainBuilding(string name, MountainUse use, string pad, string plot, VillageRect footprint, float eaves, MountainRoof roof, float pitch, MountainCovering covering, MountainWalling walling, int age, MountainState state, bool enteredFromUphill = false)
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
        for (int i = 1; i < points.Length; i++) best = Mathf.Min(best, VillageShapes.ToSegment(p, points[i - 1], points[i]));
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

    public bool Holds(Vector2 p) => VillageShapes.Inside(boundary, p);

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
