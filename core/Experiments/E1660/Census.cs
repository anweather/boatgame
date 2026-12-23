// The made islands' cliffs as they stand today, counted (#1660).
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Census
{
    public static int Run()
    {
        var rows = new ConcurrentBag<(float len, string say)>();
        var jobs = new List<(int, PlacedIsland)>();
        for (int s = 1; s <= 5; s++)
            foreach (var p in IslandLayout.All(s)) if (p.centre.magnitude < 60000f) jobs.Add((s, p));
        Console.WriteLine($"{jobs.Count} islands");
        Parallel.ForEach(jobs, j =>
        {
            var (s, p) = j;
            var shape = IslandMaker.Fitted(p.recipe, out _);
            var r = shape.recipe;
            float half = Mathf.Ceil(r.Reach / 8f) * 8f, step = half <= 330f ? 2f : half <= 480f ? 3f : 4f;
            int n = Mathf.CeilToInt(2f * half / step) + 1;
            var h = new float[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) h[y * n + x] = shape.Height(new Vector2(x * step - half, y * step - half));
            var steep = new bool[n * n];
            for (int y = 1; y < n - 1; y++) for (int x = 1; x < n - 1; x++)
            {
                int c = y * n + x;
                float a = (h[c + 1] - h[c - 1]) / (2 * step), b = (h[c + n] - h[c - n]) / (2 * step);
                steep[c] = h[c] > -2f && a * a + b * b > 1.43f * 1.43f;
            }
            var seen = new bool[n * n];
            float total = 0f, tallest = 0f; int bands = 0; float area = 0f;
            for (int c0 = 0; c0 < n * n; c0++)
            {
                if (!steep[c0] || seen[c0]) continue;
                var q = new Stack<int>(); q.Push(c0); seen[c0] = true;
                int cells = 0; float lo = 1e9f, hi = -1e9f, plan = 0f;
                while (q.Count > 0)
                {
                    int c = q.Pop(); cells++; lo = Mathf.Min(lo, h[c]); hi = Mathf.Max(hi, h[c]);
                    float a = (h[c + 1] - h[c - 1]) / (2 * step), b = (h[c + n] - h[c - n]) / (2 * step);
                    plan += step * step * Mathf.Sqrt(a * a + b * b);
                    foreach (int d in new[] { 1, -1, n, -n, n + 1, n - 1, -n + 1, -n - 1 })
                        if (steep[c + d] && !seen[c + d]) { seen[c + d] = true; q.Push(c + d); }
                }
                if (hi - lo < 6f) continue;
                bands++; tallest = Mathf.Max(tallest, hi - lo); area += plan; total += plan / Mathf.Max(6f, (hi - lo) * 0.7f);
            }
            if (bands > 0) rows.Add((area, $"s{s} key {p.key} {r.biome.id} {r.form} r{r.radius:0} peak {r.peak:0} step {step}: {bands} bands, ~{total:0} m long, tallest {tallest:0} m, rise-area {area:0} m2"));
        });
        var l = rows.OrderByDescending(r => r.len).ToList();
        Console.WriteLine($"{l.Count} with cliffs");
        foreach (var r in l.Take(25)) Console.WriteLine(r.say);
        for (int k = 25; k < l.Count; k += Math.Max(1, l.Count / 25)) Console.WriteLine(l[k].say);
        return 0;
    }
}
