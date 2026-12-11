using System.Collections.Generic;
using UnityEngine;

// The field ground's village as a plan (C145, the village brief): a farming village strung along the sunken lane among the hedged fields, its parts as plain data for the PC to draw: lanes as centre lines with widths, plots with their bounds, buildings each on a pad (its footprint and wanted floor, cut and filled later by the earthwork, C144), yards, the works, trees and clutter points; every place fixed data or a fixed hash, never a seed.
public static partial class FieldVillage
{
    public enum Use { Farmhouse, Barn, Byre, Stable, Cartshed, Granary, Pigsty, Henhouse, Cottage, Smithy, Mill, MillHouse, Manor, CoachHouse, Privy, Woodshed, Shelter }

    public enum RoofForm { Gable, Hip, HalfHip, Lean }

    public enum Cover { Thatch, Shingle, StoneSlate }

    public enum WallOf { Stone, Board, Frame, Cob }

    public enum Age { Old, Middling, Young }

    public enum State { Sound, Worn, Patched, Sagging }

    public enum Bound { None, Picket, Hedge, DryWall, Hurdle, Rails, Wall }

    public enum Holder { Farm, Croft, Cottage, Smithy, Mill, Manor, Green }

    public enum YardKind { Farmyard, Stackyard, Garden, Orchard, Paddock, MillYard, Apron, Court }

    public enum WorkKind { Pond, Wade, MillPond, Leat, Tailrace, WheelPit, Sluice, Forge, SawPit }

    public enum LaneKind { Lane, Track, Drive, Path }

    public enum Thing { Woodpile, Cart, Barrels, Haystack, Muckheap, Trough, Well, Bench, WashLine, HenCoop, Plough, Harrow, Wheels, Sacks, Millstone, Beehives, WaterButt, Ladder, Hurdles, Logs, Quench, MountingBlock, Pump, Bucket, Sledge, Barrow }

    public enum Wood { Oak, Beech, Ash, Alder, Willow, Apple, Holly, Yew, Lime }

    public const float LaneFront = 5.4f, TrackFront = 2.4f, Apron = 0.8f, ScarFrom = 0.45f, WallFrom = 0.45f, PadStep = 0.5f;

    public sealed class Lane
    {
        public string name;
        public LaneKind kind;
        public float width;
        public Vector2[] line;

        public float Length
        {
            get
            {
                float l = 0f;
                for (int i = 1; i < line.Length; i++) l += Vector2.Distance(line[i - 1], line[i]);
                return l;
            }
        }

        public Vector2 At(float s) => Frame(s, out _);

        public Vector2 Frame(float s, out Vector2 tangent)
        {
            float walked = 0f;
            for (int i = 1; i < line.Length; i++)
            {
                float l = Vector2.Distance(line[i - 1], line[i]);
                if (s <= walked + l || i == line.Length - 1)
                {
                    tangent = (line[i] - line[i - 1]).normalized;
                    return line[i - 1] + tangent * (s - walked);
                }
                walked += l;
            }
            tangent = Vector2.right;
            return line[0];
        }

        public float From(Vector2 p)
        {
            SettlementSums.Nearest(line, p, out float fromEnd);
            return Length - fromEnd;
        }

        public float Off(Vector2 p) => SettlementSums.Nearest(line, p, out _);
    }

    public sealed class Pad
    {
        public Vector2[] footprint;
        public float floor, lowest, highest;
        public Vector2 uphill;

        public float Cut => Mathf.Max(0f, highest - floor);
        public float Fill => Mathf.Max(0f, floor - lowest);
        public bool Scar => Cut > ScarFrom;
        public bool Retained => Fill > WallFrom;
    }

    public sealed class Plot
    {
        public string name;
        public Holder holder;
        public Vector2[] corners;
        public readonly List<Side> sides = new();
        public readonly List<Gate> gates = new();
        public Lane lane;
        public float s0, s1, sideOf, front, deep;

        public Vector2 Place(float u, float v) => Place(u, v, out _, out _);

        public Vector2 Place(float u, float v, out Vector2 along, out Vector2 inward)
        {
            var at = lane.Frame(s0 + u, out along);
            inward = new Vector2(-along.y, along.x) * sideOf;
            return at + inward * (front + v);
        }
    }

    public readonly struct Side
    {
        public readonly Vector2[] line;
        public readonly Bound kind;

        public Side(Vector2[] line, Bound kind)
        {
            this.line = line;
            this.kind = kind;
        }
    }

    public readonly struct Gate
    {
        public readonly Vector2 at;
        public readonly float width;

        public Gate(Vector2 at, float width)
        {
            this.at = at;
            this.width = width;
        }
    }

    public sealed class Building
    {
        public string name;
        public Use use;
        public Vector2 at, ridge, face;
        public float along, across, eaves, pitch, sag, setback, behind, floorAtLeast = float.NegativeInfinity;
        public RoofForm roof;
        public Cover cover;
        public WallOf wall;
        public Age age;
        public State state;
        public bool open;
        public Plot plot;
        public Pad pad;

