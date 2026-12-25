using System.Collections.Generic;
using UnityEngine;

// The words of the fjord's village plan (C145): its lanes as centre lines with widths, its pads (a footprint and the floor wanted on it, with the cut and fill the ground asks of earthwork), its buildings, plots and their bounds, yards, works and clutter points, every place in the fjord ground's metres (x east, z north).
public enum FjordUse { Cottage, House, BoatShed, FishStore, Smokehouse, Byre, HayBarn, Store, Privy, Garden }

public enum FjordRoof { Turf, Thatch, Slate, Lean }

public enum FjordState { Sound, Worn, Mended, Sagging }

public enum FjordWay { Lane, Alley, Path, Track }

public enum FjordSurface { TroddenEarth, Shingle, Grass, Stone }

public enum FjordBound { None, DryStoneWall, RetainingWall, WattleFence, PalingFence, Hedge }

public enum FjordWorkKind { Slipway, NetRack, FishRack, HayRack, Landing, Midden, BoatStand }

public enum FjordClutterKind { Woodpile, Barrel, UpturnedBoat, Cart, CreelStack, NetHeap, OarStack, WashingLine, Bench, ChoppingBlock, WaterButt, StonePile, Trestle, Bucket, Anchor, Ladder }

public readonly struct FjordLane
{
    public readonly string name;
    public readonly FjordWay way;
    public readonly FjordSurface surface;
    public readonly Vector2[] line;
    public readonly float width;

    public FjordLane(string name, FjordWay way, FjordSurface surface, float width, params Vector2[] line)
    {
        this.name = name;
        this.way = way;
        this.surface = surface;
        this.width = width;
        this.line = line;
    }

    public float Length
    {
        get
        {
            float l = 0f;
            for (int i = 1; i < line.Length; i++) l += Vector2.Distance(line[i - 1], line[i]);
            return l;
        }
    }
}

public readonly struct FjordPad
{
    public readonly Vector2 centre;
    public readonly Vector2 size;
    public readonly float turn, floor, cut, fill, low, high;
    public readonly Vector2 downhill;

    public FjordPad(Vector2 centre, Vector2 size, float turn, float floor, float cut, float fill, float low, float high, Vector2 downhill)
    {
        this.centre = centre;
        this.size = size;
        this.turn = turn;
        this.floor = floor;
        this.cut = cut;
        this.fill = fill;
        this.low = low;
        this.high = high;
        this.downhill = downhill;
    }

    public Vector2 Along => new(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));
    public Vector2 Across => new(-Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));

    public Vector2[] Corners
    {
        get
        {
            Vector2 a = Along * (size.x * 0.5f), b = Across * (size.y * 0.5f);
            return new[] { centre - a - b, centre + a - b, centre + a + b, centre - a + b };
        }
    }

    public bool Holds(Vector2 p, float margin = 0f)
    {
        var d = p - centre;
        return Mathf.Abs(Vector2.Dot(d, Along)) <= size.x * 0.5f + margin && Mathf.Abs(Vector2.Dot(d, Across)) <= size.y * 0.5f + margin;
    }

    public bool Scarred => cut >= FjordVillage.EarthworkFrom;
    public bool Walled => fill >= FjordVillage.EarthworkFrom;
}

public readonly struct FjordBuilding
{
    public readonly string name;
    public readonly FjordUse use;
    public readonly FjordPad pad;
    public readonly float eaves, pitch;
    public readonly FjordRoof roof;
    public readonly int floors, age;
    public readonly FjordState state;
    public readonly Vector2 door;

    public FjordBuilding(string name, FjordUse use, FjordPad pad, float eaves, FjordRoof roof, float pitch, int floors, int age, FjordState state, Vector2 door)
    {
        this.name = name;
        this.use = use;
        this.pad = pad;
        this.eaves = eaves;
        this.roof = roof;
        this.pitch = pitch;
        this.floors = floors;
        this.age = age;
        this.state = state;
        this.door = door;
    }

    public bool Poor => use == FjordUse.Cottage;
}

public readonly struct FjordPlot
{
    public readonly string name;
    public readonly string owner;
    public readonly FjordUse use;
    public readonly Vector2[] edge;
    public readonly FjordBound[] bounds;

    public FjordPlot(string name, string owner, FjordUse use, Vector2[] edge, FjordBound[] bounds)
    {
        this.name = name;
        this.owner = owner;
        this.use = use;
        this.edge = edge;
        this.bounds = bounds;
    }

    public float Area
    {
        get
        {
            float a = 0f;
            for (int i = 0; i < edge.Length; i++)
            {
                var p = edge[i];
                var q = edge[(i + 1) % edge.Length];
                a += p.x * q.y - q.x * p.y;
            }
            return Mathf.Abs(a) * 0.5f;
        }
    }

    public bool Holds(Vector2 p) => FjordVillage.Inside(edge, p);
}

public readonly struct FjordYard
{
    public readonly string name;
    public readonly FjordSurface surface;
    public readonly Vector2[] edge;

    public FjordYard(string name, FjordSurface surface, params Vector2[] edge)
    {
        this.name = name;
        this.surface = surface;
        this.edge = edge;
    }
}

public readonly struct FjordWork
{
    public readonly string name;
    public readonly FjordWorkKind kind;
    public readonly Vector2 from, to;
    public readonly float width, high;

    public FjordWork(string name, FjordWorkKind kind, Vector2 from, Vector2 to, float width, float high)
    {
        this.name = name;
        this.kind = kind;
        this.from = from;
        this.to = to;
        this.width = width;
        this.high = high;
    }

    public float Length => Vector2.Distance(from, to);
}

public readonly struct FjordClutter
{
    public readonly FjordClutterKind kind;
    public readonly Vector2 at;
    public readonly float turn;
    public readonly string by;

    public FjordClutter(FjordClutterKind kind, Vector2 at, float turn, string by)
    {
        this.kind = kind;
        this.at = at;
        this.turn = turn;
        this.by = by;
    }
}

public sealed class FjordVillagePlan
{
    public readonly ISettlementGround ground;

    public FjordVillagePlan(ISettlementGround ground) => this.ground = ground;

    public readonly List<FjordLane> lanes = new();
    public readonly List<FjordBuilding> buildings = new();
    public readonly List<FjordPad> terraces = new();
    public readonly List<FjordPlot> plots = new();
    public readonly List<FjordYard> yards = new();
    public readonly List<FjordWork> works = new();
    public readonly List<FjordClutter> clutter = new();

    public IEnumerable<FjordPad> Pads
    {
        get
        {
            foreach (var b in buildings) yield return b.pad;
            foreach (var t in terraces) yield return t;
        }
    }
}
