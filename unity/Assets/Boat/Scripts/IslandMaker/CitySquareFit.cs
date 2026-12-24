using System.Collections.Generic;
using UnityEngine;

// How large a city's square is and where its middle lies (C126): the smallest disc that holds what it must keep and reaches every arm's edge, on ground level enough for it.
public static class CitySquareFit
{
    public const float FitStep = 1f, SpreadEvery = 2f, MoveStep = 2f, TowardStep = 0.02f, SearchMost = 30f, SearchStep = 1f;

    public static float Fitted(CityWork w, CityMeetings.Meeting m)
    {
        float r = CitySquares.RadiusFor(w.plan, m), least = Mathf.Min(r, CityMeetings.RadiusFor(m)), rise = w.plan.Rules.squareRise;
        if (rise <= 0f) return r;
        while (r - FitStep >= least && Spread(w.H, m.at, r) > rise) r -= FitStep;
        return r;
    }

    public static float Spread(System.Func<Vector2, float> ground, Vector2 at, float radius)
    {
        float lo = float.MaxValue, hi = float.MinValue;
        for (float z = -radius; z <= radius + 1e-3f; z += SpreadEvery)
            for (float x = -radius; x <= radius + 1e-3f; x += SpreadEvery)
            {
                if (x * x + z * z > radius * radius) continue;
                float h = ground(at + new Vector2(x, z));
                lo = Mathf.Min(lo, h);
                hi = Mathf.Max(hi, h);
            }
        return hi - lo;
    }

    public static float Level(System.Func<Vector2, float> ground, Vector2 at, float radius, float rise)
    {
        var heights = new List<float>();
        for (float z = -radius; z <= radius + 1e-3f; z += SpreadEvery)
            for (float x = -radius; x <= radius + 1e-3f; x += SpreadEvery)
                if (x * x + z * z <= radius * radius) heights.Add(ground(at + new Vector2(x, z)));
        heights.Sort();
        int from = 0, bestFrom = 0, bestTo = 0;
        for (int to = 0; to < heights.Count; to++)
        {
            while (heights[to] - heights[from] > 2f * rise) from++;
            if (to - from > bestTo - bestFrom) (bestFrom, bestTo) = (from, to);
        }
        return heights[(bestFrom + bestTo) / 2];
    }

    internal static Vector2 Mean(List<Vector2> points)
    {
        var sum = Vector2.zero;
        foreach (var p in points) sum += p;
        return sum / points.Count;
    }

    internal static float Need(List<Vector2> keep)
    {
        var mid = Mean(keep);
        float most = 0f;
        foreach (var k in keep) most = Mathf.Max(most, (k - mid).magnitude);
        return most + CitySquares.MeetInside;
    }

    internal static float Need(List<Vector2> keep, List<Vector2> edges) => edges.Count == 0 ? Need(keep) : edges.Count == 1 ? Smallest(keep, edges[0]).radius : Smallest(keep, edges).radius;

    static (Vector2 at, float radius) Smallest(List<Vector2> keep, List<Vector2> edges)
    {
        var all = new List<Vector2>(keep);
        all.AddRange(edges);
        var mid = Mean(all);
        var best = (at: mid, radius: float.MaxValue);
        for (float z = -SearchMost; z <= SearchMost; z += SearchStep)
            for (float x = -SearchMost; x <= SearchMost; x += SearchStep)
            {
                var c = mid + new Vector2(x, z);
                float r = 0f;
                foreach (var e in edges) r = Mathf.Max(r, (e - c).magnitude);
                foreach (var p in keep) r = Mathf.Max(r, (p - c).magnitude + CitySquares.MeetInside);
                if (r < best.radius - 1e-4f) best = (c, r);
            }
        return best;
    }

    static Vector2 Nearest(List<Vector2> keep, Vector2 edge, float r, System.Func<Vector2, float, bool> holds)
    {
        var mid = Mean(keep);
        for (float t = 0f; t <= 1.001f; t += TowardStep)
        {
            var c = Vector2.Lerp(mid, edge, t);
            if (holds(c, r)) return c;
        }
        return Smallest(keep, edge).at;
    }

