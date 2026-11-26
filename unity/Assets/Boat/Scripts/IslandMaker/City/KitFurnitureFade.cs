using System.Collections.Generic;

// What furniture the towns of a great city's region take from it (C33, by the fading rule of the cities' regions, C30): a town near its city (its distance share under NearBelow, where it takes the city's street plan too) takes every piece's form, a town in the middle (under MiddleBelow, where it still takes the city's roof) only the common pieces (a seat, a bed, a table, a store, a lamp, a hearth, a stall, a sign, its water and its tie), and a town at the region's edge, or between two cities, one of the city's own pieces as a borrowed curiosity, which one by the town's seed; past its region, none. A town makes what it takes in its own materials: each of the city's looks given as the town's own look for the same kit painting, the shared ones kept.
public enum FadeReach { Near, Middle, Edge, Beyond }

public static class KitFurnitureFade
{
    public const float NearBelow = 0.35f, MiddleBelow = 0.75f, RegionEnds = 1f;
    public const int CuriositySalt = 331;

    public static FadeReach Reach(float share, bool edge)
    {
        if (share > RegionEnds) return FadeReach.Beyond;
        if (edge) return FadeReach.Edge;
        if (share < NearBelow) return FadeReach.Near;
        return share < MiddleBelow ? FadeReach.Middle : FadeReach.Edge;
    }

    public static List<KitType> Own(KitCity city)
    {
        var own = new List<KitType>();
        foreach (var f in city.furniture)
        {
            if (f.Common) continue;
            bool elsewhere = false;
            foreach (var other in KitBuildings.All)
                if (other != city && System.Array.Exists(other.furniture, o => o.Kind == f.Kind)) elsewhere = true;
            if (!elsewhere) own.Add(f);
        }
        return own;
    }

    public static List<KitType> Takes(KitCity city, float share, bool edge, int townSeed)
    {
        var taken = new List<KitType>();
        switch (Reach(share, edge))
        {
            case FadeReach.Near:
                taken.AddRange(city.furniture);
                break;
            case FadeReach.Middle:
                foreach (var f in city.furniture)
                    if (f.Common) taken.Add(f);
                break;
            case FadeReach.Edge:
                var own = Own(city);
                if (own.Count > 0) taken.Add(own[UnityEngine.Mathf.FloorToInt(Seeded.Unit(townSeed, CuriositySalt) * own.Count) % own.Count]);
                break;
        }
        return taken;
    }

    public static KitRecipe InOwnLooks(KitRecipe piece, IReadOnlyDictionary<string, string> ownByPaint) =>
        piece.Restyled(look =>
        {
            var l = CityLooks.Of(look);
            return l != null && ownByPaint.TryGetValue(l.paint, out var own) ? own : look;
        });
}
