using UnityEngine;

// The ring with one gap as the island maker's own shape (brief 440), as the island cut in two is: its ground handed in as a site that is the whole island, its black sand, wet slopes and dark stone by a biome and a recipe of its own.
public static class RingLand
{
    static GroundLook Look(string name, float r, float g, float b) => new(name, new Color(r, g, b, 1f));

    public static readonly Biome Biome = new()
    {
        id = "jungle", name = "The drowned crater", warmth = 0.6f, wetness = 0.8f, strangeness = 0.35f, canopy = 11f, palmsBelow = 5f, rock = BiomeRock.Beds,
        beach = Look("black sand", 0.2f, 0.19f, 0.19f), low = Look("wet wood", 0.17f, 0.29f, 0.12f), mid = Look("fern slope", 0.27f, 0.38f, 0.16f), high = Look("moss and grass", 0.35f, 0.42f, 0.2f), cliff = Look("dark lava", 0.27f, 0.24f, 0.22f), lake = Look("still pool", 0.12f, 0.3f, 0.28f),
        growth = new[] { "tree fern", "strangler fig", "orchid" }, roams = new[] { "fruit bat" }, fish = new[] { "reef snapper" }, goods = new[] { "spar wood" },
        oddity = "still water while the storm goes by outside",
    };

    public static float Step(RingIsle isle) => isle.half * 2f / 640f;

    public static IslandShape Shape(RingIsle isle)
    {
        var r = IslandRecipe.Of(Biome, isle.seed, IslandScale.Large);
        (r.form, r.radius, r.stretch, r.rough, r.peak) = (Landform.Dome, isle.reach * 0.86f, 1f, 0f, isle.peak);
        (r.beaches, r.beachBearing, r.beachArc, r.cliffs, r.reef, r.deep) = (1, isle.landingBearing, 20f, 0f, ReefKind.None, RingIsle.Deep);
        var most = Vector2.one * (isle.half - RingIsle.Edge);
        return new IslandShape(r)
        {
            site = new SiteGround((x, z) => isle.Ground(new Vector2(x, z)), -most, most, 0f, RingIsle.Edge, Vector2.zero, 0f) { inland = (x, z) => isle.Off(new Vector2(x, z)) },
        };
    }
}
