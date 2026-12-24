using System.Collections.Generic;
using UnityEngine;

// What a crew meets half way to a shore somebody told it of, on a crossing of LeastKm or more: one small thing of six it has neither met nor been given on another way, in the order the seed gives the two places, lying near the middle of the straight way and a little to one side, in open water. A whale is chosen only where the way crosses a whale's road, for her roads are fixed. A sum of the seed and the places (D2), the same on every machine and from either end; each is met once, and a crew that has met them all has only the sea.
public static class HalfWay
{
    public const string Whale = "a whale's breath", Gulls = "gulls over a shoal", Seals = "seals on a rock", Mast = "a mast standing out of the water", Cask = "a cask with somebody's mark", Canoe = "an empty canoe";
    public const float LeastKm = 4f, Aside = 170f, Clear = 700f, RoadWithin = 500f;
    const int Salt = 6121;

    public static readonly string[] Things = { Whale, Gulls, Seals, Mast, Cask, Canoe };

    static readonly float[] along = { 0.5f, 0.46f, 0.54f, 0.42f, 0.58f, 0.38f, 0.62f, 0.34f, 0.66f };

    public static string SignOf(string[] signs, ICollection<string> met)
    {
        foreach (var s in signs)
            if (!met.Contains(s)) return s;
        return signs.Length > 0 ? signs[0] : null;
    }

    public static string Meets(int seed, long from, long to, float km, bool crossesAWhalesRoad, ICollection<string> met)
    {
        if (km < LeastKm) return null;
        int first = (int)(Unit(seed, from, to, 0) * Things.Length) % Things.Length;
        for (int k = 0; k < Things.Length; k++)
        {
            string thing = Things[(first + k) % Things.Length];
            if (!met.Contains(thing) && (thing != Whale || crossesAWhalesRoad)) return thing;
        }
        return null;
    }

    public static bool CrossesARoad(System.Func<Vector2, (int road, Vector2 at)> nearestRoad, Vector2 a, Vector2 b, out Vector2 where)
    {
        where = (a + b) * 0.5f;
        float least = RoadWithin;
        for (float t = 0.3f; t <= 0.71f; t += 0.1f)
        {
            var on = Vector2.Lerp(a, b, t);
            var road = nearestRoad(on).at;
            if ((road - on).magnitude is var off && off < least) (least, where) = (off, road);
        }
        return least < RoadWithin;
    }

    static float Unit(int seed, long from, long to, int which)
    {
        long a = System.Math.Min(from, to), b = System.Math.Max(from, to);
        return Seeded.Unit(seed, Part(a), Part(b), Salt + which);
    }

    static int Part(long key) => unchecked((int)(key ^ key >> 32));

    public static bool Where(int seed, long from, long to, Vector2 a, Vector2 b, System.Func<Vector2, float> openWater, out Vector2 at)
    {
        if (from > to) (a, b) = (b, a);
        var way = b - a;
        var across = new Vector2(-way.y, way.x).normalized;
        float side = Unit(seed, from, to, 1) < 0.5f ? -1f : 1f, off = Aside * (0.45f + 0.55f * Unit(seed, from, to, 2));
        foreach (float t in along)
        {
            at = a + way * t + across * (side * off);
            if (openWater(at) >= Clear) return true;
        }
        at = a + way * 0.5f;
        return false;
    }

    public static float Heading(int seed, long from, long to) => Unit(seed, from, to, 3) * 360f;
}
