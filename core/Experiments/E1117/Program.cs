// Experiment #1117 (T162): would a branching ridge network grown from the summit give the made islands spurs and valleys like a real high island? dotnet run --project core/Experiments/E1117 -c Release -- <folder> <real heights folder>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    static readonly string[] High = { "jungle", "pines", "moor", "cone", "bamboo", "glowmoss", "fungus", "palms" };

    static List<IslandShape> Islands(Landform form, int count, int from, bool huge = false)
    {
        var found = new List<IslandShape>();
        for (int seed = from; found.Count < count; seed++)
        {
            var b = Biomes.All.First(x => x.id == High[seed % High.Length]);
            var r = IslandRecipe.Of(b, 5000 + seed * 7919, huge ? IslandScale.Huge : IslandScale.Unset);
            if (r.form != form || r.peak < 60f || (!huge && r.radius > 520f)) continue;
            var shape = IslandMaker.Fitted(r, out int tries);
            if (tries > 1) continue;
            found.Add(shape);
        }
        return found;
    }

    public static float Strength = 0.6f;

    public static Func<Vector2, float, float> Lift(RidgeTree tree) => (p, h) => h * (1f - Strength + Strength * tree.At(p));

    public static (int spurs, float spacing, float spread) Ring(Relief r, float seaLevel = 2f)
    {
        int w = r.width, hh = r.height;
        var dist = new float[w * hh];
        for (int k = 0; k < dist.Length; k++) dist[k] = r.h[k] > seaLevel ? 1e9f : 0f;
        for (int pass = 0; pass < 2; pass++)
            for (int y = 0; y < hh; y++)
                for (int x = 0; x < w; x++)
                {
                    int xx = pass == 0 ? x : w - 1 - x, yy = pass == 0 ? y : hh - 1 - y, k = yy * w + xx;
                    if (dist[k] == 0f) continue;
                    int s = pass == 0 ? -1 : 1;
                    float best = dist[k];
                    if (xx + s >= 0 && xx + s < w) best = Mathf.Min(best, dist[k + s] + 1f);
                    if (yy + s >= 0 && yy + s < hh) best = Mathf.Min(best, dist[k + s * w] + 1f);
                    if (xx + s >= 0 && xx + s < w && yy + s >= 0 && yy + s < hh) best = Mathf.Min(best, dist[k + s * w + s] + 1.414f);
                    if (xx - s >= 0 && xx - s < w && yy + s >= 0 && yy + s < hh) best = Mathf.Min(best, dist[k + s * w - s] + 1.414f);
                    dist[k] = best;
                }
        float most = 0f;
        int centre = 0;
        for (int k = 0; k < dist.Length; k++)
            if (dist[k] > most)
            {
                most = dist[k];
                centre = k;
            }
        const int bins = 180;
        var sum = new double[bins];
        var count = new int[bins];
        var heights = new List<float>();
        float cx = centre % w, cy = centre / w;
        for (int k = 0; k < dist.Length; k++)
        {
            if (dist[k] < most * 0.45f || dist[k] > most * 0.55f) continue;
            float a = Mathf.Atan2(k / w - cy, k % w - cx);
            int b = Mathf.Clamp((int)((a + Mathf.PI) / (2f * Mathf.PI) * bins), 0, bins - 1);
            sum[b] += r.h[k];
            count[b]++;
            heights.Add(r.h[k]);
        }
        var ring = new float[bins];
        for (int b = 0; b < bins; b++) ring[b] = count[b] > 0 ? (float)(sum[b] / count[b]) : float.NaN;
        for (int b = 0; b < bins; b++)
            if (float.IsNaN(ring[b])) ring[b] = ring[(b + bins - 1) % bins];
        heights.Sort();
        float median = heights[heights.Count / 2], spread = (heights[heights.Count * 9 / 10] - heights[heights.Count / 10]) / Mathf.Max(median, 1f);
        float prominence = median * 0.05f;
        int spurs = 0;
        for (int b = 0; b < bins; b++)
        {
            float v = ring[b];
            bool top = true;
            for (int o = 1; o <= 3 && top; o++) top = v >= ring[(b + o) % bins] && v > ring[(b - o + bins) % bins];
            if (!top) continue;
            float left = v, right = v;
            for (int o = 1; o < bins / 2; o++)
            {
                left = Mathf.Min(left, ring[(b - o + bins) % bins]);
                if (ring[(b - o + bins) % bins] > v) break;
            }
            for (int o = 1; o < bins / 2; o++)
            {
                right = Mathf.Min(right, ring[(b + o) % bins]);
                if (ring[(b + o) % bins] > v) break;
            }
            if (v - Mathf.Max(left, right) >= prominence) spurs++;
        }
        float ringLength = 2f * Mathf.PI * (most * 0.5f);
        return (spurs, spurs > 0 ? ringLength / spurs / most : float.NaN, spread);
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1117";
        string real = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(folder);
        var shapes = Islands(Landform.Dome, 3, 1).Concat(Islands(Landform.Ridge, 3, 1)).ToList();
        var before = new List<Picture>();
        var after = new List<Picture>();
        var trees = new List<Picture>();
        var slantB = new List<Picture>();
        var slantA = new List<Picture>();
        Console.WriteLine("| island | tree (cells, walkers, steps) | time to grow | landings before, after | spurs on the half-way ring before, after | spur spacing / inland depth before, after | ring's height spread before, after |");
        Console.WriteLine("|---|---|---|---|---|---|---|");
        foreach (var shape in shapes)
        {
            var rec = shape.recipe;
            float reach = rec.OwnLandReach + 20f;
            RidgeTree tree = null;
            double t = Relief.Millis(() => tree = new RidgeTree(shape, reach, 6f), 1);
            var trial = new RaisedTrial(shape, false) { lift = Lift(tree) };
            var game = Relief.Of(shape.Natural, reach, 3f);
            var grown = Relief.Of(trial.Natural, reach, 3f);
            var rb = Ring(game);
            var ra = Ring(grown);
            int lb = IslandCheck.Landings(shape).Count, la = IslandCheck.Landings(trial.Natural, trial.Ground, rec.Reach).Count;
            Console.WriteLine($"| {rec.biome.id} {rec.form} {rec.radius:0} m x{rec.stretch:0.0}, peak {rec.peak:0} m (seed {rec.seed}) | {tree.n}x{tree.n} of {tree.cell:0.0} m, {tree.order.Count}, {tree.walkers}, {tree.steps} | {t:0} ms | {lb}, {la} | {rb.spurs}, {ra.spurs} | {rb.spacing:0.00}, {ra.spacing:0.00} | {rb.spread:0.00}, {ra.spread:0.00} |");
            before.Add(game.Hillshade(300));
            after.Add(grown.Hillshade(300));
            trees.Add(tree.Drawn(300));
            slantB.Add(game.Slant(420, 260, rec.beachBearing, 35f));
            slantA.Add(grown.Slant(420, 260, rec.beachBearing, 35f));
        }
        Console.WriteLine();
        Console.WriteLine("| island | streams from 0.02 km2 before, after (joined) | from 0.005 km2 before, after (joined) |");
        Console.WriteLine("|---|---|---|");
        var waters = new List<Picture>();
        foreach (var shape in shapes)
        {
            var rec = shape.recipe;
            float reach = rec.OwnLandReach + 20f;
            var tree = new RidgeTree(shape, reach, 6f);
            var trial = new RaisedTrial(shape, false) { lift = Lift(tree) };
            var game = Relief.Of(shape.Natural, reach, 8f);
            var grown = Relief.Of(trial.Natural, reach, 8f);
            string Line(Relief r, float from, out Streams s)
            {
                s = new Streams(new Flood(r.h, r.width, r.height, r.metres), from);
                return $"{s.all.Count} ({s.all.Count(x => x.joins)})";
            }
            string a = Line(game, 20000f, out var s0), b = Line(grown, 20000f, out var s1), c = Line(game, 5000f, out _), d = Line(grown, 5000f, out var s2);
            Console.WriteLine($"| {rec.biome.id} {rec.form} {rec.radius:0} m | {a}, {b} | {c}, {d} |");
            var fine = Relief.Of(trial.Natural, reach, 3f);
            var pic = fine.Hillshade(300);
            float span = fine.width;
            foreach (var s in s2.all)
                foreach (int cell in s.cells)
                {
                    var p = s2.flood.At(cell, grown.origin);
                    pic.Dot((int)((p.x - fine.origin.x) / fine.metres / span * 300), 299 - (int)((p.y - fine.origin.y) / fine.metres / span * 300), 1, 0.1f, 0.35f, 0.85f);
                }
            waters.Add(pic);
        }
        Relief.Column(new[] { Relief.Row(waters.Take(3).ToList()), Relief.Row(waters.Skip(3).ToList()) }).Save(Path.Combine(folder, "streams.png"));
        foreach (var (skip, part) in new[] { (0, "dome"), (3, "ridge") })
        {
            Relief.Column(new[] { Relief.Row(before.Skip(skip).Take(3).ToList()), Relief.Row(trees.Skip(skip).Take(3).ToList()), Relief.Row(after.Skip(skip).Take(3).ToList()) }).Save(Path.Combine(folder, $"relief-{part}.png"));
            Relief.Column(new[] { Relief.Row(slantB.Skip(skip).Take(3).ToList()), Relief.Row(slantA.Skip(skip).Take(3).ToList()) }).Save(Path.Combine(folder, $"slant-{part}.png"));
        }
        var big = Islands(Landform.Dome, 1, 1, true)[0];
        float bigReach = big.recipe.OwnLandReach + 20f;
        RidgeTree bt = null;
        double bigTime = Relief.Millis(() => bt = new RidgeTree(big, bigReach, 6f), 1);
        double bigTime10 = Relief.Millis(() => new RidgeTree(big, bigReach, 10f), 1);
        Console.WriteLine($"huge: {big.recipe.Line()} across {2f * big.recipe.OwnLandReach:0} m: grown to {bt.cell:0.0} m cells ({bt.n}x{bt.n}) in {bigTime:0} ms, to 10 m cells in {bigTime10:0} ms");
        var bigTrial = new RaisedTrial(big, false) { lift = Lift(bt) };
        Relief.Row(new[] { Relief.Of(big.Natural, bigReach, 5f).Hillshade(420), Relief.Of(bigTrial.Natural, bigReach, 5f).Hillshade(420) }).Save(Path.Combine(folder, "huge.png"));
        if (real == null) return;
        foreach (var name in new[] { "moorea", "kauai" })
        {
            var r = Relief.Real(real, name);
            var ring = Ring(r, 5f);
            Console.WriteLine($"{name}: spurs on the half-way ring {ring.spurs}, spur spacing / inland depth {ring.spacing:0.00}, ring's height spread {ring.spread:0.00}");
        }
    }
}
