using System.Collections.Generic;
using UnityEngine;

// An ordinary made island handed its planting (#202, IslandPlantsSwitch): what the planting is told of it (PlantedIsland) from its shape, its sites and its growth's trail, the ground's colours in its kind's patches, and the footpath worn from its landing to its best view, laid as a walker would wear it, its bends rounded, and left out where one of the island's own ways already runs. A great city's island and a kind with no rules are left as they were.
public static class IslandPlantsHanded
{
    public const float LandingRound = 9f, ViewRound = 5f, Wander = 1.1f, WalkedEvery = 5f, ShortestRun = 14f, BesideAWay = 2.4f, SiteShare = 0.9f, PavedRim = 3f, BalkIn = 1.2f, BalkHalf = 0.42f, BalkWear = 0.62f;

    static int SeedOf(IslandShape shape, int worldSeed) => unchecked(shape.recipe.seed * 31 + worldSeed * 7919);

    static PlantedIsland Begun(IslandPlan plan, IslandShape shape, int worldSeed, MadeGround ground)
    {
        var from = GroundLayers.WeatherFrom(worldSeed);
        return new PlantedIsland { biome = shape.recipe.biome.id, seed = SeedOf(shape, worldSeed), weatherFrom = from.sqrMagnitude > 1e-6f ? from.normalized : Vector2.up, wind = PrevailingWind.From(worldSeed, plan.centre), peak = ground.Peak, bySquares = shape.recipe.radius >= PlantSquares.From || shape.lived != null, Clings = shape.Clothed ? IslandShape.GreenSlope - IslandShape.CliffSlope : 0f };
    }

    public static void FillFromAfar(IslandPlan plan, IslandShape shape, int worldSeed, MadeGround ground, IslandSites sites = null, PlantedIsland before = null)
    {
        string biome = shape.recipe.biome.id;
        if (!IslandPlantsSwitch.On || PlantRules.Of(biome) == null) return;
        int seed = SeedOf(shape, worldSeed);
        plan.woodsAfar = Begun(plan, shape, worldSeed, ground);
        foreach (var w in shape.ways)
            for (int k = 1; k < w.points.Count; k++) plan.woodsAfar.Add(new Vector2(w.points[k - 1].x, w.points[k - 1].z), new Vector2(w.points[k].x, w.points[k].z), w.halfWidth);
        if (sites != null)
            foreach (var s in sites.sites) plan.woodsAfar.rounds.Add(new PlantedIsland.Round { at = s.at, reach = s.type.radius * SiteShare });
        else if (before != null) plan.woodsAfar.rounds.AddRange(before.rounds);
        ground.covers = (look, at, colour) => IslandGroundCovers.Cover(biome, seed, MadeGround.GroundOf(look), colour, at);
        ground.trodden = IslandGroundCovers.Trodden(biome);
    }

    public static IslandGrowth Fill(IslandPlan plan, IslandShape shape, IslandSites sites, int worldSeed, MadeGround ground, LandKept land = null)
    {
        string biome = shape.recipe.biome.id;
        if (!IslandPlantsSwitch.On || sites?.city != null && !SleepingBody.Is(shape.recipe) && shape.lived == null || PlantRules.Of(biome) == null) return null;
        int seed = SeedOf(shape, worldSeed);
        var from = GroundLayers.WeatherFrom(worldSeed);
        var growth = IslandGrowth.For(shape, sites, worldSeed, from, ground, PrevailingWind.From(worldSeed, plan.centre), land);
        var planted = Begun(plan, shape, worldSeed, ground);
        if (shape.Old is { } old)
            foreach (var tor in old.Tors()) planted.tors.Add(new PlantedIsland.Round { at = new Vector2(tor.x, tor.y), reach = tor.z });
        if (DinosaurSwitch.On && sites != null && sites.grant == SiteGrant.Wild && WildWoods.Settles is { } settles) planted.wild = (solids, gone) => settles(worldSeed, plan.centre, shape, solids, gone);
        foreach (var w in shape.ways)
            for (int k = 1; k < w.points.Count; k++) planted.Add(new Vector2(w.points[k - 1].x, w.points[k - 1].z), new Vector2(w.points[k].x, w.points[k].z), w.halfWidth);
        foreach (var landing in growth.Landings())
        {
            planted.rounds.Add(new PlantedIsland.Round { at = landing, reach = LandingRound });
            if (shape.GroundAt(landing) != IslandGround.Beach) planted.landings.Add(new PlantedIsland.Round { at = landing, reach = OffTheSand(shape, landing) });
        }
        if (sites?.city != null) RoundTheCity(planted, sites.city);
        if (sites != null)
            foreach (var s in sites.sites)
                if (shape.lived == null || s.type.work != SiteWork.City) planted.rounds.Add(new PlantedIsland.Round { at = s.at, reach = s.type.radius * SiteShare });
        if (sites?.city == null && growth.trail.points.Count > 1)
        {
            planted.view = growth.trail.view;
            (planted.overlook, planted.viewStands) = (growth.trail.over, growth.trail.eye.y);
            planted.rounds.Add(new PlantedIsland.Round { at = growth.trail.view, reach = ViewRound });
            var walked = Rounded(Walked(growth.trail.points, seed));
            if (shape.recipe.Years > 0) (planted.stoodAt, planted.looksOver, walked) = (growth.trail.view, growth.trail.over, TrailKeptGentle.Kept(walked, growth.trail.points, p => shape.Height(p)));
            foreach (var p in walked) planted.steep[p] = Slope(shape, p);
            foreach (var run in OffTheWays(walked, shape.ways))
            {
                planted.trodden.Add(run);
                for (int k = 1; k < run.Count; k++) planted.Add(run[k - 1], run[k], PlantedIsland.TroddenHalf);
            }
        }
        if (shape.lived != null) Living(planted, shape.lived, sites?.city);
        if (shape.Left is { } left)
            for (int k = 1; k < left.channels.Count; k++)
                if (left.channels[k] is { z: > 0f } on) planted.Add(new Vector2(left.channels[k - 1].x, left.channels[k - 1].y), new Vector2(on.x, on.y), on.z);
        foreach (var f in shape.fields)
            if (f.whole != null)
                foreach (var balk in f.Balks(BalkIn)) planted.streets.Add(new PlantedIsland.Street { line = balk, half = BalkHalf, wear = BalkWear });
        ground.covers = (look, at, colour) => IslandGroundCovers.Cover(biome, seed, MadeGround.GroundOf(look), colour, at);
        if (planted.living is { } living && biome != PlantRules.LivingBiome)
        {
            var tones = new LivedTones(biome, seed, shape.lived, living, p => shape.GroundAt(p));
            ground.covers = (look, at, colour) => tones.At(MadeGround.GroundOf(look), colour, at);
        }
        if (planted.living != null) planted.living = new LivingByStreams(planted.living, ground.InABed);
        ground.trodden = IslandGroundCovers.Trodden(biome);
        plan.planted = planted;
        return growth;
    }

