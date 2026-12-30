using UnityEngine;

// When a sea lion comes to a raft left on the sand (#1782): fixed by the world, never by chance (D2). Only an island whose rocks have sea lions has one that comes, on about every second day of its own, between two hours of that day; through those hours, raft or no raft, its head stands in the water off the landing and looks ashore, which is the sign.
public static class SeaLionDays
{
    public const float Share = 0.55f, Earliest = 7.5f, Latest = 11f, Shortest = 6f, Longest = 7.5f;

    static float U(int seed, long island, long day, int salt) => Seeded.Unit(seed, unchecked((int)(island ^ (island >> 32))), unchecked((int)day), salt);

    public static bool Comes(int seed, long island, long day) => U(seed, island, day, 1782) < Share;

    public static (float from, float till) Hours(int seed, long island, long day)
    {
        float from = Mathf.Lerp(Earliest, Latest, U(seed, island, day, 1783));
        return (from, from + Mathf.Lerp(Shortest, Longest, U(seed, island, day, 1784)));
    }

    public static bool Now(int seed, long island, long day, float hour)
    {
        if (!Comes(seed, island, day)) return false;
        var (from, till) = Hours(seed, island, day);
        return hour >= from && hour < till;
    }
}
