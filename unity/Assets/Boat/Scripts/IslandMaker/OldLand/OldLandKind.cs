using System;
using System.Collections.Generic;
using UnityEngine;

// How each kind of land wears (#1770): for how many thousand years water has run over it, how much higher it stood when it was young, how soft its rock and its soil are, how steep it stands, how much its slopes creep and round, whether its hard beds lie level (flat tops), whether it is so wet that green clings to all but the sheerest of it, whether its tablelands already stand as water would leave them (they are not worn again) and whether its streams eat out bowls. A kind with no line here is too young, too low or too strange to be worn and keeps the maker's own hills. The numbers to turn when a kind looks wrong.
public sealed class OldLandKind
{
    public string id;
    public int years, soft = 60000, soil = 150000, slack = 200, creep = 5200, uneven = 230, hardStands = AgesAsked.HardStands, softStands = AgesAsked.SoftStands, bed = 15, widens;
    public double hardCuts = 0.35, stoodOver;
    public float hardShare = 0.34f;
    public bool level, green, young, standsAsTable, turfed;
    public float coast = 0.17f;
    public double tors = 6.0;
    public const double GreatAge = 0.55;

    static readonly OldLandKind[] All =
    {
        new() { id = "jungle", slack = 400, years = 40000, soft = 40000, creep = 2600, softStands = 250, hardStands = 400, hardShare = 0.22f, widens = 7000, stoodOver = 0.15, green = true, tors = 8.0 },
        new() { id = "bamboo", slack = 400, years = 40000, soft = 75000, soil = 180000, creep = 3600, softStands = 245, hardStands = 380, hardShare = 0.22f, widens = 7000, stoodOver = 0.3, green = true },
        new() { id = "palms", slack = 600, years = 30000, soft = 90000, soil = 200000, creep = 9000, softStands = 230, hardStands = 330, hardShare = 0.22f, widens = 7000, stoodOver = 0.3, green = true, turfed = true },
        new() { id = "pines", slack = 400, years = 28000, soft = 90000, soil = 200000, creep = 5200, softStands = 235, hardStands = 400, hardShare = 0.25f, widens = 7000, stoodOver = 0.3, green = true },
        new() { id = "glowmoss", years = 28000, soft = 90000, soil = 200000, creep = 5200, softStands = 235, hardStands = 400, hardShare = 0.25f, widens = 7000, stoodOver = 0.3, green = true },
        new() { id = "moor", slack = 400, years = 26000, soft = 80000, soil = 180000, creep = 12000, softStands = 180, hardStands = 250, stoodOver = 0.3, green = true, widens = 5000 },
        new() { id = "downs", slack = 400, years = 26000, soft = 100000, soil = 250000, creep = 16000, softStands = 140, hardStands = 190, uneven = 120, stoodOver = 0.05, widens = 8000, tors = 3.2 },
        new() { id = "thorn", slack = 500, years = 30000, soft = 300000, soil = 600000, creep = 1200, level = true, bed = 9, hardShare = 0.3f, hardCuts = 0.12, softStands = 200, hardStands = 520, stoodOver = 0.12 },
        new() { id = "rust", standsAsTable = true, years = 30000, soft = 110000, soil = 220000, creep = 1200, level = true, bed = 12, hardShare = 0.4f, hardCuts = 0.12, softStands = 220, hardStands = 520, stoodOver = 0.25 },
        new() { id = "organ", years = 16000, soft = 80000, soil = 180000, creep = 3000, level = true, hardCuts = 0.2, softStands = 260, hardStands = 520, stoodOver = 0.2, tors = 7.0 },
        new() { id = "cone", years = 3500, soft = 40000, soil = 90000, creep = 3000, softStands = 420, hardStands = 520, stoodOver = 0.03, coast = 0.08f, tors = 3.5, young = true },
        new() { id = "ashgarden", years = 6000, soft = 80000, soil = 160000, creep = 5200, softStands = 300, hardStands = 420, stoodOver = 0.3 },
    };

    static readonly Dictionary<string, OldLandKind> byId = Kept();

    static Dictionary<string, OldLandKind> Kept()
    {
        var kinds = new Dictionary<string, OldLandKind>();
        foreach (var k in All) kinds[k.id] = k;
        return kinds;
    }

    public static OldLandKind Of(Biome biome) => biome != null && byId.TryGetValue(biome.id, out var kind) ? kind : null;

    public const float LeastPeak = 20f, LeastRadius = 60f;

    public static int YearsOf(IslandRecipe r)
    {
        var kind = Of(r.biome);
        if (kind == null || r.Grown || r.body || r.face > 0f || r.peak < LeastPeak || r.radius < LeastRadius || r.form is Landform.Shelf or Landform.Spires or Landform.Caldera) return 0;
        if (kind.standsAsTable && r.form == Landform.Mesa) return 0;
        return (int)(kind.years * (0.75 + 0.5 * Seeded.Plan(r.seed, 1770)));
    }

    public const double StandsPerSlope = 420.0, SmallFrom = 90.0, SmallTo = 420.0, SmallAge = 0.4;

    public AgesAsked Asked(IslandRecipe r)
    {
        int most = (int)Math.Floor(r.peak / (double)r.radius * StandsPerSlope);
        var asked = Asked(r.seed, (int)(r.Years * (r.form == Landform.Valleys ? GreatAge : 1.0) * (SmallAge + (1.0 - SmallAge) * PlainSums.Edge(SmallFrom, SmallTo, r.radius))));
        asked.softStands = Math.Max(asked.softStands, most);
        asked.hardStands = Math.Max(asked.hardStands, most + most / 3);
        return asked;
    }

    AgesAsked Asked(int seed, int years) => new()
    {
        seed = seed, years = years, soft = soft, soil = soil, slack = slack, creep = creep, uneven = uneven, hardStands = hardStands, softStands = softStands,
        bed = bed * WaterCuts.One, widens = widens, hardCuts = hardCuts, hardShare = hardShare, level = level, stoodOver = stoodOver,
    };
}
