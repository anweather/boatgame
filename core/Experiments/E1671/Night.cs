// What the raft's deck sees of a town on a moonless night (#1671): its lights by the sums of Boat/Far Lights (the size by distance, the air, the curve of the world, the hours, how each moves), hidden by the town's walls and the ground as the far view's depth hides them, over the game's night sky and a sea that is flat or runs with the game's own waves; an eye 2 m up, 60 degrees over 1080 rows.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public struct Dot
{
    public float x, y, half, shown, metre;
    public Vector3 colour;
    public Vector4 moves;
    public bool doubled;
}

public sealed class Waves
{
    public const float Eye = 2f, NearTo = 1800f;
    public readonly bool flat;
    readonly SeaWaves sea = new();

    public Waves(float strength)
    {
        flat = strength <= 0f;
        if (flat) return;
        var w = SeaWeather.Default;
        w.windStrength = strength;
        w.swellHeight = 1.5f;
        sea.Build(3, w);
    }

    public float[] Lines(int columns, float pixelsEach, float seconds)
    {
        var lines = new float[columns];
        float dip = -Night.Dip / Night.Pixel;
        if (flat)
        {
            Array.Fill(lines, dip);
            return lines;
        }
        lock (kept)
        {
            if (!kept.TryGetValue((columns, pixelsEach, seconds), out var known)) kept[(columns, pixelsEach, seconds)] = known = Worked(columns, pixelsEach, seconds);
            return known;
        }
    }

    readonly Dictionary<(int, float, float), float[]> kept = new();

    float[] Worked(int columns, float pixelsEach, float seconds)
    {
        var lines = new float[columns];
        sea.Advance(seconds);
        float eye = Eye + sea.Sample(Vector2.zero).height;
        System.Threading.Tasks.Parallel.For(0, columns, c =>
        {
            float a = (c - columns * 0.5f) * pixelsEach * Night.Pixel, best = float.MinValue;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            for (float d = 4f; d < NearTo; d *= 1.03f) best = Mathf.Max(best, (sea.Sample(way * d, 2).height - eye - d * d / (2f * Night.Radius)) / d);
            lines[c] = best / Night.Pixel;
        });
        return lines;
    }
}

public sealed class Sight
{
    public Town town;
    public float away, half;
    public List<Dot> dots = new();
    public float[] land;
}

public static class Night
{
    public const float Radius = WorldShapes.NewGameKm * 1000f, Bright = 3f, Size = 2.5f, SizeTo = 2500f, Least = 0.75f, Step = 12f, Around = 620f;
    public static readonly float Pixel = 2f * Mathf.Tan(30f * Mathf.Deg2Rad) / 1080f, Dip = Mathf.Sqrt(2f * Waves.Eye / Radius), Horizon = Mathf.Sqrt(2f * Waves.Eye * Radius);
    public static readonly Air Clear = Air.Of(Air.Clear, 0f, 0f, 0.2f, 0f, 0f, 0f, 0f, Color.white), Hazy = Air.Of(Air.Clear, 0.1f, 0f, 0.9f, 0f, 0f, 0f, 0f, Color.white);

    static float Rows(float y, float d) => (y - Waves.Eye - d * d / (2f * Radius)) / d / Pixel;

