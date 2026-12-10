using UnityEngine;

// The forest hamlet's plan (ForestVillage, the cloud's) as the test grounds draw it (C145): its pads seated, its cottages, hovels and sheds in the kit's plain parts (log walls, thatch, shingle, turf or bark), its tofts' wattle and pales, its tracks and rides worn, its log stacks and clutter; key forest-village over the forest's test ground.
public static class ForestVillageDrawn
{
    public const string Key = "forest-village";

    public static WorkedGround Make() => VillageGround.Make(Key, new ForestGround(), Of);

    public static VillageDrawing Of()
    {
        var v = new VillageDrawing();
        foreach (var pad in TestGroundVillages.ForestPads) v.pads.Add(VillageDrawing.Pad(pad.print.Corners(), pad.level, 0.6f));
        int n = 0;
        foreach (var b in ForestVillage.Buildings)
        {
            n++;
            if (b.roof == ForestVillage.Roof.None) continue;
            var pad = ForestVillage.PadOf(TestGroundVillages.ForestPads, b.name);
            float floor = pad != null ? pad.Floor : 0f;
            string wall = b.walls == ForestVillage.Walls.Plank ? CityLooks.WornPlank : CityLooks.Log;
            v.houses.Add(new VillageHouse(b.print.at, b.print.Front, b.print.wide, b.print.deep, floor, b.eaves, b.Ridge - b.eaves, wall, RoofOf(b.cover), b.roof == ForestVillage.Roof.LeanTo, Lived(b.use), 11003 + n * 47));
        }
        foreach (var plot in ForestVillage.Plots)
            for (int i = 0; i < plot.edge.Length && i < plot.bounds.Length; i++)
            {
                var kind = plot.bounds[i];
                if (kind is ForestVillage.Bound.Open or ForestVillage.Bound.Gate or ForestVillage.Bound.Hedge) continue;
                var line = new[] { plot.edge[i], plot.edge[(i + 1) % plot.edge.Length] };
                v.bounds.Add((line, kind == ForestVillage.Bound.Pales ? VillageBound.Paling : VillageBound.Wattle));
            }
        foreach (var lane in ForestVillage.Lanes) v.ways.Add((lane.line, lane.width * 0.5f));
        foreach (var w in ForestVillage.Works)
            if (w.kind is ForestVillage.WorkKind.LogStack or ForestVillage.WorkKind.Cordwood)
                v.things.Add((QuarterThing.Woodpile, w.print.at, FishingQuarter.Bearing(w.print.Front)));
        foreach (var c in ForestVillage.Things) v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.facing));
        return v.JoinEaves().Gated();
    }

    static string RoofOf(ForestVillage.Cover cover) => cover switch
    {
        ForestVillage.Cover.Turf => CityLooks.Turf,
        ForestVillage.Cover.Shingle or ForestVillage.Cover.Bark => CityLooks.WornPlank,
        _ => CityLooks.Thatch,
    };

    static bool Lived(ForestVillage.Use use) => use is ForestVillage.Use.Cottage or ForestVillage.Use.Hovel or ForestVillage.Use.Lodge or ForestVillage.Use.BurnersHut;
}
