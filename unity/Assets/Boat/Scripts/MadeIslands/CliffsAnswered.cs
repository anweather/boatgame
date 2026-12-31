using System.Collections.Generic;
using UnityEngine;

// What the broken cliffs ask of an island (#1660, LandPlan/CliffsHanded), answered for the made islands and the grown home as the game and the Editor load: its rock by its biome, its seed, what must be spared (CliffsKept) and its cliffs' and turf's colours. The forest island has cut cliffs of its own and the valley isle its own ground, so they are not answered for, but for the valley isle worn by the ages (WornValleyCliffs); nor is a city roped to a living back (CityPlan.lashed), whose steep side is hide and not stone (#1794).
public static class CliffsAnswered
{
    public const int HomeRockSeed = 1660;
    public const string HomeBiome = "palms";

    static string HomeRock => RockKind.Chalk.name;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    public static void Fill() => CliffsHanded.AnsweredBy(For);

    public static CliffsAsked For(IslandPlan plan, int worldSeed, float[] heights, int n, float step, List<Vector2> trees, List<Vector2> palms)
    {
        if (plan.tall != null || heights == null && (plan.Grown != null || WornValleyCliffs.Is(plan.made))) return null;
        if (plan.Grown != null) return Asked(HomeRock, HomeRockSeed, System.Array.Find(Biomes.All, b => b.id == HomeBiome), CliffsKept.OfHome(plan, trees, palms, heights, n, step));
        if (WornValleyCliffs.Is(plan.made)) return WornValleyCliffs.For(plan, trees, palms, heights, n, step);
        if (HomesLand.Under(plan.made) is not { } ground) return null;
        bool face = SeaFace.Is(ground.shape.recipe);
        if (face && (!CityRockSwitch.On || heights == null)) return null;
        if (heights == null) return FromAfar(plan, ground.shape);
        var bare = plan.bare;
        var sites = (IslandWorld.Current.Source as MadeIslands)?.SitesOn(worldSeed, plan.made);
        if (sites?.city is { lashed: true }) return null;
        var biome = ground.shape.recipe.biome;
        var planted = ground.shape.recipe.Years > 0 ? plan.planted : null;
        var trail = ground.shape.recipe.Years > 0 && planted == null ? CliffsKept.TrailOver(IslandGrowth.For(ground.shape, sites, worldSeed, GroundLayers.WeatherFrom(worldSeed), ground, PrevailingWind.From(worldSeed, plan.centre)), sites) : null;
        var kept = CliffsKept.Of(ground, plan.made, sites, trees, palms, bare == null ? null : p => bare(p), n, step, trail);
        if (planted != null) CliffsKept.Footpath(kept, planted, plan.made);
        if (plan.spared != null) kept.AddRange(plan.spared());
        var its = OfItsOwnRock(ground.shape.recipe, kept);
        if (face) its.page = LayerPage.PaleBeds;
        return its;
    }

    static CliffsAsked FromAfar(IslandPlan plan, IslandShape shape)
    {
        if (SleepingBody.Is(shape.recipe)) return null;
        var asked = OfItsOwnRock(shape.recipe, null);
        plan.GridPoints(out float step);
        var fine = new MadeGround(shape, plan.half, step);
        fine.Warm();
        asked.fine = fine;
        return asked;
    }

    static CliffsAsked OfItsOwnRock(IslandRecipe r, List<KeptRound> kept)
    {
        var asked = Asked(CliffsKept.RockOf(r.biome.id), r.seed, r.biome, kept);
        (asked.page, asked.wet) = (CliffsKept.PageOf(r.biome.id), r.biome.wetness > CliffsKept.WetFrom);
        asked.page = NoColumnsSwitch.PageFor(asked.page, asked.seed, CommandLine.Given);
        return asked;
    }

    static CliffsAsked Asked(string rock, int seed, Biome biome, List<KeptRound> kept) => new() { rock = rock, seed = seed, kept = kept, cliff = biome.Look(IslandGround.Cliff).colour, turf = biome.Look(IslandGround.High).colour };
}
