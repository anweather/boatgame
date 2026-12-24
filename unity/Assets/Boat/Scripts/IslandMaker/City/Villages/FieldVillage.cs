using System.Collections.Generic;
using UnityEngine;

// The field ground's village as a plan (C145, the village brief): a farming village strung along the sunken lane among the hedged fields, its parts as plain data for the PC to draw: lanes as centre lines with widths, plots with their bounds, buildings each on a pad (its footprint and wanted floor, cut and filled later by the earthwork, C144), yards, the works, trees and clutter points; every place fixed data or a fixed hash, never a seed.
public static partial class FieldVillage
{
    public const float LaneFront = 5.4f, TrackFront = 2.4f, Apron = 0.8f, ScarFrom = 0.45f, WallFrom = 0.45f, PadStep = 0.5f;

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

    public static bool Inside(Vector2[] poly, Vector2 p) => VillageShapes.Inside(poly, p);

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
