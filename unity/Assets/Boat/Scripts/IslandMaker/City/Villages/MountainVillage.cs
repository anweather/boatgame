using System.Collections.Generic;
using UnityEngine;

// The mountain hamlet's plan on the mountain test ground (C145, the user 2026-12-09): plain data the PC draws later, every building on a pad (a footprint and its wanted floor, chosen from the ground) that earthwork (C144) cuts and fills to; the lanes as centre lines with widths, the plots and what bounds them, the buildings (footprint, eaves, roof, use, age, state), the yards, the works (mill, leat, quarry, spoil) and the clutter, each a fixed place, never a seed. Metres on the ground, x east and z north.
public static partial class MountainVillage
{
    public const float West = 296f, East = 440f, South = 484f, North = 640f;

    public static MountainPad[] PadsOn(ISettlementGround ground) => System.Array.ConvertAll(PadPlan, p => p.On(ground));

    public static MountainPad Pad(IReadOnlyList<MountainPad> pads, string name)
    {
        foreach (var p in pads)
            if (p.name == name) return p;
        return null;
    }

    public static MountainPlot Plot(string name)
    {
        foreach (var p in Plots)
            if (p.name == name) return p;
        return null;
    }

    public static float Grade(ISettlementGround ground, MountainLane lane, float run = 8f) => Steepest(ground, lane, run).grade;

    public static (float grade, Vector2 at) Steepest(ISettlementGround ground, MountainLane lane, float run = 8f)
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

    public static bool Inside(Vector2[] poly, Vector2 p) => VillageShapes.Inside(poly, p);

    public static float ToSegment(Vector2 p, Vector2 a, Vector2 b) => VillageShapes.ToSegment(p, a, b);

    public static float Smoothed(ISettlementGround ground, Vector2 p) => VillageShapes.Smoothed(ground, p);

    static Vector2 P(float x, float z) => new(x, z);

    public const string Key = "mountain-village";

    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(PadsOn(ground));

    public static SettlementPlan Settlement(IReadOnlyList<MountainPad> pads)
    {
        var v = new SettlementPlan(Key);
        foreach (var pad in pads) v.pads.Add(new EarthPad(pad.rect.centre, pad.rect.length, pad.rect.depth, -pad.rect.turn, pad.Floor, 0.6f));
        int n = 0;
        foreach (var b in Buildings)
        {
            n++;
            var pad = Pad(pads, b.pad);
            var down = pad.Downhill;
            var r = b.footprint;
            bool endOn = Mathf.Abs(Vector2.Dot(down, r.Along)) > Mathf.Abs(Vector2.Dot(down, r.Across));
            var front = endOn ? r.Along * Mathf.Sign(Vector2.Dot(down, r.Along) + 1e-4f) : r.Across * Mathf.Sign(Vector2.Dot(down, r.Across) + 1e-4f);
            if (b.enteredFromUphill) front = -front;
            float wide = endOn ? r.depth : r.length, deep = endOn ? r.length : r.depth;
            var walling = b.walling == MountainWalling.RubbleAndLog ? VillageWalling.RubbleAndLog : (VillageWalling?)null;
            string wall = b.walling == MountainWalling.Log || b.use is MountainUse.Woodshed or MountainUse.SplittingShed or MountainUse.FieldBarn ? CityLooks.Log : CityLooks.Rubble;
            v.buildings.Add(new SettlementBuilding(r.centre, front, wide, deep, pad.Floor, b.eaves, b.Rise, wall, RoofOf(b.covering), b.roof == MountainRoof.LeanTo, Lived(b.use), 9007 + n * 41, HouseholdOf(b), walling));
        }
        foreach (var plot in Plots)
            for (int i = 0; i < plot.boundary.Length && i < plot.edges.Length; i++)
            {
                var kind = plot.edges[i];
                if (kind is MountainEdge.Open or MountainEdge.Stream or MountainEdge.RetainingWall) continue;
                var line = new[] { plot.boundary[i], plot.boundary[(i + 1) % plot.boundary.Length] };
                v.bounds.Add((line, kind switch
                {
                    MountainEdge.DryStoneWall => VillageBound.DryStone,
                    MountainEdge.Hedge => VillageBound.HedgeBank,
                    MountainEdge.PostAndRail => VillageBound.Rails,
                    _ => VillageBound.Wattle,
                }));
            }
        foreach (var lane in Lanes) v.ways.Add((lane.points, lane.width * 0.5f));
        foreach (var w in Works)
            if (w.kind == MountainWorkKind.SpoilHeap) v.heaps.Add((w.points, w.size));
        foreach (var c in Clutter)
        {
            if (c.kind == MountainClutterKind.DryingRack) v.racks.Add((c.at - Facing(c.turn) * 1.5f, c.at + Facing(c.turn) * 1.5f));
            else v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.turn));
        }
        return v.JoinEaves().Gated();
    }

    static SettlementHousehold HouseholdOf(MountainBuilding b)
    {
        var (lived, trade, standing) = b.use switch
        {
            MountainUse.House => (true, CottageTrade.Farmer, Standing.Middle),
            MountainUse.Cottage => (true, CottageTrade.Quarrier, Standing.Low),
            MountainUse.MillerHouse => (true, CottageTrade.Miller, Standing.Middle),
            _ => (false, CottageTrade.Quarrier, Standing.Low),
        };
        return new SettlementHousehold(b.use.ToString(), b.name, lived, trade, standing);
    }

    static Vector2 Facing(float turn) => new(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));

    static string RoofOf(MountainCovering covering) => covering switch
    {
        MountainCovering.Slate => CityLooks.Slate,
        MountainCovering.Turf => CityLooks.Turf,
        _ => CityLooks.WornPlank,
    };

    static bool Lived(MountainUse use) => use is MountainUse.House or MountainUse.Cottage or MountainUse.MillerHouse or MountainUse.Bakehouse;
}
