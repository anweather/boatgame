// The picture from the raft's deck (#1274): the far shape's triangles drawn by the far island shader's own sums (its colour lit by the sun and the sky, dulled and aired toward the horizon's haze, sunk by the world's curve, cut off behind the sea) in the game's own pixels, before the game's sky from Atmosphere, at noon or against a low sun, then the tone curve.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class Lit
{
    public const float Exposure = 14f, SunIntensity = 1.25f, Behind = 25f, LowSun = 6f;

    public string name;
    public Vector3 sun, sunLight, ambient, gain;
    readonly Dictionary<int, Vector3> skies = new();

    public static Lit Noon() => Of("noon", Sky.SunDirection(12f, Sky.DefaultLatitude));

    public static Lit Low() => Of("low sun", new Vector3(-Mathf.Cos(LowSun * Mathf.Deg2Rad), Mathf.Sin(LowSun * Mathf.Deg2Rad), 0f));

    public const float NightLeft = 0.02f;

    public static Lit Night()
    {
        var lit = Noon();
        lit.name = "night";
        lit.sunLight *= NightLeft;
        lit.ambient *= NightLeft;
        lit.gain *= NightLeft;
        return lit;
    }

    static float Luma(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    static Lit Of(string name, Vector3 sun)
    {
        float noon = Luma(Atmosphere.Sky(new Vector3(1f, 0.035f, 0f).normalized, Sky.SunDirection(12f, Sky.DefaultLatitude)));
        Vector3 sum = Vector3.zero, top = Vector3.zero;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            sum += Atmosphere.Sky(new Vector3(Mathf.Cos(a), 0.035f, Mathf.Sin(a)).normalized, sun);
            foreach (float up in new[] { 0.35f, 0.7f, 1.8f }) top += Atmosphere.Sky(new Vector3(Mathf.Cos(a), up, Mathf.Sin(a)).normalized, sun);
        }
        float adapt = Mathf.Clamp(Mathf.Sqrt(noon / Mathf.Max(Luma(sum / 8f), 1e-6f)), 1f, 8f);
        return new Lit
        {
            name = name, sun = sun, gain = Vector3.one * (Exposure * SunIntensity * adapt * adapt),
            sunLight = Vector3.Scale(Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, sun.y), Sky.SunWarmth(sun.y)) * SunIntensity,
            ambient = top / 24f * (Exposure * 1.6f * SunIntensity * adapt),
        };
    }

    public Vector3 SkyAt(float fromSun, float up)
    {
        int whole = Mathf.FloorToInt(fromSun);
        return Vector3.Lerp(SkyOn(whole, up), SkyOn(whole + 1, up), fromSun - whole);
    }

    Vector3 SkyOn(int fromSun, float up)
    {
        int row = Mathf.RoundToInt(up * 2000f), key = fromSun * 100000 + row;
        lock (skies)
            if (skies.TryGetValue(key, out var known)) return known;
        var flat = new Vector3(sun.x, 0f, sun.z).normalized;
        var side = new Vector3(-flat.z, 0f, flat.x);
        float a = fromSun * Mathf.Deg2Rad;
        var c = Vector3.Scale(Atmosphere.Sky((flat * Mathf.Cos(a) + side * Mathf.Sin(a) + Vector3.up * (row / 2000f)).normalized, sun), gain);
        lock (skies) skies[key] = c;
        return c;
    }

    public Vector3 Haze(float fromSun) => SkyAt(fromSun, FarHaze.OverTheLine);

    public Vector3 Shaded(Color c, Vector3 n, Vector3 toSun) => Vector3.Scale(new Vector3(c.r, c.g, c.b), sunLight * Mathf.Max(0f, Vector3.Dot(n, toSun)) + ambient * (0.6f + 0.2f * n.y));

    static readonly Air air = global::Air.Of(global::Air.Clear, 0f, 0f, 0.2f, 0f, 0f, 0f, 0f, Color.white);

    public Vector3 Aired(Vector3 c, float d, float fromSun, bool dulls)
    {
        var haze = Haze(fromSun);
        if (dulls) c = Vector3.Lerp(c, haze * (Luma(c) / Mathf.Max(Luma(haze), 1e-4f)), 1f - Mathf.Exp(-Mathf.Max(d - 3000f, 0f) / 8000f));
        return Vector3.Lerp(haze, c, air.Seen(d));
    }

    public static Vector3 Shown(Vector3 c)
    {
        float most = Mathf.Max(c.x, Mathf.Max(c.y, c.z));
        if (most > ToneCurve.Knee)
        {
            var held = c * (ToneCurve.Held(most) / most);
            c = Vector3.Lerp(held, new Vector3(1f, 0.98f, 0.94f) * ToneCurve.Held(most), ToneCurve.TowardWhite(most));
        }
        return new Vector3(Srgb(c.x), Srgb(c.y), Srgb(c.z));
    }

    static float Srgb(float c) => c <= 0.0031308f ? 12.92f * Mathf.Max(c, 0f) : Mathf.Min(1f, 1.055f * Mathf.Pow(c, 1f / 2.4f) - 0.055f);

    public static Vector3 Lab(Vector3 srgb)
    {
        float L(float v) => v <= 0.04045f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
        float F(float t) => t > 0.008856f ? Mathf.Pow(t, 1f / 3f) : 7.787f * t + 16f / 116f;
        float r = L(srgb.x), g = L(srgb.y), b = L(srgb.z);
        float x = F((0.4124f * r + 0.3576f * g + 0.1805f * b) / 0.9505f), y = F(0.2126f * r + 0.7152f * g + 0.0722f * b), z = F((0.0193f * r + 0.1192f * g + 0.9505f * b) / 1.089f);
        return new Vector3(116f * y - 16f, 500f * (x - y), 200f * (y - z));
    }
}

