using UnityEngine;

// The coast's cove hamlet's plan (CoastalVillage, the cloud's) as the test grounds draw it (C145): its pads levelled, its buildings as cottages in the kit's plain parts by their cover, its plots' walls, hedges and fences, its ways worn, its boats, net racks and clutter; key coastal-village over the coast's test ground.
public static class CoastalVillageDrawn
{
    public const string Key = "coastal-village";

    public static WorkedGround Make() => VillageGround.Make(Key, new CoastalTestGround(), () => Of(TestGroundVillages.Coastal));

    public static VillageDrawing Of(CoastalVillagePlan plan)
    {
        var v = new VillageDrawing();
        foreach (var pad in plan.Pads()) v.pads.Add(VillageDrawing.Pad(pad.corners, pad.level, 0.6f));
        int n = 0;
        foreach (var b in plan.buildings)
        {
            n++;
            float span = b.roof == CoastalRoofForm.LeanTo ? b.depth : b.depth * 0.5f;
            float rise = span * Mathf.Tan(b.pitch * Mathf.Deg2Rad);
            string wall = b.cover == CoastalRoofCover.Boards || b.use is CoastalUse.Pigsty or CoastalUse.Privy ? CityLooks.WornPlank : CityLooks.Rubble;
            v.houses.Add(new VillageHouse(b.at, b.front, b.width, b.depth, b.Floor, b.eaves, rise, wall, RoofOf(b.cover), b.roof == CoastalRoofForm.LeanTo, Lived(b.use), 8003 + n * 37, Walling(b, wall, 8003 + n * 37)));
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
        if (lived && b.standing == CoastalStanding.Middling) return TestGround.Hash(seed, 1, 953) > 0f ? VillageWalling.Limewash : VillageWalling.Rubble;
        return lived && TestGround.Hash(seed, 2, 953) > 0.6f ? VillageWalling.Limewash : VillageWalling.Rubble;
    }

    static bool Lived(CoastalUse use) => use is CoastalUse.Cottage or CoastalUse.House or CoastalUse.Alehouse or CoastalUse.BarkingHouse or CoastalUse.WashHouse;
}
