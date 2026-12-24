using System.Collections.Generic;
using UnityEngine;

// What the coastal village's plan is made of (CoastalVillage): its pads, buildings, ways, plots, works and clutter, and the plan that holds them, as plain data.
public enum CoastalUse { Cottage, Alehouse, NetLoft, FishCellar, BoatHouse, BarkingHouse, Store, WashHouse, Privy, Pigsty, Barn, House, Stable }

public enum CoastalRoofForm { Gable, HalfHipped, Hipped, LeanTo }

public enum CoastalRoofCover { Thatch, Slate, Boards }

public enum CoastalState { Sound, Weathered, Patched, Tumbledown }

public enum CoastalStanding { Poor, Middling, Better, Gentry }

public enum CoastalFloorRule { Middle, Front, High }

public enum CoastalWayKind { Lane, Track, Path, Steps, Hard }

public enum CoastalWaySurface { Earth, Cobbles, Grass, Shingle, Stone }

public enum CoastalBound { Open, Gate, DryStoneWall, MortaredWall, HedgeBank, Wattle, Rails }

public enum CoastalPlotUse { Garden, Yard, Court, Grounds, Pound }

public enum CoastalWorkKind { Slipway, Capstan, Boat, NetRack, Footbridge, DippingPlace, Spring, Kelp }

public enum CoastalClutterKind { LobsterPots, CrabPots, Nets, Floats, Barrels, FishBoxes, Woodpile, Cart, Barrow, Oars, Anchor, RopeCoil, WaterButt, WashingLine, Bench, OldBoat, Midden, TarPot, Ladder, Mast, Copper, BarkStack }

public enum CoastalEarthKind { Scar, RetainingWall, Bank }

public readonly struct CoastalEarthEdge
{
    public readonly Vector2 from, to;
    public readonly CoastalEarthKind kind;
    public readonly float height;

    public CoastalEarthEdge(Vector2 from, Vector2 to, CoastalEarthKind kind, float height)
    {
        this.from = from;
        this.to = to;
        this.kind = kind;
        this.height = height;
    }
}

public sealed class CoastalPad
{
    public string name;
    public Vector2[] corners;
    public float level, lowest, highest, cut, fill;
    public readonly List<CoastalEarthEdge> edges = new();

    public bool Shaped => cut > CoastalVillage.LeastWork || fill > CoastalVillage.LeastWork;
}

public sealed class CoastalBuilding
{
    public string name;
    public CoastalUse use;
    public Vector2 at, front;
    public float width, depth, eaves, pitch, apron = 1f;
    public int storeys = 1, age;
    public CoastalRoofForm roof;
    public CoastalRoofCover cover;
    public CoastalState state;
    public CoastalStanding standing;
    public CoastalFloorRule rule;
    public string walls;
    public CoastalPad pad;

    public Vector2 Along => new(front.y, -front.x);
    public float Floor => pad.level + CoastalVillage.Plinth;
    public Vector2 Door => at + front * (depth * 0.5f);
    public Vector2 Back => -front;
    public Vector2[] Footprint => CoastalVillage.Rect(at, Along, width, depth);
    public float Ridge => Floor + eaves + (roof == CoastalRoofForm.LeanTo ? depth : depth * 0.5f) * Mathf.Tan(pitch * Mathf.Deg2Rad);
}

public sealed class CoastalWay
{
    public string name;
    public CoastalWayKind kind;
    public CoastalWaySurface surface;
    public Vector2[] points;
    public float half;
    public float[] heights;
    public float length, steepest;

    public Vector2 At(float along, out Vector2 direction)
    {
        float left = along;
        for (int i = 0; i < points.Length - 1; i++)
        {
            float l = Vector2.Distance(points[i], points[i + 1]);
            direction = (points[i + 1] - points[i]) / l;
            if (left <= l || i == points.Length - 2) return points[i] + direction * Mathf.Min(left, l);
            left -= l;
        }
        direction = Vector2.up;
        return points[0];
    }

    public float From(Vector2 p) => CoastalVillage.FromLine(points, p);
}

public sealed class CoastalPlot
{
    public string name, owner;
    public CoastalPlotUse use;
    public Vector2[] corners;
    public CoastalBound[] bounds;
    public float[] high;
    public CoastalPad pad;
}

public sealed class CoastalWork
{
    public string name;
    public CoastalWorkKind kind;
    public Vector2[] points;
    public float width, length;
    public Vector2 facing;
    public float[] heights;
}

public readonly struct CoastalClutter
{
    public readonly CoastalClutterKind kind;
    public readonly Vector2 at;
    public readonly float turn;
    public readonly int count;

    public CoastalClutter(CoastalClutterKind kind, Vector2 at, float turn, int count)
    {
        this.kind = kind;
        this.at = at;
        this.turn = turn;
        this.count = count;
    }
}

public sealed class CoastalVillagePlan
{
    public readonly ISettlementGround ground;
    public readonly List<CoastalWay> ways = new();
    public readonly List<CoastalBuilding> buildings = new();
    public readonly List<CoastalPlot> plots = new();
    public readonly List<CoastalWork> works = new();
    public readonly List<CoastalClutter> clutter = new();

    public CoastalVillagePlan(ISettlementGround ground) => this.ground = ground;

    public CoastalWay Way(string name) => ways.Find(w => w.name == name);
    public CoastalBuilding Building(string name) => buildings.Find(b => b.name == name);
    public IEnumerable<CoastalPad> Pads()
    {
        foreach (var b in buildings) yield return b.pad;
        foreach (var p in plots)
            if (p.pad != null) yield return p.pad;
    }
}
