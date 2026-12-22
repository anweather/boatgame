using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Experiment #1107: a grey-green hillside 1 to 30 km off seen through the game's haze (Air.Seen toward the far haze on its bearing) and through the air marched as Hillaire's aerial perspective, at three suns and three bearings, in clear and damp air.
public static class Program
{
    const float EyeKm = 0.002f, HillKm = 0.1f, Exposure = 14f, SunIntensity = 1.25f;
    static readonly Vector3 Albedo = new(0.08f, 0.11f, 0.05f);
    static readonly float[] Distances = { 1f, 3f, 10f, 30f };

    struct Light
    {
        public string name;
        public Vector3 sun;
        public float adapt;
    }

    struct Air2
    {
        public string name;
        public float humidity;
        public AtmosphereTrial air;
    }

    public static int Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : "out";
        Directory.CreateDirectory(outDir);
        var check = new AtmosphereTrial(1f);
        var probe = new Vector3(0.3f, 0.2f, 0.9f).normalized;
        var sunProbe = new Vector3(-0.8f, 0.3f, 0.1f).normalized;
        Console.WriteLine($"copy check, Atmosphere.Sky against the trial at thicken 1: {Atmosphere.Sky(probe, sunProbe, EyeKm)} {check.Sky(probe, sunProbe, EyeKm)}");

        var lights = new List<Light>
        {
            Lit("noon", Sky.SunDirection(12f, Sky.DefaultLatitude)),
            Lit("golden-hour", West(6f)),
            Lit("sunset", West(0.5f)),
        };
        var airs = new List<Air2>();
        foreach (var (name, humidity) in new[] { ("dry", 0.2f), ("damp", 0.9f) })
        {
            float reach = Air.ReachIn(humidity);
            float k = Thicken(reach);
            Console.WriteLine($"{name}: humidity {humidity}, the game's reach {reach / 1000f:F0} km, Mie thickened x{k:F2} for the same seen at 10 km");
            airs.Add(new Air2 { name = name, humidity = humidity, air = new AtmosphereTrial(k) });
        }
        var bearings = new (string, float)[] { ("toward", 0f), ("across", 90f), ("away", 180f) };

        Console.WriteLine();
        Console.WriteLine("air | light | bearing | km | game sRGB | marched sRGB | worst channel | marched with the game's far colour");
        var worst = new Dictionary<string, float>();
        foreach (var a in airs)
            foreach (var l in lights)
                foreach (var (bname, around) in bearings)
                    foreach (float d in Distances)
                    {
                        var view = View(around, d, l.sun);
                        var game = Srgb(Game(a, l, view, d));
                        var marched = Srgb(Marched(a, l, view, d, false));
                        var shape = Srgb(Marched(a, l, view, d, true));
                        float diff = Worst(game, marched), diffShape = Worst(game, shape);
                        Console.WriteLine($"{a.name} | {l.name} | {bname} | {d} | {Rgb(game)} | {Rgb(marched)} | {diff:F0} | {Rgb(shape)} {diffShape:F0}");
                        string key = $"{a.name} {l.name}";
                        worst[key] = Mathf.Max(worst.TryGetValue(key, out var w) ? w : 0f, diff);
                    }
        Console.WriteLine();
        foreach (var kv in worst) Console.WriteLine($"worst over 1-30 km and the three bearings, {kv.Key}: {kv.Value:F0} of 255");

