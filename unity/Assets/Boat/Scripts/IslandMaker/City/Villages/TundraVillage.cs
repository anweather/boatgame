using System.Collections.Generic;
using UnityEngine;

// The tundra herders' and sealers' village on the tundra test ground (C145, the user 2026-12-10): plain data the PC draws later, every building on a pad (a footprint and its wanted floor, chosen from the ground) that earthwork (C144) cuts and fills to; the lanes as centre lines with widths, the plots and what bounds them, the buildings (footprint, eaves, roof, use, age, state), the yards, the works (corral, racks, landing, peat bank, midden, spring) and the clutter, each a fixed place, never a seed. Metres on the ground, x east and z north.
public static partial class TundraVillage
{
    public const float West = 70f, East = 250f, South = 120f, North = 270f;
    public const string CorralPlot = "corral";

    public static TundraPad[] PadsOn(ISettlementGround ground) => System.Array.ConvertAll(PadPlan, p => p.On(ground));

    public static TundraPad Pad(IReadOnlyList<TundraPad> pads, string name)
    {
        foreach (var p in pads)
            if (p.name == name) return p;
        return null;
    }

    public static TundraWork Work(string name)
    {
        foreach (var w in Works)
            if (w.name == name) return w;
        return null;
    }

    public static TundraPlot Plot(string name)
    {
        foreach (var p in Plots)
            if (p.name == name) return p;
        return null;
    }

    public static float Grade(ISettlementGround ground, TundraLane lane, float run = 8f) => Steepest(ground, lane, run).grade;

    public static (float grade, Vector2 at) Steepest(ISettlementGround ground, TundraLane lane, float run = 8f)
    {
        var pts = new List<Vector2>(lane.Along(run));
        float most = 0f;
        var at = pts[0];
        for (int i = 1; i < pts.Count; i++)
        {
            float d = Vector2.Distance(pts[i - 1], pts[i]);
            if (d < 0.5f) continue;
            float g = Mathf.Abs(VillageShapes.Smoothed(ground, pts[i]) - VillageShapes.Smoothed(ground, pts[i - 1])) / d;
            if (g <= most) continue;
            most = g;
            at = (pts[i - 1] + pts[i]) * 0.5f;
        }
        return (most, at);
    }

    public static bool Wet(ISettlementGround ground, Vector2 p) => ground.Wet(p.x, p.y);

    public static bool Inside(Vector2[] poly, Vector2 p) => VillageShapes.Inside(poly, p);

    public static float ToSegment(Vector2 p, Vector2 a, Vector2 b) => VillageShapes.ToSegment(p, a, b);

    static Vector2 P(float x, float z) => new(x, z);

    public const string Key = "tundra-village";

    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(PadsOn(ground));

    public static SettlementPlan Settlement(IReadOnlyList<TundraPad> pads)
    {
        var v = new SettlementPlan(Key);
        foreach (var pad in pads)
            if (pad.kind != TundraPadKind.Posts) v.pads.Add(new EarthPad(pad.rect.centre, pad.rect.length, pad.rect.depth, -pad.rect.turn, pad.Floor, 0.6f));
        int n = 0;
        PlaceBuildings(v, pads, n);
        foreach (var plot in Plots)
        {
            if (plot.name == CorralPlot) continue;
            for (int i = 0; i < plot.boundary.Length && i < plot.edges.Length; i++)
            {
                var kind = plot.edges[i];
                if (kind is TundraEdge.Open or TundraEdge.Water) continue;
                var line = new[] { plot.boundary[i], plot.boundary[(i + 1) % plot.boundary.Length] };
                v.bounds.Add((line, BoundOf(kind)));
            }
        }
        foreach (var lane in Lanes) v.ways.Add((lane.points, lane.width * 0.5f));
        PlaceWorks(v);
        PlaceClutter(v);
        return v.JoinEaves().Gated();
    }

