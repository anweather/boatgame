using System.Collections.Generic;
using UnityEngine;

// The starting village's plan as plain data (C149): its huts (form, footprint, how each is raised off the ground, its walls, thatch, door and steps, its household and trade), the pads cut and filled for them, the worn ways from doors to the fire, the dock and the water, the shore's canoes, racks and nets, the ground cleared round every footprint, and every household's things inside and out, each sleeping mat a bed play lies on (Beds: its hips, its height, the way its feet point); laid by HomeVillage.Lay on the island's own ground.
public enum HomeTrade { Grower, Fisher, NetMender, Weaver, Boatwright, Elders, Salter, FlaxGrower, RopeMaker, Gleaner, StallKeeper }

public enum HomeForm { Round, Long, Shed }

public enum HomeRaise { Footing, Platform, Stilts }

public enum HomeWalls { Reed, Woven, Open }

public enum HomeWayKind { Door, Landing, Bay, Yard, Shed, Shore, Work, Spring }

public enum HomeShoreKind { Canoe, NetRack, Floats }

public sealed class HomeHousehold
{
    public HomeTrade trade;
    public int grown, old, children;
    public string who;

    public int People => grown + old + children;

    public bool HasChildren => children > 0;

    public int Mats => (grown + 1) / 2 + old + (children + 1) / 2;

    public override string ToString() => $"{who}: {Words(trade)}, {grown} grown{(old > 0 ? $", {old} old" : "")}{(children > 0 ? $", {children} child{(children > 1 ? "ren" : "")}" : "")}";

    public static string Words(HomeTrade t) => t switch
    {
        HomeTrade.Grower => "growers of taro and coconut",
        HomeTrade.Fisher => "fishers",
        HomeTrade.NetMender => "a net-mender",
        HomeTrade.Weaver => "a weaver of mats and sails",
        HomeTrade.Boatwright => "a boatwright",
        HomeTrade.Salter => "salters",
        HomeTrade.FlaxGrower => "growers of flax",
        HomeTrade.RopeMaker => "makers of rope",
        HomeTrade.Gleaner => "gleaners of the reef",
        HomeTrade.StallKeeper => "the keeper of the stall and the board",
        _ => "old folk who plait and grate",
    };
}

public sealed class HomeHut
{
    public int index = -1;
    public string name;
    public HomeForm form;
    public HomeRaise raise;
    public HomeWalls walls;
    public Vector2 at;
    public float doorTo, wide, deep, wall, eaves, peak, floor, groundLow, groundHigh, age;
    public bool kept, mended, onTheRound;
    public HomeHousehold household;
    public int pad = -1;
    public readonly List<Vector2> posts = new();
    public readonly List<float> postsHigh = new();
    public Vector2 stepFoot;
    public float stepFootHigh;

    public Vector2 Front => HomeVillageSite.Compass(doorTo);

    public Vector2 Across => new(Front.y, -Front.x);

    public bool Round => form == HomeForm.Round;

    public float Radius => wide * 0.5f;

    public Vector2 Door => at + Front * (deep * 0.5f);

    public Vector2 DoorOut => raise == HomeRaise.Stilts ? stepFoot + (stepFoot - Door).normalized * 0.6f : Door + Front * 0.9f;

    public bool HasHearth => raise != HomeRaise.Stilts && form != HomeForm.Shed;

    public Vector2 Local(Vector2 p) => new(Vector2.Dot(p - at, Across), Vector2.Dot(p - at, Front));

    public Vector2 World(Vector2 local) => at + Across * local.x + Front * local.y;

    public float Outside(Vector2 p)
    {
        if (Round) return (p - at).magnitude - Radius;
        var l = Local(p);
        float qx = Mathf.Abs(l.x) - wide * 0.5f, qz = Mathf.Abs(l.y) - deep * 0.5f;
        return new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qz, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qz), 0f);
    }

    public IEnumerable<Vector2> Footprint(float step = 0.5f)
    {
        for (float x = -wide * 0.5f; x <= wide * 0.5f + 1e-3f; x += step)
            for (float y = -deep * 0.5f; y <= deep * 0.5f + 1e-3f; y += step)
            {
                var p = World(new Vector2(x, y));
                if (Outside(p) <= 1e-3f) yield return p;
            }
    }

    public float UnderFloor(Vector2 p, System.Func<Vector2, float> ground) => floor - ground(p);

    public override string ToString() => $"{name} ({form}, {raise}, {walls}, {wide:0.0} x {deep:0.0} m, floor {floor:0.00})";
}

