using UnityEngine;

// The field village's plan (FieldVillage, the cloud's) as the test grounds draw it (C145): its pads levelled, its farmhouses, barns, smithy, mill and cottages in the kit's plain parts by their walls and cover, its plots' walls, hedges and fences, its lanes worn, its clutter; key field-village over the field's test ground.
public static class FieldVillageDrawn
{
    public const string Key = "field-village";

    public static WorkedGround Make() => VillageGround.Make(Key, new FieldGround(), () => Of(TestGroundVillages.Field));

    public static VillageDrawing Of(FieldVillage.Plan plan)
    {
        var v = new VillageDrawing();
        foreach (var pad in plan.Pads)
            if (pad != null && pad.footprint.Length == 4) v.pads.Add(VillageDrawing.Pad(pad.footprint, pad.floor, 0.6f));
        int n = 0;
        foreach (var b in plan.buildings)
        {
            n++;
            float floor = b.pad != null ? b.pad.floor : Mathf.Max(b.floorAtLeast, 0f);
            float rise = b.Ridge - b.eaves;
            string wall = b.wall is FieldVillage.WallOf.Board or FieldVillage.WallOf.Frame || b.open ? CityLooks.WornPlank : CityLooks.Rubble;
            v.houses.Add(new VillageHouse(b.at, b.face, b.along, b.across, floor, b.eaves, rise, wall, RoofOf(b.cover), b.roof == FieldVillage.RoofForm.Lean, Lived(b.use), 10009 + n * 43, Walling(b, wall, 10009 + n * 43)));
        }
        foreach (var plot in plan.plots)
            foreach (var side in plot.sides)
            {
                if (side.kind is FieldVillage.Bound.None or FieldVillage.Bound.Hedge) continue;
                v.bounds.Add((side.line, side.kind switch
                {
                    FieldVillage.Bound.DryWall or FieldVillage.Bound.Wall => VillageBound.DryStone,
                    FieldVillage.Bound.Picket => VillageBound.Paling,
                    FieldVillage.Bound.Rails => VillageBound.Rails,
                    _ => VillageBound.Wattle,
                }));
            }
        foreach (var lane in plan.lanes) v.ways.Add((lane.line, lane.width * 0.5f));
        foreach (var c in plan.clutter) v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.turn));
        return v.JoinEaves().Gated();
    }

    static string RoofOf(FieldVillage.Cover cover) => cover switch
    {
        FieldVillage.Cover.StoneSlate => CityLooks.Slate,
        FieldVillage.Cover.Shingle => CityLooks.WornPlank,
        _ => CityLooks.Thatch,
    };

    static VillageWalling? Walling(FieldVillage.Building b, string wall, int seed)
    {
        if (b.wall == FieldVillage.WallOf.Cob) return VillageWalling.Cob;
        if (wall != CityLooks.Rubble) return null;
        if (b.use is FieldVillage.Use.Manor or FieldVillage.Use.MillHouse) return VillageWalling.Limewash;
        bool lived = b.use is FieldVillage.Use.Farmhouse or FieldVillage.Use.Cottage;
        return lived && TestGround.Hash(seed, 1, 955) > 0.1f ? VillageWalling.Limewash : VillageWalling.Rubble;
    }

    static bool Lived(FieldVillage.Use use) => use is FieldVillage.Use.Farmhouse or FieldVillage.Use.Cottage or FieldVillage.Use.Smithy or FieldVillage.Use.MillHouse or FieldVillage.Use.Manor;
}
