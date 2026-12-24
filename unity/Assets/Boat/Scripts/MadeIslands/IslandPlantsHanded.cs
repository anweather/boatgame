using System.Collections.Generic;
using UnityEngine;

// An ordinary made island handed its planting (#202, IslandPlantsSwitch): what the planting is told of it (PlantedIsland) from its shape, its sites and its growth's trail, the ground's colours in its kind's patches, and the footpath worn from its landing to its best view, laid as a walker would wear it and left out where one of the island's own ways already runs. A great city's island and a kind with no rules are left as they were.
public static class IslandPlantsHanded
{
    public const float LandingRound = 9f, ViewRound = 5f, Wander = 1.1f, WalkedEvery = 5f, ShortestRun = 14f, BesideAWay = 2.4f, SiteShare = 0.9f;

    public static IslandGrowth Fill(IslandPlan plan, IslandShape shape, IslandSites sites, int worldSeed, MadeGround ground)
    {
        string biome = shape.recipe.biome.id;
        if (!IslandPlantsSwitch.On || sites?.city != null || PlantRules.Of(biome) == null) return null;
        int seed = unchecked(shape.recipe.seed * 31 + worldSeed * 7919);
        var from = GroundLayers.WeatherFrom(worldSeed);
        var growth = IslandGrowth.For(shape, sites, worldSeed, from, ground);
        var planted = new PlantedIsland { biome = biome, seed = seed, weatherFrom = growth.weatherFrom, peak = ground.Peak, thinned = shape.recipe.radius >= BusyGround.ThinnedFrom };
        if (DinosaurSwitch.On && sites != null && sites.grant == SiteGrant.Wild && WildWoods.Settles is { } settles) planted.wild = (solids, gone) => settles(worldSeed, plan.centre, shape, solids, gone);
        foreach (var w in shape.ways)
            for (int k = 1; k < w.points.Count; k++) planted.Add(new Vector2(w.points[k - 1].x, w.points[k - 1].z), new Vector2(w.points[k].x, w.points[k].z), w.halfWidth);
        foreach (var landing in growth.Landings()) planted.rounds.Add(new PlantedIsland.Round { at = landing, reach = LandingRound });
        if (sites != null)
            foreach (var s in sites.sites) planted.rounds.Add(new PlantedIsland.Round { at = s.at, reach = s.type.radius * SiteShare });
        if (growth.trail.points.Count > 1)
        {
            planted.view = growth.trail.view;
            planted.rounds.Add(new PlantedIsland.Round { at = growth.trail.view, reach = ViewRound });
            var walked = Walked(growth.trail.points, seed);
            foreach (var run in OffTheWays(walked, shape.ways))
            {
                planted.trodden.Add(run);
                for (int k = 1; k < run.Count; k++) planted.Add(run[k - 1], run[k], PlantedIsland.TroddenHalf);
            }
        }
        ground.covers = (look, at, colour) => IslandGroundCovers.Cover(biome, seed, MadeGround.GroundOf(look), colour, at);
        ground.trodden = IslandGroundCovers.Trodden(biome);
        plan.planted = planted;
        return growth;
    }

    public static List<Vector2> Walked(List<Vector3> points, int seed)
    {
        var line = new List<Vector2>();
        foreach (var p in points) line.Add(new Vector2(p.x, p.z));
        for (int round = 0; round < 2; round++)
        {
            var cut = new List<Vector2> { line[0] };
            for (int k = 1; k < line.Count; k++)
            {
                cut.Add(Vector2.Lerp(line[k - 1], line[k], 0.25f));
                cut.Add(Vector2.Lerp(line[k - 1], line[k], 0.75f));
            }
            cut.Add(line[line.Count - 1]);
            line = cut;
        }
        var walked = new List<Vector2> { line[0] };
        for (int k = 1; k < line.Count; k++)
        {
            var a = line[k - 1];
            var ab = line[k] - a;
            float length = ab.magnitude;
            if (length < 1e-3f) continue;
            var side = new Vector2(-ab.y, ab.x) / length;
            int parts = Mathf.Max(1, Mathf.RoundToInt(length / WalkedEvery));
            for (int s = 1; s <= parts; s++)
            {
                var p = a + ab * (s / (float)parts);
                bool last = k == line.Count - 1 && s == parts;
                walked.Add(last ? p : p + side * ((PlantFields.At(seed, 21, p, 13f) - 0.5f) * 2f * Wander));
            }
        }
        return walked;
    }

    static List<List<Vector2>> OffTheWays(List<Vector2> line, List<Way> ways)
    {
        var runs = new List<List<Vector2>>();
        List<Vector2> run = null;
        foreach (var p in line)
        {
            bool on = false;
            foreach (var w in ways)
                if (w.kind != WayKind.Bridge && w.NearestWithin(p, w.halfWidth + BesideAWay, out float d, out _) && d < w.halfWidth + BesideAWay) on = true;
            if (!on)
            {
                run ??= new List<Vector2>();
                run.Add(p);
                continue;
            }
            if (run != null && run.Count > 1) runs.Add(run);
            run = null;
        }
        if (run != null && run.Count > 1) runs.Add(run);
        runs.RemoveAll(r => LengthOf(r) < ShortestRun);
        return runs;
    }

    static float LengthOf(List<Vector2> line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Count; k++) sum += (line[k] - line[k - 1]).magnitude;
        return sum;
    }
}
