using UnityEngine;

// The tilted island as the island maker's own shape (brief 441), as the islands cut in two are (CutLand): its ground handed in as a site that is the whole island, its shingle, bushes and sheep-short grass by a biome and a recipe of its own.
public static class TiltLand
{
    static GroundLook Look(string name, float r, float g, float b) => new(name, new Color(r, g, b, 1f));

    public static readonly Biome Biome = new()
    {
        id = "moor", name = "The tilted meadow", warmth = 0.35f, wetness = 0.6f, strangeness = 0.25f, canopy = 3f, rock = BiomeRock.Beds,
        beach = Look("grey shingle", 0.5f, 0.47f, 0.41f), low = Look("rough grass", 0.36f, 0.45f, 0.19f), mid = Look("sheep-short grass", 0.41f, 0.53f, 0.22f), high = Look("wind-combed turf", 0.45f, 0.54f, 0.26f), cliff = Look("banded flagstone", 0.4f, 0.36f, 0.3f), lake = Look("peat pool", 0.12f, 0.15f, 0.14f),
        growth = new[] { "thrift", "bent hawthorn" }, roams = new[] { "wild sheep", "puffin" }, fish = new[] { "herring", "pollock" }, goods = new[] { "wool", "feathers" },
        oddity = "a meadow that ends in the air",
    };

    public static float Step(TiltIsle isle) => isle.half * 2f / 640f;

    public static IslandShape Shape(TiltIsle isle)
    {
        var r = IslandRecipe.Of(Biome, isle.seed, IslandScale.Large);
        (r.form, r.radius, r.stretch, r.rough, r.peak) = (Landform.Dome, isle.reach * 0.86f, 1f, 0f, isle.peak);
        (r.beaches, r.beachBearing, r.beachArc, r.cliffs, r.reef, r.deep) = (1, isle.landingBearing, 20f, 0f, ReefKind.None, TiltIsle.Deep);
        var most = Vector2.one * (isle.half - TiltIsle.Edge);
        return new IslandShape(r)
        {
            site = new SiteGround((x, z) => isle.Ground(new Vector2(x, z)), -most, most, 0f, TiltIsle.Edge, Vector2.zero, 0f) { inland = (x, z) => Mathf.Min(isle.Off(new Vector2(x, z)), isle.ShoreAt(z) - x) },
        };
    }
}
