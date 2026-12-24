using System.Collections.Generic;
using UnityEngine;

// What the tundra village's plan is made of (TundraVillage): its pads, buildings, lanes, plots, yards, works and clutter, as plain data.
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

public sealed class TundraPad
{
    public readonly string name;
    public readonly TundraPadKind kind;
    public readonly VillageRect rect;
    readonly ISettlementGround ground;
    public readonly float share, sunk;

    public TundraPad(string name, TundraPadKind kind, VillageRect rect, float share, float sunk = 0f, ISettlementGround ground = null)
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
    public readonly VillageRect footprint;
    public readonly float eaves, pitch;
    public readonly TundraRoof roof;
    public readonly TundraCovering covering;
    public readonly TundraWalling walling;
    public readonly int age;
    public readonly TundraState state;
    public readonly bool enteredFromUphill;

    public TundraBuilding(string name, TundraUse use, string pad, string plot, VillageRect footprint, float eaves, TundraRoof roof, float pitch, TundraCovering covering, TundraWalling walling, int age, TundraState state, bool enteredFromUphill = false)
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
        for (int i = 1; i < points.Length; i++) best = Mathf.Min(best, VillageShapes.ToSegment(p, points[i - 1], points[i]));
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