        foreach (var a in airs)
        {
            Strips(a, lights, bearings, Path.Combine(outDir, $"haze-strips-{a.name}.png"));
            Islands(a, lights[1], Path.Combine(outDir, $"haze-island-golden-hour-{a.name}.png"));
        }
        return 0;
    }

    static Vector3 West(float degrees) => new Vector3(-Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad), 0f);

    static float Luminance(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    static Light Lit(string name, Vector3 sun)
    {
        float noon = Luminance(Atmosphere.Sky(new Vector3(1f, 0.035f, 0f).normalized, Sky.SunDirection(12f, Sky.DefaultLatitude)));
        Vector3 sum = Vector3.zero;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            sum += Atmosphere.Sky(new Vector3(Mathf.Cos(a), 0.035f, Mathf.Sin(a)).normalized, sun);
        }
        return new Light { name = name, sun = sun, adapt = Mathf.Clamp(Mathf.Sqrt(noon / Mathf.Max(Luminance(sum / 8f), 1e-6f)), 1f, 8f) };
    }

    static float Thicken(float reach)
    {
        float seen = Mathf.Exp(-10000f / reach);
        float lo = 0f, hi = 60f;
        for (int i = 0; i < 60; i++)
        {
            float k = (lo + hi) * 0.5f;
            var ext = Atmosphere.RayleighScattering + Vector3.one * (Atmosphere.MieExtinction * k);
            var t = new Vector3(Mathf.Exp(-ext.x * 10f), Mathf.Exp(-ext.y * 10f), Mathf.Exp(-ext.z * 10f));
            if (Luminance(t) > seen) lo = k;
            else hi = k;
        }
        return (lo + hi) * 0.5f;
    }

    static Vector3 Flat(Vector3 sun)
    {
        var f = new Vector3(sun.x, 0f, sun.z);
        return f.sqrMagnitude > 1e-8f ? f.normalized : Vector3.right;
    }

    static Vector3 Bearing(float around, Vector3 sun)
    {
        var flat = Flat(sun);
        var side = Vector3.Cross(Vector3.up, flat);
        float a = around * Mathf.Deg2Rad;
        return flat * Mathf.Cos(a) + side * Mathf.Sin(a);
    }

    static Vector3 View(float around, float km, Vector3 sun)
    {
        float drop = km * km / (2f * Atmosphere.Ground);
        float up = (HillKm - EyeKm - drop) / km;
        return (Bearing(around, sun) + Vector3.up * up).normalized;
    }

    static Vector3 Gain(Light l) => Vector3.one * (Exposure * SunIntensity * l.adapt * l.adapt);

    static Vector3 Land(Light l, Vector3 view)
    {
        var flatBack = -new Vector3(view.x, 0f, view.z).normalized;
        var normal = (flatBack * Mathf.Cos(35f * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(35f * Mathf.Deg2Rad)).normalized;
        var sunLight = Vector3.Scale(Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, l.sun.y), Sky.SunWarmth(l.sun.y)) * SunIntensity;
        Vector3 top = Vector3.zero;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            foreach (float up in new[] { 0.35f, 0.7f, 1.8f }) top += Atmosphere.Sky(new Vector3(Mathf.Cos(a), up, Mathf.Sin(a)).normalized, l.sun);
        }
        var ambient = top / 24f * (Exposure * 1.6f * SunIntensity * l.adapt);
        return Vector3.Scale(Albedo, sunLight * Mathf.Max(0f, Vector3.Dot(normal, l.sun)) + ambient * 0.8f);
    }

    static Vector3 Ring(Vector3 view, Light l)
    {
        var line = new Vector3(view.x, 0f, view.z).normalized + Vector3.up * FarHaze.OverTheLine;
        return Vector3.Scale(Atmosphere.Sky(line.normalized, l.sun), Gain(l));
    }

    static Vector3 Game(Air2 a, Light l, Vector3 view, float km)
    {
        var air = global::Air.Of(global::Air.Clear, 0f, 0f, a.humidity, 0f, 0f, 0f, 0f, Color.white);
        return Vector3.Lerp(Ring(view, l), Land(l, view), air.Seen(km * 1000f));
    }

    static Vector3 Marched(Air2 a, Light l, Vector3 view, float km, bool gameFar)
    {
        var added = Vector3.Scale(a.air.Between(view, l.sun, EyeKm, km, 48, false, out var through), Gain(l));
        var c = Vector3.Scale(Land(l, view), through) + added;
        if (!gameFar) return c;
        var line = (new Vector3(view.x, 0f, view.z).normalized + Vector3.up * FarHaze.OverTheLine).normalized;
        var far = Vector3.Scale(a.air.Sky(line, l.sun, EyeKm), Gain(l));
        var game = Ring(view, l);
        var t = Vector3.one - through;
        return c + Vector3.Scale(t, game - far);
    }

    static float Srgb1(float linear)
    {
        float c = Mathf.Clamp01(linear);
        return 255f * (c <= 0.0031308f ? 12.92f * c : 1.055f * Mathf.Pow(c, 1f / 2.4f) - 0.055f);
    }

    static Vector3 Srgb(Vector3 c) => new Vector3(Srgb1(c.x), Srgb1(c.y), Srgb1(c.z));

    static float Worst(Vector3 a, Vector3 b) => Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Max(Mathf.Abs(a.y - b.y), Mathf.Abs(a.z - b.z)));

    static string Rgb(Vector3 c) => $"{c.x:F0},{c.y:F0},{c.z:F0}";

    static void Fill(Png png, int x0, int y0, int w, int h, Vector3 c)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++) png.Set(x, y, (byte)c.x, (byte)c.y, (byte)c.z);
    }

    static void Strips(Air2 a, List<Light> lights, (string, float)[] bearings, string path)
    {
        const int W = 640, strip = 36, gap = 22, left = 4;
        int block = strip * 2 + gap;
        var png = new Png(W + 70, 20 + lights.Count * bearings.Length * block);
        Font.Write(png, 4, 4, $"{a.name} air. each pair: game (top) marched air (below), 0.5 to 40 km, log; right: the far haze", 2, 255, 255, 255);
        int row = 0;
        foreach (var l in lights)
            foreach (var (bname, around) in bearings)
            {
                int top = 20 + row * block;
                Font.Write(png, left, top + 4, $"{l.name} {bname} the sun", 2, 230, 230, 230);
                for (int x = 0; x < W; x++)
                {
                    float km = 0.5f * Mathf.Pow(80f, x / (W - 1f));
                    var view = View(around, km, l.sun);
                    Fill(png, left + x, top + gap - 6, 1, strip, Srgb(Game(a, l, view, km)));
                    Fill(png, left + x, top + gap - 6 + strip, 1, strip, Srgb(Marched(a, l, view, km, false)));
                }
                var far = Srgb(Ring(View(around, 40f, l.sun), l));
                Fill(png, left + W + 6, top + gap - 6, 50, strip * 2, far);
                foreach (float km in Distances)
                {
                    int x = left + (int)((W - 1f) * Mathf.Log(km / 0.5f) / Mathf.Log(80f));
                    Fill(png, x, top + gap - 9, 1, 3, new Vector3(255f, 255f, 255f));
                    Font.Write(png, x + 2, top + gap - 13 - 2, $"{km}", 1, 255, 255, 255);
                }
                row++;
            }
        png.Save(path);
    }

    static void Islands(Air2 a, Light l, string path)
    {
        const int W = 360, H = 160;
        var png = new Png(W * 2 + 12, (H + 16) * 4 + 4);
        int panel = 0;
        foreach (var (bname, around) in new[] { ("toward", 0f), ("away", 180f) })
            foreach (float km in new[] { 5f, 15f })
            {
                int top = 4 + panel * (H + 16);
                Font.Write(png, 4, top, $"{a.name} {l.name} {bname} the sun, island {km} km: game", 1, 255, 255, 255);
                Font.Write(png, W + 12, top, "marched air", 1, 255, 255, 255);
                for (int side = 0; side < 2; side++)
                    for (int y = 0; y < H; y++)
                        for (int x = 0; x < W; x++)
                        {
                            float across = (x - W * 0.5f) / W * 40f, up = 6f - y * 8f / H;
                            float hill = Hill(across, km);
                            var b = Bearing(around + across, l.sun);
                            Vector3 c;
                            if (up > hill && up > 0f) c = Vector3.Scale(Atmosphere.Sky((b + Vector3.up * Mathf.Tan(up * Mathf.Deg2Rad)).normalized, l.sun), Gain(l));
                            else if (up > hill) c = new Vector3(0.02f, 0.05f, 0.08f) * l.adapt;
                            else
                            {
                                var view = (b + Vector3.up * Mathf.Tan(up * Mathf.Deg2Rad)).normalized;
                                c = side == 0 ? Game(a, l, view, km) : Marched(a, l, view, km, false);
                            }
                            var s = Srgb(c);
                            png.Set(side * (W + 12) + x, top + 10 + y, (byte)s.x, (byte)s.y, (byte)s.z);
                        }
                panel++;
            }
        png.Save(path);
    }

    static float Hill(float acrossDegrees, float km)
    {
        float halfWidth = Mathf.Atan(2.5f / km) * Mathf.Rad2Deg, height = Mathf.Atan(0.35f / km) * Mathf.Rad2Deg;
        float t = acrossDegrees / halfWidth;
        return Mathf.Abs(t) >= 1f ? -1f : height * (1f - t * t) * (0.8f + 0.2f * Mathf.Cos(t * 7f)) - 0.02f;
    }
}
