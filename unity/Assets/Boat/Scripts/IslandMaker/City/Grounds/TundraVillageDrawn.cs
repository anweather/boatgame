using UnityEngine;

// The tundra village's plan (TundraVillage, the cloud's) as the test grounds draw it (C145): its pads levelled, its turf houses, huts, store and fish shed in the kit's plain parts by their walling and covering, each fronting down the scarp, its plots' turf dykes, stone walls and driftwood fences, the corral's walls, its paths worn, its racks and skin frames, its boats hauled up and its clutter; key tundra-village over the tundra's test ground.
public static class TundraVillageDrawn
{
    public const string Key = "tundra-village";

    public static WorkedGround Make() => VillageGround.Make(Key, new TundraTestGround(), Of);

    public static VillageDrawing Of()
    {
        var v = new VillageDrawing();
        foreach (var pad in TestGroundVillages.TundraPads)
            if (pad.kind != TundraPadKind.Posts) v.pads.Add(new EarthPad(pad.rect.centre, pad.rect.length, pad.rect.depth, -pad.rect.turn, pad.Floor, 0.6f));
        int n = 0;
        foreach (var b in TundraVillage.Buildings)
        {
            n++;
            var pad = TundraVillage.Pad(TestGroundVillages.TundraPads, b.pad);
            var down = pad.Front;
            if (down.sqrMagnitude < 1e-6f) down = Vector2.down;
            var r = b.footprint;
            bool endOn = Mathf.Abs(Vector2.Dot(down, r.Along)) > Mathf.Abs(Vector2.Dot(down, r.Across));
            var front = endOn ? r.Along * Mathf.Sign(Vector2.Dot(down, r.Along) + 1e-4f) : r.Across * Mathf.Sign(Vector2.Dot(down, r.Across) + 1e-4f);
            if (b.enteredFromUphill) front = -front;
            float wide = endOn ? r.depth : r.length, deep = endOn ? r.length : r.depth;
            v.houses.Add(new VillageHouse(r.centre, front, wide, deep, pad.Floor, b.eaves, b.Rise, WallOf(b.walling), RoofOf(b.covering), b.roof == TundraRoof.LeanTo, Lived(b.use), 11003 + n * 37, WallingOf(b.walling)));
        }
        foreach (var plot in TundraVillage.Plots)
        {
            if (plot.name == TundraVillage.CorralPlot) continue;
            for (int i = 0; i < plot.boundary.Length && i < plot.edges.Length; i++)
            {
                var kind = plot.edges[i];
                if (kind is TundraEdge.Open or TundraEdge.Water) continue;
                var line = new[] { plot.boundary[i], plot.boundary[(i + 1) % plot.boundary.Length] };
                v.bounds.Add((line, BoundOf(kind)));
            }
        }
        foreach (var lane in TundraVillage.Lanes) v.ways.Add((lane.points, lane.width * 0.5f));
        foreach (var w in TundraVillage.Works)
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
        foreach (var c in TundraVillage.Clutter)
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
        return v.JoinEaves().Gated();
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