        public Vector2 Door => at + face * (across * 0.5f);

        public float Turn => Mathf.Atan2(ridge.y, ridge.x) * Mathf.Rad2Deg;

        public float Ridge => eaves + Mathf.Tan(pitch * Mathf.Deg2Rad) * (roof == RoofForm.Lean ? across : across * 0.5f);

        public Vector2[] Footprint(float grow = 0f)
        {
            var a = ridge * (along * 0.5f + grow);
            var b = face * (across * 0.5f + grow);
            return new[] { at - a - b, at + a - b, at + a + b, at - a + b };
        }

        public Vector2 Local(float x, float z) => at + ridge * x + face * z;
    }

    public sealed class Yard
    {
        public YardKind kind;
        public Vector2[] corners;
        public float v0;
        public Plot plot;
        public Pad pad;
    }

    public sealed class Work
    {
        public WorkKind kind;
        public Vector2[] shape;
        public float level, width;
        public bool closed;
    }

    public readonly struct Frontage
    {
        public readonly Lane lane;
        public readonly float s0, s1, side;
        readonly ISettlementGround ground;

        public Frontage(Lane lane, float s0, float s1, float side, ISettlementGround ground)
        {
            this.ground = ground;
            this.lane = lane;
            this.s0 = s0;
            this.s1 = s1;
            this.side = side;
        }

        public Vector2[] Bank
        {
            get
            {
                int m = Mathf.Max(1, Mathf.CeilToInt((s1 - s0) / 2f));
                var line = new Vector2[m + 1];
                for (int k = 0; k <= m; k++)
                {
                    var at = lane.Frame(Mathf.Lerp(s0, s1, k / (float)m), out var t);
                    line[k] = at + new Vector2(-t.y, t.x) * side * (ground.Marks.NumberOf(LaneHalf) + 2.6f);
                }
                return line;
            }
        }
    }

    public readonly struct Clutter
    {
        public readonly Thing kind;
        public readonly Vector2 at;
        public readonly float turn;

        public Clutter(Thing kind, Vector2 at, float turn)
        {
            this.kind = kind;
            this.at = at;
            this.turn = turn;
        }
    }

    public readonly struct Tree
    {
        public readonly Vector2 at;
        public readonly Wood wood;
        public readonly float height;

        public Tree(Vector2 at, Wood wood, float height)
        {
            this.at = at;
            this.wood = wood;
            this.height = height;
        }
    }

    public sealed class Plan
    {
        public readonly ISettlementGround ground;
        public readonly List<Lane> lanes = new();
        public readonly List<Plot> plots = new();
        public readonly List<Building> buildings = new();
        public readonly List<Yard> yards = new();
        public readonly List<Work> works = new();
        public readonly List<Clutter> clutter = new();
        public readonly List<Tree> trees = new();
        public readonly List<Frontage> frontages = new();

        public IEnumerable<Vector2[]> Clearings
        {
            get
            {
                foreach (var p in plots) yield return p.corners;
            }
        }

        public IEnumerable<Pad> Pads
        {
            get
            {
                foreach (var b in buildings) yield return b.pad;
                foreach (var y in yards)
                    if (y.pad != null) yield return y.pad;
            }
        }

        public Lane LaneNamed(string name) => lanes.Find(l => l.name == name);

        public Plot PlotNamed(string name) => plots.Find(p => p.name == name);

        public Plan(ISettlementGround ground) => this.ground = ground;
    }

    public static Plan Laid(ISettlementGround ground)
    {
        var plan = new Plan(ground);
        LayLanes(plan);
        LayPlots(plan);
        LayFrontages(plan);
        LayBuildings(plan);
        LayYards(plan);
        LayWorks(plan, ground);
        LayTrees(plan);
        foreach (var b in plan.buildings) b.pad = PadFor(ground, b.Footprint(Apron), b.floorAtLeast);
        foreach (var y in plan.yards)
            if (y.kind is YardKind.Farmyard or YardKind.MillYard or YardKind.Apron) y.pad = PadFor(ground, y.corners, float.NegativeInfinity);
        LayPaths(plan);
        LayClutter(plan);
        return plan;
    }

    static void LayFrontages(Plan plan)
    {
        foreach (var p in plan.plots)
            if (p.lane.kind == LaneKind.Lane && p.sides[0].kind is Bound.Picket or Bound.Rails or Bound.None) plan.frontages.Add(new Frontage(p.lane, p.s0, p.s1, p.sideOf, plan.ground));
    }

