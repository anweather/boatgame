// The forest island's cliffs as the game draws them (C185): forest-rock [seed] makes the island's ground grid and its cliffs, the hole the cliffs cut in the grid, every chunk at mid range and a stretch of fine ones by the face, and prints their counts, triangles and cost.
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class ForestRockTool
{
    public static int Run(string[] args)
    {
        int seed = args.Length > 1 ? int.Parse(args[1]) : 1;
        var plan = IslandPlan.MakeForest(seed, IslandPlan.MakeKeptHome(seed));
        var timer = Stopwatch.StartNew();
        var cliffs = ForestCliffs.Of(plan);
        Console.WriteLine($"cliffs made in {timer.ElapsedMilliseconds} ms");
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = plan.Shape(plan.centre + new Vector2(-plan.half + i * step, -plan.half + j * step), out _, out _, out _);
        });
        timer.Restart();
        var rock = ForestRock.Of(cliffs, heights, n, step, plan.half);
        Console.WriteLine($"grid {n} points a side, {step:0.00} m; hole {rock.holes} quads ({rock.holes * step * step:0} m2) in {timer.ElapsedMilliseconds} ms; bounds {rock.low} to {rock.high}");
        var offs = new System.Collections.Generic.List<float>();
        int steep = 0;
        for (int j = 0; j < n; j += 1)
            for (int i = 0; i < n; i++)
            {
                var xz = rock.Point(i, j);
                if (!cliffs.InZone(xz)) continue;
                float h = heights[j * n + i];
                if (h < 1f) continue;
                float top = rock.Topmost(xz);
                float slope = i > 0 && i < n - 1 && j > 0 && j < n - 1 ? Math.Max(Math.Abs(heights[j * n + i + 1] - heights[j * n + i - 1]), Math.Abs(heights[(j + 1) * n + i] - heights[(j - 1) * n + i])) / (2f * step) : 0f;
                if (slope > ForestRock.Steep) { steep++; continue; }
                offs.Add(top - h);
            }
        offs.Sort();
        if (offs.Count > 0) Console.WriteLine($"land points in the zone: {offs.Count} gentle, {steep} steep; top minus grid: 5% {offs[offs.Count / 20]:0.00} 25% {offs[offs.Count / 4]:0.00} 50% {offs[offs.Count / 2]:0.00} 75% {offs[offs.Count * 3 / 4]:0.00} 95% {offs[offs.Count * 19 / 20]:0.00}; within 0.12 {offs.Count(o => Math.Abs(o) < 0.12f)}, within 0.5 {offs.Count(o => Math.Abs(o) < 0.5f)}");
        foreach (int level in new[] { 2, 1, 0 })
        {
            timer.Restart();
            var keys = rock.Chunks(level);
            long listMs = timer.ElapsedMilliseconds;
            var chosen = level == 2 ? keys : keys.Where(k => Near(rock, k)).ToList();
            timer.Restart();
            var pieces = new ForestRock.Piece[chosen.Count];
            Parallel.For(0, chosen.Count, c => pieces[c] = rock.Mesh(chosen[c]));
            long ms = timer.ElapsedMilliseconds;
            var made = pieces.Where(p => !p.Empty).ToList();
            var one = Stopwatch.StartNew();
            var slowest = chosen.Take(6).Select(k => { one.Restart(); rock.Mesh(k); return one.Elapsed.TotalMilliseconds; }).ToList();
            Console.WriteLine($"{"level " + level}: {keys.Count} chunks listed in {listMs} ms; {chosen.Count} meshed in {ms} ms on all cores, {made.Count} not empty, {made.Sum(p => p.tris.Length / 3)} triangles, {made.Sum(p => p.verts.Length)} vertices, most {made.Select(p => p.tris.Length / 3).DefaultIfEmpty().Max()} in one; one at a time {string.Join(", ", slowest.Select(t => t.ToString("0")))} ms; samples {pieces.Sum(p => (long)p.samples)}");
        }
        return 0;
    }

    static bool Near(ForestRock rock, ForestRock.Key k)
    {
        var at = rock.cliffs.sea.frame.World(rock.cliffs.sea.frame.length * 0.4f, 0f);
        var mid = rock.Middle(k);
        return new Vector2(mid.x - at.x, mid.z - at.y).magnitude < 40f;
    }
}
