using System.Collections.Generic;
using UnityEngine;

// How far a city's people walk by its streets (C35): the homes no street joins to the market, the farthest pair of places, and the way from door to door against the straight line.
public static class CityWalks
{
    public const float LeastApart = 30f;
    public const int Pairs = 3000;

    public static (int a, int b, float metres) Farthest(this CityNetwork net)
    {
        int Far(float[] d)
        {
            int best = net.market;
            for (int k = 0; k < d.Length; k++)
                if (!float.IsPositiveInfinity(d[k]) && d[k] > d[best]) best = k;
            return best;
        }
        int a = Far(net.From(net.market));
        var fromA = net.From(a);
        int b = Far(fromA);
        return (a, b, fromA[b]);
    }

    public static int HomesApart(this CityNetwork net)
    {
        int n = 0;
        foreach (var p in net.plan.plots)
            if (p.type.zone == CityZone.Dwelling && !net.Joined(net.Nearest(CityNetwork.Door(p))) && net.Counted(net.piece[net.Nearest(CityNetwork.Door(p))])) n++;
        return n;
    }

    public static List<float> DoorRatios(this CityNetwork net, int pairs = Pairs)
    {
        var doors = new List<Vector2>();
        foreach (var p in net.plan.plots)
            if (p.type.zone == CityZone.Dwelling) doors.Add(CityNetwork.Door(p));
        var ratios = new List<float>();
        if (doors.Count < 2) return ratios;
        var at = new int[doors.Count];
        var off = new float[doors.Count];
        for (int k = 0; k < doors.Count; k++)
        {
            at[k] = net.Nearest(doors[k]);
            off[k] = (net.nodes[at[k]] - doors[k]).magnitude;
        }
        int sources = Mathf.Min(doors.Count, Mathf.Max(1, Mathf.CeilToInt(Mathf.Sqrt(pairs))));
        int each = Mathf.CeilToInt(pairs / (float)sources);
        for (int i = 0; i < sources; i++)
        {
            int a = (int)((long)i * doors.Count / sources);
            var dist = net.From(at[a]);
            for (int j = 0, tried = 1; j < each && tried < doors.Count; tried++)
            {
                int b = (int)((a + (long)tried * 7919) % doors.Count);
                float straight = (doors[a] - doors[b]).magnitude;
                if (b == a || straight < LeastApart) continue;
                float walk = dist[at[b]];
                if (float.IsPositiveInfinity(walk)) continue;
                ratios.Add((walk + off[a] + off[b]) / straight);
                j++;
            }
        }
        ratios.Sort();
        return ratios;
    }

    public static float Middle(List<float> sorted) => sorted.Count == 0 ? 1f : sorted[sorted.Count / 2];

    public static float Share(List<float> sorted, float within)
    {
        if (sorted.Count == 0) return 1f;
        int n = 0;
        foreach (var x in sorted)
            if (x <= within) n++;
        return n / (float)sorted.Count;
    }
}
