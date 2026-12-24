using System.Collections.Generic;
using UnityEngine;

// Where the three cities nobody has seen stand while each is an island by itself (the user, 2026-12-24: farther out, and they may move in later): squares of the open sea more than Hidden from home, clear of every island and wide of a great city, out of the stormy seas, off the ice and the southern edge, and far from each other. Of those that will do, the one by the world's seed. Whoever moves a city hands another place to CitiesHeard, and nothing else changes.
public static class FarPlaces
{
    public const float Hidden = 100000f, Apart = 30000f, FromAnyIsle = 3200f, FromACity = 12000f, FromTheIce = 15000f, FromTheSouth = 12000f;
    const int Salt = 425;

    public static bool WillDo(Vector2 at, HeardSea sea, float hidden)
    {
        if (World.Distance(at, sea.home) < hidden || World.North - at.y < FromTheIce || at.y - World.South < FromTheSouth) return false;
        foreach (var i in sea.isles)
            if (World.Distance(at, i.at) - i.reach < (i.great ? FromACity : FromAnyIsle)) return false;
        return true;
    }

    public static Vector2[] Of(HeardSea sea, System.Func<Vector2, bool> stormy = null, float hidden = Hidden, float farthest = float.PositiveInfinity)
    {
        var fit = new List<Vector2>();
        for (int j = 0; j < World.SquaresNorthSouth * 2; j++)
            for (int i = 0; i < World.SquaresAround * 2; i++)
            {
                var at = new Vector2(World.West + (i + 0.5f) * World.Square * 0.5f, World.South + (j + 0.5f) * World.Square * 0.5f);
                if (WillDo(at, sea, hidden) && World.Distance(at, sea.home) <= farthest && (stormy == null || !stormy(at))) fit.Add(at);
            }
        var chosen = new List<Vector2>();
        foreach (HeardCity city in System.Enum.GetValues(typeof(HeardCity)))
        {
            Vector2? best = null;
            for (float apart = Apart; best == null && apart > 1000f; apart *= 0.7f) best = First(fit, chosen, apart, sea.seed, (int)city);
            if (best == null) return null;
            chosen.Add(best.Value);
        }
        return chosen.ToArray();
    }

    static Vector2? First(List<Vector2> fit, List<Vector2> chosen, float apart, int seed, int city)
    {
        Vector2? best = null;
        float least = float.PositiveInfinity;
        foreach (var at in fit)
        {
            if (chosen.Exists(c => World.Distance(c, at) < apart)) continue;
            float key = Seeded.Unit(seed, Mathf.RoundToInt(at.x / 1000f), Mathf.RoundToInt(at.y / 1000f), Salt + city);
            if (key < least) (least, best) = (key, at);
        }
        return best;
    }
}