    static (Vector2 at, float radius) Smallest(List<Vector2> keep, Vector2 edge)
    {
        var mid = Mean(keep);
        var best = (at: mid, radius: float.MaxValue);
        for (float t = 0f; t <= 1.001f; t += TowardStep)
        {
            var c = Vector2.Lerp(mid, edge, t);
            float r = (edge - c).magnitude;
            foreach (var p in keep) r = Mathf.Max(r, (p - c).magnitude + CitySquares.MeetInside);
            if (r < best.radius - 1e-4f) best = (c, r);
        }
        return best;
    }

    public static float ArmsLevel(CityWork w, CityMeetings.Meeting m, float radius)
    {
        var heights = new List<float>();
        foreach (var arm in m.arms)
        {
            var dir = new Vector2(Mathf.Cos(arm.bearing * Mathf.Deg2Rad), Mathf.Sin(arm.bearing * Mathf.Deg2Rad));
            arm.street.way.Nearest(m.at + dir * radius, out float h);
            heights.Add(h);
        }
        if (heights.Count == 0) return w.H(m.at);
        heights.Sort();
        int best = 0, bestCount = 0;
        for (int i = 0; i < heights.Count; i++)
        {
            int n = heights.FindAll(h => Mathf.Abs(h - heights[i]) <= w.plan.Rules.squareRise).Count;
            if (n > bestCount) (best, bestCount) = (i, n);
        }
        return heights[best];
    }

    internal static (Vector2 at, float radius) Disc(CityWork w, List<Vector2> keep, List<Vector2> edges, float wanted, float least, float level)
    {
        float rise = w.plan.Rules.squareRise;
        var mid = Mean(keep);
        least = Mathf.Max(least, Need(keep, edges));
        wanted = Mathf.Max(wanted, least);
        bool Holds(Vector2 c, float r) => keep.TrueForAll(p => (p - c).magnitude <= r - CitySquares.MeetInside) && edges.TrueForAll(e => (e - c).magnitude <= r + 1e-3f);
        if (edges.Count == 1 && !Holds(mid, wanted)) mid = Nearest(keep, edges[0], wanted, Holds);
        else if (edges.Count > 1 && !Holds(mid, wanted)) mid = Smallest(keep, edges).at;
        if (rise <= 0f) return (mid, wanted);
        for (float r = wanted; r >= least - 1e-3f; r -= FitStep)
            if (Holds(mid, r) && Flat(w.H, mid, r, rise)) return (mid, r);
        foreach (bool onItsTerrace in new[] { true, false })
            for (float r = wanted; r >= least - 1e-3f; r -= MoveStep)
                for (float ring = MoveStep; ring <= r; ring += MoveStep)
                {
                    int around = Mathf.Max(6, Mathf.CeilToInt(2f * Mathf.PI * ring / MoveStep));
                    for (int k = 0; k < around; k++)
                    {
                        float a = k * 2f * Mathf.PI / around;
                        var c = mid + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * ring;
                        if (!Holds(c, r)) continue;
                        if (!Flat(w.H, c, r, rise)) continue;
                        if (onItsTerrace && Mathf.Abs(Level(w.H, c, r, rise) - level) > rise) continue;
                        return (c, r);
                    }
                }
        return (mid, Holds(mid, least) ? least : wanted);
    }

    public static bool Flat(System.Func<Vector2, float> ground, Vector2 at, float radius, float rise)
    {
        float lo = float.MaxValue, hi = float.MinValue;
        for (float z = -radius; z <= radius + 1e-3f; z += SpreadEvery)
            for (float x = -radius; x <= radius + 1e-3f; x += SpreadEvery)
            {
                if (x * x + z * z > radius * radius) continue;
                float h = ground(at + new Vector2(x, z));
                lo = Mathf.Min(lo, h);
                hi = Mathf.Max(hi, h);
                if (hi - lo > rise) return false;
            }
        return true;
    }
}