public sealed class HomePad
{
    public string name;
    public int hut;
    public EarthPad pad;
    public float cut, fill, wall;

    public override string ToString() => $"{name}: floor {pad.floor:0.00}, cut {cut:0.00} m, fill {fill:0.00} m{(wall > 0f ? $", a stone face {wall:0.00} m high" : "")}";
}

public sealed class HomeWay
{
    public HomeWayKind kind;
    public string name, label;
    public int hut = -1, joins = -1;
    public float wide, worn;
    public Vector2[] line;

    public float Distance(Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 1; i < line.Length; i++) best = Mathf.Min(best, Segment(p, line[i - 1], line[i]));
        return best;
    }

    public static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var d = b - a;
        float t = d.sqrMagnitude < 1e-8f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude);
        return (p - (a + d * t)).magnitude;
    }

    public float Length
    {
        get
        {
            float l = 0f;
            for (int i = 1; i < line.Length; i++) l += (line[i] - line[i - 1]).magnitude;
            return l;
        }
    }
}

public sealed class HomeShore
{
    public HomeShoreKind kind;
    public string name;
    public int hut = -1;
    public Vector2 at;
    public float turn, lng, wide, ground;
    public bool upturned;

    public Vector2 Along => HomeVillageSite.Compass(turn);

    public Vector2 Across => new(Along.y, -Along.x);

    public float Outside(Vector2 p)
    {
        var d = p - at;
        float qx = Mathf.Abs(Vector2.Dot(d, Across)) - wide * 0.5f, qz = Mathf.Abs(Vector2.Dot(d, Along)) - lng * 0.5f;
        return new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qz, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qz), 0f);
    }
}

public sealed class HomeClearing
{
    public string what;
    public Vector2 at;
    public float round, margin, phase1, phase2;
    public int hut = -1;

    public float Ragged(Vector2 p)
    {
        var d = p - at;
        float a = Mathf.Atan2(d.x, d.y);
        return margin * HomeVillage.Ragged * (0.6f * Mathf.Sin(3f * a + phase1 * 6.283f) + 0.4f * Mathf.Sin(7f * a + phase2 * 6.283f));
    }

    public float Bare(Vector2 p, HomeVillagePlan plan)
    {
        float d = hut >= 0 ? plan.huts[hut].Outside(p) : (p - at).magnitude - round;
        if (d <= 1e-3f) return 1f;
        return Mathf.Clamp01(1f - (d - Ragged(p) * Mathf.Clamp01(d / 0.6f)) / margin);
    }
}

public sealed class HomeThing
{
    public ThingKind kind;
    public int hut, variation;
    public bool inside, under, onWall;
    public Vector2 at, half;
    public float turn, y, lean, tipped, pushed;
    public YardUse use;
    public string why = "";

    public Vector2 Along => new(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));

    public Vector2 Front => new(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));

    public Vector2[] Corners(float grow = 0f)
    {
        var a = Along * (half.x + grow);
        var f = Front * (half.y + grow);
        return new[] { at - a - f, at + a - f, at + a + f, at - a + f };
    }

    public float Past(Vector2 p)
    {
        var d = p - at;
        float x = Mathf.Max(Mathf.Abs(Vector2.Dot(d, Along)) - half.x, 0f), y = Mathf.Max(Mathf.Abs(Vector2.Dot(d, Front)) - half.y, 0f);
        return Mathf.Sqrt(x * x + y * y);
    }

    public bool Overlaps(HomeThing o, float grow) => HomeVillage.Overlap(Corners(grow), o.Corners(), Along, Front, o.Along, o.Front);

    public override string ToString() => $"{ThingKinds.Words(kind)}{(inside ? " inside" : under ? " under the floor" : "")} ({why})";
}

