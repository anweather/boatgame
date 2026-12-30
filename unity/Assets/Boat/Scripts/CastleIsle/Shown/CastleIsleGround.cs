using UnityEngine;

// The castle island's ground as the island maker's own shape (#1823): its heights the island's own as people left them (CastleIsleRaised, a corner a metre), its colours what lies on each metre (CastleCover: a trodden way, leaves under trees, sand, tended moss), bare granite where it is steep.
public static class CastleIsleGround
{
    public const float Edge = 20f, Deep = 26f, Peak = 150f;

    static GroundLook Look(string name, float r, float g, float b) => new(name, new Color(r, g, b, 1f));

    public static readonly Biome Biome = new()
    {
        id = "castle", name = "The castle island", warmth = 0.6f, wetness = 0.65f, strangeness = 0.1f, canopy = 12f, rock = BiomeRock.Soft,
        beach = Look("white sand", 0.80f, 0.76f, 0.66f), low = Look("short turf", 0.30f, 0.34f, 0.17f), mid = Look("leaves of the wood", 0.25f, 0.24f, 0.14f), high = Look("thin turf", 0.35f, 0.35f, 0.20f), cliff = Look("granite", 0.50f, 0.48f, 0.44f), lake = Look("clear pool", 0.20f, 0.30f, 0.24f), road = Look("trodden earth", 0.60f, 0.53f, 0.42f),
        growth = new[] { "mountain cherry", "black pine", "bamboo" }, roams = new[] { "deer", "heron" }, fish = new[] { "sea bream" }, goods = new[] { "rice" }, signs = new[] { "a red gate standing in the sea" },
        oddity = "cherries that flower from the foot of the mountain up",
    };

    static readonly Color Way = new(0.60f, 0.53f, 0.42f), Shaded = new(0.22f, 0.215f, 0.115f), Shore = new(0.80f, 0.76f, 0.66f), Moss = new(0.25f, 0.31f, 0.14f), Bed = new(0.34f, 0.33f, 0.30f), Petals = new(0.86f, 0.70f, 0.73f);

    public static float Step => 2f * CastleIsleRock.Half / 640f;

    public static IslandShape Shape(CastleIsle isle)
    {
        var r = IslandRecipe.Of(Biome, CastleIsleRock.Seed, IslandScale.Large);
        (r.form, r.radius, r.stretch, r.rough, r.peak) = (Landform.Dome, CastleIsleRock.Half * 0.78f, 1f, 0f, Peak);
        (r.beaches, r.beachBearing, r.beachArc, r.cliffs, r.reef, r.deep) = (1, 188f, 40f, 0f, ReefKind.None, Deep);
        var most = Vector2.one * (CastleIsleRock.Half - Edge);
        return new IslandShape(r) { site = new SiteGround((x, z) => isle.land.Height(new Vector2(x, z)), -most, most, 0f, Edge, Vector2.zero, 0f) { inland = (x, z) => CastleIsleRock.Inland(new Vector2(x, z)) } };
    }

    public static Color Painted(CastleIsle isle, Vector2 at, Color under)
    {
        int half = CastleIsleRaised.Wide / 2, i = Mathf.Clamp(Mathf.RoundToInt(at.x) + half, 0, CastleIsleRaised.Wide - 1), j = Mathf.Clamp(Mathf.RoundToInt(at.y) + half, 0, CastleIsleRaised.Wide - 1), c = (j * CastleIsleRaised.Wide + i) * 4;
        byte[] on = isle.cover.after, more = isle.cover.more;
        var colour = Color.Lerp(under, Shaded, on[c + 1] / 255f * 0.9f);
        colour = Color.Lerp(colour, Shore, on[c + 2] / 255f);
        colour = Color.Lerp(colour, Moss, on[c + 3] / 255f * 0.8f);
        colour = Color.Lerp(colour, Bed, more[c + 1] / 255f);
        colour = Color.Lerp(colour, Way, on[c] / 255f);
        float fallen = more[c] / 255f * CastleIsleRock.Smooth(-0.5f, 0.6f, CastleIsleRock.Noise(at, 2.6f, 105));
        return Color.Lerp(colour, Petals, fallen * 0.62f);
    }
}
