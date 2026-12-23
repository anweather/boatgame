using System.Collections.Generic;
using UnityEngine;

// The words of the fjord town's plan (C152): its buildings each on a pad with a use, a quarter, a household and a trade; its ways as centre lines, the wharf's quay among them; its plots and free walls with their bounds, and the openings a way may pass a bound by; its works and earthworks; every place in the fjord ground's metres (x east, z north), beside the fjord village's plan, which it leaves as it is.
public enum FjordTownUse { WharfStore, WharfHouse, FireHouse, TownHouse, MerchantHouse, Inn, CustomsHouse, Bakery, Church, Rectory, School, Loft, Barn, Byre, Woodshed, Boathouse, Cottage, FarmHouse, Smithy, Smokehouse, TarHouse, Mill, Sawmill, MillHouse }

public enum FjordTownQuarter { Wharf, Market, Street, Church, Shore, Scree, Farms, Mill }

public enum FjordTownRoof { Turf, Slate, Board }

public enum FjordTownPaint { Tar, Red, Ochre, White, Bare }

public enum FjordTownWayKind { Quay, Street, Lane, Passage, Path, Steps, Track, Bridge }

public enum FjordTownBoundKind { None, DryStoneWall, RetainingWall, PicketFence, RoundpoleFence }

public enum FjordTownOpeningKind { Gap, Gate, Stile, Steps }

public enum FjordTownPlotKind { Yard, Garden, Churchyard, Field, Terrace, Square }

public enum FjordTownWorkKind { Crane, FishRack, NetRack, HayRack, MillRace, Landing, Well, Slipway }

public enum FjordTownEarthKind { Cut, Fill, Terrace, Quay }

public readonly struct FjordTownBuilding
{
    public readonly string name;
    public readonly FjordTownUse use;
    public readonly FjordTownQuarter quarter;
    public readonly FjordPad pad;
    public readonly float eaves, pitch, porch;
    public readonly FjordTownRoof roof;
    public readonly FjordTownPaint paint;
    public readonly int floors, households, people, age;
    public readonly string household, trade;
    public readonly Vector2 door, outward;

    public FjordTownBuilding(string name, FjordTownUse use, FjordTownQuarter quarter, FjordPad pad, float eaves, FjordTownRoof roof, float pitch, FjordTownPaint paint, int floors, int age, string household, string trade, int households, int people, Vector2 door, Vector2 outward, float porch = 0f)
    {
        this.name = name;
        this.use = use;
        this.quarter = quarter;
        this.pad = pad;
        this.eaves = eaves;
        this.roof = roof;
        this.pitch = pitch;
        this.paint = paint;
        this.floors = floors;
        this.age = age;
        this.household = household;
        this.trade = trade;
        this.households = households;
        this.people = people;
        this.door = door;
        this.outward = outward;
        this.porch = porch;
    }

    public FjordTownBuilding Doored(Vector2 at) => new(name, use, quarter, pad, eaves, roof, pitch, paint, floors, age, household, trade, households, people, at, outward, porch);

    public float Ridge => eaves + Mathf.Tan(pitch * Mathf.Deg2Rad) * Mathf.Min(pad.size.x, pad.size.y) * 0.5f;

    public bool Home => households > 0;

    public Vector2 Side => new(-outward.y, outward.x);

    public float HalfDeep => Mathf.Abs(Vector2.Dot(outward, pad.Along)) > 0.7f ? pad.size.x * 0.5f : pad.size.y * 0.5f;

    public float HalfWide => Mathf.Abs(Vector2.Dot(outward, pad.Along)) > 0.7f ? pad.size.y * 0.5f : pad.size.x * 0.5f;

    public Vector2 Front => pad.centre + outward * HalfDeep;

    public float DoorOff => Vector2.Dot(door - pad.centre, Side);
}

