using UnityEngine;

// The castle town's island as the island maker's own shape (#1824): its ground is the very ground the town was laid on, on the same grid of 2 m, so that the game draws and carries the streets, the moats and the ward as they were dug.
public static class CastleIsleLand
{
    public const float Half = 816f, Step = 2f, Edge = 30f, Reach = 760f;
    public const string BiomeId = "pines";

    public static IslandShape Shape(CastlePlan plan)
    {
        var r = IslandRecipe.Of(Biomes.Find(BiomeId), plan.recipe.seed, IslandScale.Large);
        (r.form, r.radius, r.stretch, r.rough, r.peak) = (Landform.Dome, Reach * 0.86f, 1f, 0f, Peak(plan));
        (r.beaches, r.beachBearing, r.beachArc, r.cliffs, r.reef, r.deep) = (1, 90f, 20f, 0f, ReefKind.None, 24f);
        var most = Vector2.one * (Half - Edge);
        return new IslandShape(r)
        {
            site = new SiteGround((x, z) => plan.ground.High(new Vector2(x, z)), -most, most, 0f, Edge, Vector2.zero, 0f) { inland = (x, z) => plan.land.Inland(new Vector2(x, z)) },
        };
    }

    static float Peak(CastlePlan plan)
    {
        float most = 1f;
        for (float z = -Half; z <= Half; z += 8f)
            for (float x = -Half; x <= Half; x += 8f) most = Mathf.Max(most, plan.land.High(new Vector2(x, z)));
        return most;
    }
}
