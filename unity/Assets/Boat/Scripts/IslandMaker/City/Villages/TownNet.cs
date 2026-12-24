using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A town's ways as a net of points somebody walks between, a step or so apart: which points join which and how far, the point nearest a place, and from a goal how far every point is and which way it lies. Each town lays its own ways into it (CapNet, GiantNet, HulkNet). TownNets is what the towns ask of their lamps along a line.
public abstract class TownNet<TWay> where TWay : class
{
    public readonly List<Vector2> at = new();
    public readonly List<TWay> way = new();
    public readonly List<List<(int to, float far)>> next = new();

    protected void Add(Vector2 point, TWay along)
    {
        at.Add(point);
        way.Add(along);
        next.Add(new List<(int, float)>());
    }

    protected virtual float Far(int a, int b) => Vector2.Distance(at[a], at[b]);

    protected void Join(int a, int b)
    {
        float far = Far(a, b);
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

public static class TownNets
{
    public static float WidestLampGap(List<Vector2> posts, Vector2[] line, float beside)
    {
        float last = 0f, worst = 0f, length = CapLanding.LengthOf(line);
        for (float s = 0f; s <= length; s += 0.5f)
        {
            var p = CapLanding.At(line, s, out _);
            if (posts.Any(l => Vector2.Distance(l, p) < beside)) last = s;
            worst = Mathf.Max(worst, s - last);
        }
        return worst;
    }
}
