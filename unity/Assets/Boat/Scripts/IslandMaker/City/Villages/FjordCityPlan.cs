using System.Collections.Generic;
using UnityEngine;

// The words of the fjord city's plan (C152): its buildings each on a pad with a use, a quarter, a household and a trade; its ways as centre lines, the wharf's quay among them; its plots and free walls with their bounds, and the openings a way may pass a bound by; its works and earthworks; every place in the fjord ground's metres (x east, z north), beside the fjord village's plan, which it leaves as it is.
public enum FjordCityUse { WharfStore, WharfHouse, FireHouse, TownHouse, MerchantHouse, Inn, CustomsHouse, Bakery, Church, Rectory, School, Loft, Barn, Byre, Woodshed, Boathouse, Cottage, FarmHouse, Smithy, Smokehouse, TarHouse, Mill, Sawmill, MillHouse }

public enum FjordCityQuarter { Wharf, Market, Street, Church, Shore, Scree, Farms, Mill }

public enum FjordCityRoof { Turf, Slate, Board }

public enum FjordCityPaint { Tar, Red, Ochre, White, Bare }

public enum FjordCityWayKind { Quay, Street, Lane, Passage, Path, Steps, Track, Bridge }

public enum FjordCityBoundKind { None, DryStoneWall, RetainingWall, PicketFence, RoundpoleFence }

public enum FjordCityOpeningKind { Gap, Gate, Stile, Steps }

public enum FjordCityPlotKind { Yard, Garden, Churchyard, Field, Terrace, Square }

public enum FjordCityWorkKind { Crane, FishRack, NetRack, HayRack, MillRace, Landing, Well, Slipway }

public enum FjordCityEarthKind { Cut, Fill, Terrace, Quay }

public readonly struct FjordCityBuilding
{
    public readonly string name;
    public readonly FjordCityUse use;
    public readonly FjordCityQuarter quarter;
    public readonly FjordPad pad;
    public readonly float eaves, pitch;
    public readonly FjordCityRoof roof;
    public readonly FjordCityPaint paint;
    public readonly int floors, households, people, age;
    public readonly string household, trade;
    public readonly Vector2 door;

    public FjordCityBuilding(string name, FjordCityUse use, FjordCityQuarter quarter, FjordPad pad, float eaves, FjordCityRoof roof, float pitch, FjordCityPaint paint, int floors, int age, string household, string trade, int households, int people, Vector2 door)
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
    }

    public float Ridge => eaves + Mathf.Tan(pitch * Mathf.Deg2Rad) * Mathf.Min(pad.size.x, pad.size.y) * 0.5f;

    public bool Home => households > 0;
}

public readonly struct FjordCityWay
{
    public readonly string name;
    public readonly FjordCityWayKind kind;
    public readonly float width;
    public readonly Vector2[] line;

    public FjordCityWay(string name, FjordCityWayKind kind, float width, params Vector2[] line)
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

public readonly struct FjordCityPlot
{
    public readonly string name, owner;
    public readonly FjordCityPlotKind kind;
    public readonly Vector2[] edge;
    public readonly FjordCityBoundKind[] bounds;
    public readonly float floor;

    public FjordCityPlot(string name, string owner, FjordCityPlotKind kind, Vector2[] edge, FjordCityBoundKind[] bounds, float floor = float.NaN)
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

public readonly struct FjordCityWall
{
    public readonly string name;
    public readonly FjordCityBoundKind kind;
    public readonly Vector2[] line;
    public readonly float high, top;

    public FjordCityWall(string name, FjordCityBoundKind kind, float high, float top, params Vector2[] line)
    {
        this.name = name;
        this.kind = kind;
        this.high = high;
        this.top = top;
        this.line = line;
    }
}

public readonly struct FjordCityBound
{
    public readonly string of;
    public readonly FjordCityBoundKind kind;
    public readonly Vector2 a, b;

    public FjordCityBound(string of, FjordCityBoundKind kind, Vector2 a, Vector2 b)
    {
        this.of = of;
        this.kind = kind;
        this.a = a;
        this.b = b;
    }
}

public readonly struct FjordCityOpening
{
    public readonly FjordCityOpeningKind kind;
    public readonly string of, by;
    public readonly Vector2 at;
    public readonly float width;

    public FjordCityOpening(FjordCityOpeningKind kind, string of, string by, Vector2 at, float width)
    {
        this.kind = kind;
        this.of = of;
        this.by = by;
        this.at = at;
        this.width = width;
    }
}

public readonly struct FjordCityWork
{
    public readonly string name;
    public readonly FjordCityWorkKind kind;
    public readonly Vector2 from, to;
    public readonly float width, high;

    public FjordCityWork(string name, FjordCityWorkKind kind, Vector2 from, Vector2 to, float width, float high)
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

public readonly struct FjordCityEarth
{
    public readonly string name;
    public readonly FjordCityEarthKind kind;
    public readonly Vector2[] edge;
    public readonly float floor, cut, fill;

    public FjordCityEarth(string name, FjordCityEarthKind kind, Vector2[] edge, float floor, float cut, float fill)
    {
        this.name = name;
        this.kind = kind;
        this.edge = edge;
        this.floor = floor;
        this.cut = cut;
        this.fill = fill;
    }
}

public sealed class FjordCityPlan
{
    public readonly List<FjordCityBuilding> buildings = new();
    public readonly List<FjordCityWay> ways = new();
    public readonly List<FjordCityPlot> plots = new();
    public readonly List<FjordCityWall> walls = new();
    public readonly List<FjordCityOpening> openings = new();
    public readonly List<FjordCityWork> works = new();
    public readonly List<FjordCityEarth> earth = new();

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

    public IEnumerable<FjordCityBound> Bounds
    {
        get
        {
            foreach (var p in plots)
                for (int i = 0; i < p.edge.Length; i++)
                    if (p.bounds[i] != FjordCityBoundKind.None) yield return new FjordCityBound(p.name, p.bounds[i], p.edge[i], p.edge[(i + 1) % p.edge.Length]);
            foreach (var w in walls)
                for (int i = 1; i < w.line.Length; i++) yield return new FjordCityBound(w.name, w.kind, w.line[i - 1], w.line[i]);
        }
    }
}
