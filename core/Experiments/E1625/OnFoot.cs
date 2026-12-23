// A way on foot over an island's ground (#1625): the way that costs a walker least from one place to another, on a 4 m grid, a climb dearer the steeper it is and nothing steeper than a sailor walks, then drawn smooth.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class OnFoot
{
    const float Step = 4f, Tried = 0.42f;
    static readonly (int i, int j)[] Ways =
    {
        (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1), (2, 1), (2, -1), (-2, 1), (-2, -1), (1, 2), (1, -2), (-1, 2), (-1, -2),
    };

    public static List<Vector2> Find(Func<Vector2, float> height, Func<Vector2, bool> wet, Vector2 from, Vector2 to)
    {
        int n = Mathf.RoundToInt(2f * SongIsland.HalfSide / Step);
        var cost = new float[n * n];
        var before = new int[n * n];
        var done = new bool[n * n];
        var ground = new float[n * n];
        for (int k = 0; k < cost.Length; k++)
        {
            cost[k] = float.MaxValue;
            before[k] = -1;
            ground[k] = float.NaN;
        }
        Vector2 At(int k) => new((k % n + 0.5f) * Step - SongIsland.HalfSide, (k / n + 0.5f) * Step - SongIsland.HalfSide);
        int Of(Vector2 p) => Mathf.Clamp((int)((p.y + SongIsland.HalfSide) / Step), 0, n - 1) * n + Mathf.Clamp((int)((p.x + SongIsland.HalfSide) / Step), 0, n - 1);
        float Up(int k)
        {
            if (float.IsNaN(ground[k])) ground[k] = wet(At(k)) ? float.PositiveInfinity : height(At(k));
            return ground[k];
        }
        int start = Of(from), end = Of(to);
        ground[start] = height(from);
        ground[end] = height(to);
        var open = new PriorityQueue<int, float>();
        cost[start] = 0f;
        before[start] = -1;
        open.Enqueue(start, 0f);
        while (open.TryDequeue(out int k, out _))
        {
            if (done[k]) continue;
            done[k] = true;
            if (k == end) break;
            int i = k % n, j = k / n;
            foreach (var (di, dj) in Ways)
            {
                int i2 = i + di, j2 = j + dj;
                if (i2 < 1 || j2 < 1 || i2 >= n - 1 || j2 >= n - 1) continue;
                int q = j2 * n + i2;
                float there = Up(q);
                if (done[q] || float.IsInfinity(there)) continue;
                float run = Mathf.Sqrt(di * di + dj * dj) * Step, steep = Mathf.Abs(there - Up(k)) / run;
                float across = height((At(k) + At(q)) * 0.5f);
                steep = Mathf.Max(steep, Mathf.Abs(across - ground[k]) / (run * 0.5f), Mathf.Abs(there - across) / (run * 0.5f));
                float dear = run * (1f + 3f * steep * steep + (steep > Tried ? 60f * (steep - Tried) : 0f) + (steep > SongIsland.SteepestWay ? 2000f * (steep - SongIsland.SteepestWay) : 0f));
                if (cost[k] + dear >= cost[q]) continue;
                cost[q] = cost[k] + dear;
                before[q] = k;
                open.Enqueue(q, cost[q] + (At(q) - to).magnitude);
            }
        }
        if (!done[end]) throw new InvalidOperationException($"no way on foot from {from} to {to}");
        var line = new List<Vector2>();
        for (int k = end; k >= 0; k = before[k])
        {
            line.Add(At(k));
            if (k == start) break;
        }
        line.Reverse();
        line[0] = from;
        line[^1] = to;
        for (int round = 0; round < 3; round++)
        {
            var soft = new List<Vector2>(line);
            for (int k = 1; k < line.Count - 1; k++) soft[k] = line[k] * 0.5f + (line[k - 1] + line[k + 1]) * 0.25f;
            line = soft;
        }
        return line;
    }
}
