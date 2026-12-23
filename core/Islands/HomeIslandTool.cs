// The grown home island's pictures (C151): home-island <folder> [seed] draws hillshade.png (from above, the flora's zones tinted, the kept ground outlined, the summit, the west peak, the falls, the hill path and its shrine marked), hill-path.png (the village's hill path close up on the grown ground, today's in red, the shrine, the storm shrine's bowl and the calm stone), section.png (a side cut from the reef over the village to the summit, today's ground and the grown, the zones along its top), before-after.png (today's island and the grown at one scale) and three panoramas at eye height (from the dock head, the wreck cay where a new game starts and the reef's gap leaving), and prints the island's size, peak, zones, grid, memory and making time.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class HomeIslandTool
{
    public const float Pixel = 2f, BytesAPoint = 72f;

    internal static readonly Dictionary<GrownZone, (float r, float g, float b)> Tints = new()
    {
        [GrownZone.Deep] = (0.1f, 0.2f, 0.38f),
        [GrownZone.Reef] = (0.55f, 0.75f, 0.72f),
        [GrownZone.Lagoon] = (0.25f, 0.55f, 0.62f),
        [GrownZone.Strand] = (0.93f, 0.88f, 0.7f),
        [GrownZone.SaltScrub] = (0.62f, 0.78f, 0.36f),
        [GrownZone.Gardens] = (0.85f, 0.55f, 0.3f),
        [GrownZone.Lowland] = (0.32f, 0.58f, 0.25f),
        [GrownZone.StreamBank] = (0.18f, 0.5f, 0.45f),
        [GrownZone.DryLee] = (0.78f, 0.66f, 0.35f),
        [GrownZone.Montane] = (0.2f, 0.4f, 0.24f),
        [GrownZone.CloudForest] = (0.45f, 0.5f, 0.3f),
        [GrownZone.Top] = (0.6f, 0.52f, 0.45f),
    };

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "home";
        int seed = args.Length > 2 ? int.Parse(args[2]) : 1;
        Directory.CreateDirectory(folder);
        var timer = Stopwatch.StartNew();
        var today = IslandPlan.MakeHome(seed);
        double todayMs = timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        var plan = IslandPlan.MakeGrownHome(seed);
        double planMs = timer.Elapsed.TotalMilliseconds;
        var grown = plan.Grown;
        int n = plan.GridPoints(out float step);
        timer.Restart();
        float top = float.MinValue;
        Vector2 summit = default;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var at = plan.centre + new Vector2(-plan.half + i * step, -plan.half + j * step);
                float h = plan.Height(at);
                if (h > top)
                {
                    top = h;
                    summit = at;
                }
            }
        double gridS = timer.Elapsed.TotalSeconds;
        int todayN = today.GridPoints(out float todayStep);
        timer.Restart();
        for (int j = 0; j < todayN; j++)
            for (int i = 0; i < todayN; i++) today.Height(today.centre + new Vector2(-today.half + i * todayStep, -today.half + j * todayStep));
        double todayGridS = timer.Elapsed.TotalSeconds;

        int size = (int)(plan.half * 2f / Pixel);
        var heights = new float[size * size];
        var zones = new GrownZone[size * size];
        var before = new float[size * size];
        var keptMask = new bool[size * size];
        Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                var at = Corner(plan) + new Vector2(i * Pixel, j * Pixel);
                heights[j * size + i] = plan.Height(at);
                zones[j * size + i] = grown.Zone(at);
                before[j * size + i] = today.Height(at);
                keptMask[j * size + i] = grown.KeptWeight(at) <= 0f;
            }
        });

        var picture = new Picture(size, size);
        Shade(picture, heights, size, (k, h) => Tints[zones[k]], 0);
        Contours(picture, heights, size, 50f, 0);
        Outline(picture, keptMask, size, 0);
        foreach (var stream in grown.streams)
            foreach (var p in stream.at)
                if (plan.Height(p) > -0.3f) Mark(picture, plan, p, 1, 0.1f, 0.3f, 0.9f, 0);
        Mark(picture, plan, grown.FallsAt, 4, 1f, 1f, 1f, 0);
        Mark(picture, plan, grown.WestPeak, 4, 1f, 0.5f, 0.1f, 0);
        Mark(picture, plan, summit, 5, 1f, 0.1f, 0.1f, 0);
        Mark(picture, plan, today.village, 4, 1f, 1f, 1f, 0);
        Mark(picture, plan, today.DockHead, 3, 0.2f, 0.2f, 0.2f, 0);
        if (plan.path != null)
        {
            foreach (var p in plan.path.points) Mark(picture, plan, new Vector2(p.x, p.z), 1, 1f, 0.9f, 0.1f, 0);
            Mark(picture, plan, plan.path.Top, 3, 0.9f, 0.2f, 0.9f, 0);
        }
        picture.Save(Path.Combine(folder, "hillshade.png"));
        Closeup(Path.Combine(folder, "hill-path.png"), today, plan);

        var pair = new Picture(size * 2 + 8, size);
        Shade(pair, before, size, (k, h) => Plain(h), 0);
        Shade(pair, heights, size, (k, h) => Plain(h), size + 8);
        Contours(pair, before, size, 50f, 0);
        Contours(pair, heights, size, 50f, size + 8);
        Outline(pair, keptMask, size, 0);
        Outline(pair, keptMask, size, size + 8);
        for (int j = 0; j < size; j++)
            for (int x = size; x < size + 8; x++) pair.Set(x, j, 1f, 1f, 1f);
        int bar = (int)(500f / Pixel);
        for (int x = 20; x < 20 + bar; x++)
            for (int y = size - 24; y < size - 18; y++)
            {
                pair.Set(x, y, 1f, 1f, 1f);
                pair.Set(x + size + 8, y, 1f, 1f, 1f);
            }
        pair.Number(20, size - 44, 500, 3);
        pair.Number(20 + size + 8, size - 44, 500, 3);
        pair.Save(Path.Combine(folder, "before-after.png"));

        var from = today.village + today.villageWay * 260f;
        var to = summit + (summit - today.village).normalized * 500f;
        Section(Path.Combine(folder, "section.png"), today, plan, grown, from, to, today.village, summit);
        var water = Panorama.Water(plan, grown, size, Pixel);
        var cay = IslandPlan.MakeWreck(seed, today);
        var leaving = grown.gap + (grown.gap - grown.origin).normalized * 150f;
        Panorama.Draw(Path.Combine(folder, "panorama-dock.png"), plan, heights, zones, water, size, Pixel, today.DockHead, Panorama.Eye, summit, summit, cay, k => Tints[k]);
        Panorama.Draw(Path.Combine(folder, "panorama-wreck-cay.png"), plan, heights, zones, water, size, Pixel, cay.village, Panorama.Eye, summit, summit, cay, k => Tints[k]);
        Panorama.Draw(Path.Combine(folder, "panorama-reef-gap.png"), plan, heights, zones, water, size, Pixel, leaving, Panorama.Eye, summit, summit, cay, k => Tints[k]);

        var counts = new Dictionary<GrownZone, int>();
        foreach (var z in zones) counts[z] = counts.TryGetValue(z, out int c) ? c + 1 : 1;
        float landLo = float.MaxValue, landHi = float.MinValue, wideLo = float.MaxValue, wideHi = float.MinValue;
        int land = 0;
        for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++)
            {
                if (heights[j * size + i] <= 0f) continue;
                land++;
                var st = grown.Local(Corner(plan) + new Vector2(i * Pixel, j * Pixel));
                landLo = Mathf.Min(landLo, st.x);
                landHi = Mathf.Max(landHi, st.x);
                wideLo = Mathf.Min(wideLo, st.y);
                wideHi = Mathf.Max(wideHi, st.y);
            }
        float cell = Pixel * Pixel;
        Console.WriteLine($"seed {seed}: land {landHi - landLo:0} by {wideHi - wideLo:0} m, {land * cell / 1e6f:0.00} km2; peak {top:0.0} m at {summit} ({(summit - today.DockHead).magnitude:0} m from the dock head)");
        Console.WriteLine($"today: land {CountLand(before) * cell / 1e6f:0.000} km2, peak {Max(before):0.0} m; grid {todayN}^2 at {todayStep} m");
        Console.WriteLine($"grown: centre {plan.centre}, half {plan.half} m, grid {n}^2 at {step} m = {n * (long)n} points, ground mesh about {n * (double)n * BytesAPoint / 1048576.0:0} MB (today {todayN * (double)todayN * BytesAPoint / 1048576.0:0} MB)");
        Console.WriteLine($"making, one thread: the plan {planMs:0} ms (today {todayMs:0} ms), its heights over the grid {gridS:0.00} s (today {todayGridS:0.00} s)");
        Console.WriteLine($"weather from {grown.weatherFrom}, weather side {(grown.weatherSign > 0 ? "+across" : "-across")}; streams:");
        foreach (var s in grown.streams) Console.WriteLine($"  {(s.weatherSide ? "weather" : "lee")} side, {s.Length:0} m, bed {s.bed[0]:0.0} m to {s.bed[^1]:0.0} m");
        foreach (var z in (GrownZone[])Enum.GetValues(typeof(GrownZone)))
            Console.WriteLine($"  {z}: {(counts.TryGetValue(z, out int c) ? c : 0) * cell / 1e6f:0.000} km2");
        return 0;
    }

    internal static Vector2 Corner(IslandPlan plan) => plan.centre - new Vector2(plan.half, plan.half);

    static int CountLand(float[] h)
    {
        int c = 0;
        foreach (float v in h) if (v > 0f) c++;
        return c;
    }

    static float Max(float[] h)
    {
        float m = float.MinValue;
        foreach (float v in h) m = Mathf.Max(m, v);
        return m;
    }

    static (float r, float g, float b) Plain(float h)
    {
        if (h < -9f) return (0.1f, 0.2f, 0.38f);
        if (h < -0.2f) return (0.25f, 0.55f, 0.62f);
        if (h < 2.5f) return (0.93f, 0.88f, 0.7f);
        float k = Mathf.Clamp01(h / 320f);
        return (Mathf.Lerp(0.35f, 0.62f, k), Mathf.Lerp(0.6f, 0.55f, k), Mathf.Lerp(0.28f, 0.45f, k));
    }

    internal static void Shade(Picture picture, float[] h, int size, Func<int, float, (float r, float g, float b)> tint, int dx, float pixel = Pixel)
    {
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                int k = j * size + i;
                float y = Mathf.Max(0f, h[k]);
                float gx = (Mathf.Max(0f, h[j * size + Math.Min(size - 1, i + 1)]) - y) / pixel;
                float gz = (Mathf.Max(0f, h[Math.Min(size - 1, j + 1) * size + i]) - y) / pixel;
                var normal = new Vector3(-gx, 1f, -gz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(normal, light)) * 0.8f + 0.25f;
                var t = tint(k, h[k]);
                picture.Set(dx + i, size - 1 - j, t.r * lit, t.g * lit, t.b * lit);
            }
        });
    }

    internal static void Contours(Picture picture, float[] h, int size, float every, int dx)
    {
        for (int j = 0; j < size - 1; j++)
            for (int i = 0; i < size - 1; i++)
            {
                float a = h[j * size + i];
                if (a <= 0f) continue;
                int band = (int)(a / every);
                if ((int)(h[j * size + i + 1] / every) != band || (int)(h[(j + 1) * size + i] / every) != band)
                    picture.Set(dx + i, size - 1 - j, 0.15f, 0.15f, 0.12f);
            }
    }

    static void Outline(Picture picture, bool[] kept, int size, int dx)
    {
        for (int j = 1; j < size - 1; j++)
            for (int i = 1; i < size - 1; i++)
            {
                int k = j * size + i;
                if (!kept[k]) continue;
                if (kept[k - 1] && kept[k + 1] && kept[k - size] && kept[k + size]) continue;
                picture.Set(dx + i, size - 1 - j, 1f, 1f, 1f);
            }
    }

    internal static void Mark(Picture picture, IslandPlan plan, Vector2 at, int r, float cr, float cg, float cb, int dx)
    {
        var p = (at - Corner(plan)) / Pixel;
        int size = (int)(plan.half * 2f / Pixel);
        if (r == 0) picture.Set(dx + (int)p.x, size - 1 - (int)p.y, cr, cg, cb);
        else picture.Dot(dx + (int)p.x, size - 1 - (int)p.y, r, cr, cg, cb);
    }

    public const float CloseupPixel = 0.5f, CloseupHalf = 150f;

    static void Closeup(string path, IslandPlan today, IslandPlan plan)
    {
        if (plan.path == null) return;
        var g = plan.Grown;
        var middle = (today.village + plan.path.Top) * 0.5f;
        var corner = middle - Vector2.one * CloseupHalf;
        int size = (int)(CloseupHalf * 2f / CloseupPixel);
        var heights = new float[size * size];
        var kept = new bool[size * size];
        Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                var at = corner + new Vector2(i, j) * CloseupPixel;
                heights[j * size + i] = plan.Height(at);
                kept[j * size + i] = g.KeptWeight(at) <= 0f;
            }
        });
        var picture = new Picture(size, size);
        Shade(picture, heights, size, (k, h) => Plain(h * 8f), 0, CloseupPixel);
        Contours(picture, heights, size, 5f, 0);
        Outline(picture, kept, size, 0);
        void Dot(Vector2 at, int r, float cr, float cg, float cb)
        {
            var p = (at - corner) / CloseupPixel;
            if (r == 0) picture.Set((int)p.x, size - 1 - (int)p.y, cr, cg, cb);
            else picture.Dot((int)p.x, size - 1 - (int)p.y, r, cr, cg, cb);
        }
        for (int i = 0; i < today.path.points.Count; i += 2) Dot(new Vector2(today.path.points[i].x, today.path.points[i].z), 0, 0.85f, 0.1f, 0.1f);
        foreach (var p in plan.path.points) Dot(new Vector2(p.x, p.z), 1, 1f, 0.9f, 0.1f);
        Dot(plan.path.Top, 6, 0.9f, 0.2f, 0.9f);
        Dot(plan.path.StormShrine, 2, 0.2f, 0.2f, 0.9f);
        Dot(plan.path.CalmStone, 2, 1f, 1f, 1f);
        Dot(today.village, 5, 1f, 1f, 1f);
        int bar = (int)(50f / CloseupPixel);
        for (int x = 20; x < 20 + bar; x++)
            for (int y = size - 24; y < size - 18; y++) picture.Set(x, y, 1f, 1f, 1f);
        picture.Number(20, size - 44, 50, 3);
        picture.Save(path);
    }

    static void Section(string path, IslandPlan today, IslandPlan plan, GrownHome grown, Vector2 from, Vector2 to, Vector2 village, Vector2 summit)
    {
        float span = (to - from).magnitude;
        const float metre = 1f, upright = 2f, low = -32f, high = 340f;
        int width = (int)(span / metre) + 1, height = (int)((high - low) * upright) + 1;
        var picture = new Picture(width, height);
        int Row(float y) => height - 1 - (int)((y - low) * upright);
        for (int x = 0; x < width; x++)
        {
            var at = Vector2.Lerp(from, to, x * metre / span);
            float now = today.Height(at), then = plan.Height(at);
            bool kept = grown.KeptWeight(at) <= 0f;
            var zone = then > -0.2f ? Tints[grown.Zone(at)] : (0f, 0f, 0f);
            for (int y = 0; y < height; y++)
            {
                float level = low + (height - 1 - y) / upright;
                (float r, float g, float b) c = level < 0f ? (0.35f, 0.55f, 0.75f) : (0.92f, 0.95f, 1f);
                if (kept) c = (c.r * 0.9f, c.g * 0.92f, c.b * 0.85f);
                if (level <= then) c = level >= GrownHome.CapBase ? (0.45f, 0.5f, 0.3f) : level >= GrownHome.MontaneFrom ? (0.25f, 0.42f, 0.25f) : (0.35f, 0.58f, 0.28f);
                if (level <= then && then < 0f) c = (0.85f, 0.78f, 0.6f);
                if (level <= then && then >= -0.2f && then - level < 6f) c = zone;
                picture.Set(x, y, c.r, c.g, c.b);
            }
            picture.Set(x, Row(now), 0.85f, 0.1f, 0.1f);
            picture.Set(x, Row(now) + 1, 0.85f, 0.1f, 0.1f);
            picture.Set(x, Row(0f), 0.1f, 0.3f, 0.7f);
            if ((x / 8) % 2 == 0) picture.Set(x, Row(GrownHome.CapBase), 0.5f, 0.5f, 0.5f);
        }
        int villageX = (int)((village - from).magnitude / metre), summitX = (int)(Vector2.Dot(summit - from, (to - from).normalized) / metre);
        for (int y = 0; y < height; y += 2)
        {
            picture.Set(villageX, y, 0.2f, 0.2f, 0.2f);
            picture.Set(summitX, y, 0.2f, 0.2f, 0.2f);
        }
        for (int m = 0; m <= 300; m += 100)
        {
            for (int x = 0; x < 14; x++) picture.Set(x, Row(m), 0f, 0f, 0f);
            picture.Number(18, Row(m) - 6, m, 3);
        }
        picture.Save(path);
    }
}
