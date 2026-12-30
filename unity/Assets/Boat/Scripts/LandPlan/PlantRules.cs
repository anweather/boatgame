using System.Collections.Generic;
using UnityEngine;

// The rules each kind of ordinary island is planted by (#202), in the order they are laid, the trees (those with a crown) first; the colours its ground takes in the same drifts are IslandGroundCovers'. Every kind has besides them what its beaches are strewn with (PlantBeaches) and what holds on its steep banks (PlantBanks).
public static partial class PlantRules
{
    public const string ConeBiome = PlantFields.ConeBiome, SaltBiome = PlantFields.SaltBiome, GiantBiome = PlantFields.GiantBiome;

    static readonly Dictionary<string, PlantRule[]> byBiome = new()
    {
        ["downs"] = Downs(),
        ["thorn"] = Thorn(),
        ["birdmount"] = BirdMountain(),
        ["pines"] = Pines(),
        ["palms"] = PalmIsle(),
        ["jungle"] = Jungle(),
        ["mangrove"] = Mangrove(),
        ["organ"] = Organ(),
        [PlantFields.ConeBiome] = Cone(),
        ["moor"] = Moor(),
        [HomePlanted.Biome] = Home(),
        [PlantFields.SaltBiome] = SaltPans(),
        ["ice"] = Skerry(),
        ["glass"] = GlassDunes(),
        ["ashgarden"] = AshGarden(),
        ["rust"] = Lodestone(),
        ["whalefall"] = Whalefall(),
        [PlantFields.GiantBiome] = SleepingGiant(),
        ["dryreef"] = RisenReef(),
        ["fungus"] = MushroomWood(),
        ["glowmoss"] = LanternMoss(),
        ["bamboo"] = Bamboo(),
        ["geode"] = GeodeIsle(),
    };

    public static PlantRule[] Of(string biome) => byBiome.TryGetValue(biome ?? "", out var rules) ? rules : null;

    static PlantRules()
    {
        foreach (string biome in new List<string>(byBiome.Keys))
        {
            if (biome == HomePlanted.Biome) continue;
            var all = new List<PlantRule>(byBiome[biome]);
            all.AddRange(PlantBanks.Of(biome));
            all.AddRange(PlantBeaches.Of(biome));
            byBiome[biome] = all.ToArray();
        }
    }

    public static float GrassTall(string biome) => biome switch
    {
        "downs" => 1.15f,
        "thorn" => 0.8f,
        "pines" => 0.7f,
        PlantFields.ConeBiome => 0.7f,
        PlantFields.SaltBiome => 0.35f,
        "ice" => 0.35f,
        "glass" => 0.4f,
        "geode" => 0.7f,
        "rust" => 0.6f,
        "dryreef" => 0.5f,
        _ => 1f,
    };

    public static float GrassCover(string biome) => biome == "dryreef" ? 0f : 1f;

    public static IEnumerable<string> Biomes
    {
        get
        {
            foreach (string biome in byBiome.Keys)
                if (biome != HomePlanted.Biome) yield return biome;
        }
    }

    static float S(float from, float to, float x) => PlantFields.Step(from, to, x);
}
