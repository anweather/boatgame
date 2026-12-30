using System.Collections.Generic;
using UnityEngine;

// What people grow on the fields of a city that had the land's life before it (#1807), by its ground: each whole plot (FieldPatch.whole) one crop, as the colour the ground and its blades take there. Every other field keeps its own colours (Biome.Crops).
public static class LivedCrops
{
    static readonly Dictionary<string, Color[]> byBiome = new()
    {
        [PlantFields.ConeBiome] = new[] { C(0.38f, 0.56f, 0.20f), C(0.84f, 0.68f, 0.30f), C(0.29f, 0.44f, 0.18f), C(0.58f, 0.62f, 0.24f), C(0.46f, 0.35f, 0.25f) },
        ["mangrove"] = new[] { C(0.44f, 0.60f, 0.24f), C(0.74f, 0.66f, 0.32f), C(0.30f, 0.46f, 0.22f), C(0.40f, 0.42f, 0.30f), C(0.56f, 0.64f, 0.28f) },
        [PlantFields.SaltBiome] = new[] { C(0.72f, 0.64f, 0.38f), C(0.40f, 0.50f, 0.28f), C(0.60f, 0.60f, 0.36f), C(0.50f, 0.42f, 0.32f) },
        ["whalefall"] = new[] { C(0.84f, 0.71f, 0.36f), C(0.30f, 0.48f, 0.30f), C(0.50f, 0.60f, 0.27f), C(0.54f, 0.42f, 0.28f), C(0.70f, 0.68f, 0.38f) },
        ["birdmount"] = new[] { C(0.40f, 0.54f, 0.24f), C(0.68f, 0.64f, 0.36f), C(0.28f, 0.42f, 0.24f), C(0.44f, 0.36f, 0.26f), C(0.56f, 0.60f, 0.32f) },
        ["fungus"] = new[] { C(0.38f, 0.54f, 0.30f), C(0.74f, 0.58f, 0.42f), C(0.48f, 0.35f, 0.31f), C(0.60f, 0.66f, 0.36f) },
    };

    public static bool At(IslandShape shape, Vector2 p, out Color colour)
    {
        colour = default;
        foreach (var f in shape.fields)
        {
            if (f.whole == null || !f.Plot(p, out int crop, out _)) continue;
            colour = byBiome.TryGetValue(shape.recipe.biome.id, out var own) ? own[crop % own.Length] : shape.recipe.biome.Crops[crop % shape.recipe.biome.Crops.Length].colour;
            return true;
        }
        return false;
    }

    static Color C(float r, float g, float b) => new(r, g, b, 1f);
}
