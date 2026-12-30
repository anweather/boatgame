using UnityEngine;

// The island a fresh city is made on (#1792): of its recipe's kind and size from one number, its hills whole and its beaches in its bays, given to both ways of laying a city.
public static class FreshIsland
{
    public static IslandShape Shape(LandRecipe land, int seed)
    {
        var r = IslandRecipe.Of(Biomes.Find(land.biome), Mathf.FloorToInt(Seeded.Unit(1792, seed) * 1e6f), land.scale);
        r.form = land.form;
        r.reef = ReefKind.None;
        r.peak = Mathf.Clamp(r.peak, land.leastPeak, land.mostPeak);
        r.radius = Mathf.Max(r.radius, land.leastRadius);
        r.beachesInBays = true;
        if (land.face > 0f) (r.face, r.brow, r.foot) = (land.face, land.brow, land.foot);
        if (land.body) (r.body, r.stretch, r.rough) = (true, 1f, 0f);
        r.Fold(LifeFirst.On);
        return IslandMaker.Fitted(r, out _);
    }
}
