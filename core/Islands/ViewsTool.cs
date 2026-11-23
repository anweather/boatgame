// The island tool's views (D34): islands of several biomes drawn from above with their sights, the vantages they are seen from and the lines of sight, and the counts over many islands.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ViewsTool
{
    static readonly string[] Shown = { "jungle", "palms", "downs", "cone", "moor", "salt", "whalefall", "glowmoss", "rust" };

    public static void Pictures(int seed, string path)
    {
        const int Size = 440;
        var picked = new List<(IslandShape, IslandSites)>();
        foreach (var id in Shown)
            for (int k = 0; k < 12; k++)
            {
                var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(id), seed * 400 + k * 37, IslandScale.Large), out _);
                var plan = IslandMaker.Settle(shape, SiteGrant.Own);
                if (plan.views.sights.Count < 3) continue;
                picked.Add((shape, plan));
                break;
            }
        int cols = 3, rows = (picked.Count + cols - 1) / cols;
        var pic = new Picture(Size * cols, Size * rows);
        for (int n = 0; n < picked.Count; n++)
        {
            var (shape, plan) = picked[n];
            int ox = n % cols * Size, oy = n / cols * Size;
            float span = shape.recipe.LandReach * 2.3f;
            float mpp = span / Size;
            Program.Close(pic, shape, Vector2.zero, mpp, ox, oy, Size);
            (int, int) Px(Vector2 p) => (ox + (int)(p.x / mpp) + Size / 2, oy + Size / 2 - (int)(p.y / mpp));
            void Line(Vector2 a, Vector2 b, int r, float cr, float cg, float cb, int dash = 0)
            {
                var (ax, ay) = Px(a);
                var (bx, by) = Px(b);
                int steps = Math.Max(1, Math.Max(Math.Abs(bx - ax), Math.Abs(by - ay)));
                for (int t = 0; t <= steps; t++)
                {
                    if (dash > 0 && t / dash % 2 == 1) continue;
                    int qx = ax + (bx - ax) * t / steps, qy = ay + (by - ay) * t / steps;
                    if (qx < ox + 3 || qx >= ox + Size - 3 || qy < oy + 3 || qy >= oy + Size - 3) continue;
                    pic.Dot(qx, qy, r, cr, cg, cb);
                }
            }
            foreach (var w in shape.ways)
                for (int k = 1; k < w.points.Count; k++)
                {
                    var a = new Vector2(w.points[k - 1].x, w.points[k - 1].z);
                    var b = new Vector2(w.points[k].x, w.points[k].z);
                    if (w.kind == WayKind.Track) Line(a, b, 0, 0.55f, 0.35f, 0.15f, 3);
                    else if (w.kind == WayKind.Bridge) Line(a, b, 1, 0.45f, 0.28f, 0.12f);
                    else Line(a, b, 0, 0.97f, 0.9f, 0.62f);
                }
            foreach (var s in plan.views.sights)
            {
                var top = new Vector2(s.top.x, s.top.z);
                if (s.vantage != null) Line(s.vantage.At, top, 0, 1f, 0.82f, 0.1f, 2);
            }
            foreach (var v in plan.views.vantages)
            {
                var (vx, vy) = Px(v.At);
                if (vx > ox + 4 && vx < ox + Size - 4 && vy > oy + 4 && vy < oy + Size - 4)
                {
                    pic.Dot(vx, vy, 4, 0.05f, 0.05f, 0.05f);
                    pic.Dot(vx, vy, 2, 1f, 1f, 1f);
                }
            }
            foreach (var s in plan.views.sights)
            {
                var (sx, sy) = Px(s.type.place == SightPlace.Sky ? s.at : new Vector2(s.top.x, s.top.z));
                var c = s.approach == ApproachKind.Trail ? new Color(0.2f, 0.85f, 0.3f, 1f) : s.approach == ApproachKind.Track ? new Color(1f, 0.75f, 0.1f, 1f) : new Color(0.95f, 0.2f, 0.2f, 1f);
                if (sx > ox + 5 && sx < ox + Size - 5 && sy > oy + 5 && sy < oy + Size - 5)
                {
                    pic.Dot(sx, sy, 5, 0.05f, 0.05f, 0.05f);
                    pic.Dot(sx, sy, 3, c.r, c.g, c.b);
                }
            }
            pic.Number(ox + 6, oy + 6, n + 1, 3);
            Console.WriteLine($"{n + 1}. {shape.recipe.Line()}");
            foreach (var s in plan.views.sights) Console.WriteLine($"   {s.Line()}{(s.found.Length > 0 ? $"; found: {s.found}" : "")}{(s.reveal >= 0f ? $"; in view from {s.reveal * 100f:0}% of its trail before the last {Views.RevealTail:0} m" : "")}");
            foreach (var f in plan.views.Faults(shape)) Console.WriteLine($"   FAULT {f}");
        }
        pic.Save(path);
        Console.WriteLine($"wrote {path}: sights as dots (green a trail, gold a track, red wild), vantages white, lines of sight dashed gold, trails cream, tracks dashed brown, bridges brown");
    }

    public static void Counts(int seed, int count)
    {
        var approaches = new Dictionary<ApproachKind, int>();
        var vantages = new Dictionary<VantageKind, int>();
        var faults = new Dictionary<string, int>();
        var reveals = new List<float>();
        var bySize = new Dictionary<SiteSize, (int, int)>();
        int islands = 0, sights = 0, teasers = 0, faulty = 0, trailed = 0, teasing = 0;
        for (int k = 0; k < count; k++)
        {
            var b = Biomes.All[k % Biomes.All.Length];
            var scale = (IslandScale)(k / Biomes.All.Length % 4 + 1);
            var shape = IslandMaker.Fitted(IslandRecipe.Of(b, seed * 977 + k * 131, scale), out _);
            var plan = IslandMaker.Settle(shape, SiteGrant.Own);
            islands++;
            var was = bySize.GetValueOrDefault(plan.size);
            bySize[plan.size] = (was.Item1 + 1, was.Item2 + plan.views.sights.Count(x => !x.type.teaser));
            foreach (var s in plan.views.sights)
            {
                sights++;
                if (s.type.teaser) teasers++;
                approaches[s.approach] = approaches.GetValueOrDefault(s.approach) + 1;
                if (s.vantage != null) vantages[s.vantage.kind] = vantages.GetValueOrDefault(s.vantage.kind) + 1;
                if (s.reveal >= 0f) reveals.Add(s.reveal);
            }
            trailed += plan.views.Trailed;
            teasing += plan.views.Teasing;
            var f = plan.views.Faults(shape);
            if (f.Count > 0 && faulty++ < 12) Console.WriteLine($"{shape.recipe.Line()}: {string.Join("; ", f)}; sights: {string.Join(" | ", plan.views.sights.Select(x => x.Line()))}");
            foreach (var x in f)
            {
                string key = x.Substring(x.IndexOf(':') + 1).Trim();
                if (x.StartsWith("a ")) key = x;
                faults[key] = faults.GetValueOrDefault(key) + 1;
            }
        }
        reveals.Sort();
        Console.WriteLine($"{islands} islands, {sights} sights ({sights / (float)islands:0.0} an island), {teasers} of them caves put in as something out of reach");
        Console.WriteLine("sights an island by size, caves out of reach left out: " + string.Join(", ", bySize.OrderBy(x => x.Key).Select(x => $"{x.Key} {x.Value.Item2 / (float)x.Value.Item1:0.0}")));
        Console.WriteLine("approaches: " + string.Join(", ", approaches.OrderBy(x => x.Key).Select(x => $"{x.Key} {x.Value}")));
        Console.WriteLine("vantages: " + string.Join(", ", vantages.OrderByDescending(x => x.Value).Select(x => $"{x.Key} {x.Value}")));
        if (reveals.Count > 0) Console.WriteLine($"trails: the sight in view from {reveals[reveals.Count / 2] * 100f:0}% of the trail before its last {Views.RevealTail:0} m (median), {reveals.Count(r => r <= 0.25f) * 100f / reveals.Count:0}% of trails hide it for three quarters or more");
        Console.WriteLine($"vantages a way reaches: {trailed}, of which {teasing * 100f / Math.Max(1, trailed):0}% show something out of reach");
        Console.WriteLine($"islands with a fault: {faulty}");
        foreach (var x in faults.OrderByDescending(x => x.Value)) Console.WriteLine($"  {x.Value} {x.Key}");
    }

    public static void Spectacles(int seed, string folder)
    {
        System.IO.Directory.CreateDirectory(folder);
        int n = 0;
        for (int k = 0; k < 60; k++)
        {
            var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(k % 2 == 0 ? "jungle" : "bamboo"), 300 + k * 17, k % 3 == 0 ? IslandScale.Huge : IslandScale.Large), out _);
            var plan = SitePlanner.Plan(shape, SiteGrant.Own);
            if (!plan.sites.Any(x => x.type.work == SiteWork.Gorge)) continue;
            IslandMaker.Shape(shape, plan);
            if (shape.gorge == null) continue;
            Spectacle.Draw(shape, plan.views.sights[0], System.IO.Path.Combine(folder, $"{n++}-gorge.png"));
            break;
        }
        foreach (var id in Shown)
            for (int k = 0; k < 12; k++)
            {
                var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(id), seed * 400 + k * 37, IslandScale.Large), out _);
                var plan = IslandMaker.Settle(shape, SiteGrant.Own);
                if (plan.views.sights.Count < 3) continue;
                foreach (var s in plan.views.sights.Take(2))
                {
                    Spectacle.Draw(shape, s, System.IO.Path.Combine(folder, $"{n}-{id}-{s.type.id}.png"));
                    Console.WriteLine($"{n++}: {s.Line()}");
                }
                break;
            }
    }
}