    static void PlaceBuildings(SettlementPlan v, IReadOnlyList<TundraPad> pads, int n)
    {
        foreach (var b in Buildings)
        {
            n++;
            var pad = Pad(pads, b.pad);
            var down = pad.Front;
            if (down.sqrMagnitude < 1e-6f) down = Vector2.down;
            var r = b.footprint;
            bool endOn = Mathf.Abs(Vector2.Dot(down, r.Along)) > Mathf.Abs(Vector2.Dot(down, r.Across));
            var front = endOn ? r.Along * Mathf.Sign(Vector2.Dot(down, r.Along) + 1e-4f) : r.Across * Mathf.Sign(Vector2.Dot(down, r.Across) + 1e-4f);
            if (b.enteredFromUphill) front = -front;
            float wide = endOn ? r.depth : r.length, deep = endOn ? r.length : r.depth;
            v.buildings.Add(new SettlementBuilding(r.centre, front, wide, deep, pad.Floor, b.eaves, b.Rise, WallOf(b.walling), RoofOf(b.covering), b.roof == TundraRoof.LeanTo, Lived(b.use), 11003 + n * 37, HouseholdOf(b), WallingOf(b.walling)));
        }
    }

    static void PlaceWorks(SettlementPlan v)
    {
        foreach (var w in Works)
            switch (w.kind)
            {
                case TundraWorkKind.Corral:
                    for (int i = 1; i < w.points.Length; i++) v.bounds.Add((new[] { w.points[i - 1], w.points[i] }, VillageBound.DryStone));
                    break;
                case TundraWorkKind.DryingRack:
                case TundraWorkKind.SkinFrame:
                    v.racks.Add((w.points[0], w.points[^1]));
                    break;
                case TundraWorkKind.Midden:
                    v.heaps.Add((w.points, w.size));
                    break;
                case TundraWorkKind.PeatStack:
                    v.things.Add((QuarterThing.Woodpile, w.points[0], 0f));
                    break;
                case TundraWorkKind.MeatCache:
                case TundraWorkKind.Hearth:
                    v.things.Add((QuarterThing.Crate, w.points[0], 0f));
                    break;
            }
    }

    static void PlaceClutter(SettlementPlan v)
    {
        foreach (var c in Clutter)
            switch (c.kind)
            {
                case TundraClutterKind.Boat:
                case TundraClutterKind.Kayak:
                case TundraClutterKind.UpturnedBoat:
                    v.boats.Add((c.at, c.turn, c.kind != TundraClutterKind.Boat));
                    break;
                case TundraClutterKind.DryingRack:
                case TundraClutterKind.SkinFrame:
                    v.racks.Add((c.at - Facing(c.turn) * 0.8f, c.at + Facing(c.turn) * 0.8f));
                    break;
                case TundraClutterKind.PeatStack:
                    v.things.Add((QuarterThing.Woodpile, c.at, c.turn));
                    break;
                default:
                    v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.turn));
                    break;
            }
    }

    static SettlementHousehold HouseholdOf(TundraBuilding b)
    {
        var (lived, trade, standing) = b.use switch
        {
            TundraUse.House => (true, CottageTrade.Farmer, Plot(b.plot).standing == TundraStanding.Better ? Standing.Middle : Standing.Low),
            TundraUse.Cottage => (true, CottageTrade.Fisher, Standing.Low),
            _ => (false, CottageTrade.Fisher, Standing.Low),
        };
        return new SettlementHousehold(b.use.ToString(), b.name, lived, trade, standing);
    }

    static Vector2 Facing(float turn) => new(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));

    static string WallOf(TundraWalling w) => w switch
    {
        TundraWalling.Turf => CityLooks.Turf,
        TundraWalling.TurfOnStone => CityLooks.Rubble,
        _ => CityLooks.WornPlank,
    };

    static VillageWalling WallingOf(TundraWalling w) => w is TundraWalling.Plank or TundraWalling.Driftwood ? VillageWalling.Plank : VillageWalling.Rubble;

    static string RoofOf(TundraCovering covering) => covering switch
    {
        TundraCovering.Turf => CityLooks.Turf,
        TundraCovering.Hide => CityLooks.Cloth,
        _ => CityLooks.WornPlank,
    };

    static VillageBound BoundOf(TundraEdge e) => e switch
    {
        TundraEdge.StoneWall => VillageBound.DryStone,
        TundraEdge.TurfDyke => VillageBound.HedgeBank,
        _ => VillageBound.Paling,
    };

    static bool Lived(TundraUse use) => use is TundraUse.House or TundraUse.Cottage;
}
