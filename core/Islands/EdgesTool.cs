// The island tool's `edges [seed:which ...] [--png <folder>]` (C100): each city's terrace stairs, the streets cut back at their terrace's edge with none, where TerraceAlong's search along each edge stopped and why, and the quay landings moved off a cut end to the quay or taken off; with --png, the ground round them from above (shaded by height with a line every metre, the sea blue), the streets grey, the buildings brown, a stair that fits green from its head to its foot, a cut end red, the edge searched each way yellow to where the search stopped, a quay landing on a cut end orange, a red line from it to the nearest point of the quay (a red cross where that point lies within 70 m of the city's quay or another landing, so the landing is taken off) or white to where it moved, the landings green and the bollards black.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class EdgesTool
{
    public const float PixelMetres = 0.25f, Margin = 40f, Widest = 320f;

    public static int Run(string[] args)
    {
        var chosen = new List<(int, string)>();
        string folder = null;
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png") { folder = args[++k]; continue; }
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (chosen.Count == 0) chosen.AddRange(new[] { (1, "bone"), (3, "bone") });
        foreach (var (seed, which) in chosen)
        {
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            if (plan == null) { Console.WriteLine($"seed {seed} has no {which} city"); continue; }
            int homes = plan.plots.Count(p => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse);
            Console.WriteLine($"{plan.name} (seed {seed}): {plan.stairs.Count} of {plan.stairs.Count + plan.cutBack.Count} stairs fit; {homes} homes");
            foreach (var t in plan.stairs) Console.WriteLine($"  stair {t.street.name} {t.top.y:0.0} to {t.foot.y:0.0} m{(t.carriedFrom is Vector3 f ? $", carried {new Vector2(t.top.x - f.x, t.top.z - f.z).magnitude:0.0} m along its terrace" : "")}");
            foreach (var t in plan.cutBack)
            {
                TerraceAlong.Search(plan, t, shape.Height, out string why);
                Console.WriteLine($"  cut back {t.street.name} at ({t.top.x:0.0}, {t.top.z:0.0}) {t.top.y:0.0} m: {TerraceStairFit.Why(plan, t, shape.Height)}; along the edge: {why}");
            }
            foreach (var m in plan.toTheQuay) Console.WriteLine($"  landing moved from ({m.from.x:0.0}, {m.from.y:0.0}) to the quay at ({m.to.x:0.0}, {m.to.y:0.0}), {(m.to - m.from).magnitude:0} m");
            foreach (var m in plan.landingsOff) Console.WriteLine($"  landing at ({m.from.x:0.0}, {m.from.y:0.0}) taken off with its bollards: the nearest point of the quay, ({m.nearest.x:0.0}, {m.nearest.y:0.0}) {(m.nearest - m.from).magnitude:0} m off, is {plan.quayLandings.Select(l => (l - m.nearest).magnitude).Append((plan.quay - m.nearest).magnitude).Min():0} m from the city's quay or another landing (under {CityLandings.LandingApart:0})");
            if (folder != null) Draw(folder, $"{plan.theme.id}-seed{seed}-{plan.name.ToLowerInvariant()}", shape, plan);
        }
        return 0;
    }

    static void Draw(string folder, string name, IslandShape shape, CityPlan plan)
    {
        var marks = new List<Vector2>();
        foreach (var t in plan.cutBack.Concat(plan.stairs.Where(t => t.carriedFrom != null))) marks.Add(new Vector2(t.top.x, t.top.z));
        foreach (var m in plan.toTheQuay) { marks.Add(m.from); marks.Add(m.to); }
        foreach (var m in plan.landingsOff) { marks.Add(m.from); marks.Add(m.nearest); }
        if (marks.Count == 0) return;
        var low = marks.Aggregate(Vector2.Min) - Vector2.one * Margin;
        var high = marks.Aggregate(Vector2.Max) + Vector2.one * Margin;
        var size = Vector2.Min(high - low, Vector2.one * Widest);
        var middle = (low + high) * 0.5f;
        low = middle - size * 0.5f;
        int w = Mathf.RoundToInt(size.x / PixelMetres), h = Mathf.RoundToInt(size.y / PixelMetres);
        var pic = new Picture(w, h);
        Vector2 World(int px, int py) => low + new Vector2((px + 0.5f) * PixelMetres, (h - py - 0.5f) * PixelMetres);
        (int x, int y) Pixel(Vector2 p) => (Mathf.FloorToInt((p.x - low.x) / PixelMetres), h - 1 - Mathf.FloorToInt((p.y - low.y) / PixelMetres));
        for (int py = 0; py < h; py++)
            for (int px = 0; px < w; px++)
            {
                var p = World(px, py);
                float g = shape.Height(p);
                if (g < 0f) { pic.Set(px, py, 0.2f, 0.4f, 0.65f); continue; }
                float t = Mathf.Clamp01(g / 30f);
                bool contour = Mathf.Floor(g) != Mathf.Floor(shape.Height(p + new Vector2(PixelMetres, 0f))) || Mathf.Floor(g) != Mathf.Floor(shape.Height(p + new Vector2(0f, PixelMetres)));
                float shade = contour ? 0.7f : 1f;
                pic.Set(px, py, (0.42f + 0.3f * t) * shade, (0.55f + 0.2f * t) * shade, (0.3f + 0.2f * t) * shade);
            }
        void Line(Vector2 a, Vector2 b, float half, float r, float g, float bl)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / PixelMetres));
            int rad = Mathf.Max(0, Mathf.RoundToInt(half / PixelMetres));
            for (int i = 0; i <= n; i++)
            {
                var (x, y) = Pixel(Vector2.Lerp(a, b, i / (float)n));
                pic.Dot(x, y, rad, r, g, bl);
            }
        }
        foreach (var s in plan.streets)
            for (int k = 1; k < s.way.points.Count; k++)
                Line(new Vector2(s.way.points[k - 1].x, s.way.points[k - 1].z), new Vector2(s.way.points[k].x, s.way.points[k].z), s.way.halfWidth, 0.62f, 0.6f, 0.56f);
        foreach (var b in plan.plots)
        {
            if (b.type.floating) continue;
            var f = b.front.sqrMagnitude > 1e-6f ? b.front.normalized : Vector2.up;
            var side = new Vector2(f.y, -f.x);
            for (float u = -b.BuildingWidth * 0.5f; u <= b.BuildingWidth * 0.5f; u += PixelMetres)
                for (float v = -b.BuildingDepth * 0.5f; v <= b.BuildingDepth * 0.5f; v += PixelMetres)
                {
                    var (x, y) = Pixel(b.Building + side * u + f * v);
                    pic.Set(x, y, 0.45f, 0.3f, 0.2f);
                }
        }
        foreach (var t in plan.cutBack)
        {
            var reached = new List<Vector2>();
            TerraceAlong.Search(plan, t, shape.Height, out _, reached);
            foreach (var e in reached)
            {
                var (x, y) = Pixel(e);
                pic.Dot(x, y, 2, 0.95f, 0.85f, 0.2f);
            }
        }
        foreach (var t in plan.stairs) Line(new Vector2(t.top.x, t.top.z), new Vector2(t.foot.x, t.foot.z), 1.5f, 0.2f, 0.8f, 0.3f);
        foreach (var t in plan.cutBack)
        {
            var (x, y) = Pixel(new Vector2(t.top.x, t.top.z));
            for (int d = -10; d <= 10; d++) { pic.Dot(x + d, y + d, 1, 0.9f, 0.1f, 0.1f); pic.Dot(x + d, y - d, 1, 0.9f, 0.1f, 0.1f); }
        }
        foreach (var m in plan.toTheQuay)
        {
            Line(m.from, m.to, 0.25f, 1f, 1f, 1f);
            var (x, y) = Pixel(m.from);
            pic.Dot(x, y, 9, 1f, 0.55f, 0.1f);
            (x, y) = Pixel(m.to);
            pic.Dot(x, y, 9, 0.2f, 0.85f, 0.3f);
        }
        foreach (var m in plan.landingsOff)
        {
            Line(m.from, m.nearest, 0.25f, 0.9f, 0.1f, 0.1f);
            var (x, y) = Pixel(m.from);
            pic.Dot(x, y, 9, 1f, 0.55f, 0.1f);
            (x, y) = Pixel(m.nearest);
            for (int d = -8; d <= 8; d++) { pic.Dot(x + d, y + d, 1, 0.9f, 0.1f, 0.1f); pic.Dot(x + d, y - d, 1, 0.9f, 0.1f, 0.1f); }
        }
        foreach (var l in plan.quayLandings)
        {
            var (x, y) = Pixel(l);
            pic.Dot(x, y, 6, 0.2f, 0.85f, 0.3f);
        }
        foreach (var f in plan.furniture.Where(f => f.kind == "bollard"))
        {
            var (x, y) = Pixel(f.at);
            pic.Dot(x, y, 3, 0.05f, 0.05f, 0.05f);
        }
        Directory.CreateDirectory(folder);
        pic.Save(Path.Combine(folder, $"{name}-edges.png"));
    }
}
