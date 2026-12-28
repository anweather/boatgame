using UnityEngine;

// The chalk island a fresh city is made on (#1792): green downs of a large size from one number, its hills whole and its beaches in its bays, given to both ways of laying a city.
public static class FreshIsland
{
    public const float LeastPeak = 50f, LeastRadius = 520f;

    public static IslandShape Shape(int seed)
    {
        var r = IslandRecipe.Of(Biomes.Find("downs"), Mathf.FloorToInt(Seeded.Unit(1792, seed) * 1e6f), IslandScale.Large);
        r.form = Landform.Rolling;
        r.reef = ReefKind.None;
        r.peak = Mathf.Max(r.peak, LeastPeak);
        r.radius = Mathf.Max(r.radius, LeastRadius);
        r.beachesInBays = true;
        return IslandMaker.Fitted(r, out _);
    }
}
