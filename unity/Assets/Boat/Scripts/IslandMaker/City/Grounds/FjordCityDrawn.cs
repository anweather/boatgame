using UnityEngine;

// The fjord city's plan (FjordCity, C152) drawn with the fjord village on the fjord's test ground as the test grounds draw a village: the village as FjordVillageDrawn draws it, and the city's pads and terrace treads levelled, its buildings in the kit's plain parts by their use, paint and roof, its plots' walls and fences, its ways worn and its racks; key fjord-city. The bridges, the quay's crib, the retaining walls, the steps, the cranes and the painted boards are not the kit's yet.
public static class FjordCityDrawn
{
    public const string Key = "fjord-city";

    public static WorkedGround Make() => VillageGround.Make(Key, new FjordTestGround(), () => Of(FjordVillage.Plan, FjordCity.Plan));

    public static VillageDrawing Of(FjordVillagePlan village, FjordCityPlan city)
    {
        var v = FjordVillageDrawn.Of(village);
        var c = new VillageDrawing();
        foreach (var b in city.buildings) c.pads.Add(new EarthPad(b.pad.centre, b.pad.size.x, b.pad.size.y, -b.pad.turn, b.pad.floor, 0.6f));
        foreach (var p in city.plots)
        {
            if (p.kind != FjordCityPlotKind.Terrace) continue;
            int n = p.edge.Length / 2;
            for (int k = 0; k + 1 < n; k++) c.pads.Add(VillageDrawing.Pad(new[] { p.edge[k], p.edge[k + 1], p.edge[2 * n - 2 - k], p.edge[2 * n - 1 - k] }, p.floor, 0f));
        }
        int seed = 0;
        foreach (var b in city.buildings)
        {
            seed++;
            var pad = b.pad;
            var toDoor = b.door - pad.centre;
            bool endOn = Mathf.Abs(Vector2.Dot(toDoor, pad.Along)) * pad.size.y > Mathf.Abs(Vector2.Dot(toDoor, pad.Across)) * pad.size.x;
            var front = endOn ? pad.Along * Mathf.Sign(Vector2.Dot(toDoor, pad.Along)) : pad.Across * Mathf.Sign(Vector2.Dot(toDoor, pad.Across));
            float wide = endOn ? pad.size.y : pad.size.x, deep = endOn ? pad.size.x : pad.size.y;
            float rise = Mathf.Min(wide, deep) * 0.5f * Mathf.Tan(b.pitch * Mathf.Deg2Rad);
            c.houses.Add(new VillageHouse(pad.centre, front, wide, deep, pad.floor, b.eaves, rise, WallOf(b), RoofOf(b.roof), false, b.Home || b.use is FjordCityUse.FireHouse or FjordCityUse.Smithy or FjordCityUse.Smokehouse or FjordCityUse.Bakery, 9001 + seed * 37, Walling(b)));
        }
        foreach (var bound in city.Bounds)
        {
            if (bound.kind is FjordCityBoundKind.None or FjordCityBoundKind.RetainingWall) continue;
            c.bounds.Add((new[] { bound.a, bound.b }, bound.kind switch { FjordCityBoundKind.DryStoneWall => VillageBound.DryStone, FjordCityBoundKind.PicketFence => VillageBound.Paling, _ => VillageBound.Rails }));
        }
        foreach (var w in city.ways)
            if (w.kind is not FjordCityWayKind.Bridge and not FjordCityWayKind.Quay) c.ways.Add((w.line, w.width * 0.5f));
        foreach (var w in city.works)
        {
            if (w.kind is FjordCityWorkKind.FishRack or FjordCityWorkKind.NetRack or FjordCityWorkKind.HayRack) c.racks.Add((w.from, w.to));
            else if (w.kind is FjordCityWorkKind.Slipway or FjordCityWorkKind.Landing) c.ways.Add((new[] { w.from, w.to }, w.width * 0.5f));
        }
        c.JoinEaves();
        v.pads.AddRange(c.pads);
        v.houses.AddRange(c.houses);
        v.bounds.AddRange(c.bounds);
        v.ways.AddRange(c.ways);
        v.racks.AddRange(c.racks);
        return v;
    }

    static string WallOf(FjordCityBuilding b) => b.use switch
    {
        FjordCityUse.Boathouse or FjordCityUse.FireHouse or FjordCityUse.Smithy => CityLooks.Rubble,
        _ => b.paint switch
        {
            FjordCityPaint.Tar => CityLooks.Tarred,
            FjordCityPaint.Bare => CityLooks.WornPlank,
            _ => CityLooks.FreshPlank,
        },
    };

    static string RoofOf(FjordCityRoof roof) => roof switch
    {
        FjordCityRoof.Turf => CityLooks.Turf,
        FjordCityRoof.Slate => CityLooks.Slate,
        _ => CityLooks.OldPlank,
    };

    static VillageWalling Walling(FjordCityBuilding b) => b.use switch
    {
        FjordCityUse.Boathouse or FjordCityUse.FireHouse or FjordCityUse.Smithy => VillageWalling.Rubble,
        FjordCityUse.Cottage or FjordCityUse.Loft or FjordCityUse.FarmHouse or FjordCityUse.Byre => VillageWalling.Log,
        _ => VillageWalling.Plank,
    };
}
