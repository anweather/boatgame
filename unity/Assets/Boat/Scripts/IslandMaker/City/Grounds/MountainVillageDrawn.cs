using UnityEngine;

// The mountain hamlet's plan (MountainVillage, the cloud's) as the test grounds draw it (C145): its pads levelled, its farmhouses, barns, mill and cottages in the kit's plain parts by their walling and covering, each fronting down the hill (or up it where entered from uphill), its plots' walls and fences, its lanes worn, its clutter, its quarry's spoil heap; key mountain-village over the mountain's test ground.
public static class MountainVillageDrawn
{
    public const string Key = "mountain-village";

    public static WorkedGround Make() => VillageGround.Make(Key, new MountainTestGround(), Of);

    public static VillageDrawing Of()
    {
        var v = new VillageDrawing();
        foreach (var pad in TestGroundVillages.MountainPads) v.pads.Add(PadOf(pad.rect, pad.Floor));
        int n = 0;
        foreach (var b in MountainVillage.Buildings)
        {
            n++;
            var pad = MountainVillage.Pad(TestGroundVillages.MountainPads, b.pad);
            var down = pad.Downhill;
            var r = b.footprint;
            bool endOn = Mathf.Abs(Vector2.Dot(down, r.Along)) > Mathf.Abs(Vector2.Dot(down, r.Across));
            var front = endOn ? r.Along * Mathf.Sign(Vector2.Dot(down, r.Along) + 1e-4f) : r.Across * Mathf.Sign(Vector2.Dot(down, r.Across) + 1e-4f);
            if (b.enteredFromUphill) front = -front;
            float wide = endOn ? r.depth : r.length, deep = endOn ? r.length : r.depth;
            var walling = b.walling == MountainWalling.RubbleAndLog ? VillageWalling.RubbleAndLog : (VillageWalling?)null;
            string wall = b.walling == MountainWalling.Log || b.use is MountainUse.Woodshed or MountainUse.SplittingShed or MountainUse.FieldBarn ? CityLooks.Log : CityLooks.Rubble;
            v.houses.Add(new VillageHouse(r.centre, front, wide, deep, pad.Floor, b.eaves, b.Rise, wall, RoofOf(b.covering), b.roof == MountainRoof.LeanTo, Lived(b.use), 9007 + n * 41, walling));
        }
        foreach (var plot in MountainVillage.Plots)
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
        foreach (var lane in MountainVillage.Lanes) v.ways.Add((lane.points, lane.width * 0.5f));
        foreach (var w in MountainVillage.Works)
            if (w.kind == MountainWorkKind.SpoilHeap) v.heaps.Add((w.points, w.size));
        foreach (var c in MountainVillage.Clutter)
        {
            if (c.kind == MountainClutterKind.DryingRack) v.racks.Add((c.at - Facing(c.turn) * 1.5f, c.at + Facing(c.turn) * 1.5f));
            else v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.turn));
        }
        return v.JoinEaves().Gated();
    }

    static Vector2 Facing(float turn) => new(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));

    static EarthPad PadOf(MountainRect r, float floor) => new(r.centre, r.length, r.depth, -r.turn, floor, 0.6f);

    static string RoofOf(MountainCovering covering) => covering switch
    {
        MountainCovering.Slate => CityLooks.Slate,
        MountainCovering.Turf => CityLooks.Turf,
        _ => CityLooks.WornPlank,
    };

    static bool Lived(MountainUse use) => use is MountainUse.House or MountainUse.Cottage or MountainUse.MillerHouse or MountainUse.Bakehouse;
}
