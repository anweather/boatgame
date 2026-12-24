using UnityEngine;

// The island cut in two as the island maker's own shape (brief 421), as the islands of spires are: its ground handed in as a site that is the whole island, its shingle, dry wood and red stone by a biome and a recipe of its own.
public static class CutLand
{
    static GroundLook Look(string name, float r, float g, float b) => new(name, new Color(r, g, b, 1f));

    public static readonly Biome Biome = new()
    {
        id = "jungle", name = "The cut table", warmth = 0.7f, wetness = 0.5f, strangeness = 0.3f, canopy = 13f, palmsBelow = 8f, rock = BiomeRock.Beds,
        beach = Look("red shingle", 0.62f, 0.46f, 0.34f), low = Look("dry wood", 0.24f, 0.32f, 0.13f), mid = Look("gold grass", 0.44f, 0.43f, 0.2f), high = Look("wind-bitten grass", 0.46f, 0.43f, 0.23f), cliff = Look("red stone", 0.6f, 0.41f, 0.29f), lake = Look("clear pool", 0.18f, 0.44f, 0.38f),
        growth = new[] { "strangler fig", "tree fern", "orchid" }, roams = new[] { "fruit bat" }, fish = new[] { "reef snapper" }, goods = new[] { "spar wood" },
        oddity = "a street of water between two walls",
    };

    public static float Step(CutIsle isle) => isle.half * 2f / 640f;

    public static IslandShape Shape(CutIsle isle)
    {
        var r = IslandRecipe.Of(Biome, isle.seed, IslandScale.Large);
        (r.form, r.radius, r.stretch, r.rough, r.peak) = (Landform.Dome, isle.reach * 0.86f, 1f, 0f, isle.peak);
        (r.beaches, r.beachBearing, r.beachArc, r.cliffs, r.reef, r.deep) = (1, isle.landingBearing, 20f, 0f, ReefKind.None, CutIsle.Deep);
        var most = Vector2.one * (isle.half - CutIsle.Edge);
        return new IslandShape(r)
        {
            site = new SiteGround((x, z) => isle.Ground(new Vector2(x, z)), -most, most, 0f, CutIsle.Edge, Vector2.zero, 0f) { inland = (x, z) => isle.Off(new Vector2(x, z)) },
        };
    }
}
