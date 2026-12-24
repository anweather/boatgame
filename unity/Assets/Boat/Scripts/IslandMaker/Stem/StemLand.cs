using UnityEngine;

// An island on a stem as the island maker's own shapes (brief 420). Two grounds: the sea's bed with the bar of shingle, which is the isle's ground as the sea, the boats and the shore ask it; and the land in the air over it (Above), which only the wood is planted on, each tree then set on the rock itself (StemCliffs.Seated).
public static class StemLand
{
    public const float OffTheRim = -6f;

    static GroundLook Look(string name, float r, float g, float b) => new(name, new Color(r, g, b, 1f));

    public static readonly Biome Biome = new()
    {
        id = "jungle", name = "The land on a stem", warmth = 0.7f, wetness = 0.9f, strangeness = 0.4f, canopy = 15f, palmsBelow = 8f, rock = BiomeRock.Beds,
        beach = Look("pale shingle", 0.7f, 0.64f, 0.52f), low = Look("deep wood", 0.17f, 0.31f, 0.12f), mid = Look("mossy wood", 0.25f, 0.36f, 0.14f), high = Look("windy grass", 0.36f, 0.44f, 0.2f), cliff = Look("honey stone", 0.6f, 0.5f, 0.36f), lake = Look("clear pool", 0.18f, 0.44f, 0.38f),
        growth = new[] { "strangler fig", "tree fern", "orchid" }, roams = new[] { "fruit bat" }, fish = new[] { "reef snapper" }, goods = new[] { "spar wood" },
        oddity = "a wood in the air, and the sea under it",
    };

    public static float Step(StemIsle isle) => Mathf.Clamp(isle.half * 2f / 640f, 1.6f, 3f);

    static IslandRecipe Recipe(StemIsle isle, float peak)
    {
        var r = IslandRecipe.Of(Biome, isle.seed, IslandScale.Large);
        (r.form, r.radius, r.stretch, r.rough, r.peak) = (Landform.Dome, isle.reach * 0.86f, 1f, 0f, peak);
        (r.beaches, r.beachBearing, r.beachArc, r.cliffs, r.reef, r.deep) = (1, isle.crackBearing, 20f, 0f, ReefKind.None, StemIsle.Deep);
        return r;
    }

    static IslandShape Shape(StemIsle isle, float peak, System.Func<float, float, float> ground, System.Func<float, float, float> inland)
    {
        var most = Vector2.one * (isle.half - StemIsle.Edge);
        return new IslandShape(Recipe(isle, peak)) { site = new SiteGround(ground, -most, most, 0f, StemIsle.Edge, Vector2.zero, 0f) { inland = inland } };
    }

    public static IslandShape Shape(StemIsle isle) => Shape(isle, 6f, (x, z) => isle.Land(new Vector2(x, z)), (x, z) => isle.FromLand(new Vector2(x, z)));

    public static IslandShape Above(StemIsle isle) => Shape(isle, isle.peak, (x, z) => isle.Over(new Vector2(x, z)) ? isle.Top(new Vector2(x, z)) : OffTheRim, (x, z) => isle.Inside(new Vector2(x, z)));
}
