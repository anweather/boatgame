using UnityEngine;

// The dam's island as the island maker's own shape (702): its heights its own (DamLand, a corner a metre), its colours what lies on each metre (DamCover): trodden earth, the stream's gravel, sand, leaves under trees, the lake's grey silt and the pale ring its wash has bared. Its cliffs are the game's own broken rock in tilted beds.
public static class DamIsleGround
{
    public const string BiomeId = "dam";
    public const float Edge = 20f, Deep = 26f, Peak = 125f, Reach = 330f;

    static GroundLook Look(string name, float r, float g, float b) => new(name, new Color(r, g, b, 1f));

    public static readonly Biome Biome = new()
    {
        id = BiomeId, name = "The island with a dam", warmth = 0.55f, wetness = 0.6f, strangeness = 0.1f, canopy = 10f, rock = BiomeRock.Beds,
        beach = Look("grey shingle", 0.56f, 0.53f, 0.46f), low = Look("rough grass", 0.29f, 0.32f, 0.16f), mid = Look("leaves of the wood", 0.26f, 0.25f, 0.14f), high = Look("thin turf", 0.36f, 0.36f, 0.21f), cliff = Look("bedded stone", 0.52f, 0.48f, 0.41f), lake = Look("dark lake", 0.10f, 0.16f, 0.12f), road = Look("trodden earth", 0.50f, 0.45f, 0.36f),
        growth = new[] { "black pine", "bracken" }, roams = new[] { "heron" }, fish = new[] { "sea bream" }, goods = new[] { "stone" }, signs = new[] { "white water falling beside a wall in a cleft" },
        oddity = "a lake one can let down, with a street under it",
    };

    static readonly Color Way = new(0.50f, 0.45f, 0.36f), Gravel = new(0.40f, 0.385f, 0.34f), Shore = new(0.60f, 0.56f, 0.48f), Shaded = new(0.23f, 0.22f, 0.12f), Silt = new(0.35f, 0.325f, 0.265f), Bared = new(0.57f, 0.54f, 0.47f);

    public static float Step => 2f * DamLand.Half / 640f;

    public static IslandShape Shape(DamIsle isle)
    {
        var r = IslandRecipe.Of(Biome, DamSite.Seed, IslandScale.Large);
        (r.form, r.radius, r.stretch, r.rough, r.peak) = (Landform.Dome, DamLand.Half * 0.7f, 1f, 0f, Peak);
        (r.beaches, r.beachBearing, r.beachArc, r.cliffs, r.reef, r.deep) = (1, 182f, 24f, 0f, ReefKind.None, Deep);
        var most = Vector2.one * (DamLand.Half - Edge);
        return new IslandShape(r) { site = new SiteGround((x, z) => isle.land.Height(new Vector2(x, z)), -most, most, 0f, Edge, Vector2.zero, 0f) { inland = (x, z) => DamLand.Inland(new Vector2(x, z)) } };
    }

    public static Color Painted(DamIsle isle, Vector2 at, Color under)
    {
        var on = isle.cover;
        var colour = Color.Lerp(under, Shaded, on.Leaves(at) * 0.8f);
        colour = Color.Lerp(colour, Shore, on.Sand(at));
        colour = Color.Lerp(colour, Gravel, Mathf.Clamp01(1.3f - Mathf.Max(0f, on.OffStream(at)) * 0.28f));
        colour = Color.Lerp(colour, Bared, on.Washed(at) * 0.75f);
        colour = Color.Lerp(colour, Silt, on.Under(at) > 0.8f ? Mathf.Max(0.55f, on.Silt(at)) : 0f);
        return Color.Lerp(colour, Way, Mathf.Clamp01(1.1f - Mathf.Max(0f, on.Way(at) + 0.4f) * 0.9f));
    }
}
