using System;
using UnityEngine;

// An island of spires as the island maker's own shape (brief 406), as the Evening Door is: its ground handed in as a site that is the whole island, its sand, wood and stone by a biome and a recipe of its own. The rock is hard sandstone in thick flat beds, cut by upright joints: water widens the joints, the beds stay level, and what is left between them stands as needles in rows (Zhangjiajie, Meteora).
public static class SpireLand
{
    static GroundLook Look(string name, float r, float g, float b) => new(name, new Color(r, g, b, 1f));

    public static readonly Biome Biome = new()
    {
        id = "jungle", name = "The needles", warmth = 0.7f, wetness = 0.85f, strangeness = 0.3f, canopy = 24f, palmsBelow = 20f, rock = BiomeRock.Beds,
        beach = Look("tawny shingle", 0.66f, 0.58f, 0.44f), low = Look("deep wood", 0.17f, 0.31f, 0.12f), mid = Look("mossy wood", 0.25f, 0.36f, 0.14f), high = Look("bare ridge grass", 0.42f, 0.42f, 0.24f), cliff = Look("tawny stone", 0.55f, 0.48f, 0.37f), lake = Look("clear pool", 0.18f, 0.44f, 0.38f),
        growth = new[] { "strangler fig", "tree fern", "orchid" }, roams = new[] { "fruit bat" }, fish = new[] { "reef snapper" }, goods = new[] { "spar wood" },
        oddity = "needles of rock taller than any mast, in rows",
    };

    public static float Step(SpireIsle isle) => Mathf.Clamp(isle.half * 2f / 640f, 2f, 10f);

    public static float CoreInside(SpireIsle isle) => Step(isle) * 1.25f + 2f;

    public static IslandShape Shape(SpireIsle isle)
    {
        var r = IslandRecipe.Of(Biome, isle.seed, IslandScale.Large);
        (r.form, r.radius, r.stretch, r.rough, r.peak) = (Landform.Dome, isle.reach * 0.86f, 1f, 0f, isle.massif);
        (r.beaches, r.beachBearing, r.beachArc, r.cliffs, r.reef, r.deep) = (1, isle.landingBearing, 20f, 0f, ReefKind.None, SpireIsle.Deep);
        var most = Vector2.one * (isle.half - SpireIsle.Edge);
        float inside = CoreInside(isle);
        return new IslandShape(r)
        {
            site = new SiteGround((x, z) => isle.Height(new Vector2(x, z), inside), -most, most, 0f, SpireIsle.Edge, Vector2.zero, 0f) { inland = (x, z) => isle.Inland(new Vector2(x, z)) },
        };
    }
}
