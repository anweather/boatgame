using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A town's ways as one network of points, each on its way and joined to the next at so many metres: the point of a way nearest a place, and how far every point is from a goal and which way it lies. What a town reads off it (its walks, its feet, its lamps) stays the town's own (CapNet, GiantNet, HulkNet). TownLit is what the towns ask of their lamps along a line.
public class TownNet<TWay>
{
    public readonly List<Vector2> at = new();
    public readonly List<TWay> way = new();
    public readonly List<List<(int to, float far)>> next = new();

    public int Add(Vector2 p, TWay w)
    {
        at.Add(p);
        way.Add(w);
        next.Add(new List<(int, float)>());
        return at.Count - 1;
    }

    public void Join(int a, int b) => Join(a, b, Vector2.Distance(at[a], at[b]));

    public void Join(int a, int b, float far)
    {
        next[a].Add((b, far));
        next[b].Add((a, far));
    }

    public int Near(Vector2 p, Func<TWay, bool> of = null)
    {
        int best = -1;
        for (int i = 0; i < at.Count; i++)
            if ((of == null || of(way[i])) && (best < 0 || Vector2.Distance(at[i], p) < Vector2.Distance(at[best], p))) best = i;
        return best;
    }

    public (float[] far, int[] toward) From(int goal, Func<TWay, bool> shut = null)
    {
        var far = Enumerable.Repeat(float.PositiveInfinity, at.Count).ToArray();
        var toward = Enumerable.Repeat(-1, at.Count).ToArray();
        var open = new SortedSet<(float, int)> { (0f, goal) };
        far[goal] = 0f;
        while (open.Count > 0)
        {
            var (d, i) = open.Min;
            open.Remove((d, i));
            foreach (var (to, step) in next[i])
            {
                if (d + step >= far[to] || shut != null && shut(way[to])) continue;
                open.Remove((far[to], to));
                far[to] = d + step;
                toward[to] = i;
                open.Add((far[to], to));
            }
        }
        return (far, toward);
    }
}

public static class TownLit
{
    const float Every = 0.5f;

    public static (float share, float dark) Of(IEnumerable<Vector2[]> lines, List<Vector2> lights, float reach)
    {
        int all = 0, lit = 0;
        float dark = 0f;
        foreach (var line in lines)
        {
            float run = 0f;
            for (float s = 0f; s < CapLanding.LengthOf(line); s += Every, all++)
            {
                var p = CapLanding.At(line, s, out _);
                if (lights.Any(l => Vector2.Distance(l, p) < reach))
                {
                    lit++;
                    run = 0f;
                }
                else dark = Mathf.Max(dark, run += Every);
            }
        }
        return (lit / (float)Mathf.Max(1, all), dark);
    }

    public static float WidestLampGap(List<Vector2> posts, Vector2[] line, float beside)
    {
        float last = 0f, worst = 0f, length = CapLanding.LengthOf(line);
        for (float s = 0f; s <= length; s += Every)
        {
            var p = CapLanding.At(line, s, out _);
            if (posts.Any(l => Vector2.Distance(l, p) < beside)) last = s;
            worst = Mathf.Max(worst, s - last);
        }
        return worst;
    }
}
