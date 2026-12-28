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

    public Vector2 Downhill => VillagePadShape.Downhill(ground, rect.centre);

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

    IEnumerable<(Vector2 from, Vector2 to, float high)> Edges(bool cut, float least) => kind == TundraPadKind.Posts ? System.Array.Empty<(Vector2, Vector2, float)>() : VillagePadShape.Edges(ground, rect, Floor, cut, least);

    float Ground(bool lowest) => VillagePadShape.Extreme(ground, rect, lowest);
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

    public float Length => VillageLengths.Length(points);

    public IEnumerable<Vector2> Along(float step) => VillageLengths.Along(points, step);

    public float Distance(Vector2 p) => VillageLengths.Distance(points, p);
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

    public float Area => VillageLengths.Area(boundary);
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
