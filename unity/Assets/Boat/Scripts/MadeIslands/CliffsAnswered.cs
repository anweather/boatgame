using System.Collections.Generic;
using UnityEngine;

// What the broken cliffs ask of an island (#1660, LandPlan/CliffsHanded), answered for the made islands and the grown home as the game and the Editor load: its rock by its biome, its seed, what must be spared (CliffsKept) and its cliffs' and turf's colours. The forest island has cut cliffs of its own and the valley isle its own ground, so they are not answered for.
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

    public static CliffsAsked For(IslandPlan plan, int worldSeed, float[] heights, int n, float step, List<Vector2> standing)
    {
        if (plan.tall != null) return null;
        if (plan.Grown != null) return Asked(HomeRock, HomeRockSeed, System.Array.Find(Biomes.All, b => b.id == HomeBiome), CliffsKept.OfHome(plan, standing, heights, n, step));
        if (plan.made is not MadeGround ground) return null;
        var bare = plan.bare;
        var sites = (IslandWorld.Current.Source as MadeIslands)?.SitesOn(worldSeed, ground);
        var biome = ground.shape.recipe.biome;
        return Asked(CliffsKept.RockOf(biome.id), ground.shape.recipe.seed, biome, CliffsKept.Of(ground, sites, standing, bare == null ? null : p => bare(p), n, step));
    }

    static CliffsAsked Asked(string rock, int seed, Biome biome, List<KeptRound> kept) => new() { rock = rock, seed = seed, kept = kept, cliff = biome.Look(IslandGround.Cliff).colour, turf = biome.Look(IslandGround.High).colour };
}
