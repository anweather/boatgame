using System;
using System.Collections.Generic;
using UnityEngine;

// The near isle (#1571, D59): a small palm isle about 7 km from home, the first other place with people a crew reaches, the same in every world: a palms recipe with one beach that faces home and lies out of the wind both ways along the home waters' belts, a reef round it with one gap off the beach, and in it a site ground (NearVillageGround, D56) for the near village (NearVillage), kept exact inside its kept bounds and blended into the isle outside them. Metres round the isle's middle, x east and z north; the site ground's own frame has the village's fire at its origin and the sea ahead (y up the page). Where in the world it stands is the islands' plan's (IslandPlan.NearIsleCentre); nothing here knows it.
public sealed class NearIsle
{
    public const int RecipeSeed = 1571;
    public const float HomeBearing = 155f, Radius = 150f, Stretch = 1.12f, Peak = 24f, BeachArc = 78f, ReefOut = 84f, ReefWidth = 26f, ReefFlat = 0.6f, Lagoon = 2.6f, GridStep = 2f, Half = 330f;

    static readonly Lazy<NearIsle> made = new(() => new NearIsle());

    public static NearIsle Isle => made.Value;

    public readonly IslandShape shape;
    public readonly SiteGround site;

    NearIsle()
    {
        shape = new IslandShape(Recipe());
        var seaward = IslandShape.Compass(HomeBearing);
        float shore = 0f;
        for (float t = shape.recipe.Reach; t > 0f; t -= 0.25f)
        {
            shore = t;
            if (shape.Inland(seaward * t, out _) > 0f) break;
        }
        site = new SiteGround(NearVillageGround.Height, NearVillageGround.KeptMin, NearVillageGround.KeptMax, NearVillageGround.KeptCorner, NearVillageGround.Blend, seaward * (shore - NearVillageGround.Shore), -HomeBearing);
        shape.site = site;
    }

    public static IslandRecipe Recipe()
    {
        var r = IslandRecipe.Of(Biomes.Find("palms"), RecipeSeed, IslandScale.Medium);
        r.form = Landform.Dome;
        r.radius = Radius;
        r.stretch = Stretch;
        r.rough = 0.24f;
        r.peak = Peak;
        r.beaches = 1;
        r.beachArc = BeachArc;
        r.beachBearing = HomeBearing;
        r.cliffs = 0.12f;
        r.reef = ReefKind.Barrier;
        r.reefOut = ReefOut;
        r.reefWidth = ReefWidth;
        r.reefFlat = ReefFlat;
        r.lagoon = Lagoon;
        return r;
    }

    public float Height(Vector2 p) => shape.Height(p);

    public ISettlementGround VillageGround(int worldSeed) => new ShapedSettlementGround(shape, worldSeed, new SettlementBounds(NearVillageGround.KeptMin, NearVillageGround.KeptMax), site, NearVillageGround.Marks());

    public HomeVillagePlan Village(int worldSeed) => NearVillage.Lay(VillageGround(worldSeed));

    public Landing Landing()
    {
        Landing best = null;
        foreach (var l in IslandCheck.Landings(shape))
            if (best == null || Mathf.Abs(Mathf.DeltaAngle(l.bearing, HomeBearing)) < Mathf.Abs(Mathf.DeltaAngle(best.bearing, HomeBearing))) best = l;
        return best;
    }
}

public static class NearVillageGround
{
    public const float Shore = 46f, ShoreBend = 0.003f, BeachRise = 0.07f, ShelfRise = 0.055f, Deepest = 2.4f, Level = 2.8f, Round = 16f;
    public const float BermFrom = 18f, BermTo = 28f, WestFrom = 14f, WestTo = 26f, WestDrop = 0.9f, BackFrom = 16f, BackTo = 46f, BackRise = 2.6f;
    public const float PansLevel = 1.15f, PansKeep = 2.5f, Rough = 0.05f, RoughEvery = 9f, KeptCorner = 12f, Blend = 32f;

    public static readonly Vector2 KeptMin = new(-46f, -36f), KeptMax = new(46f, 60f);
    public static readonly Vector2 Pans = new(-31f, 25f), PansHalf = new(5f, 4f);

    public static float ShoreAt(float x) => Shore - ShoreBend * x * x;

    public static float Height(float x, float z)
    {
        float up = ShoreAt(x) - z;
        if (up <= 0f) return -Deepest * (1f - Mathf.Exp(up * ShelfRise / Deepest));
        float plain = Level - WestDrop * IslandShape.Edge(WestFrom, WestTo, -x) + BackRise * IslandShape.Edge(BackFrom, BackTo, -z);
        float rough = Rough * SettlementSums.Noise(x / RoughEvery, z / RoughEvery, 1571) * IslandShape.Edge(Round + 1f, Round + 8f, Mathf.Sqrt(x * x + z * z));
        float h = Mathf.Lerp(Mathf.Min(BeachRise * up, plain), plain + rough, IslandShape.Edge(BermFrom, BermTo, up));
        float qx = Mathf.Max(Mathf.Abs(x - Pans.x) - PansHalf.x, 0f), qz = Mathf.Max(Mathf.Abs(z - Pans.y) - PansHalf.y, 0f);
        return Mathf.Lerp(PansLevel, h, IslandShape.Edge(0f, PansKeep, Mathf.Sqrt(qx * qx + qz * qz)));
    }

    public static SiteMarks Marks() => new SiteMarks().Point(NearVillage.Fire, Vector2.zero).Point(NearVillage.SeaWay, Vector2.up).Number(NearVillage.Level, Level).Number(NearVillage.Round, Round).Point(NearVillage.Landing, new Vector2(0f, Shore - 4f)).Point(NearVillage.Pans, Pans);
}