    public static Sight Of(Town t, bool own, float away, float turn, float hour, Air air)
    {
        var night = t.Night(own);
        var sky = t.Skyline(own);
        var toEye = Turned(t.plan.seaward, turn);
        var eye = t.plan.quay + toEye * away;
        var ahead = -toEye;
        var right = new Vector2(ahead.y, -ahead.x);
        const int Fine = 2;
        float wide = Around * 1.3f / away / Pixel, high = 130f / away / Pixel;
        int W = Mathf.CeilToInt(wide * 2f * Fine) + 8, H = Mathf.CeilToInt(high * Fine) + 8;
        var depth = new float[W * H];
        Array.Fill(depth, float.MaxValue);
        (float x, float y, float d) Put(Vector3 v)
        {
            var off = new Vector2(v.x, v.z) - eye;
            float d = Mathf.Max(Vector2.Dot(off, ahead), 5f);
            return (Vector2.Dot(off, right) / d / Pixel, Rows(v.y, d), d);
        }
        void Triangle(Vector3 a, Vector3 b, Vector3 c)
        {
            var (ax, ay, ad) = Put(a);
            var (bx, by, bd) = Put(b);
            var (cx, cy, cd) = Put(c);
            ax = ax * Fine + W / 2; bx = bx * Fine + W / 2; cx = cx * Fine + W / 2;
            ay *= Fine; by *= Fine; cy *= Fine;
            float area = (bx - ax) * (cy - ay) - (cx - ax) * (by - ay);
            if (Mathf.Abs(area) < 1e-5f) return;
            for (int y = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(ay, Mathf.Min(by, cy)) - 0.5f)); y <= Mathf.Min(H - 1, Mathf.FloorToInt(Mathf.Max(ay, Mathf.Max(by, cy)) - 0.5f)); y++)
                for (int x = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(ax, Mathf.Min(bx, cx)) - 0.5f)); x <= Mathf.Min(W - 1, Mathf.FloorToInt(Mathf.Max(ax, Mathf.Max(bx, cx)) - 0.5f)); x++)
                {
                    float fx = x + 0.5f, fy = y + 0.5f;
                    float u = ((fx - ax) * (cy - ay) - (cx - ax) * (fy - ay)) / area, v = ((bx - ax) * (fy - ay) - (fx - ax) * (by - ay)) / area;
                    if (u < -1e-4f || v < -1e-4f || u + v > 1.0001f) continue;
                    float d = ad + u * (bd - ad) + v * (cd - ad);
                    int k = y * W + x;
                    if (d < depth[k]) depth[k] = d;
                }
        }
        var (n, ground) = t.Ground();
        Vector3 G(int i, int j) => new(t.plan.centre.x + (i - n / 2) * Step, ground[j * n + i] - 0.8f, t.plan.centre.y + (j - n / 2) * Step);
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                if (ground[j * n + i] <= -0.5f && ground[j * n + i + 1] <= -0.5f && ground[(j + 1) * n + i] <= -0.5f) continue;
                Triangle(G(i, j), G(i, j + 1), G(i + 1, j));
                Triangle(G(i + 1, j), G(i, j + 1), G(i + 1, j + 1));
            }
        for (int k = 0; k < sky.triangles.Count; k += 3) Triangle(sky.vertices[sky.triangles[k]], sky.vertices[sky.triangles[k + 1]], sky.vertices[sky.triangles[k + 2]]);
        var s = new Sight { town = t, away = away, half = W / 2f / Fine, land = new float[W] };
        for (int x = 0; x < W; x++)
            for (int y = 0; y < H; y++)
                if (depth[y * W + x] < float.MaxValue) s.land[x] = (y + 1f) / Fine;
        float since = night.Since(hour), lit = night.LitBy(hour, 0.25f);
        for (int i = 0; i < sky.lights.Count; i++)
        {
            var hours = sky.lightHours[i];
            if (lit <= 0f || hours.y > 0f && (since < hours.x || since > hours.y)) continue;
            var (x, y, d) = Put(sky.lights[i]);
            bool doubled = sky.lights[i].y < 0f;
            if (doubled && CityNightLights.DoubleSeen(d) <= 0f) continue;
            var c = sky.lightColours[i];
            float half = Mathf.Clamp(Size * SizeTo / d, Least, Size) * (own ? c.a : 1f);
            float shown = 1f;
            if (!doubled)
            {
                int free = 0, all = 0;
                int reach = Mathf.Max(1, Mathf.RoundToInt(half * 0.7f * Fine));
                for (int q = -reach; q <= reach; q++)
                    for (int p = -reach; p <= reach; p++)
                    {
                        if (p * p + q * q > reach * reach) continue;
                        int px = Mathf.FloorToInt(x * Fine + W / 2) + p, py = Mathf.FloorToInt(y * Fine) + q;
                        all++;
                        if (px < 0 || px >= W || py >= H || py < 0 || depth[py * W + px] > d - 6f) free++;
                    }
                shown = free / (float)all;
                if (shown <= 0.05f) continue;
            }
            float seen = air.Seen(d) * lit * (doubled ? CityNightLights.DoubleSeen(d) : 1f);
            s.dots.Add(new Dot { x = x, y = y, half = half, shown = shown * seen, metre = 1f / d / Pixel, colour = new Vector3(c.r, c.g, c.b), moves = i < sky.lightMoves.Count ? sky.lightMoves[i] : Vector4.zero, doubled = doubled });
        }
        return s;
    }

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c).normalized;
    }

    public static Vector3 Shown(Vector3 c)
    {
        float most = Mathf.Max(c.x, Mathf.Max(c.y, c.z));
        if (most > ToneCurve.Knee) c = Vector3.Lerp(c * (ToneCurve.Held(most) / most), new Vector3(1f, 0.98f, 0.94f) * ToneCurve.Held(most), ToneCurve.TowardWhite(most));
        return new Vector3(Srgb(c.x), Srgb(c.y), Srgb(c.z));
    }

    static float Srgb(float c) => c <= 0.0031308f ? 12.92f * Mathf.Max(c, 0f) : Mathf.Min(1f, 1.055f * Mathf.Pow(c, 1f / 2.4f) - 0.055f);

    public static Vector3[] Light(Sight s, Waves sea, float seconds, int w, int h, int zoom, float seaAt, out float[] line, bool backed = true)
    {
        var pic = new Vector3[w * h];
        line = sea.Lines(w / 4 + 2, 4f / zoom, seconds);
        float horizon = h * seaAt;
        for (int x = 0; x < w; x++)
        {
            float f = x / 4f;
            int c = (int)f;
            float l = Mathf.Lerp(line[c], line[c + 1], f - c), px = (x + 0.5f - w * 0.5f) / zoom;
            int at = Mathf.FloorToInt((px + s.half) * 2f);
            float land = at >= 0 && at < s.land.Length ? s.land[at] : 0f;
            for (int y = 0; y < h && backed; y++)
            {
                float up = (horizon - y - 0.5f) / zoom;
                Vector3 c3 = up <= l ? new Vector3(0.0035f, 0.005f, 0.0085f) : up < land ? new Vector3(0.003f, 0.004f, 0.006f) : new Vector3(0.010f, 0.014f, 0.026f) * (0.75f + 0.25f * Mathf.Clamp01(up / 150f));
                pic[y * w + x] = c3;
            }
        }
        if (backed)
            for (int k = 0; k < w * h / 2600; k++)
            {
                int x = (int)(Seeded.Unit(77, k, 1) * w), y = (int)(Seeded.Unit(77, k, 2) * (horizon - 4f * zoom));
                if (pic[y * w + x].x > 0.007f) pic[y * w + x] += Vector3.one * (0.02f + 0.35f * Mathf.Pow(Seeded.Unit(77, k, 3), 6f)) * Mathf.Clamp01((horizon - y) / (60f * zoom));
            }
        foreach (var d in s.dots)
        {
            if (d.doubled && !sea.flat) continue;
            float bright = CityNightLights.BrightAt(d.moves, seconds) * d.shown * Bright;
            float cx = w * 0.5f + d.x * zoom, up = d.y + CityNightLights.LiftAt(d.moves, seconds) * d.metre, cy = horizon - up * zoom, r = d.half * zoom;
            for (int y = Mathf.Max(0, Mathf.FloorToInt(cy - r)); y <= Mathf.Min(h - 1, Mathf.CeilToInt(cy + r)); y++)
                for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - r)); x <= Mathf.Min(w - 1, Mathf.CeilToInt(cx + r)); x++)
                {
                    float sum = 0f;
                    for (int q = 0; q < 4; q++)
                    {
                        float dx = (x + 0.25f + 0.5f * (q % 2) - cx) / r, dy = (y + 0.25f + 0.5f * (q / 2) - cy) / r;
                        float soft = Mathf.Clamp01(1f - dx * dx - dy * dy);
                        sum += soft * soft * 0.25f;
                    }
                    if (sum <= 0f) continue;
                    float f = x / 4f;
                    float l = Mathf.Lerp(line[(int)f], line[(int)f + 1], f - (int)f);
                    if (!d.doubled && (horizon - y - 0.5f) / zoom < l) continue;
                    pic[y * w + x] += d.colour * (bright * sum);
                }
        }
        return pic;
    }

    public static Picture Draw(Sight s, Waves sea, float seconds, int w, int h, int zoom = 1, float seaAt = 0.8f)
    {
        var light = Light(s, sea, seconds, w, h, zoom, seaAt, out _);
        var pic = new Picture(w, h);
        for (int k = 0; k < light.Length; k++)
        {
            var c = Shown(light[k]);
            pic.Set(k % w, k / w, c.x, c.y, c.z);
        }
        return pic;
    }

    public static void Paste(Picture into, Picture from, int x0, int y0)
    {
        for (int y = 0; y < from.height; y++) Array.Copy(from.rgb, y * from.width * 3, into.rgb, ((y0 + y) * into.width + x0) * 3, from.width * 3);
    }
}
