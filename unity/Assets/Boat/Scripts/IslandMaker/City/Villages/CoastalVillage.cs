using System.Collections.Generic;
using UnityEngine;

// The coastal test ground's village plan (C145, the cloud's brief): a cove fishing hamlet behind the beach, as plain data on the ground it is handed (the coastal test ground, C162): its ways (centre lines with widths), its buildings (footprint, eaves, roof, use, age and state), each on a pad (its footprint, the floor wanted and the cut, scar, fill and retaining wall the ground asks of it, for C144's earthwork to make), its plots with their walls, hedge banks and gates, its works (the slipway, the capstan, the boats drawn up, the net racks, the footbridge) and its clutter; no seed, every unevenness a fixed hash of the place. CoastalVillageData.cs holds the places chosen by hand.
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

public static partial class CoastalVillage
{
    public const float Plinth = 0.15f, LeastWork = 0.3f, ScarFrom = 0.3f, WallFrom = 0.6f, BankFrom = 0.2f, Spacing = 0.5f;
    public const float StormReach = 2.2f, AboveStream = 0.3f, StreamNear = 10f, CellarShare = 0.8f;
    public const float LaneSteepest = 0.2f, TrackSteepest = 0.2f, PathSteepest = 0.3f, StepsSteepest = 0.6f, HardSteepest = 0.12f;
    public const float WindBackMost = 40f, DoorStep = 0.5f, DoorPathFrom = 1f;
    public const string DoorPath = " door path", Stream = "stream";

    public static float Ground(ISettlementGround ground, Vector2 p) => ground.Height(p.x, p.y);

    public static float StreamBeside(ISettlementGround ground, Vector2 p, out float from)
    {
        var line = ground.Marks.LineOf(Stream);
        from = float.MaxValue;
        var nearest = line[0];
        for (int i = 0; i < line.Length - 1; i++)
        {
            var ab = line[i + 1] - line[i];
            var q = line[i] + ab * Mathf.Clamp01(Vector2.Dot(p - line[i], ab) / ab.sqrMagnitude);
            float d = Vector2.Distance(p, q);
            if (d < from)
            {
                from = d;
                nearest = q;
            }
        }
        return ground.WaterAt(nearest.x, nearest.y);
    }

    public static float Steepest(CoastalWayKind kind) => kind switch
    {
        CoastalWayKind.Lane => LaneSteepest,
        CoastalWayKind.Track => TrackSteepest,
        CoastalWayKind.Path => PathSteepest,
        CoastalWayKind.Steps => StepsSteepest,
        _ => HardSteepest,
    };

    public static Vector2[] Rect(Vector2 middle, Vector2 along, float width, float depth)
    {
        var a = along.normalized * (width * 0.5f);
        var f = new Vector2(-along.y, along.x).normalized * (depth * 0.5f);
        return new[] { middle - a - f, middle + a - f, middle + a + f, middle - a + f };
    }

