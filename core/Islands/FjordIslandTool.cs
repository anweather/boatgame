// The fjord island's pictures and numbers (C168): fjord-island <folder> [seed] draws hillshade.png (the island from above at 2 m a pixel, its kept ground outlined, beside the fjord test ground at the same scale and the kept bounds on it), seam.png (the kept ground and its blend at 1 m a pixel), section.png (from the open sea up the inlet over the delta and across the fjord's head to the fall) panorama.png (eye height off the inlet's mouth, sailing in), panorama-far.png (the whole island's skyline from 3 km off the mouth), panorama-second.png (eye height off the second inlet's mouth, looking up it), slant.png and slant-north-west.png (the island from 1.5 km up at a slant, from off the main mouth and from the north-west), the breakers drawn white, and prints the island's making time and memory, its inlets, valleys and skerries, its lane and landings and the peaks on its skyline from the sea; fjord-island place [seeds] searches the cold band for its place.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class FjordIslandTool
{
    public const float Pixel = 2f;

    public static int Run(string[] args)
    {
        if (args.Length > 1 && args[1] == "place") return Place(args);
        string folder = args.Length > 1 ? args[1] : "fjord-island";
        int seed = args.Length > 2 ? int.Parse(args[2]) : 1;
        Directory.CreateDirectory(folder);
        var timer = Stopwatch.StartNew();
        FjordGround.Height(400f, 400f);
        Console.WriteLine($"the test ground ready in {timer.Elapsed.TotalSeconds:0.00} s");
        var island = FjordIsland.For(seed);
        Numbers(island);
        var map = new Map(island, Pixel);
        Console.WriteLine($"the 2 m picture grid {map.n} x {map.n} in {map.seconds:0.0} s");
        Hillshade(island, map, Path.Combine(folder, "hillshade.png"));
        Seam(island, Path.Combine(folder, "seam.png"));
        Section(island, Path.Combine(folder, "section.png"));
        Panorama(island, map, Path.Combine(folder, "panorama.png"));
        PanoramaFar(island, map, Path.Combine(folder, "panorama-far.png"));
        Slant(island, map, Path.Combine(folder, "slant.png"));
        Slant(island, map, Path.Combine(folder, "slant-north-west.png"), new Vector2(-1f, 1f).normalized, "the north-west");
        PanoramaSecond(island, map, Path.Combine(folder, "panorama-second.png"));
        Console.WriteLine($"done in {timer.Elapsed.TotalSeconds:0.0} s");
        return 0;
    }

    static void Numbers(FjordIsland island)
    {
        var site = island.site;
        Console.WriteLine($"the island at ({FjordIsland.Centre.x:0}, {FjordIsland.Centre.y:0}), {FjordIsland.Away / 1000f:0.0} km at {FjordIsland.Bearing:0} degrees from home's middle; its site ground turned {site.turn:0.0} degrees so the inlet opens toward home");
        var timer = Stopwatch.StartNew();
        var grid = island.Grid(FjordIsland.GridStep, out int points, out float from);
        double seconds = timer.Elapsed.TotalSeconds;
        int land = 0;
        float highest = float.MinValue;
        foreach (var h in grid)
        {
            if (h > 0f) land++;
            highest = Mathf.Max(highest, h);
        }
        Console.WriteLine($"its grid: {points} x {points} at {FjordIsland.GridStep:0} m from {from:0} m, made in {seconds:0.00} s on {Environment.ProcessorCount} threads ({OneThread(island):0.00} s on one), {grid.Length * 4 / 1048576f:0.0} MB of heights (the test ground's own 1 m grid beside it, {FjordGround.GridPoints * (long)FjordGround.GridPoints * 5 / 1048576f:0.0} MB, made once), the ground mesh at 72 bytes a point {points * (long)points * 72 / 1048576f:0} MB");
        Console.WriteLine($"land {land * FjordIsland.GridStep * FjordIsland.GridStep / 1e6f:0.00} km2, highest {highest:0} m");
        var lane = island.LaneInIsland();
        Console.WriteLine($"the lane: {FjordIsland.Length(lane):0} m from the open sea to the slip's foot; least depth in the fjord {island.LaneLeast(true):0.0} m, in the river {island.LaneLeast(false):0.0} m; landing at the village's slip: {island.LandsAtTheSlip()}");
        var landings = IslandCheck.Landings(island.Height, p => FjordCovers.GroundAt(island, p), island.Reach);
        Console.WriteLine($"the island's own landings from the open sea: {landings.Count} ({string.Join(", ", landings.ConvertAll(l => $"{l.bearing:0} degrees over {l.arc:0}"))})");
        foreach (var (z, wide, west, east) in island.InletWidths()) Console.WriteLine($"the inlet at z {z:0}: water {wide:0} m wide, walls {west:0} and {east:0} m");
        foreach (var v in island.valleys) Console.WriteLine($"a valley {v.length:0} m from ({v.line[0].x:0}, {v.line[0].y:0}) to ({v.lip.x:0}, {v.lip.y:0}), {2f * v.half:0} m across, its cirque's floor {v.headFloor:0} m, its mouth's {v.mouthFloor:0} m{(v.falls ? ", hanging" : "")}");
        var weather = WorldSites.WeatherFrom(island.seed);
        Console.WriteLine($"the weather from {(Mathf.Atan2(weather.x, weather.y) * Mathf.Rad2Deg + 360f) % 360f:0} degrees (the world's), the rock's grain along {(Mathf.Atan2(island.site.IslandWay(island.grain).x, island.site.IslandWay(island.grain).y) * Mathf.Rad2Deg + 360f) % 360f:0} degrees");
        var skerries = island.Skerries(2f);
        var bands = new int[4];
        var sizes = new int[4];
        float alongSum = 0f, acrossSum = 0f;
        foreach (var (at, area, off, along, across) in skerries)
        {
            bands[Mathf.Min(3, (int)(off / 150f))]++;
            sizes[area < 200f ? 0 : area < 1000f ? 1 : area < 5000f ? 2 : 3]++;
            alongSum += along;
            acrossSum += across;
        }
        Console.WriteLine($"skerries: {skerries.Count}; by the coast's distance 0-150 m {bands[0]}, 150-300 {bands[1]}, 300-450 {bands[2]}, over 450 {bands[3]}; under 200 m2 {sizes[0]}, 200-1000 {sizes[1]}, 1000-5000 {sizes[2]}, over 5000 {sizes[3]}; along the grain {alongSum / Mathf.Max(1, skerries.Count):0} m to {acrossSum / Mathf.Max(1, skerries.Count):0} m across on average");
        var skyline = island.Skyline(island.SkylineEyeAt, island.site.ToIsland(FjordIsland.SiteMiddle), FjordIsland.SkylineField, 360, out var tops);
        var peaks = FjordSurvey.Peaks(skyline, tops, FjordIsland.PeakStands);
        Console.WriteLine($"the skyline from {FjordIsland.SkylineOff / 1000f:0} km off the main mouth: {peaks.Count} peaks standing {FjordIsland.PeakStands:0.0} degrees or more over the cols either side ({string.Join(", ", peaks.ConvertAll(p => $"{p.height:0} m, {p.stands:0.0} degrees"))})");
        Console.WriteLine($"the second inlet: mouth ({island.secondMouth.x:0}, {island.secondMouth.y:0}) in the site's frame, heading {Mathf.Atan2(island.secondWay.x, island.secondWay.y) * Mathf.Rad2Deg:0} degrees, {island.secondLength:0} m long");
    }

    static double OneThread(FjordIsland island)
    {
        var timer = Stopwatch.StartNew();
        float from = -island.Reach;
        int n = Mathf.CeilToInt(2f * island.Reach / FjordIsland.GridStep) + 1;
        float sum = 0f;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) sum += island.Height(new Vector2(from + i * FjordIsland.GridStep, from + j * FjordIsland.GridStep));
        return sum > float.MinValue ? timer.Elapsed.TotalSeconds : 0.0;
    }

    sealed class Map
    {
        public readonly int n;
        public readonly float from, step, seconds;
        public readonly float[] h;
        public readonly FjordCover[] cover;
        public readonly bool[] kept, foam;

        public Map(FjordIsland island, float step)
        {
            this.step = step;
            from = -island.Reach;
            n = Mathf.CeilToInt(2f * island.Reach / step);
            var timer = Stopwatch.StartNew();
            var heights = new float[n * n];
            int count = n;
            float start = from;
            Parallel.For(0, n, j =>
            {
                for (int i = 0; i < count; i++) heights[j * count + i] = island.Height(new Vector2(start + (i + 0.5f) * step, start + (j + 0.5f) * step));
            });
            h = heights;
            cover = new FjordCover[n * n];
            kept = new bool[n * n];
            foam = new bool[n * n];
            var covers = cover;
            var keeps = kept;
            var foams = foam;
            Parallel.For(0, n, j =>
            {
                for (int i = 0; i < count; i++)
                {
                    var p = new Vector2(start + (i + 0.5f) * step, start + (j + 0.5f) * step);
                    var s = island.site.ToSite(p);
                    keeps[j * count + i] = island.site.Outside(s) <= 0f;
                    covers[j * count + i] = keeps[j * count + i] ? FjordGround.Cover(s.x, s.y) : Look(island, heights, count, step, i, j, s);
                    float y = heights[j * count + i];
                    if (!keeps[j * count + i] && y < 0f && y > -FjordCovers.Breaks) foams[j * count + i] = FjordCovers.Breaking(island, s, y);
                }
            });
            seconds = (float)timer.Elapsed.TotalSeconds;
        }

        static FjordCover Look(FjordIsland island, float[] heights, int n, float step, int i, int j, Vector2 s)
        {
            float H(int a, int b) => heights[Mathf.Clamp(b, 0, n - 1) * n + Mathf.Clamp(a, 0, n - 1)];
            float y = H(i, j);
            float dx = (H(i + 1, j) - H(i - 1, j)) / (2f * step), dz = (H(i, j + 1) - H(i, j - 1)) / (2f * step);
            float slope = Mathf.Sqrt(dx * dx + dz * dz);
            int r = Mathf.Max(1, Mathf.RoundToInt(6f / step));
            float hollow = (H(i + r, j) + H(i - r, j) + H(i, j + r) + H(i, j - r)) * 0.25f - y;
            return FjordCovers.CoverOf(island, s, y, slope, hollow);
        }

        public float At(Vector2 p)
        {
            float gx = (p.x - from) / step - 0.5f, gz = (p.y - from) / step - 0.5f;
            int i = Mathf.FloorToInt(gx), j = Mathf.FloorToInt(gz);
            if (i < 0 || j < 0 || i >= n - 1 || j >= n - 1) return FjordSea.ShelfFloor;
            float fx = gx - i, fz = gz - j;
            return Mathf.Lerp(Mathf.Lerp(h[j * n + i], h[j * n + i + 1], fx), Mathf.Lerp(h[(j + 1) * n + i], h[(j + 1) * n + i + 1], fx), fz);
        }

        public bool FoamAt(Vector2 p)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt((p.x - from) / step), 0, n - 1), j = Mathf.Clamp(Mathf.FloorToInt((p.y - from) / step), 0, n - 1);
            return foam[j * n + i];
        }

        public FjordCover CoverAt(Vector2 p)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt((p.x - from) / step), 0, n - 1), j = Mathf.Clamp(Mathf.FloorToInt((p.y - from) / step), 0, n - 1);
            return cover[j * n + i];
        }
    }

    static readonly Color Foam = new(0.86f, 0.9f, 0.9f);

    static readonly Vector3 Light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;

    static Color Shade(float y, FjordCover cover, float dx, float dz)
    {
        var normal = new Vector3(-dx, 1f, -dz).normalized;
        float lit = Mathf.Max(0f, Vector3.Dot(normal, Light)) * 0.7f + 0.3f;
        var c = FjordGroundTool.Tint(cover);
        if (y < FjordGround.Water)
        {
            c = Color.Lerp(new Color(0.35f, 0.5f, 0.55f), new Color(0.08f, 0.16f, 0.25f), Mathf.Clamp01(-y / 30f));
            lit = 0.9f + 0.1f * lit;
        }
        return c * lit;
    }

    static void Hillshade(FjordIsland island, Map map, string path)
    {
        int n = map.n, gap = 30;
        int groundWide = Mathf.CeilToInt((island.site.keptMax.x - island.site.keptMin.x + 2f * (island.site.blend + 60f)) / Pixel);
        var picture = new Picture(n + gap + groundWide + 20, n);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < picture.width; i++) picture.Set(i, j, 1f, 1f, 1f);
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float y = map.h[j * n + i];
                float dx = (map.h[j * n + Mathf.Min(i + 1, n - 1)] - map.h[j * n + Mathf.Max(i - 1, 0)]) / (2f * Pixel);
                float dz = (map.h[Mathf.Min(j + 1, n - 1) * n + i] - map.h[Mathf.Max(j - 1, 0) * n + i]) / (2f * Pixel);
                var c = Shade(y, map.cover[j * n + i], dx, dz);
                if (map.foam[j * n + i]) c = Color.Lerp(c, Foam, 0.75f);
                picture.Set(i, n - 1 - j, c.r, c.g, c.b);
            }
        });
        (float, float) OnIsland(Vector2 p) => ((p.x - map.from) / Pixel, n - 1 - (p.y - map.from) / Pixel);
        Line(picture, island.site.Outline(Pixel), OnIsland, 1f, 0.9f, 0.2f, 1);
        Line(picture, island.site.Outline(Pixel, island.site.blend), OnIsland, 1f, 0.9f, 0.2f, 2);
        Line(picture, island.LaneInIsland(), OnIsland, 0.9f, 0.15f, 0.1f, 3);
        var lo = island.site.keptMin - Vector2.one * (island.site.blend + 60f);
        var hi = island.site.keptMax + Vector2.one * (island.site.blend + 60f);
        int gw = Mathf.CeilToInt((hi.x - lo.x) / Pixel), gh = Mathf.CeilToInt((hi.y - lo.y) / Pixel);
        int ox = n + gap, oy = (n - gh) / 2;
        Parallel.For(0, gh, j =>
        {
            for (int i = 0; i < gw; i++)
            {
                float x = lo.x + (i + 0.5f) * Pixel, z = lo.y + (j + 0.5f) * Pixel;
                float y = FjordGround.Height(x, z);
                float dx = (FjordGround.Height(x + 1f, z) - FjordGround.Height(x - 1f, z)) / 2f, dz = (FjordGround.Height(x, z + 1f) - FjordGround.Height(x, z - 1f)) / 2f;
                var c = Shade(y, FjordGround.Cover(x, z), dx, dz);
                bool square = x >= 0f && x <= FjordGround.Size && z >= 0f && z <= FjordGround.Size;
                if (!square) c *= 0.75f;
                picture.Set(ox + i, oy + gh - 1 - j, c.r, c.g, c.b);
            }
        });
        var bare = new SiteGround(FjordGround.Height, island.site.keptMin, island.site.keptMax, island.site.corner, island.site.blend, Vector2.zero, 0f);
        (float, float) OnGround(Vector2 p) => (ox + (p.x - lo.x) / Pixel, oy + gh - 1 - (p.y - lo.y) / Pixel);
        Line(picture, bare.Outline(Pixel), OnGround, 1f, 0.9f, 0.2f, 1);
        Line(picture, bare.Outline(Pixel, island.site.blend), OnGround, 1f, 0.9f, 0.2f, 2);
        Line(picture, new[] { Vector2.zero, new Vector2(FjordGround.Size, 0f), new Vector2(FjordGround.Size, FjordGround.Size), new Vector2(0f, FjordGround.Size), Vector2.zero }, OnGround, 1f, 1f, 1f, 2);
        picture.Save(path);
        Console.WriteLine($"{path}: the island {n} x {n} at {Pixel:0} m a pixel, the test ground beside it at the same scale");
    }

    static void Line(Picture picture, Vector2[] line, Func<Vector2, (float x, float y)> to, float r, float g, float b, int dash)
    {
        for (int k = 1; k < line.Length; k++)
        {
            var a = to(line[k - 1]);
            var c = to(line[k]);
            float len = Mathf.Max(1f, Mathf.Sqrt((c.x - a.x) * (c.x - a.x) + (c.y - a.y) * (c.y - a.y)));
            for (float t = 0f; t <= len; t += 1f)
            {
                if (dash > 1 && ((int)(t + k * 7) / 4) % dash != 0) continue;
                int x = Mathf.RoundToInt(a.x + (c.x - a.x) * t / len), y = Mathf.RoundToInt(a.y + (c.y - a.y) * t / len);
                if (x >= 0 && x < picture.width && y >= 0 && y < picture.height) picture.Set(x, y, r, g, b);
            }
        }
    }

    static void Seam(FjordIsland island, string path)
    {
        var site = island.site;
        var lo = site.keptMin - Vector2.one * (site.blend + 160f);
        var hi = site.keptMax + Vector2.one * (site.blend + 160f);
        const float step = 1f;
        int w = Mathf.CeilToInt((hi.x - lo.x) / step), hgt = Mathf.CeilToInt((hi.y - lo.y) / step);
        var heights = new float[(w + 2) * (hgt + 2)];
        Parallel.For(0, hgt + 2, j =>
        {
            for (int i = 0; i < w + 2; i++) heights[j * (w + 2) + i] = island.Height(site.ToIsland(new Vector2(lo.x + (i - 1) * step, lo.y + (j - 1) * step)));
        });
        var picture = new Picture(w, hgt);
        Parallel.For(0, hgt, j =>
        {
            for (int i = 0; i < w; i++)
            {
                int k = (j + 1) * (w + 2) + i + 1;
                float y = heights[k];
                float dx = (heights[k + 1] - heights[k - 1]) / (2f * step), dz = (heights[k + w + 2] - heights[k - w - 2]) / (2f * step);
                var c = Shade(y, y < 0f ? FjordCover.Water : FjordCover.Rock, dx, dz);
                picture.Set(i, hgt - 1 - j, c.r, c.g, c.b);
            }
        });
        var bare = new SiteGround(FjordGround.Height, site.keptMin, site.keptMax, site.corner, site.blend, Vector2.zero, 0f);
        Line(picture, bare.Outline(step), p => ((p.x - lo.x) / step, hgt - 1 - (p.y - lo.y) / step), 1f, 0.9f, 0.2f, 2);
        picture.Save(path);
        Console.WriteLine($"{path}: the site's frame from ({lo.x:0}, {lo.y:0}) to ({hi.x:0}, {hi.y:0}) at {step:0} m a pixel, lit as bare rock so only the shape shows; the dashed line is the kept ground's edge, the blend is the {site.blend:0} m outside it");
    }

    public static Vector2[] SectionLine()
    {
        var axis = FjordGround.Axis;
        var outward = (axis[0] - axis[1]).normalized;
        return new[]
        {
            axis[0] + outward * 900f, axis[0], axis[1], axis[2], axis[3], axis[4], axis[5], new Vector2(396f, 440f), new Vector2(402f, 545f), new Vector2(440f, 600f),
            new Vector2(470f, 520f), new Vector2(560f, 400f), FjordGround.FallFoot, FjordGround.FallTop, new Vector2(760f, FjordGround.HangingZ(760f)),
        };
    }

    static void Section(FjordIsland island, string path)
    {
        var line = SectionLine();
        var samples = new List<(float along, float island, float ground, bool kept)>();
        float run = 0f;
        for (int k = 1; k < line.Length; k++)
        {
            float len = Vector2.Distance(line[k - 1], line[k]);
            for (float t = 0f; t < len; t += 1f)
            {
                var s = Vector2.Lerp(line[k - 1], line[k], t / len);
                var p = island.site.ToIsland(s);
                samples.Add((run + t, island.Height(p), island.site.Outside(s) < island.site.blend ? FjordGround.Height(s.x, s.y) : float.NaN, island.site.Outside(s) <= 0f));
            }
            run += len;
        }
        const float low = -100f, high = 320f, hPixel = 1f, vPixel = 0.5f;
        int w = Mathf.CeilToInt(run / hPixel) + 1, hgt = Mathf.CeilToInt((high - low) / vPixel) + 1;
        var picture = new Picture(w, hgt);
        for (int j = 0; j < hgt; j++)
        {
            float y = high - j * vPixel;
            for (int i = 0; i < w; i++)
            {
                var c = y < 0f ? new Color(0.75f, 0.85f, 0.92f) : new Color(1f, 1f, 1f);
                if (Mathf.Abs(y % 50f) < vPixel * 0.5f) c *= 0.85f;
                picture.Set(i, j, c.r, c.g, c.b);
            }
        }
        foreach (var (along, h, g, kept) in samples)
        {
            int i = Mathf.RoundToInt(along / hPixel);
            int top = Mathf.Clamp(Mathf.RoundToInt((high - h) / vPixel), 0, hgt - 1);
            var c = kept ? new Color(0.45f, 0.4f, 0.3f) : new Color(0.32f, 0.34f, 0.36f);
            for (int j = top; j < hgt; j++) picture.Set(i, j, c.r, c.g, c.b);
            if (!kept && !float.IsNaN(g))
            {
                int gj = Mathf.RoundToInt((high - g) / vPixel);
                if (gj >= 0 && gj < hgt) picture.Set(i, gj, 0.85f, 0.2f, 0.15f);
            }
        }
        run = 0f;
        for (int k = 1; k < line.Length; k++)
        {
            run += Vector2.Distance(line[k - 1], line[k]);
            int i = Mathf.RoundToInt(run / hPixel);
            for (int j = 0; j < hgt; j += 3) if (i < w) picture.Set(i, j, 0.2f, 0.4f, 0.9f);
        }
        picture.Save(path);
        Console.WriteLine($"{path}: {run:0} m along, {low:0} to {high:0} m high, {hPixel:0} m a pixel across and {vPixel:0.0} m up (the heights twice drawn); kept ground brown, the island's own grey, the test ground's own heights red in the blend, where the island leaves them, the line's corners blue");
    }

    static void Panorama(FjordIsland island, Map map, string path)
    {
        var axis = FjordGround.Axis;
        var outward = (axis[0] - axis[1]).normalized;
        Panorama(map, path, island.site.ToIsland(axis[0] + outward * 350f), island.site.ToIsland(axis[2]), 62f, 0.56f, 5000f, "350 m off the inlet's mouth on its line, looking up the inlet");
    }

    static void PanoramaFar(FjordIsland island, Map map, string path)
    {
        var axis = FjordGround.Axis;
        var outward = (axis[0] - axis[1]).normalized;
        var middle = island.site.ToIsland(FjordIsland.SiteMiddle);
        Panorama(map, path, island.site.ToIsland(axis[0] + outward * Off), middle, 52f, 0.62f, 9000f, $"{Off / 1000f:0} km off the inlet's mouth on its line, looking at the island's middle");
    }

    public const float Off = 3000f, SecondOff = 350f;

    static void PanoramaSecond(FjordIsland island, Map map, string path)
    {
        var from = island.secondMouth - island.secondWay * SecondOff;
        Panorama(map, path, island.site.ToIsland(from), island.site.ToIsland(FjordSecondInlet.SecondAt(island, 420f)), 62f, 0.56f, 5000f, $"{SecondOff:0} m off the second inlet's mouth, looking up it");
    }

    static void Panorama(Map map, string path, Vector2 from, Vector2 toward, float field, float horizonRow, float far, string what)
    {
        const int wide = 1800, high = 640;
        const float eye = 2.6f, hazeReach = 2600f;
        var forward = (toward - from).normalized;
        var right = new Vector2(forward.y, -forward.x);
        float focal = wide * 0.5f / Mathf.Tan(field * 0.5f * Mathf.Deg2Rad);
        float horizon = high * horizonRow;
        var sky = new Color(0.72f, 0.8f, 0.88f);
        var haze = new Color(0.74f, 0.8f, 0.86f);
        var colour = new Color[wide * high];
        var sun = new Vector3(-0.3f, 0.6f, 0.5f).normalized;
        Parallel.For(0, wide, i =>
        {
            float sx = (i + 0.5f - wide * 0.5f) / focal;
            var dir = (forward + right * sx).normalized;
            float cosine = Vector2.Dot(dir, forward);
            int next = high;
            float z = 2f;
            while (z < far && next > 0)
            {
                var p = from + dir * z;
                float h = map.At(p);
                float depth = z * cosine;
                float top = Mathf.Max(h, 0f);
                int row = Mathf.CeilToInt(horizon - focal * (top - eye) / depth);
                if (row < next)
                {
                    Color c;
                    if (h > 0f)
                    {
                        float dx = (map.At(p + new Vector2(2f, 0f)) - map.At(p - new Vector2(2f, 0f))) / 4f, dz = (map.At(p + new Vector2(0f, 2f)) - map.At(p - new Vector2(0f, 2f))) / 4f;
                        var normal = new Vector3(-dx, 1f, -dz).normalized;
                        float lit = Mathf.Max(0f, Vector3.Dot(normal, sun)) * 0.7f + 0.12f + 0.25f * normal.y * normal.y;
                        c = FjordGroundTool.Tint(map.CoverAt(p)) * lit;
                    }
                    else c = map.FoamAt(p) ? Foam : Color.Lerp(new Color(0.3f, 0.42f, 0.5f), new Color(0.16f, 0.26f, 0.36f), Mathf.Clamp01(depth / 2000f));
                    c = Color.Lerp(c, haze, (1f - Mathf.Exp(-depth / hazeReach)) * 0.8f);
                    for (int r = Mathf.Max(0, row); r < next; r++) colour[r * wide + i] = c;
                    next = Mathf.Max(0, row);
                }
                z += Mathf.Max(1f, z * 0.004f);
            }
            for (int r = 0; r < next; r++)
            {
                float up = Mathf.Clamp01((horizon - r) / horizon);
                var c = r >= horizon ? Color.Lerp(new Color(0.3f, 0.42f, 0.5f), haze, 0.7f) : Color.Lerp(haze, sky * 0.92f, up);
                colour[r * wide + i] = c;
            }
        });
        var picture = new Picture(wide, high);
        for (int j = 0; j < high; j++)
            for (int i = 0; i < wide; i++)
            {
                var c = colour[j * wide + i];
                picture.Set(i, j, c.r, c.g, c.b);
            }
        picture.Save(path);
        Console.WriteLine($"{path}: from ({from.x:0}, {from.y:0}), {what}, eye {eye:0.0} m, {field:0} degrees wide");
    }

    static void Slant(FjordIsland island, Map map, string path) => Slant(island, map, path, island.site.IslandWay((FjordGround.Axis[0] - FjordGround.Axis[1]).normalized), "the main inlet's line");

    static void Slant(FjordIsland island, Map map, string path, Vector2 outward, string side)
    {
        const int wide = 1800, high = 1000;
        const float field = 50f, hazeReach = 9000f, far = 9000f;
        var middle = island.site.ToIsland(FjordIsland.SiteMiddle);
        var eye = new Vector3(middle.x + outward.x * SlantAway, SlantHigh, middle.y + outward.y * SlantAway);
        var target = new Vector3(middle.x, 60f, middle.y);
        var forward = (target - eye).normalized;
        var right = Vector3.Cross(Vector3.up, forward).normalized;
        var up = Vector3.Cross(forward, right);
        float focal = wide * 0.5f / Mathf.Tan(field * 0.5f * Mathf.Deg2Rad);
        var haze = new Color(0.74f, 0.8f, 0.86f);
        var sun = new Vector3(-0.3f, 0.6f, 0.5f).normalized;
        var picture = new Picture(wide, high);
        var colour = new Color[wide * high];
        Parallel.For(0, high, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var ray = (forward * focal + right * (i + 0.5f - wide * 0.5f) - up * (j + 0.5f - high * 0.5f)).normalized;
                Color c;
                float t = 0f;
                bool hit = false;
                var p = eye;
                while (t < far)
                {
                    p = eye + ray * t;
                    float ground = Mathf.Max(map.At(new Vector2(p.x, p.z)), 0f);
                    float above = p.y - ground;
                    if (above <= 0f)
                    {
                        hit = true;
                        break;
                    }
                    t += Mathf.Max(1f, 0.45f * above);
                }
                if (!hit)
                {
                    float rise = Mathf.Clamp01(ray.y * 3f + 0.4f);
                    c = Color.Lerp(haze, new Color(0.62f, 0.73f, 0.86f), rise);
                }
                else
                {
                    var at = new Vector2(p.x, p.z);
                    float h = map.At(at);
                    if (h > 0f)
                    {
                        float dx = (map.At(at + new Vector2(2f, 0f)) - map.At(at - new Vector2(2f, 0f))) / 4f, dz = (map.At(at + new Vector2(0f, 2f)) - map.At(at - new Vector2(0f, 2f))) / 4f;
                        var normal = new Vector3(-dx, 1f, -dz).normalized;
                        float lit = Mathf.Max(0f, Vector3.Dot(normal, sun)) * 0.7f + 0.12f + 0.25f * normal.y * normal.y;
                        c = FjordGroundTool.Tint(map.CoverAt(at)) * lit;
                    }
                    else c = map.FoamAt(at) ? Foam : Color.Lerp(new Color(0.35f, 0.5f, 0.55f), new Color(0.1f, 0.19f, 0.28f), Mathf.Clamp01(-h / 30f));
                    c = Color.Lerp(c, haze, (1f - Mathf.Exp(-t / hazeReach)) * 0.85f);
                }
                colour[j * wide + i] = c;
            }
        });
        for (int j = 0; j < high; j++)
            for (int i = 0; i < wide; i++)
            {
                var c = colour[j * wide + i];
                picture.Set(i, j, c.r, c.g, c.b);
            }
        picture.Save(path);
        Console.WriteLine($"{path}: from {SlantHigh:0} m up and {SlantAway / 1000f:0.0} km off the island's middle on {side}, looking down at its middle, {field:0} degrees wide");
    }

    public const float SlantHigh = 1500f, SlantAway = 3600f;

    static int Place(string[] args)
    {
        int seeds = args.Length > 2 ? int.Parse(args[2]) : 20;
        var world = new IslandWorld();
        float reach = FjordIsland.LandReach;
        var all = new List<(int seed, List<PlacedIsland> placed, List<SeaLane> lanes, List<(Vector2, float)> planned)>();
        for (int seed = 1; seed <= seeds; seed++)
        {
            var timer = Stopwatch.StartNew();
            var placed = IslandLayout.All(seed, world.HandMade(seed));
            var sites = WorldSites.Make(seed, placed);
            var planned = new List<(Vector2, float)>();
            for (int j = 5; j <= 10; j++)
                for (int i = -4; i <= 4; i++)
                {
                    var p = world.For(seed, i, j);
                    if (p != null) planned.Add((p.centre, p.half));
                }
            all.Add((seed, placed, sites.lanes, planned));
            Console.WriteLine($"seed {seed}: {placed.Count} islands, {sites.lanes.Count} lanes, {planned.Count} of the plan's in the band, {timer.Elapsed.TotalSeconds:0.0} s");
        }
        var best = (bearing: 0f, away: 0f, clear: float.MinValue, by: "");
        for (float bearing = -40f; bearing <= 40f; bearing += 5f)
            for (float away = 40000f; away <= World.North - World.HomeCentre.y - reach - 1000f; away += 500f)
            {
                var at = World.HomeCentre + IslandShape.Compass(bearing) * away;
                float clear = float.MaxValue;
                string by = "";
                foreach (var (seed, placed, lanes, planned) in all)
                {
                    float c = FjordSurvey.Clearance(placed, lanes, planned, at, reach, out string what);
                    if (c < clear)
                    {
                        clear = c;
                        by = $"seed {seed}: {what}";
                    }
                }
                if (clear > best.clear + 1f || (Mathf.Abs(clear - best.clear) <= 1f && away < best.away)) best = (bearing, away, clear, by);
                if (clear >= FjordIsland.PlaceClear) Console.WriteLine($"  {away:0} m at {bearing:0} degrees: {clear:0} m clear, nearest {by}");
            }
        Console.WriteLine($"the clearest place over seeds 1 to {seeds}: {best.away:0} m at {best.bearing:0} degrees, {best.clear:0} m clear, nearest {best.by}");
        return 0;
    }
}
