using System.Collections.Generic;
using UnityEngine;

// A great city's island is about ten times the city (C95, the user, 2026-11-30: "City should be like 10% of the island area in most cases. The rest of the island exists to support the city"): once the world has its five cities and their kinds, each city's island is grown, its recipe's radius and peak, until its land is Tenfold a city's land, but for a kind that lives by trade alone (TradeAlone), which may fill its island; the growth stops where its land would come within IslandLayout.Apart of another island's, of its square's edge or of home's hand-made islands (HomeKeep), so the world's islands keep apart and every island but the cities' stands where it stood.
public static class CityIslands
{
    public const float CityLand = 226000f, Tenfold = 10f, LandOverEstimate = 1.25f, HomeKeep = 4000f;

    public static readonly string[] TradeAlone = { };

    public static bool Grows(CityTheme theme) => theme != null && System.Array.IndexOf(TradeAlone, theme.id) < 0;

    public static float LandWanted => Tenfold * CityLand / LandOverEstimate;

    public static void Grow(WorldSites ws, List<PlacedIsland> placed)
    {
        foreach (var p in placed)
        {
            if (!ws.cityKeys.Contains(p.key) || !Grows(ws.ThemeOf(p.key))) continue;
            p.recipe = p.recipe.ToLand(LandWanted, ReachMost(p, placed));
        }
    }

    public static float ReachMost(PlacedIsland p, List<PlacedIsland> placed)
    {
        float most = float.MaxValue;
        foreach (var o in placed)
        {
            if (o == p) continue;
            float d = World.Distance(o.centre, p.centre);
            if (d < 2f * IslandRecipe.Square) most = Mathf.Min(most, d - o.recipe.LandReach - IslandLayout.Apart);
        }
        var off = p.centre - WorldSites.Middle(new Vector2Int(p.i, p.j));
        most = Mathf.Min(most, IslandRecipe.Square * 0.5f - IslandLayout.Apart * 0.5f - Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.y)));
        most = Mathf.Min(most, World.Distance(p.centre, World.HomeCentre) - HomeKeep - IslandLayout.Apart);
        return Mathf.Max(most, p.recipe.LandReach);
    }
}