    public static float FromLine(Vector2[] line, Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 0; i < line.Length - 1; i++)
        {
            var ab = line[i + 1] - line[i];
            float t = Mathf.Clamp01(Vector2.Dot(p - line[i], ab) / ab.sqrMagnitude);
            best = Mathf.Min(best, Vector2.Distance(p, line[i] + ab * t));
        }
        return best;
    }

    public static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                inside = !inside;
        return inside;
    }

    public static float Jitter(Vector2 p, int salt) => SettlementSums.Hash(Mathf.RoundToInt(p.x * 4f), Mathf.RoundToInt(p.y * 4f), salt);

    public static CoastalVillagePlan Make(ISettlementGround ground)
    {
        var plan = new CoastalVillagePlan(ground);
        Ways(plan);
        foreach (var w in plan.ways) Measure(ground, w);
        Buildings(plan);
        Stand(plan);
        foreach (var b in plan.buildings) b.pad = PadFor(ground, b);
        DoorPaths(plan);
        Plots(plan);
        Outbuildings(plan);
        foreach (var p in plan.plots)
            if (p.pad != null) p.pad = Terrace(ground, p);
        Works(plan);
        foreach (var w in plan.works) w.heights = System.Array.ConvertAll(w.points, q => Ground(ground, q));
        Clutter(plan);
        return plan;
    }

    static void DoorPaths(CoastalVillagePlan plan)
    {
        var ways = new List<CoastalWay>(plan.ways);
        foreach (var b in plan.buildings)
        {
            if (b.use != CoastalUse.Cottage && b.use != CoastalUse.Alehouse && b.use != CoastalUse.House) continue;
            var step = b.Door + b.front * DoorStep;
            CoastalWay nearest = null;
            float best = float.MaxValue;
            foreach (var w in ways)
            {
                float d = w.From(step) - w.half;
                if (d >= best) continue;
                best = d;
                nearest = w;
            }
            if (nearest == null || best < DoorPathFrom) continue;
            var to = Nearest(nearest.points, step);
            to += (step - to).normalized * (nearest.half - 0.2f);
            var path = new CoastalWay { name = b.name + DoorPath, kind = CoastalWayKind.Path, surface = CoastalWaySurface.Earth, half = 0.45f, points = new[] { step, to } };
            Measure(plan.ground, path);
            plan.ways.Add(path);
        }
    }

    public static Vector2 Nearest(Vector2[] line, Vector2 p)
    {
        float best = float.MaxValue;
        var at = line[0];
        for (int i = 0; i < line.Length - 1; i++)
        {
            var ab = line[i + 1] - line[i];
            var q = line[i] + ab * Mathf.Clamp01(Vector2.Dot(p - line[i], ab) / ab.sqrMagnitude);
            float d = Vector2.Distance(p, q);
            if (d >= best) continue;
            best = d;
            at = q;
        }
        return at;
    }

    static void Measure(ISettlementGround ground, CoastalWay w)
    {
        var heights = new List<float>();
        float length = 0f;
        for (int i = 0; i < w.points.Length - 1; i++)
        {
            float l = Vector2.Distance(w.points[i], w.points[i + 1]);
            int n = Mathf.Max(1, Mathf.CeilToInt(l));
            for (int k = 0; k < n; k++) heights.Add(Ground(ground, Vector2.Lerp(w.points[i], w.points[i + 1], k / (float)n)));
            length += l;
        }
        heights.Add(Ground(ground, w.points[w.points.Length - 1]));
        w.heights = heights.ToArray();
        w.length = length;
        float step = length / (w.heights.Length - 1), steepest = 0f;
        int span = Mathf.Max(1, Mathf.RoundToInt(4f / step));
        for (int i = 0; i + span < w.heights.Length; i++) steepest = Mathf.Max(steepest, Mathf.Abs(w.heights[i + span] - w.heights[i]) / (span * step));
        w.steepest = steepest;
    }

    static CoastalPad PadFor(ISettlementGround ground, CoastalBuilding b)
    {
        var inner = b.Footprint;
        var samples = new List<float>();
        Over(inner, 0f, p => samples.Add(Ground(ground, p)));
        samples.Sort();
        float level = b.rule switch
        {
            CoastalFloorRule.Front => Ground(ground, b.Door + b.front * 0.6f),
            CoastalFloorRule.High => samples[(int)(samples.Count * CellarShare)],
            _ => samples[(int)(samples.Count * 0.45f)],
        };
        float stream = StreamBeside(ground, b.at, out float from);
        if (from < StreamNear + Mathf.Max(b.width, b.depth) * 0.5f) level = Mathf.Max(level, stream + AboveStream);
        level = Mathf.Max(level, StormReach);
        return Shape(ground, b.name, CoastalVillage.Rect(b.at, b.Along, b.width + 2f * b.apron, b.depth + 2f * b.apron), level);
    }

    static CoastalPad Terrace(ISettlementGround ground, CoastalPlot p)
    {
        var samples = new List<float>();
        Over(p.corners, 0f, q => samples.Add(Ground(ground, q)));
        samples.Sort();
        return Shape(ground, p.name, p.corners, samples[samples.Count / 2]);
    }

    static CoastalPad Shape(ISettlementGround ground, string name, Vector2[] corners, float level)
    {
        var pad = new CoastalPad { name = name, corners = corners, level = level, lowest = float.MaxValue, highest = float.MinValue };
        Over(corners, 0f, q =>
        {
            float h = Ground(ground, q);
            pad.lowest = Mathf.Min(pad.lowest, h);
            pad.highest = Mathf.Max(pad.highest, h);
        });
        pad.cut = Mathf.Max(0f, pad.highest - level);
        pad.fill = Mathf.Max(0f, level - pad.lowest);
        for (int i = 0; i < corners.Length; i++)
        {
            var a = corners[i];
            var c = corners[(i + 1) % corners.Length];
            var middle = (a + c) * 0.5f;
            var centre = Vector2.zero;
            foreach (var k in corners) centre += k;
            centre /= corners.Length;
            var outward = middle - centre;
            var side = c - a;
            var normal = new Vector2(side.y, -side.x).normalized;
            if (Vector2.Dot(normal, outward) < 0f) normal = -normal;
            float above = 0f, below = 0f;
            int n = Mathf.Max(2, Mathf.CeilToInt(side.magnitude / Spacing));
            for (int k = 0; k <= n; k++)
            {
                float d = Ground(ground, Vector2.Lerp(a, c, k / (float)n) + normal * 0.25f) - level;
                above = Mathf.Max(above, d);
                below = Mathf.Max(below, -d);
            }
            if (above >= ScarFrom && above >= below) pad.edges.Add(new CoastalEarthEdge(a, c, CoastalEarthKind.Scar, above));
            else if (below >= WallFrom) pad.edges.Add(new CoastalEarthEdge(a, c, CoastalEarthKind.RetainingWall, below));
            else if (below >= BankFrom) pad.edges.Add(new CoastalEarthEdge(a, c, CoastalEarthKind.Bank, below));
        }
        return pad;
    }

    public static void Over(Vector2[] poly, float pad, System.Action<Vector2> at)
    {
        float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
        foreach (var p in poly)
        {
            x0 = Mathf.Min(x0, p.x);
            x1 = Mathf.Max(x1, p.x);
            z0 = Mathf.Min(z0, p.y);
            z1 = Mathf.Max(z1, p.y);
        }
        for (float z = z0 - pad + Spacing * 0.5f; z < z1 + pad; z += Spacing)
            for (float x = x0 - pad + Spacing * 0.5f; x < x1 + pad; x += Spacing)
            {
                var q = new Vector2(x, z);
                if (Inside(poly, q)) at(q);
            }
    }

    public const string Key = "coastal-village";

    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(Make(ground));

    public static SettlementPlan Settlement(CoastalVillagePlan plan)
    {
        var v = new SettlementPlan(Key);
        foreach (var pad in plan.Pads()) v.pads.Add(SettlementPlan.Pad(pad.corners, pad.level, 0.6f));
        int n = 0;
        foreach (var b in plan.buildings)
        {
            n++;
            float span = b.roof == CoastalRoofForm.LeanTo ? b.depth : b.depth * 0.5f;
            float rise = span * Mathf.Tan(b.pitch * Mathf.Deg2Rad);
            string wall = b.cover == CoastalRoofCover.Boards || b.use is CoastalUse.Pigsty or CoastalUse.Privy ? CityLooks.WornPlank : CityLooks.Rubble;
            v.buildings.Add(new SettlementBuilding(b.at, b.front, b.width, b.depth, b.Floor, b.eaves, rise, wall, RoofOf(b.cover), b.roof == CoastalRoofForm.LeanTo, Lived(b.use), 8003 + n * 37, HouseholdOf(b), Walling(b, wall, 8003 + n * 37)));
        }
        foreach (var plot in plan.plots)
            for (int i = 0; i < plot.corners.Length && i < plot.bounds.Length; i++)
            {
                var kind = plot.bounds[i];
                if (kind is CoastalBound.Open or CoastalBound.Gate) continue;
                var line = new[] { plot.corners[i], plot.corners[(i + 1) % plot.corners.Length] };
                v.bounds.Add((line, kind switch
                {
                    CoastalBound.DryStoneWall or CoastalBound.MortaredWall => VillageBound.DryStone,
                    CoastalBound.HedgeBank => VillageBound.HedgeBank,
                    CoastalBound.Rails => VillageBound.Rails,
                    _ => VillageBound.Wattle,
                }));
            }
        foreach (var w in plan.ways) v.ways.Add((w.points, w.half));
        foreach (var w in plan.works)
        {
            var first = w.points[0];
            var last = w.points[^1];
            switch (w.kind)
            {
                case CoastalWorkKind.Boat:
                    v.boats.Add(((first + last) * 0.5f, FishingQuarter.Bearing(w.facing), false));
                    break;
                case CoastalWorkKind.NetRack:
                    v.racks.Add((first, last));
                    break;
                case CoastalWorkKind.Slipway:
                case CoastalWorkKind.DippingPlace:
                case CoastalWorkKind.Footbridge:
                    v.ways.Add((w.points, w.width * 0.5f));
                    break;
                case CoastalWorkKind.Capstan:
                    v.things.Add((QuarterThing.Barrel, first, FishingQuarter.Bearing(w.facing)));
                    break;
            }
        }
        foreach (var c in plan.clutter)
        {
            if (c.kind == CoastalClutterKind.OldBoat) v.boats.Add((c.at, c.turn, true));
            else v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.turn));
        }
        return v.JoinEaves().Gated();
    }

    static SettlementHousehold HouseholdOf(CoastalBuilding b) => new(b.use == CoastalUse.House && b.standing == CoastalStanding.Gentry ? "Manor" : b.use.ToString(), b.name, b.use is CoastalUse.Cottage or CoastalUse.House or CoastalUse.Alehouse, b.use == CoastalUse.Alehouse ? CottageTrade.Alewife : CottageTrade.Fisher, StandingOf(b.standing));

    static Standing StandingOf(CoastalStanding s) => s switch { CoastalStanding.Poor => Standing.Low, CoastalStanding.Middling => Standing.Middle, _ => Standing.High };

    static string RoofOf(CoastalRoofCover cover) => cover switch
    {
        CoastalRoofCover.Slate => CityLooks.Slate,
        CoastalRoofCover.Boards => CityLooks.WornPlank,
        _ => CityLooks.Thatch,
    };

    static VillageWalling? Walling(CoastalBuilding b, string wall, int seed)
    {
        if (wall != CityLooks.Rubble) return null;
        if (b.standing is CoastalStanding.Better or CoastalStanding.Gentry) return VillageWalling.Limewash;
        bool lived = b.use is CoastalUse.Cottage or CoastalUse.Alehouse or CoastalUse.House;
        if (lived && b.standing == CoastalStanding.Middling) return SettlementSums.Hash(seed, 1, 953) > 0f ? VillageWalling.Limewash : VillageWalling.Rubble;
        return lived && SettlementSums.Hash(seed, 2, 953) > 0.6f ? VillageWalling.Limewash : VillageWalling.Rubble;
    }

    static bool Lived(CoastalUse use) => use is CoastalUse.Cottage or CoastalUse.House or CoastalUse.Alehouse or CoastalUse.BarkingHouse or CoastalUse.WashHouse;
}
