using System.Collections.Generic;
using UnityEngine;

// What an ordinary storm over home (StormsAtHome, #1706) costs a crew that left things lying low on home's beach: at the middle of its time overhead the sea comes up to Reach over the common sea, takes the fish that lie lower and carries whatever else lies there along the shore, where it is found at dawn on dry sand (FoundBy) with nothing of it lost. What lies higher, hangs, is held, stands or is aboard is left alone, and so is everything of the village's: that was carried in. The one who asks before it (StormSays) says so while there is time. Plain.
public static class StormTakes
{
    public const float Reach = 0.95f, HighestAt = 0.5f, Farther = 24f, Step = 3f, TriesUpTo = 400f;

    public const double LooksBack = 60.0;

    public static bool Due(ref int done, in StormsAtHome.Front front, double clock)
    {
        bool before = clock < At(front), was = done == front.key;
        if (before || was)
        {
            if (before && was) done = 0;
            return false;
        }
        done = front.key;
        return clock < At(front) + LooksBack;
    }

    public static double At(in StormsAtHome.Front front) => front.overheadAt + front.Over * HighestAt;

    public static bool Lies(bool free, bool aboard, float overTheSea) => free && !aboard && overTheSea < Reach;

    public static bool Eats(LooseKind kind) => kind == LooseKind.Fish;

    public static Vector2? FoundBy(IslandPlan home, Vector2 lay)
    {
        var from = lay - home.Anchor;
        float around = Mathf.Max(from.magnitude, 10f), bearing = Mathf.Atan2(from.x, from.y);
        for (float along = Farther; along <= TriesUpTo; along += Step)
            foreach (float side in new[] { 1f, -1f })
            {
                float a = bearing + side * along / around;
                var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                if (!Strewn.Edge(home, way, Strewn.AboveSea, out var edge)) continue;
                for (float inland = 0f; inland <= Strewn.Inland; inland += Strewn.InlandStep)
                    if (Strewn.DrySand(home, edge - way * inland, out _, out _)) return edge - way * inland;
            }
        return null;
    }

    public static List<Strewn.Place> Places(IslandPlan home, Vector2 lay, int seed, int count, IReadOnlyList<Vector2> lying) =>
        FoundBy(home, lay) is { } by ? Strewn.Places(home, by, seed, count, lying) : new List<Strewn.Place>();
}