public readonly struct FjordTownWay
{
    public readonly string name;
    public readonly FjordTownWayKind kind;
    public readonly float width;
    public readonly Vector2[] line;

    public FjordTownWay(string name, FjordTownWayKind kind, float width, params Vector2[] line)
    {
        this.name = name;
        this.kind = kind;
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

public readonly struct FjordTownPlot
{
    public readonly string name, owner;
    public readonly FjordTownPlotKind kind;
    public readonly Vector2[] edge;
    public readonly FjordTownBoundKind[] bounds;
    public readonly float floor;

    public FjordTownPlot(string name, string owner, FjordTownPlotKind kind, Vector2[] edge, FjordTownBoundKind[] bounds, float floor = float.NaN)
    {
        this.name = name;
        this.owner = owner;
        this.kind = kind;
        this.edge = edge;
        this.bounds = bounds;
        this.floor = floor;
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

public readonly struct FjordTownWall
{
    public readonly string name;
    public readonly FjordTownBoundKind kind;
    public readonly Vector2[] line;
    public readonly float high, top;

    public FjordTownWall(string name, FjordTownBoundKind kind, float high, float top, params Vector2[] line)
    {
        this.name = name;
        this.kind = kind;
        this.high = high;
        this.top = top;
        this.line = line;
    }
}

public readonly struct FjordTownBound
{
    public readonly string of;
    public readonly FjordTownBoundKind kind;
    public readonly Vector2 a, b;

    public FjordTownBound(string of, FjordTownBoundKind kind, Vector2 a, Vector2 b)
    {
        this.of = of;
        this.kind = kind;
        this.a = a;
        this.b = b;
    }
}

public readonly struct FjordTownOpening
{
    public readonly FjordTownOpeningKind kind;
    public readonly string of, by;
    public readonly Vector2 at;
    public readonly float width;

    public FjordTownOpening(FjordTownOpeningKind kind, string of, string by, Vector2 at, float width)
    {
        this.kind = kind;
        this.of = of;
        this.by = by;
        this.at = at;
        this.width = width;
    }
}

public readonly struct FjordTownWork
{
    public readonly string name;
    public readonly FjordTownWorkKind kind;
    public readonly Vector2 from, to;
    public readonly float width, high;

    public FjordTownWork(string name, FjordTownWorkKind kind, Vector2 from, Vector2 to, float width, float high)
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

public readonly struct FjordTownEarth
{
    public readonly string name;
    public readonly FjordTownEarthKind kind;
    public readonly Vector2[] edge;
    public readonly float floor, cut, fill;

    public FjordTownEarth(string name, FjordTownEarthKind kind, Vector2[] edge, float floor, float cut, float fill)
    {
        this.name = name;
        this.kind = kind;
        this.edge = edge;
        this.floor = floor;
        this.cut = cut;
        this.fill = fill;
    }
}

public sealed class FjordTownPlan
{
    public readonly ISettlementGround ground;
    public readonly FjordVillagePlan village;

    public FjordTownPlan(FjordVillagePlan village)
    {
        this.village = village;
        ground = village.ground;
    }

    public readonly List<FjordTownBuilding> buildings = new();
    public readonly List<FjordTownWay> ways = new();
    public readonly List<FjordTownPlot> plots = new();
    public readonly List<FjordTownWall> walls = new();
    public readonly List<FjordTownOpening> openings = new();
    public readonly List<FjordTownWork> works = new();
    public readonly List<FjordTownEarth> earth = new();

    public int People
    {
        get
        {
            int n = 0;
            foreach (var b in buildings) n += b.people;
            return n;
        }
    }

    public int Households
    {
        get
        {
            int n = 0;
            foreach (var b in buildings) n += b.households;
            return n;
        }
    }

    public IEnumerable<FjordTownBound> Bounds
    {
        get
        {
            foreach (var p in plots)
                for (int i = 0; i < p.edge.Length; i++)
                    if (p.bounds[i] != FjordTownBoundKind.None) yield return new FjordTownBound(p.name, p.bounds[i], p.edge[i], p.edge[(i + 1) % p.edge.Length]);
            foreach (var w in walls)
                for (int i = 1; i < w.line.Length; i++) yield return new FjordTownBound(w.name, w.kind, w.line[i - 1], w.line[i]);
        }
    }
}
