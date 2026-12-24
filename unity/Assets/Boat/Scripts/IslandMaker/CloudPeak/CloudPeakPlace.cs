using System.Collections.Generic;
using UnityEngine;

// Where the one mountain above the clouds stands in a world (brief 312): an empty square of the open sea, so far from home that no eye on the home island's beaches could have it over the curve of the world, clear of the cities, the great sites and the Evening Door, not under the ice nor in the sand coast's heat. Of the squares that will do, the one by the world's own seed. How far off that is (hiddenFrom, metres) is handed in by whoever knows the world's shape. A pure function of the seed.
public static class CloudPeakPlace
{
    public const float FromACity = 15000f, FromGreat = 9000f, FromAnyIsland = 3200f, FromTheIce = 24000f, FromTheSand = 15000f;
    public const int Salt = 312;

    static bool InOpenWater(Vector2 at, float hiddenFrom) =>
        World.Distance(at, World.HomeCentre) >= hiddenFrom && World.North - at.y >= FromTheIce && at.y - World.South >= FromTheSand && EveningDoorPlace.Off(at) >= EveningDoorPlace.Quiet + CloudPeakGround.Farthest;

    static bool ClearOfAll(Vector2 at, List<PlacedIsland> placed, WorldSites sites)
    {
        foreach (var p in placed)
        {
            var grant = sites.GrantOf(p);
            float least = Mathf.Max(FromAnyIsland + p.recipe.LandReach, grant == SiteGrant.City ? FromACity : grant == SiteGrant.Great ? FromGreat : 0f);
            if (World.Distance(at, p.centre) < least) return false;
        }
        return true;
    }

    public static List<Vector2> Candidates(float hiddenFrom, List<PlacedIsland> placed, WorldSites sites)
    {
        var fit = new List<Vector2>();
        int west = -World.SquaresAround / 2, south = -World.SquaresNorthSouth / 2;
        for (int j = south; j < south + World.SquaresNorthSouth; j++)
            for (int i = west; i < west + World.SquaresAround; i++)
            {
                var at = new Vector2(World.Wrap(i * IslandRecipe.Square), j * IslandRecipe.Square);
                if (InOpenWater(at, hiddenFrom) && ClearOfAll(at, placed, sites)) fit.Add(at);
            }
        return fit;
    }

    public static Vector2? Choose(int worldSeed, float hiddenFrom, List<PlacedIsland> placed, WorldSites sites)
    {
        Vector2? best = null;
        float key = float.MaxValue;
        foreach (var at in Candidates(hiddenFrom, placed, sites))
        {
            float k = Seeded.Unit(worldSeed, IslandRecipe.Key(Mathf.RoundToInt(at.x / IslandRecipe.Square), Mathf.RoundToInt(at.y / IslandRecipe.Square)), Salt);
            if (k >= key) continue;
            key = k;
            best = at;
        }
        return best;
    }
}
