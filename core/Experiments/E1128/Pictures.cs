// E1128's pictures: each seed's islands round home as dots sized by their making, the heaviest's making in bars by step, and an island's ground from above with its land's height shaded.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Pictures
{
    public static readonly float[][] StepColours =
    {
        new[] { 0.55f, 0.55f, 0.60f },
        new[] { 0.85f, 0.65f, 0.30f },
        new[] { 0.55f, 0.35f, 0.25f },
        new[] { 0.95f, 0.85f, 0.35f },
        new[] { 0.20f, 0.50f, 0.20f },
        new[] { 0.40f, 0.70f, 0.95f },
        new[] { 0.75f, 0.70f, 0.65f },
        new[] { 0.45f, 0.85f, 0.45f },
        new[] { 0.95f, 0.45f, 0.75f },
    };

    public static void Maps(List<Swept> all, string folder, int seeds, float km)
    {
        const int panel = 400, gap = 8;
        var png = new E1128Png(seeds * panel + (seeds - 1) * gap, panel);
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, 0.06f, 0.10f, 0.16f);
        double most = all.Max(s => s.Make);
        var top = new HashSet<Swept>(all.OrderByDescending(s => s.Make).Take(10));
        for (int seed = 1; seed <= seeds; seed++)
        {
            int ox = (seed - 1) * (panel + gap);
            var home = all.First(s => s.seed == seed && s.name == "home");
            float scale = panel / (2f * km * 1000f);
            for (int a = 0; a < 720; a++)
            {
                float t = a * Mathf.PI / 360f;
                foreach (float r in new[] { 5000f, 10000f, 15000f, 20000f })
                    png.Set(ox + panel / 2 + (int)(Mathf.Cos(t) * r * scale), panel / 2 - (int)(Mathf.Sin(t) * r * scale), 0.18f, 0.24f, 0.32f);
            }
            foreach (var s in all.Where(s => s.seed == seed).OrderBy(s => s.Make))
            {
                var d = new Vector2(World.Near(s.centre.x, home.centre.x), s.centre.y) - home.centre;
                int x = ox + panel / 2 + (int)(d.x * scale), y = panel / 2 - (int)(d.y * scale);
                int r = 2 + (int)(14 * System.Math.Sqrt(s.Make / most));
                if (s.watched) png.Dot(x, y, r + 2, 0.35f, 0.65f, 1f);
                if (top.Contains(s)) png.Dot(x, y, r, 0.95f, 0.30f, 0.25f);
                else png.Dot(x, y, r, 0.80f, 0.80f, 0.75f);
            }
            png.Number(ox + 6, 6, seed, 3);
        }
        png.Save(Path.Combine(folder, "maps.png"));
    }

    public static void Bars(List<Swept> list, string folder)
    {
        var rows = list.OrderByDescending(s => s.Make).ToList();
        const int left = 70, rowH = 22, width = 900;
        var png = new E1128Png(left + width + 20, rows.Count * rowH + 40);
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, 0.10f, 0.10f, 0.12f);
        double most = rows.Max(s => s.Make);
        double perPx = most / width;
        for (int sec = 1; sec <= most; sec++)
            for (int y = 0; y < png.height - 30; y++) png.Set(left + (int)(sec / perPx), y, 0.22f, 0.22f, 0.26f);
        for (int k = 0; k < rows.Count; k++)
        {
            var s = rows[k];
            int y = 6 + k * rowH;
            png.Number(4, y + 4, k + 1, 2);
            png.Number(30, y + 4, s.seed, 2);
            if (s.watched)
                for (int dy = 0; dy < rowH - 4; dy++) png.Set(48, y + dy, 0.35f, 0.65f, 1f);
            double at = 0;
            var parts = new List<double> { s.planSeconds };
            parts.AddRange(MakingTrial.Steps.Select(x => s.made.seconds.TryGetValue(x, out var t) ? t : 0));
            for (int p = 0; p < parts.Count; p++)
            {
                int x0 = left + (int)(at / perPx), x1 = left + (int)((at + parts[p]) / perPx);
                var c = StepColours[p];
                for (int x = x0; x < x1; x++)
                    for (int dy = 0; dy < rowH - 6; dy++) png.Set(x, y + dy, c[0], c[1], c[2]);
                at += parts[p];
            }
        }
        for (int p = 0; p < StepColours.Length; p++)
        {
            int x = left + p * 90, y = png.height - 24;
            for (int dy = 0; dy < 16; dy++)
                for (int dx = 0; dx < 16; dx++) png.Set(x + dx, y + dy, StepColours[p][0], StepColours[p][1], StepColours[p][2]);
            png.Number(x + 22, y + 2, p, 2);
        }
        png.Save(Path.Combine(folder, "bars.png"));
    }

    public static void Island(Swept s, string folder)
    {
        IslandPlan plan;
        if (s.key < 0)
        {
            MadeIslands.Stop();
            plan = s.name == "home" ? IslandPlan.Home(s.seed) : IslandPlan.Forest(s.seed);
        }
        else
        {
            MadeIslands.Use();
            var placed = IslandLayout.All(s.seed, IslandWorld.Current.HandMade(s.seed));
            plan = Program.Plan(s.seed, placed.First(p => p.key == s.key), out _);
        }
        const int size = 500;
        var png = new E1128Png(size, size);
        float metre = 2f * plan.half / size;
        float top = Mathf.Max(20f, plan.peak);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var at = plan.centre + new Vector2(-plan.half + (x + 0.5f) * metre, plan.half - (y + 0.5f) * metre);
                float h = plan.Height(at);
                if (h <= 0f)
                {
                    float d = Mathf.Clamp01(-h / 20f);
                    png.Set(x, y, 0.15f + 0.3f * (1 - d), 0.35f + 0.35f * (1 - d), 0.50f + 0.25f * (1 - d));
                    continue;
                }
                float east = plan.Height(at + new Vector2(metre, 0f)) - h, north = plan.Height(at + new Vector2(0f, metre)) - h;
                float shade = Mathf.Clamp01(0.75f - (east - north) / metre * 0.8f);
                float u = Mathf.Clamp01(h / top);
                png.Set(x, y, (0.30f + 0.55f * u) * (0.5f + 0.6f * shade), (0.50f + 0.30f * u) * (0.5f + 0.6f * shade), (0.25f + 0.55f * u) * (0.5f + 0.6f * shade));
            }
        png.Number(6, 6, (int)(2 * plan.half), 2);
        png.Save(Path.Combine(folder, $"island-seed{s.seed}-{s.name.Replace("*", "")}-{(s.key < 0 ? 0 : s.key)}.png"));
    }
}