    public static void Living(PlantedIsland planted, GrownLand grown, CityPlan city)
    {
        planted.living = grown;
        if (city != null)
            Paved(planted, city);
        if (city != null)
            foreach (var p in city.open) planted.rounds.Add(new PlantedIsland.Round { at = p.at, reach = Mathf.Max(p.width, p.depth) * 0.5f });
        foreach (var t in grown.tracks)
        {
            planted.streets.Add(new PlantedIsland.Street { line = t.line, half = t.half, wear = PlantedIsland.TroddenWear });
            for (int k = 1; k < t.line.Count; k++) planted.Add(t.line[k - 1], t.line[k], t.half);
        }
    }

    static void Paved(PlantedIsland planted, CityPlan city)
    {
        foreach (var a in city.areas)
        {
            if (a.form != null)
                for (int k = 0; k < a.form.rim.Count; k++) planted.Add(a.at, a.form.rim[k], PavedRim);
            if (a.radius > 0f) planted.Add(a.at, a.at, a.form != null ? a.form.Within : a.radius);
        }
        foreach (var p in city.plots)
        {
            var along = p.front.normalized * Mathf.Max(0f, (p.depth - p.width) * 0.5f);
            planted.Add(p.at - along, p.at + along, Mathf.Min(p.width, p.depth) * 0.5f);
        }
    }

    static void RoundTheCity(PlantedIsland planted, CityPlan city)
    {
        foreach (var s in city.streets)
            for (int k = 1; k < s.way.points.Count; k++) planted.Add(new Vector2(s.way.points[k - 1].x, s.way.points[k - 1].z), new Vector2(s.way.points[k].x, s.way.points[k].z), s.way.halfWidth);
        foreach (var p in city.plots) planted.rounds.Add(new PlantedIsland.Round { at = p.at, reach = new Vector2(p.width, p.depth).magnitude * 0.5f });
        foreach (var a in city.areas) planted.rounds.Add(new PlantedIsland.Round { at = a.at, reach = Mathf.Max(a.radius, new Vector2(a.width, a.depth).magnitude * 0.35f) });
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

    public const float BendEvery = 0.4f, BendMoves = 1.7f, BendKeeps = 0.04f, SlopeOver = 1.5f;
    public const int BendRounds = 40;

    public static List<Vector2> Rounded(List<Vector2> line, float moves = BendMoves)
    {
        var fine = new List<Vector2> { line[0] };
        for (int k = 1; k < line.Count; k++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((line[k] - line[k - 1]).magnitude / BendEvery));
            for (int s = 1; s <= parts; s++) fine.Add(Vector2.Lerp(line[k - 1], line[k], s / (float)parts));
        }
        var was = fine.ToArray();
        for (int round = 0; round < BendRounds; round++)
            for (int k = 1; k < fine.Count - 1; k++)
            {
                var off = Vector2.Lerp(fine[k], (fine[k - 1] + fine[k + 1]) * 0.5f, 0.8f) - was[k];
                fine[k] = was[k] + (off.magnitude > moves ? off.normalized * moves : off);
            }
        var kept = new List<Vector2> { fine[0] };
        int from = 0;
        for (int k = 2; k < fine.Count; k++)
        {
            bool bends = (fine[k] - fine[from]).magnitude > WalkedEvery;
            for (int j = from + 1; j < k && !bends; j++) bends = ForestTrees.FromLine(fine[j], fine[from], fine[k]) > BendKeeps;
            if (!bends) continue;
            kept.Add(fine[k - 1]);
            from = k - 1;
        }
        kept.Add(fine[fine.Count - 1]);
        return kept;
    }

    static float OffTheSand(IslandShape shape, Vector2 landing)
    {
        var way = landing.sqrMagnitude > 1f ? landing.normalized : Vector2.up;
        float clear = 0f;
        while (clear < PlantedIsland.LandingOut + PlantedIsland.LandingWide && shape.GroundAt(landing + way * (clear + 0.5f)) != IslandGround.Beach) clear += 0.5f;
        return clear - PlantedIsland.LandingWide;
    }

    static float Slope(IslandShape shape, Vector2 p)
    {
        float x = shape.Height(p + Vector2.right * SlopeOver) - shape.Height(p - Vector2.right * SlopeOver), y = shape.Height(p + Vector2.up * SlopeOver) - shape.Height(p - Vector2.up * SlopeOver);
        return Mathf.Sqrt(x * x + y * y) / (2f * SlopeOver);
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
