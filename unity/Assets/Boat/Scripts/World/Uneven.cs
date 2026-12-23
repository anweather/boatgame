using UnityEngine;

// Moments that come again and again but never evenly (a knock, a drip, a groan), each fixed by a seed and the world's clock, so every machine hears the same at the same second (D2): the nth lies somewhere in the nth stretch of `every` seconds, up to `strays` of the stretch from its middle. Between says whether one falls after `from` and not after `to`, and which.
public static class Uneven
{
    public static double When(int seed, long n, float every, float strays) => (n + 0.5 + strays * (Seeded.Unit(seed, unchecked((int)n), 7211) - 0.5)) * every;

    public static bool Between(int seed, double from, double to, float every, float strays, out long n)
    {
        n = 0;
        if (to <= from) return false;
        long last = (long)System.Math.Floor(to / every);
        for (long k = (long)System.Math.Floor(from / every); k <= last; k++)
        {
            double at = When(seed, k, every, strays);
            if (at <= from || at > to) continue;
            n = k;
            return true;
        }
        return false;
    }

    public static float Of(int seed, long n, int salt) => Seeded.Unit(seed, unchecked((int)n), 7213 + salt);
}
