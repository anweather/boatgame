using UnityEngine;

// An island of pools as the island maker's own shape (brief 419), as the island of spires is: its ground handed in as a site that is the whole island, its sand, wood and stone by a biome and a recipe of its own. The hill is limestone; the warm water that comes out of it lays the lime down again below, a thin skin a year.
public static class PoolLand
{
    static GroundLook Look(string name, float r, float g, float b) => new(name, new Color(r, g, b, 1f));

    public static readonly Biome Biome = new()
    {
        id = "jungle", name = "The warm steps", warmth = 0.75f, wetness = 0.8f, strangeness = 0.4f, canopy = 13f, palmsBelow = 14f, rock = BiomeRock.Beds,
        beach = Look("white lime sand", 0.86f, 0.82f, 0.72f), low = Look("deep wood", 0.17f, 0.31f, 0.12f), mid = Look("thin wood", 0.27f, 0.37f, 0.15f), high = Look("dry hill grass", 0.5f, 0.48f, 0.28f), cliff = Look("grey limestone", 0.6f, 0.57f, 0.5f), lake = Look("warm pool", 0.3f, 0.68f, 0.68f),
        growth = new[] { "strangler fig", "tree fern", "orchid" }, roams = new[] { "fruit bat" }, fish = new[] { "reef snapper" }, goods = new[] { "lime" },
        oddity = "hundreds of warm pools on a white slope, one under the other",
    };

    public static float Step(PoolIsle isle) => Mathf.Clamp(isle.half * 2f / 640f, 2f, 10f);

    public static IslandShape Shape(PoolIsle isle)
    {
        var r = IslandRecipe.Of(Biome, isle.seed, IslandScale.Large);
        (r.form, r.radius, r.stretch, r.rough, r.peak) = (Landform.Dome, isle.reach * 0.86f, 1f, 0f, isle.peak);
        (r.beaches, r.beachBearing, r.beachArc, r.cliffs, r.reef, r.deep) = (1, isle.landingBearing, 20f, 0f, ReefKind.None, PoolIsle.Deep);
        var most = Vector2.one * (isle.half - PoolIsle.Edge);
        return new IslandShape(r)
        {
            site = new SiteGround((x, z) => isle.Height(new Vector2(x, z)), -most, most, 0f, PoolIsle.Edge, Vector2.zero, 0f) { inland = (x, z) => isle.Inland(new Vector2(x, z)) },
        };
    }
}
