using System.Collections.Generic;
using UnityEngine;

// The rules each kind of ordinary island is planted by (#202), in the order they are laid, the trees (those with a crown) first; the colours its ground takes in the same drifts are IslandGroundCovers'. A kind with no rules is raised as before.
public static partial class PlantRules
{
    public const string ConeBiome = "cone";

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
        [ConeBiome] = Cone(),
        ["moor"] = Moor(),
        [HomePlanted.Biome] = Home(),
    };

    public static PlantRule[] Of(string biome) => byBiome.TryGetValue(biome ?? "", out var rules) ? rules : null;

    public static float GrassTall(string biome) => biome switch
    {
        "downs" => 1.15f,
        "thorn" => 0.8f,
        "pines" => 0.7f,
        ConeBiome => 0.7f,
        _ => 1f,
    };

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
