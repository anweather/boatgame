// Experiment #1116 (T162): would the made islands' hills read as weathered land if their small bumps faded out on steep slopes? dotnet run --project core/Experiments/E1116 -c Release -- <folder> <real heights folder>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static readonly Landform[] Wanted = { Landform.Dome, Landform.Dome, Landform.Ridge, Landform.Ridge, Landform.Rolling, Landform.Caldera };
    static readonly string[] High = { "jungle", "pines", "moor", "cone", "bamboo", "glowmoss", "downs", "fungus", "palms", "ashgarden" };

    public static List<IslandShape> Islands(int from = 1)
    {
        var found = new List<IslandShape>();
        var used = new HashSet<string>();
        int seed = from;
        foreach (var form in Wanted)
            for (; ; seed++)
            {
                var b = Biomes.All.First(x => x.id == High[seed % High.Length]);
                var r = IslandRecipe.Of(b, 1000 + seed * 7919);
                if (r.form != form || r.peak < 40f || used.Contains(b.id + form)) continue;
                var shape = IslandMaker.Fitted(r, out int tries);
                if (tries > 1 || shape.recipe.form != form) continue;
                used.Add(b.id + form);
                found.Add(shape);
                seed++;
                break;
            }
        return found;
    }

    static readonly (string name, bool faded, float k, int octaves)[] Variants = { ("game", false, 0f, 3), ("5 octaves, k 0", true, 0f, 5), ("k 4", true, 4f, 5), ("k 16", true, 16f, 5), ("k 64", true, 64f, 5) };

    public static float[] Share(Relief r)
    {
        int bins = Relief.SlopeBins.Length - 1;
        var share = new float[bins];
        int land = 0;
        for (int y = 1; y < r.height - 1; y++)
            for (int x = 1; x < r.width - 1; x++)
            {
                if (r[x, y] <= 2f) continue;
                float s = r.Gradient(x, y).magnitude;
                int b = 0;
                while (b < bins - 1 && s >= Relief.SlopeBins[b + 1]) b++;
                share[b]++;
                land++;
            }
        for (int b = 0; b < bins; b++) share[b] /= Mathf.Max(land, 1);
        return share;
    }

    static float[] DetailBySlope(Relief r, Relief bare)
    {
        int bins = Relief.SlopeBins.Length - 1;
        var sum = new double[bins];
        var n = new int[bins];
        for (int y = 1; y < r.height - 1; y++)
            for (int x = 1; x < r.width - 1; x++)
            {
                if (bare[x, y] <= 2f) continue;
                float s = bare.Gradient(x, y).magnitude, d = r[x, y] - bare[x, y];
                int b = 0;
                while (b < bins - 1 && s >= Relief.SlopeBins[b + 1]) b++;
                sum[b] += d * d;
                n[b]++;
            }
        var rms = new float[bins];
        for (int b = 0; b < bins; b++) rms[b] = n[b] > 50 ? (float)Math.Sqrt(sum[b] / n[b]) : float.NaN;
        return rms;
    }

    static string Bins(float[] v, string f = "0.00") => string.Join(" / ", v.Select(x => float.IsNaN(x) ? "-" : x.ToString(f)));

    static Picture DetailMap(Relief r, Relief bare, int size)
    {
        var pic = new Picture(size, size);
        for (int py = 0; py < size; py++)
            for (int px = 0; px < size; px++)
            {
                int x = (int)((px + 0.5f) / size * r.width), y = (int)((size - 1 - py + 0.5f) / size * r.height);
                if (bare[x, y] <= 0f)
                {
                    pic.Set(px, py, 0.85f, 0.9f, 0.95f);
                    continue;
                }
                float d = Mathf.Clamp((r[x, y] - bare[x, y]) / Mathf.Max(bare.peak * 0.06f, 0.5f), -1f, 1f);
                pic.Set(px, py, 0.5f + 0.5f * d, 0.5f + 0.25f * d, 0.5f - 0.5f * d);
            }
        return pic;
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1116";
        string real = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(folder);
        var shapes = Islands();
        var rows = Variants.Select(_ => new List<Picture>()).ToArray();
        var maps = Variants.Select(_ => new List<Picture>()).ToArray();
        var slants = new[] { new List<Picture>(), new List<Picture>() };
        var table = new List<string>();
        var mean = Variants.Select(_ => new double[Relief.SlopeBins.Length - 1]).ToArray();
        var meanN = Variants.Select(_ => new int[Relief.SlopeBins.Length - 1]).ToArray();
        var shares = new double[Relief.SlopeBins.Length - 1];
        Console.WriteLine("| island | detail | time to make its ground | landings | detail (m rms) on slopes 0-0.15 / 0.15-0.35 / 0.35-0.7 / over 0.7 |");
        Console.WriteLine("|---|---|---|---|---|");
        foreach (var shape in shapes)
        {
            var rec = shape.recipe;
            float reach = rec.OwnLandReach + 20f;
            var copy = new RaisedTrial(shape, false);
            var bare = Relief.Of(new RaisedTrial(shape, false) { bare = true }.Natural, reach, 2f);
            var game = Relief.Of(shape.Natural, reach, 2f);
            float worst = 0f;
            for (int j = 0; j < game.h.Length; j += 3) worst = Mathf.Max(worst, Mathf.Abs(copy.Natural(game.At(j % game.width, j / game.width)) - game.h[j]));
            var share = Share(bare);
            for (int b = 0; b < share.Length; b++) shares[b] += share[b] / shapes.Count;
            Console.WriteLine($"| {rec.biome.id} {rec.form} {rec.radius:0} m x{rec.stretch:0.0}, peak {rec.peak:0} m (seed {rec.seed}; the copy within {worst:0.0e0} m of the game's; land by slope {Bins(share)}) | | | | |");
            float step = 2f * rec.Reach / 240f;
            double tGame = Relief.Millis(() => { for (int j = 0; j < 241; j++) for (int i = 0; i < 241; i++) shape.Natural(new Vector2(-rec.Reach + i * step, -rec.Reach + j * step)); });
            for (int v = 0; v < Variants.Length; v++)
            {
                var (name, faded, k, octaves) = Variants[v];
                var trial = new RaisedTrial(shape, faded) { k = k, octaves = octaves };
                double t = Relief.Millis(() => { for (int j = 0; j < 241; j++) for (int i = 0; i < 241; i++) trial.Natural(new Vector2(-rec.Reach + i * step, -rec.Reach + j * step)); });
                var r = v == 0 ? game : Relief.Of(trial.Natural, reach, 2f);
                var landings = v == 0 ? IslandCheck.Landings(shape) : IslandCheck.Landings(trial.Natural, trial.Ground, rec.Reach);
                var d = DetailBySlope(r, bare);
                for (int b = 0; b < d.Length; b++)
                    if (!float.IsNaN(d[b]))
                    {
                        mean[v][b] += d[b];
                        meanN[v][b]++;
                    }
                table.Add("");
                Console.WriteLine($"| | {name} | {(v == 0 ? $"{tGame:0} ms" : $"{t / tGame * 100f - 100f:+0;-0}%")} | {landings.Count} | {Bins(d)} |");
                rows[v].Add(r.Hillshade(300, 3f));
                maps[v].Add(DetailMap(r, bare, 300));
                if (v == 0) slants[0].Add(r.Slant(420, 260, rec.beachBearing, 35f));
                if (v == 3) slants[1].Add(r.Slant(420, 260, rec.beachBearing, 35f));
            }
        }
        Console.WriteLine();
        Console.WriteLine($"made islands' land by slope (mean of 6): {Bins(shares.Select(x => (float)x).ToArray())}");
        for (int v = 0; v < Variants.Length; v++)
        {
            var m = Enumerable.Range(0, mean[v].Length).Select(b => meanN[v][b] > 0 ? (float)(mean[v][b] / meanN[v][b]) : float.NaN).ToArray();
            Console.WriteLine($"mean detail by slope, {Variants[v].name}: {Bins(m)}; 0.35-0.7 over 0-0.15: {m[2] / m[0]:0.00}");
        }
        foreach (var (half, part) in new[] { (0, "1"), (3, "2") })
        {
            Relief.Column(new[] { Relief.Row(rows[0].Skip(half).Take(3).ToList()), Relief.Row(rows[3].Skip(half).Take(3).ToList()) }).Save(Path.Combine(folder, $"relief-{part}.png"));
            Relief.Column(new[] { Relief.Row(maps[0].Skip(half).Take(3).ToList()), Relief.Row(maps[1].Skip(half).Take(3).ToList()), Relief.Row(maps[3].Skip(half).Take(3).ToList()), Relief.Row(maps[4].Skip(half).Take(3).ToList()) }).Save(Path.Combine(folder, $"detail-{part}.png"));
            Relief.Column(new[] { Relief.Row(slants[0].Skip(half).Take(3).ToList()), Relief.Row(slants[1].Skip(half).Take(3).ToList()) }).Save(Path.Combine(folder, $"slant-{part}.png"));
        }
        var close = shapes[3];
        var cGame = Relief.Of(close.Natural, 150f, 1f);
        var cAfter = Relief.Of(new RaisedTrial(close, true) { k = 16f }.Natural, 150f, 1f);
        Relief.Row(new[] { cGame.Hillshade(450, 2f), cAfter.Hillshade(450, 2f) }).Save(Path.Combine(folder, "close.png"));
        if (real == null) return;
        foreach (var name in new[] { "moorea", "kauai" })
        {
            var r = Relief.Real(real, name);
            var rb = r.RoughnessBySlope(r.metres * 3f, out var counts);
            Console.WriteLine($"{name}: {r.width} x {r.height} at {r.metres:0.0} m, highest {r.peak:0} m; land by slope {Bins(Share(r))}; roughness under {r.metres * 3f * 2:0} m by slope {Bins(rb)}");
            r.Hillshade(640).Save(Path.Combine(folder, name + ".png"));
        }
    }
}
