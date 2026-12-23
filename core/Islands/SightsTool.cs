// The island tool's `sights [seed:which ...] [--png <folder>] [--table <file>]` (C122, #940): lays each city and reads what a crew can steer by from its quay, its gates, its market and every 25 m of its streets (CitySights): a row a city for the table, and with --png a map with the streets coloured (green where the great building shows, blue where only another landmark does, red where none does); three of each of the nine kinds by default.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class SightsTool
{
    public static readonly (int seed, string which)[] Three =
    {
        (1, "bone"), (3, "bone"), (13, "bone"), (2, "chalk"), (5, "chalk"), (6, "chalk"), (1, "cone"), (2, "cone"), (5, "cone"), (3, "grid"), (8, "grid"), (9, "grid"),
        (1, "giant"), (2, "giant"), (3, "giant"), (5, "stilt"), (7, "stilt"), (26, "stilt"), (3, "caps"), (4, "caps"), (6, "caps"), (1, "cliff"), (2, "cliff"), (4, "cliff"), (1, "hulks"), (2, "hulks"), (5, "hulks"),
    };

    public const string Head = "| City | Great building | Streets: great | another only | none | Quay | Market | Gates |\n|---|---|---|---|---|---|---|---|";

    const float Metre = 1.5f;

    public static int Run(string[] args)
    {
        string After(string flag) => args.SkipWhile(a => a != flag).Skip(1).FirstOrDefault();
        string png = After("--png"), table = After("--table");
        var chosen = args.Skip(1).Where(a => a.Contains(':')).Select(a => (seed: int.Parse(a.Split(':')[0]), which: a.Split(':')[1])).ToList();
        if (chosen.Count == 0) chosen.AddRange(Three);
        var rows = new string[chosen.Count];
        Parallel.For(0, chosen.Count, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) }, k =>
        {
            var (seed, which) = chosen[k];
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            var sights = CitySights.Of(shape, sites.city);
            rows[k] = Row(sites.city, seed, sights);
            if (png != null) Map(shape, sites.city, sights).Save(Path.Combine(Directory.CreateDirectory(png).FullName, $"{sites.city.theme.id}-{seed}.png"));
        });
        string text = Head + "\n" + string.Join("\n", rows);
        Console.WriteLine(text);
        if (table != null) File.WriteAllText(table, text + "\n");
        return 0;
    }

    static string Word(CitySights.View v) => v.great ? "great" : v.other ? "another" : "none";

    static string Row(CityPlan plan, int seed, CitySights s)
    {
        string Of(CitySights.Spot spot) => string.Join(", ", s.views.Where(v => v.spot == spot).GroupBy(Word).Select(g => g.Count() == 1 && spot != CitySights.Spot.Gate ? g.Key : $"{g.Count()} {g.Key}")) is var t && t.Length > 0 ? t : "-";
        var great = s.great;
        return $"| {plan.theme.id} {seed} {plan.name} | {(great == null ? "none" : $"{great.plot.type.name}, {great.levels.Count} m, floor {great.corner.y:0} m")} | {s.Share(v => v.great) * 100f:0}% | {s.Share(v => !v.great && v.other) * 100f:0}% | {s.Share(v => !v.Any) * 100f:0}% | {Of(CitySights.Spot.Quay)} | {Of(CitySights.Spot.Market)} | {Of(CitySights.Spot.Gate)} |";
    }

    static Picture Map(IslandShape shape, CityPlan plan, CitySights s)
    {
        float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
        foreach (var q in plan.plots.Select(p => p.at).Concat(s.views.Select(v => v.at)))
        {
            x0 = Mathf.Min(x0, q.x);
            y0 = Mathf.Min(y0, q.y);
            x1 = Mathf.Max(x1, q.x);
            y1 = Mathf.Max(y1, q.y);
        }
        const float edge = 40f;
        int wide = Mathf.CeilToInt((x1 - x0 + 2f * edge) / Metre), tall = Mathf.CeilToInt((y1 - y0 + 2f * edge) / Metre);
        var pic = new Picture(wide, tall);
        Vector2 At(int i, int j) => new Vector2(x0 - edge + i * Metre, y1 + edge - j * Metre);
        (int, int) Px(Vector2 q) => (Mathf.RoundToInt((q.x - x0 + edge) / Metre), Mathf.RoundToInt((y1 + edge - q.y) / Metre));
        for (int j = 0; j < tall; j++)
            for (int i = 0; i < wide; i++)
            {
                float h = shape.Height(At(i, j));
                float g = 0.97f - Mathf.Clamp01(h / 90f) * 0.3f - (Mathf.FloorToInt(h / 10f) % 2 == 0 ? 0f : 0.03f);
                if (h < 0f) pic.Set(i, j, 0.78f, 0.86f, 0.93f);
                else pic.Set(i, j, g, g, g * 0.95f);
            }
        void Fill(CityPlot p, float r, float g, float b, float grow = 0f)
        {
            foreach (var q in p.Points(Metre * 0.5f, true))
            {
                var (i, j) = Px(q + (q - p.Building) * grow);
                pic.Set(i, j, r, g, b);
            }
        }
        foreach (var p in plan.plots) Fill(p, 0.62f, 0.58f, 0.54f);
        if (plan.wall != null)
            foreach (var run in plan.wall.runs)
                foreach (var (a, b) in run.Segments())
                    for (float t = 0f; t <= 1f; t += Metre / Mathf.Max(Metre, (b - a).magnitude))
                    {
                        var (i, j) = Px(Vector2.Lerp(a, b, t));
                        pic.Dot(i, j, 1, 0.3f, 0.3f, 0.3f);
                    }
        var spots = s.views.Where(v => v.spot == CitySights.Spot.Street).ToList();
        foreach (var v in spots)
        {
            var c = Colour(v);
            foreach (var (q, _, _) in CitySights.Walk(v.street, Metre).Where(w => (w.at - v.at).magnitude <= CitySights.Every * 0.5f))
            {
                var (i, j) = Px(q);
                pic.Dot(i, j, 1, c.r, c.g, c.b);
            }
        }
        foreach (var b in s.others) Fill(b.plot, 0.05f, 0.15f, 0.55f, 0.4f);
        if (s.great != null) Fill(s.great.plot, 0f, 0f, 0f, 0.2f);
        foreach (var v in s.views.Where(v => v.spot != CitySights.Spot.Street))
        {
            var (i, j) = Px(v.at);
            var c = Colour(v);
            pic.Dot(i, j, 6, 0f, 0f, 0f);
            pic.Dot(i, j, 5, c.r, c.g, c.b);
        }
        return pic;
    }

    static Color Colour(CitySights.View v) => v.great ? new Color(0.1f, 0.62f, 0.2f) : v.other ? new Color(0.2f, 0.45f, 0.95f) : new Color(0.85f, 0.12f, 0.1f);
}
