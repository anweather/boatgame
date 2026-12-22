// Experiment #1119 (T162): would a made island's lakes read as real if each were a hollow filled to its spill point, flat, with a stream leaving at its lip? dotnet run --project core/Experiments/E1119 -c Release -- <folder>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    const float Cell = 8f;

    static List<IslandShape> Wet(int count, int from)
    {
        var wet = Biomes.All.Where(b => b.wetness >= IslandMaker.RiverWetness).ToArray();
        var found = new List<IslandShape>();
        for (int seed = from; found.Count < count; seed++)
        {
            var b = wet[seed % wet.Length];
            var r = IslandRecipe.Of(b, 11000 + seed * 7919);
            if (r.peak < IslandMaker.RiverPeak) continue;
            var shape = IslandMaker.Fitted(r, out int tries);
            if (tries > 1) continue;
            found.Add(shape);
        }
        return found;
    }

    static Flood FloodOf(Func<Vector2, float> height, float reach, out Vector2 origin)
    {
        int n = Mathf.Clamp(Mathf.CeilToInt(2f * reach / Cell), 32, 360);
        float step = 2f * reach / (n - 1);
        origin = new Vector2(-reach, -reach);
        var h = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) h[j * n + i] = height(new Vector2(-reach + i * step, -reach + j * step));
        return new Flood(h, n, n, step);
    }

    static int TodaysLakeCells(IslandShape shape, Flood f, Vector2 origin)
    {
        int count = 0;
        for (int c = 0; c < f.w * f.h; c++)
        {
            shape.Height(f.At(c, origin), out _, out bool lake);
            if (lake) count++;
        }
        return count;
    }

    static Picture Plan(Func<Vector2, float> height, float reach, Flood f, Vector2 origin, List<Lake> lakes, int size)
    {
        var r = Relief.Of(height, reach, 2f);
        r.paint = new Color[r.h.Length];
        foreach (var lake in lakes)
            foreach (int c in lake.cells)
            {
                var p = f.At(c, origin);
                for (float dy = -f.cell * 0.5f; dy < f.cell * 0.5f; dy += 2f)
                    for (float dx = -f.cell * 0.5f; dx < f.cell * 0.5f; dx += 2f)
                    {
                        int x = Mathf.RoundToInt((p.x + dx - r.origin.x) / 2f), y = Mathf.RoundToInt((p.y + dy - r.origin.y) / 2f);
                        if (x < 0 || y < 0 || x >= r.width || y >= r.height || r[x, y] > lake.surface) continue;
                        r[x, y] = lake.surface;
                        r.paint[y * r.width + x] = new Color(0.25f, 0.5f, 0.8f, 1f);
                    }
            }
        var pic = r.Hillshade(size);
        foreach (var lake in lakes)
        {
            var p = f.At(lake.spill >= 0 ? lake.spill : lake.outlet, origin);
            pic.Dot((int)((p.x - r.origin.x) / 2f / r.width * size), size - 1 - (int)((p.y - r.origin.y) / 2f / r.width * size), 3, 0.9f, 0.1f, 0.1f);
        }
        return pic;
    }

    static Picture Shore(Func<Vector2, float> height, Lake lake, Flood f, Vector2 origin, int w, int hh)
    {
        var lakeCells = new HashSet<int>(lake.cells);
        var middle = Vector2.zero;
        foreach (int c in lake.cells) middle += f.At(c, origin);
        middle /= lake.cells.Count;
        var spill = f.At(lake.spill >= 0 ? lake.spill : lake.outlet, origin);
        var look = (spill - middle).sqrMagnitude > 1f ? -(spill - middle).normalized : Vector2.up;
        var eyeAt = middle - look * Mathf.Sqrt(lake.area) * 0.75f;
        for (int k = 0; k < 60 && InLake(eyeAt); k++) eyeAt -= look * 4f;
        bool InLake(Vector2 p)
        {
            int x = Mathf.RoundToInt((p.x - origin.x) / f.cell), y = Mathf.RoundToInt((p.y - origin.y) / f.cell);
            return x >= 0 && y >= 0 && x < f.w && y < f.h && lakeCells.Contains(y * f.w + x);
        }
        float eye = Mathf.Max(height(eyeAt), lake.surface) + 1.7f;
        var pic = new Picture(w, hh);
        var side = new Vector2(look.y, -look.x);
        float fov = 1.1f;
        for (int px = 0; px < w; px++)
        {
            var dir = (look + side * ((px - w * 0.5f) / w * fov)).normalized;
            int top = hh;
            for (float d = 2f; d < 1500f; d *= 1.01f)
            {
                var p = eyeAt + dir * d;
                float g = height(p);
                bool water = InLake(p) && g < lake.surface;
                float v = water ? lake.surface : g <= 0f ? 0f : g;
                int sy = (int)(hh * 0.5f - (v - eye) / d * w / fov);
                if (sy >= top) continue;
                var c = water ? new Color(0.3f, 0.5f, 0.75f) : g <= 0f ? new Color(0.15f, 0.3f, 0.5f) : Relief.Tint(g, 150f);
                float gx = height(p + new Vector2(1f, 0f)) - g, gy = height(p + new Vector2(0f, 1f)) - g;
                float s = water || g <= 0f ? 1f : Mathf.Clamp01(0.35f + 0.8f * Vector3.Dot(new Vector3(-gx, 1f, -gy).normalized, new Vector3(-0.5f, 0.75f, 0.45f).normalized));
                float fog = Mathf.Clamp01(d / 1500f);
                for (int y = Mathf.Max(sy, 0); y < top; y++) pic.Set(px, y, Mathf.Lerp(c.r * s, 0.8f, fog), Mathf.Lerp(c.g * s, 0.86f, fog), Mathf.Lerp(c.b * s, 0.92f, fog));
                top = Mathf.Max(sy, 0);
                if (top == 0) break;
            }
            for (int y = 0; y < top; y++) pic.Set(px, y, 0.7f, 0.82f, 0.95f);
        }
        return pic;
    }

    static string Over(IslandShape shape, Flood f, Vector2 origin, List<Lake> lakes)
    {
        if (lakes.Count == 0) return "-";
        var settled = new IslandShape(shape.recipe);
        var sites = IslandMaker.Settle(settled, SiteGrant.Own);
        var landings = IslandCheck.Landings(settled);
        int onSite = 0, onWay = 0, onLanding = 0;
        foreach (var lake in lakes)
        {
            bool s = false, w = false, l = false;
            foreach (int c in lake.cells)
            {
                var p = f.At(c, origin);
                s |= sites.sites.Any(x => (x.at - p).magnitude < x.type.radius);
                w |= settled.ways.Any(x => x.On(p));
                l |= landings.Any(x => (x.shore - p).magnitude < 40f);
            }
            onSite += s ? 1 : 0;
            onWay += w ? 1 : 0;
            onLanding += l ? 1 : 0;
        }
        return $"{onSite} / {onWay} / {onLanding}";
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1119";
        Directory.CreateDirectory(folder);
        var shapes = Wet(10, 1);
        var plans = new List<Picture>();
        var shores = new List<Picture>();
        int withLake = 0, withLakeGrown = 0;
        double most = 0;
        Console.WriteLine("| island | today's lake cells | hollows; lakes (area m2, deepest m, surface m) | over a site / a way / a landing | on #1117's ridged ground: lakes |");
        Console.WriteLine("|---|---|---|---|---|");
        foreach (var shape in shapes)
        {
            var rec = shape.recipe;
            var f = FloodOf(shape.Natural, rec.Reach, out var origin);
            var lakes = Lakes.Of(f, out int hollows);
            most = Math.Max(most, Relief.Millis(() => Lakes.Of(f, out _)));
            float reach = rec.OwnLandReach + 20f;
            var tree = new RidgeTree(shape, reach, 6f);
            var trial = new RaisedTrial(shape, false) { lift = (p, h) => h * (0.4f + 0.6f * tree.At(p)) };
            var fg = FloodOf(trial.Natural, rec.Reach, out _);
            var grownLakes = Lakes.Of(fg, out int grownHollows);
            if (lakes.Count > 0) withLake++;
            if (grownLakes.Count > 0) withLakeGrown++;
            string Say(List<Lake> ls) => ls.Count == 0 ? "none" : string.Join("; ", ls.Select(l => $"{l.area:0}, {l.deepest:0.0}, {l.surface:0}"));
            Console.WriteLine($"| {rec.biome.id} {rec.form} {rec.radius:0} m, peak {rec.peak:0} m (seed {rec.seed}) | {TodaysLakeCells(shape, f, origin)} | {hollows}; {Say(lakes)} | {Over(shape, f, origin, lakes)} | {grownHollows}; {Say(grownLakes)} |");
            if (lakes.Count > 0 || grownLakes.Count > 0)
            {
                if (lakes.Count > 0) plans.Add(Plan(shape.Natural, reach, f, origin, lakes, 300));
                if (grownLakes.Count > 0) plans.Add(Plan(trial.Natural, reach, fg, origin, grownLakes, 300));
                var best = lakes.Concat(grownLakes).OrderByDescending(l => l.area).First();
                Func<Vector2, float> ground = lakes.Contains(best) ? shape.Natural : trial.Natural;
                var ff = lakes.Contains(best) ? f : fg;
                if (shores.Count < 3) shores.Add(Shore(ground, best, ff, origin, 480, 240));
            }
        }
        Console.WriteLine($"finding the lakes on the flood took at most {most:0.0} ms an island");
        Console.WriteLine($"islands with a hill lake: {withLake} of {shapes.Count} today's ground, {withLakeGrown} of {shapes.Count} on #1117's ridged ground");
        if (plans.Count > 0) Relief.Row(plans.Take(4).ToList()).Save(Path.Combine(folder, "lakes.png"));
        if (plans.Count > 4) Relief.Row(plans.Skip(4).Take(4).ToList()).Save(Path.Combine(folder, "lakes-2.png"));
        if (shores.Count > 0) Relief.Column(shores).Save(Path.Combine(folder, "shore.png"));
    }
}
