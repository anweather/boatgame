using UnityEngine;

// The fjord village's plan as the settlement plan every place gives: its buildings' walls, roofs and households, its bounds, ways and things.
public static partial class FjordVillage
{
    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(Make(ground));

    public static SettlementPlan Settlement(FjordVillagePlan plan, string key = Key)
    {
        var v = new SettlementPlan(key);
        foreach (var pad in plan.Pads) v.pads.Add(new EarthPad(pad.centre, pad.size.x, pad.size.y, -pad.turn, pad.floor, 0.6f));
        int n = 0;
        foreach (var b in plan.buildings)
        {
            n++;
            if (b.use == FjordUse.Garden) continue;
            var pad = b.pad;
            var toDoor = b.door - pad.centre;
            bool endOn = Mathf.Abs(Vector2.Dot(toDoor, pad.Along)) * pad.size.y > Mathf.Abs(Vector2.Dot(toDoor, pad.Across)) * pad.size.x;
            var front = endOn ? pad.Along * Mathf.Sign(Vector2.Dot(toDoor, pad.Along)) : pad.Across * Mathf.Sign(Vector2.Dot(toDoor, pad.Across));
            float wide = endOn ? pad.size.y : pad.size.x, deep = endOn ? pad.size.x : pad.size.y;
            float rise = Mathf.Min(wide, deep) * 0.5f * Mathf.Tan(b.pitch * Mathf.Deg2Rad);
            var household = new SettlementHousehold(b.use.ToString(), b.name, b.use is FjordUse.Cottage or FjordUse.House, CottageTrade.Fisher, b.use == FjordUse.House ? Standing.Middle : Standing.Low);
            v.buildings.Add(new SettlementBuilding(pad.centre, front, wide, deep, pad.floor, b.eaves, rise, WallOf(b.use), RoofOf(b.roof), b.roof == FjordRoof.Lean, Lived(b.use), 7001 + n * 31, household, Walling(b.use, 7001 + n * 31)));
        }
        foreach (var plot in plan.plots)
            for (int i = 0; i < plot.edge.Length && i < plot.bounds.Length; i++)
            {
                var kind = plot.bounds[i];
                if (kind == FjordBound.None || kind == FjordBound.RetainingWall) continue;
                var line = new[] { plot.edge[i], plot.edge[(i + 1) % plot.edge.Length] };
                v.bounds.Add((line, kind switch { FjordBound.DryStoneWall => VillageBound.DryStone, FjordBound.PalingFence => VillageBound.Paling, _ => VillageBound.Wattle }));
            }
        foreach (var lane in plan.lanes) v.ways.Add((lane.line, lane.width * 0.5f));
        foreach (var w in plan.works)
        {
            var along = w.to - w.from;
            if (w.kind is FjordWorkKind.NetRack or FjordWorkKind.FishRack or FjordWorkKind.HayRack) v.racks.Add((w.from, w.to));
            else if (w.kind == FjordWorkKind.BoatStand) v.boats.Add(((w.from + w.to) * 0.5f, FishingQuarter.Bearing(along), false));
            else if (w.kind is FjordWorkKind.Slipway or FjordWorkKind.Landing) v.ways.Add((new[] { w.from, w.to }, w.width * 0.5f));
            else v.things.Add((QuarterThing.Crate, (w.from + w.to) * 0.5f, FishingQuarter.Bearing(along)));
        }
        foreach (var c in plan.clutter)
        {
            if (c.kind == FjordClutterKind.UpturnedBoat) v.boats.Add((c.at, c.turn, true));
            else v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.turn));
        }
        return v.JoinEaves().Gated();
    }

    static string WallOf(FjordUse use) => use switch
    {
        FjordUse.BoatShed or FjordUse.HayBarn or FjordUse.Store or FjordUse.Privy => CityLooks.WornPlank,
        _ => CityLooks.Rubble,
    };

    static string RoofOf(FjordRoof roof) => roof switch
    {
        FjordRoof.Turf => CityLooks.Turf,
        FjordRoof.Slate => CityLooks.Slate,
        FjordRoof.Lean => CityLooks.WornPlank,
        _ => CityLooks.Thatch,
    };

    static VillageWalling? Walling(FjordUse use, int seed) => use switch
    {
        FjordUse.House => VillageWalling.Limewash,
        FjordUse.Cottage => SettlementSums.Hash(seed, 1, 951) > 0.35f ? VillageWalling.Rubble : VillageWalling.Limewash,
        _ => null,
    };

    static bool Lived(FjordUse use) => use is FjordUse.Cottage or FjordUse.House or FjordUse.Smokehouse;
}
