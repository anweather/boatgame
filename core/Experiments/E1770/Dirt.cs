// #1819 on the erosion's bench: what the water carries off, by its three sizes, on the jungle island and the chalk city's, with the budget's table and maps of before beside after. dirt <folder> [dome|chalk]
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Dirt
{
    public static readonly string[] Names = { "boulders", "gravel", "mud" };

    public sealed class Isle
    {
        public string name;
        public AgesAsked asked;
        public int[] today;
        public DirtLaid dirt;
        public StreamBeds beds, bedsToday;
        public FreshLand land, landToday;
    }

    public static Isle Of(string name)
    {
        var i = new Isle { name = name };
        double from = Program.Spent();
        if (name == "chalk")
        {
            FreshLand Made(bool on)
            {
                var r = CityRecipes.Kept("chalk");
                r.land.DirtStays = on;
                return new FreshLand(FreshIsland.Shape(r.land, r.seed), new Vector2(0.6f, 0.8f), r);
            }
            i.landToday = Made(false);
            i.land = Made(true);
            (i.asked, i.today, i.dirt, i.beds, i.bedsToday) = (i.land.ages.asked, i.landToday.worn.v.Select(v => (int)Math.Round(v * 65536.0)).ToArray(), i.land.dirt, i.land.streams, i.landToday.streams);
            return i;
        }
        var a = Asked.OfDome(4f, 60f);
        i.bedsToday = new StreamBeds(new LongAges(a), 12000.0);
        i.today = i.bedsToday.Whole();
        i.asked = Asked.OfDome(4f, 60f);
        i.asked.dirtStays = true;
        i.beds = new StreamBeds(new LongAges(i.asked), 12000.0);
        i.dirt = new DirtLaid(i.beds);
        return i;
    }

    public static void Run(string folder, string[] only)
    {
        foreach (string name in new[] { "dome", "chalk" })
        {
            if (only.Length > 0 && !only.Contains(name)) continue;
            var i = Of(name);
            Said(i);
            Clocked(i);
            Relief.Row(new List<Picture> { Map(i, i.today, null, 1100), Map(i, i.dirt.ground, i.dirt.lying, 1100) }).Save(Path.Combine(folder, name + "-sizes.png"));
            Relief.Row(new List<Picture> { Map(i, i.today, null, 1100, true), Map(i, i.dirt.ground, i.dirt.lying, 1100, true) }).Save(Path.Combine(folder, name + "-lit.png"));
        }
    }

    static void Said(Isle i)
    {
        double each = i.asked.cell / 256.0 * (i.asked.cell / 256.0) / 65536.0 / 1e6;
        var d = i.dirt;
        Console.WriteLine($"| {i.name} | broken | lies on land | lies in the sea | deep water |\n|---|---|---|---|---|");
        void Row(string name, double cut, double land, double sea, double deep) => Console.WriteLine($"| {name} | {cut * each:0.000} M m3 | {100 * land / cut:0.0}% | {100 * sea / cut:0.0}% | {100 * deep / cut:0.0}% |");
        for (int k = 0; k < 3; k++) Row(Names[k], d.cut[k], d.onLand[k], d.inSea[k], d.deep[k]);
        Row("all", d.cut.Sum(), d.onLand.Sum(), d.inSea.Sum(), d.deep.Sum());
        double gone = 0.0;
        for (int c = 0; c < i.today.Length; c++) if (i.asked.ground[c] > 0) gone += i.asked.ground[c] - (double)i.today[c];
        Console.WriteLine($"today: {gone * each:0.00} M m3 less land than at the start");
        Console.WriteLine($"all steps of all four grids summed, as the issue counted: cut {d.ages.cutAll / 65536e6:0.0} M m3, laid on land {100 * d.ages.laidAll / d.ages.cutAll:0.0}%");
        Console.WriteLine(Reading.Head);
        Console.WriteLine(Reading.Of(Program.Grid(i.asked, i.today)).Row("today's worn"));
        Console.WriteLine(Reading.Of(Program.Grid(i.asked, d.ground)).Row("dirt stays"));
        Console.WriteLine($"peak {i.today.Max() / 65536.0:0} and {d.ground.Max() / 65536.0:0} m; deepest lying {Enumerable.Range(0, d.ground.Length).Max(c => (double)d.lying[0][c] + d.lying[1][c] + d.lying[2][c]) / 65536.0:0.0} m; land {i.today.Count(g => g > 0) * each * 65536:0.000} and {d.ground.Count(g => g > 0) * each * 65536:0.000} km2");
    }

    static void Clocked(Isle i)
    {
        double Best(Action a)
        {
            double best = 1e9;
            for (int k = 0; k < 4; k++)
            {
                double from = Program.Spent();
                a();
                best = Math.Min(best, Program.Spent() - from);
            }
            return best;
        }
        i.asked.dirtStays = false;
        double was = Best(() => new LongAges(i.asked));
        i.asked.dirtStays = true;
        Console.WriteLine($"the ages {was:0} ms today, {Best(() => new LongAges(i.asked)):0} with the sizes; where it lies {Best(() => new DirtLaid(i.beds, i.beds.Whole())) - Best(() => i.beds.Whole()):0} ms more");
    }

    public static readonly Color[] Paints = { new(0.72f, 0.2f, 0.16f), new(0.95f, 0.72f, 0.18f), new(0.42f, 0.28f, 0.5f) };

    public static Picture Map(Isle i, int[] ground, int[][] lying, int size, bool lit = false)
    {
        var r = Program.Grid(i.asked, ground);
        int w = i.asked.wide, x0 = w, x1 = 0, y0 = w, y1 = 0;
        for (int c = 0; c < ground.Length; c++)
        {
            if (i.asked.ground[c] <= 0) continue;
            (x0, x1, y0, y1) = (Math.Min(x0, c % w), Math.Max(x1, c % w), Math.Min(y0, c / w), Math.Max(y1, c / w));
        }
        const int round = 40;
        (x0, y0, x1, y1) = (Math.Max(0, x0 - round), Math.Max(0, y0 - round), Math.Min(w - 1, x1 + round), Math.Min(w - 1, y1 + round));
        float per = size / (float)(x1 - x0);
        var p = new Picture(size, (int)((y1 - y0) * per));
        for (int py = 0; py < p.height; py++)
            for (int px = 0; px < p.width; px++)
            {
                float fx = x0 + px / per, fy = y1 - py / per;
                int x = Mathf.Clamp((int)fx, 1, w - 2), y = Mathf.Clamp((int)fy, 1, w - 2), c = y * w + x;
                float h = Smooth(ground, w, fx, fy) / 65536f, gx = (Smooth(ground, w, fx + 0.7f, fy) - Smooth(ground, w, fx - 0.7f, fy)) / 65536f / (1.4f * i.asked.cell / 256f), gy = (Smooth(ground, w, fx, fy + 0.7f) - Smooth(ground, w, fx, fy - 0.7f)) / 65536f / (1.4f * i.asked.cell / 256f);
                bool wet = h <= 0f;
                float light = Mathf.Clamp01((0.72f + gx * 0.62f - gy * 0.5f) / Mathf.Sqrt(1f + gx * gx + gy * gy)) * 1.15f + 0.1f;
                Color col = wet ? Color.Lerp(new Color(0.62f, 0.8f, 0.86f), new Color(0.16f, 0.3f, 0.5f), Mathf.Pow(Mathf.Clamp01(-h / 16f), 0.6f)) : lit ? Grown(h, r.peak, Mathf.Sqrt(gx * gx + gy * gy)) : new Color(0.72f, 0.75f, 0.68f);
                if (lying != null)
                {
                    float a = Smooth(lying[0], w, fx, fy) / 65536f, b = Smooth(lying[1], w, fx, fy) / 65536f, m = Smooth(lying[2], w, fx, fy) / 65536f, all = a + b + m;
                    if (all > (wet ? 0.12f : 0.3f) && lit)
                    {
                        float coarse = Mathf.Clamp01((a * 1.5f + b) / all * 1.5f - 0.25f);
                        var open = Color.Lerp(wet ? new Color(0.42f, 0.42f, 0.34f) : new Color(0.38f, 0.5f, 0.24f), new Color(0.74f, 0.69f, 0.58f), coarse);
                        col = Color.Lerp(col, open, Mathf.Clamp01(all * 0.8f) * (wet ? 0.8f * Mathf.Clamp01(1.15f + h / 9f) : 0.6f));
                    }
                    else if (all > (wet ? 0.12f : 0.3f))
                    {
                        var of = a * 1.6f > b + m ? Paints[0] : b > m * 0.8f ? Paints[1] : Paints[2];
                        col = Color.Lerp(col, of, Mathf.Clamp01(0.25f + all * 0.9f) * (wet ? 0.72f : 0.85f));
                    }
                }
                p.Set(px, py, col.r * light, col.g * light, col.b * light);
            }
        return p;
    }

    static Color Grown(float h, float peak, float steep)
    {
        var c = h < 1.5f ? new Color(0.85f, 0.76f, 0.55f) : Color.Lerp(new Color(0.5f, 0.64f, 0.34f), new Color(0.72f, 0.66f, 0.48f), Mathf.Clamp01(h / peak));
        return Color.Lerp(c, new Color(0.66f, 0.6f, 0.54f), Mathf.Clamp01((steep - 0.7f) * 2f));
    }

    public static float Smooth(int[] g, int w, float fx, float fy)
    {
        int x = Mathf.Clamp((int)fx, 0, w - 2), y = Mathf.Clamp((int)fy, 0, w - 2), c = y * w + x;
        float u = Mathf.Clamp01(fx - x), v = Mathf.Clamp01(fy - y);
        return Mathf.Lerp(Mathf.Lerp(g[c], g[c + 1], u), Mathf.Lerp(g[c + w], g[c + w + 1], u), v);
    }
}