public sealed class HomeVillagePlan
{
    public HomeVillageSite site;
    public HomeVillageLayout layout = HomeVillageLayout.Home;
    public readonly List<HomePiece> pieces = new();
    public readonly List<HomeHut> huts = new();
    public readonly List<HomePad> pads = new();
    public readonly List<HomeWay> ways = new();
    public readonly List<HomeShore> shore = new();
    public readonly List<HomeClearing> clearings = new();
    public readonly List<HomeThing> things = new();
    public readonly List<(int hut, ThingKind kind, string why)> missed = new();
    public GroundWorks works;
    public Vector2 hearth;

    public float Ground(Vector2 p) => works != null ? works.Height(p.x, p.y) : site.Ground(p);

    public const float MostPadWall = 1.5f, LeastFloorOverSea = 0.4f;

    public List<string> Faults()
    {
        var faults = new List<string>();
        foreach (var (hut, kind, why) in missed) faults.Add($"{kind} for {(hut >= 0 && hut < huts.Count ? huts[hut].name : "the yard")} not laid: {why}");
        foreach (var p in pads) if (p.wall > MostPadWall) faults.Add($"a pad's wall {p.wall:F2} m high");
        foreach (var h in huts) if (h.floor < LeastFloorOverSea) faults.Add($"{h.name}'s floor {h.floor:F2} m, at the sea");
        return faults;
    }

    public float Ground(float x, float z) => Ground(new Vector2(x, z));

    public bool Has(HomePieceKind kind) => pieces.Exists(p => p.kind == kind);

    public HomePiece Piece(HomePieceKind kind) => pieces.Find(p => p.kind == kind);

    public float Bare(Vector2 p)
    {
        float most = 0f;
        foreach (var c in clearings) most = Mathf.Max(most, c.Bare(p, this));
        foreach (var w in ways) most = Mathf.Max(most, Mathf.Clamp01(1f - (w.Distance(p) - w.wide * 0.5f) / 0.6f) * (0.6f + 0.4f * w.worn));
        return most;
    }

    public List<HomeThing> Inside(int hut) => things.FindAll(t => t.hut == hut && t.inside);

    public const float BedHips = 0.2f;

    public List<(Vector2 at, float y, float facing)> Beds(int hut)
    {
        var list = new List<(Vector2, float, float)>();
        foreach (var t in Inside(hut))
        {
            if (t.kind != ThingKind.SleepingMat || t.variation == 3) continue;
            var h = huts[hut];
            float facing = Mathf.Abs(Mathf.DeltaAngle(t.turn - 90f, h.doorTo)) <= 90f ? t.turn - 90f : t.turn + 90f;
            list.Add((t.at + HomeVillageSite.Compass(facing) * BedHips, t.y, facing));
        }
        return list;
    }

    public List<InteriorThing> Interior(int hut)
    {
        var h = huts[hut];
        var list = new List<InteriorThing>();
        foreach (var t in Inside(hut))
            list.Add(new InteriorThing
            {
                kind = t.kind,
                room = 0,
                at = h.Local(t.at),
                size = t.half * 2f,
                facing = Mathf.DeltaAngle(0f, t.turn - h.doorTo),
                world = t.at,
                worldFacing = t.turn,
                lift = t.y - h.floor,
                pushed = t.pushed,
                tipped = t.tipped,
                why = t.why,
            });
        return list;
    }

    public List<YardThing> Yard()
    {
        var list = new List<YardThing>();
        foreach (var t in things)
        {
            if (t.inside) continue;
            float grade = YardPlan.Grade(new YardSite("home-village", Ground, (x, z) => 0f), t.at - t.Along * t.half.x, t.at + t.Along * t.half.x, Mathf.Max(0.05f, t.half.y));
            list.Add(new YardThing(t.kind, t.at, t.turn, t.use, t.hut, grade, t.onWall, default, t.lean));
        }
        return list;
    }
}