    public static Pad PadFor(ISettlementGround ground, Vector2[] footprint, float atLeast)
    {
        var heights = new List<float>();
        Vector2 min = footprint[0], max = footprint[0];
        foreach (var c in footprint)
        {
            min = Vector2.Min(min, c);
            max = Vector2.Max(max, c);
        }
        float sx = 0f, sz = 0f, sh = 0f, sxx = 0f, szz = 0f, sxh = 0f, szh = 0f;
        var mid = (min + max) * 0.5f;
        for (float x = min.x; x <= max.x + 0.01f; x += PadStep)
            for (float z = min.y; z <= max.y + 0.01f; z += PadStep)
            {
                var p = new Vector2(x, z);
                if (!Inside(footprint, p)) continue;
                float h = ground.Height(x, z);
                heights.Add(h);
                float dx = x - mid.x, dz = z - mid.y;
                sx += dx;
                sz += dz;
                sh += h;
                sxx += dx * dx;
                szz += dz * dz;
                sxh += dx * h;
                szh += dz * h;
            }
        heights.Sort();
        int n = heights.Count;
        float lo = heights[(int)(n * 0.1f)], hi = heights[(int)(n * 0.9f)];
        float floor = Mathf.Max(atLeast, Mathf.Ceil((lo + 0.45f * (hi - lo)) * 20f) / 20f);
        float gx = (sxh - sx * sh / n) / Mathf.Max(1e-3f, sxx - sx * sx / n), gz = (szh - sz * sh / n) / Mathf.Max(1e-3f, szz - sz * sz / n);
        return new Pad { footprint = footprint, floor = floor, lowest = heights[0], highest = heights[n - 1], uphill = new Vector2(gx, gz) };
    }

    public static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) inside = !inside;
        return inside;
    }

    public static float Area(Vector2[] poly)
    {
        float a = 0f;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++) a += poly[j].x * poly[i].y - poly[i].x * poly[j].y;
        return Mathf.Abs(a) * 0.5f;
    }

    public static float Hashed(int i, int j, int salt) => SettlementSums.Hash(i, j, salt);

    public const string Key = "field-village";

    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(Laid(ground));

    public static SettlementPlan Settlement(Plan plan)
    {
        var v = new SettlementPlan(Key);
        foreach (var pad in plan.Pads)
            if (pad != null && pad.footprint.Length == 4) v.pads.Add(SettlementPlan.Pad(pad.footprint, pad.floor, 0.6f));
        int n = 0;
        foreach (var b in plan.buildings)
        {
            n++;
            float floor = b.pad != null ? b.pad.floor : Mathf.Max(b.floorAtLeast, 0f);
            float rise = b.Ridge - b.eaves;
            string wall = b.wall is WallOf.Board or WallOf.Frame || b.open ? CityLooks.WornPlank : CityLooks.Rubble;
            v.buildings.Add(new SettlementBuilding(b.at, b.face, b.along, b.across, floor, b.eaves, rise, wall, RoofOf(b.cover), b.roof == RoofForm.Lean, Lived(b.use), 10009 + n * 43, HouseholdOf(b), Walling(b, wall, 10009 + n * 43)));
        }
        foreach (var plot in plan.plots)
            foreach (var side in plot.sides)
            {
                if (side.kind is Bound.None or Bound.Hedge) continue;
                v.bounds.Add((side.line, side.kind switch
                {
                    Bound.DryWall or Bound.Wall => VillageBound.DryStone,
                    Bound.Picket => VillageBound.Paling,
                    Bound.Rails => VillageBound.Rails,
                    _ => VillageBound.Wattle,
                }));
            }
        foreach (var lane in plan.lanes) v.ways.Add((lane.line, lane.width * 0.5f));
        foreach (var c in plan.clutter) v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.turn));
        return v.JoinEaves().Gated();
    }

    static SettlementHousehold HouseholdOf(Building b)
    {
        var holder = b.plot != null ? b.plot.holder : Holder.Cottage;
        var (lived, trade, standing) = b.use switch
        {
            Use.Farmhouse => (true, CottageTrade.Farmer, Standing.Middle),
            Use.Manor => (true, CottageTrade.Farmer, Standing.High),
            Use.MillHouse => (true, CottageTrade.Miller, Standing.Middle),
            Use.Cottage => (true, holder switch
            {
                Holder.Smithy => CottageTrade.Smith,
                Holder.Mill => CottageTrade.Miller,
                Holder.Croft => CottageTrade.Farmer,
                _ => CottageTrade.Labourer,
            }, Standing.Low),
            _ => (false, CottageTrade.Labourer, Standing.Low),
        };
        return new SettlementHousehold(b.use.ToString(), b.name, lived, trade, standing);
    }

    static string RoofOf(Cover cover) => cover switch
    {
        Cover.StoneSlate => CityLooks.Slate,
        Cover.Shingle => CityLooks.WornPlank,
        _ => CityLooks.Thatch,
    };

    static VillageWalling? Walling(Building b, string wall, int seed)
    {
        if (b.wall == WallOf.Cob) return VillageWalling.Cob;
        if (wall != CityLooks.Rubble) return null;
        if (b.use is Use.Manor or Use.MillHouse) return VillageWalling.Limewash;
        bool lived = b.use is Use.Farmhouse or Use.Cottage;
        return lived && SettlementSums.Hash(seed, 1, 955) > 0.1f ? VillageWalling.Limewash : VillageWalling.Rubble;
    }

    static bool Lived(Use use) => use is Use.Farmhouse or Use.Cottage or Use.Smithy or Use.MillHouse or Use.Manor;
}
