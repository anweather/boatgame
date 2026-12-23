// What a crew meets half way to a shore it has never walked, on a crossing longer than LeastKm: first the sign that shore gives (its biome's: pumice rafts, brown water far out, puffins carrying fish), the one its people told (Talk's Tales) if the crew has not met it before; and when it knows all of that shore's signs, one small thing it has not met yet of six, in the order the seed gives the two places. A sum of the seed and the places (D2), the same on every machine; a crew that has met them all has only the sea.
using System.Collections.Generic;

public static class HalfWay
{
    public const float LeastKm = 4f;
    const int Salt = 6121;

    public static readonly string[] Things = { "a whale's breath", "gulls over a shoal", "seals on a rock", "a mast standing out of the water", "a cask with somebody's mark", "an empty canoe" };

    public static string SignOf(string[] signs, ICollection<string> met)
    {
        foreach (var s in signs)
            if (!met.Contains(s)) return s;
        return signs.Length > 0 ? signs[0] : null;
    }

    public static string Meets(int seed, int from, int to, float km, string[] signs, ICollection<string> met)
    {
        if (km < LeastKm) return null;
        var sign = SignOf(signs, met);
        if (sign != null && !met.Contains(sign)) return sign;
        int a = System.Math.Min(from, to), b = System.Math.Max(from, to), first = (int)(Seeded.Unit(seed, a, b, Salt) * Things.Length) % Things.Length;
        for (int k = 0; k < Things.Length; k++)
        {
            string thing = Things[(first + k) % Things.Length];
            if (!met.Contains(thing)) return thing;
        }
        return null;
    }
}