public static class Look
{
    const int Fine = 2;
    static readonly Air air = Air.Of(Air.Clear, 0f, 0f, 0.2f, 0f, 0f, 0f, 0f, Color.white);

    public static Picture Draw(Grid g, float distance, float bearing, Lit lit, int w, int h, int zoom = 1, float seaAt = 0.72f, bool dulls = true, List<FarSpeck> specks = null)
    {
        float away = lit.sun.y > 0.5f ? 140f : Lit.Behind;
        var toEye = IslandShape.Compass(bearing);
        Vector3 ahead = new Vector3(-toEye.x, 0f, -toEye.y), right = new Vector3(ahead.z, 0f, -ahead.x);
        float a = away * Mathf.Deg2Rad;
        var flat = ahead * Mathf.Cos(a) + right * Mathf.Sin(a);
        var toSun = (flat * new Vector2(lit.sun.x, lit.sun.z).magnitude + Vector3.up * lit.sun.y).normalized;
        int W = w * Fine, H = h * Fine, n = g.n;
        float px = Outline.Pixel / (Fine * zoom), horizonY = H * seaAt;
        var colour = new Vector3[W * H];
        var depth = new float[W * H];
        for (int k = 0; k < depth.Length; k++) depth[k] = float.MaxValue;
        for (int y = 0; y < H; y++)
        {
            float up = (horizonY - y) * px;
            for (int x = 0; x < W; x += Fine)
            {
                float from = Mathf.Abs(away - Mathf.Atan((x - W / 2) * px) * Mathf.Rad2Deg);
                Vector3 c;
                if (up >= 0f) c = lit.SkyAt(from, up);
                else
                {
                    float below = Outline.Dip - up, k = below * below - Outline.Dip * Outline.Dip;
                    float met = Outline.Radius * (below - Mathf.Sqrt(Mathf.Max(k, 0f)));
                    float mirror = Mathf.Lerp(0.55f, 0.08f, Mathf.Clamp01(below * 7f));
                    c = Vector3.Lerp(Vector3.Scale(new Vector3(0.016f, 0.06f, 0.09f), lit.ambient + lit.sunLight * Mathf.Max(lit.sun.y, 0f)), lit.SkyAt(from, 0.12f), mirror);
                    c = lit.Aired(c, met, from, false);
                }
                for (int f = 0; f < Fine && x + f < W; f++) colour[y * W + x + f] = c;
            }
        }
        var sx = new List<float>(new float[n * n]);
        var sy = new List<float>(new float[n * n]);
        var sd = new List<float>(new float[n * n]);
        var sc = new List<Vector3>(new Vector3[n * n]);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                float X = -g.half + i * g.step, Z = -g.half + j * g.step;
                float d = distance - (X * toEye.x + Z * toEye.y), across = X * right.x + Z * right.z;
                sd[k] = Mathf.Max(d, 20f);
                float height = Mathf.Max(g.h[k], 0f);
                sx[k] = W * 0.5f + across / sd[k] / px;
                sy[k] = horizonY - ((height - Outline.Eye - d * d / (2f * Outline.Radius)) / sd[k] + Outline.Dip) / px;
                if (g.h[k] <= -1f) continue;
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), b = Mathf.Max(j - 1, 0), t = Mathf.Min(j + 1, n - 1);
                var normal = new Vector3(-(g.h[j * n + r] - g.h[j * n + l]) / ((r - l) * g.step), 1f, -(g.h[t * n + i] - g.h[b * n + i]) / ((t - b) * g.step)).normalized;
                sc[k] = lit.Aired(lit.Shaded(g.c[k], normal, toSun), sd[k], away, dulls);
            }
        for (int k = 0; k < g.over.Count; k++)
        {
            var v = g.over[k];
            float d = distance - (v.x * toEye.x + v.z * toEye.y);
            sd.Add(d);
            sx.Add(W * 0.5f + (v.x * right.x + v.z * right.z) / d / px);
            sy.Add(horizonY - ((v.y - Outline.Eye - d * d / (2f * Outline.Radius)) / d + Outline.Dip) / px);
            sc.Add(lit.Aired(lit.Shaded(g.overColour, new Vector3(toEye.x, 0.3f, toEye.y).normalized, toSun), d, away, dulls));
        }
        void Triangle(int a0, int b0, int c0)
        {
            float x0 = Mathf.Min(sx[a0], Mathf.Min(sx[b0], sx[c0])), x1 = Mathf.Max(sx[a0], Mathf.Max(sx[b0], sx[c0]));
            float y0 = Mathf.Min(sy[a0], Mathf.Min(sy[b0], sy[c0])), y1 = Mathf.Max(sy[a0], Mathf.Max(sy[b0], sy[c0]));
            float area = (sx[b0] - sx[a0]) * (sy[c0] - sy[a0]) - (sx[c0] - sx[a0]) * (sy[b0] - sy[a0]);
            if (Mathf.Abs(area) < 1e-5f) return;
            for (int y = Mathf.Max(0, Mathf.CeilToInt(y0 - 0.5f)); y <= Mathf.Min(H - 1, Mathf.FloorToInt(y1 - 0.5f)); y++)
                for (int x = Mathf.Max(0, Mathf.CeilToInt(x0 - 0.5f)); x <= Mathf.Min(W - 1, Mathf.FloorToInt(x1 - 0.5f)); x++)
                {
                    float fx = x + 0.5f, fy = y + 0.5f;
                    float u = ((fx - sx[a0]) * (sy[c0] - sy[a0]) - (sx[c0] - sx[a0]) * (fy - sy[a0])) / area;
                    float v = ((sx[b0] - sx[a0]) * (fy - sy[a0]) - (fx - sx[a0]) * (sy[b0] - sy[a0])) / area;
                    if (u < -1e-4f || v < -1e-4f || u + v > 1.0001f) continue;
                    float d = sd[a0] + u * (sd[b0] - sd[a0]) + v * (sd[c0] - sd[a0]);
                    int k = y * W + x;
                    if (d >= depth[k] || (fy > horizonY && d > Outline.Horizon)) continue;
                    depth[k] = d;
                    colour[k] = sc[a0] + (sc[b0] - sc[a0]) * u + (sc[c0] - sc[a0]) * v;
                }
        }
        void Land(int a0, int b0, int c0)
        {
            if (g.h[a0] > 0.05f || g.h[b0] > 0.05f || g.h[c0] > 0.05f) Triangle(a0, b0, c0);
        }
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int k = j * n + i;
                Land(k, k + n, k + 1);
                Land(k + 1, k + n, k + n + 1);
            }
        for (int t = 0; t < g.overTris.Count; t += 3) Triangle(n * n + g.overTris[t], n * n + g.overTris[t + 1], n * n + g.overTris[t + 2]);
        if (specks != null)
            foreach (var s in specks)
            {
                float d = Mathf.Max(20f, distance - (s.at.x * toEye.x + s.at.z * toEye.y));
                float cx = W * 0.5f + (s.at.x * right.x + s.at.z * right.z) / d / px, cy = horizonY - ((s.at.y - Outline.Eye - d * d / (2f * Outline.Radius)) / d + Outline.Dip) / px;
                float r = s.radius / d / px, drawn = Mathf.Max(r, 0.7f * Fine), thin = r * r / (drawn * drawn);
                var c = lit.Aired(lit.Shaded(s.colour, Vector3.up, toSun), d, away, false);
                var glow = new Vector3(FarSights.Fire.r, FarSights.Fire.g, FarSights.Fire.b) * (s.glow * air.Seen(d) * 0.8f);
                for (int y = Mathf.Max(0, Mathf.FloorToInt(cy - drawn)); y <= Mathf.Min(H - 1, Mathf.CeilToInt(cy + drawn)); y++)
                    for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - drawn)); x <= Mathf.Min(W - 1, Mathf.CeilToInt(cx + drawn)); x++)
                    {
                        float dx = (x + 0.5f - cx) / drawn, dy = (y + 0.5f - cy) / drawn, soft = Mathf.Clamp01(1f - dx * dx - dy * dy);
                        int k = y * W + x;
                        if (soft <= 0f || y > horizonY || d >= depth[k]) continue;
                        colour[k] = Vector3.Lerp(colour[k], c, soft * s.opacity * thin) + glow * (soft * soft * thin);
                    }
            }
        var pic = new Picture(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var c = Vector3.zero;
                for (int q = 0; q < Fine; q++)
                    for (int p = 0; p < Fine; p++) c += Lit.Shown(colour[(y * Fine + q) * W + x * Fine + p]);
                c /= Fine * Fine;
                pic.Set(x, y, c.x, c.y, c.z);
            }
        return pic;
    }

    public static Vector3 Hue(Grid g, float distance, float bearing, Lit lit)
    {
        var toEye = IslandShape.Compass(bearing);
        var ahead = new Vector3(-toEye.x, 0f, -toEye.y);
        float a = 140f * Mathf.Deg2Rad;
        var toSun = ((ahead * Mathf.Cos(a) + new Vector3(ahead.z, 0f, -ahead.x) * Mathf.Sin(a)) * new Vector2(lit.sun.x, lit.sun.z).magnitude + Vector3.up * lit.sun.y).normalized;
        var sum = Vector3.zero;
        float weight = 0f, hidden = Mathf.Max(0f, distance - Outline.Horizon);
        hidden = hidden * hidden / (2f * Outline.Radius);
        for (int j = 1; j + 1 < g.n; j++)
            for (int i = 1; i + 1 < g.n; i++)
            {
                int k = j * g.n + i;
                if (g.h[k] <= Mathf.Max(hidden, 0.3f)) continue;
                var normal = new Vector3(-(g.h[k + 1] - g.h[k - 1]) / (2f * g.step), 1f, -(g.h[k + g.n] - g.h[k - g.n]) / (2f * g.step)).normalized;
                float faces = normal.x * toEye.x + normal.z * toEye.y;
                if (faces <= 0f) continue;
                sum += lit.Shaded(g.c[k], normal, toSun) * faces;
                weight += faces;
            }
        return weight <= 0f ? Vector3.zero : Lit.Lab(Lit.Shown(lit.Aired(sum / weight, distance, 140f, true)));
    }

    public static void Paste(Picture into, Picture from, int x0, int y0)
    {
        for (int y = 0; y < from.height; y++)
            for (int x = 0; x < from.width; x++)
            {
                int k = (y * from.width + x) * 3;
                into.Set(x0 + x, y0 + y, from.rgb[k] / 255f, from.rgb[k + 1] / 255f, from.rgb[k + 2] / 255f);
            }
    }
}
