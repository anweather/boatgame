using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Experiment #1106: the sky drawn from a small sky-view table (Hillaire 2020) against the per-pixel march, both from Atmosphere.Sky's sums, at five lights.
public static class Program
{
    const float EyeKm = 0.002f, Exposure = 14f, SunIntensity = 1.25f;
    const int Steps = 24, PanoW = 720, PanoH = 300, BandH = 150;
    const float BandTop = 10f, PanoBottom = -3f;

    struct Scene
    {
        public string name;
        public Vector3 light, colour;
    }

    struct Table
    {
        public string name;
        public int w, h;
        public bool bunched;
        public Vector3[] texels;
    }

    struct Score
    {
        public float max, band, nearSun, p99, mean, relative;
    }

    public static int Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : "out";
        Directory.CreateDirectory(outDir);
        var scenes = Scenes();
        var shapes = new (string, int, int, bool)[] { ("192x108 bunched", 192, 108, true), ("192x108 even", 192, 108, false), ("96x54 bunched", 96, 54, true), ("384x216 bunched", 384, 216, true) };
        Console.WriteLine("# Sky table against the march (0-255 sRGB, clamped, no tonemap)");
        Console.WriteLine("scene | table | max above line | max 0-5 deg | max within 5 deg of sun | 99th pct | mean | max relative (linear)");
        foreach (var scene in scenes)
        {
            foreach (var (name, w, h, bunched) in shapes)
            {
                var table = Fill(name, w, h, bunched, scene.light);
                var s = Compare(scene, table, null);
                Console.WriteLine($"{scene.name} | {name} | {s.max:F1} | {s.band:F1} | {s.nearSun:F1} | {s.p99:F2} | {s.mean:F3} | {s.relative * 100f:F1}%");
                if (name == "192x108 bunched") Sheet(scene, table, Path.Combine(outDir, $"sky-{scene.name}.png"));
            }
        }
        Cost();
        return 0;
    }

    static List<Scene> Scenes()
    {
        var white = Vector3.one * SunIntensity;
        var moon = new Vector3(0.62f, 0.74f, 1f) * (0.02f * SunIntensity);
        return new List<Scene>
        {
            new Scene { name = "noon", light = Sky.SunDirection(12f, Sky.DefaultLatitude), colour = white },
            new Scene { name = "golden-hour", light = West(6f), colour = white },
            new Scene { name = "sunset", light = West(0.5f), colour = white },
            new Scene { name = "deep-dusk", light = West(-6f), colour = white },
            new Scene { name = "night-moon", light = East(40f), colour = moon },
        };
    }

    static Vector3 West(float degrees) => new Vector3(-Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad), 0f);

    static Vector3 East(float degrees) => new Vector3(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad), 0f);

    static float Luminance(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    static float Adapt(Vector3 light)
    {
        float noon = Luminance(Atmosphere.Sky(new Vector3(1f, 0.035f, 0f).normalized, Sky.SunDirection(12f, Sky.DefaultLatitude)));
        Vector3 sum = Vector3.zero;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            sum += Atmosphere.Sky(new Vector3(Mathf.Cos(a), 0.035f, Mathf.Sin(a)).normalized, light);
        }
        return Mathf.Clamp(Mathf.Sqrt(noon / Mathf.Max(Luminance(sum / 8f), 1e-6f)), 1f, 8f);
    }

    static Vector3 Ground(Scene s)
    {
        float adapt = Adapt(s.light);
        return s.colour * (Exposure * adapt * adapt);
    }

    static float HorizonZenith()
    {
        float r = Atmosphere.Ground + EyeKm;
        float beta = Mathf.Acos(Mathf.Sqrt(r * r - Atmosphere.Ground * Atmosphere.Ground) / r);
        return Mathf.PI - beta;
    }

    static Vector2 ToTable(Vector3 view, Vector3 light, bool bunched)
    {
        float zh = HorizonZenith(), beta = Mathf.PI - zh;
        float zenith = Mathf.Acos(Mathf.Clamp(view.y, -1f, 1f));
        float v;
        if (!bunched) v = zenith / Mathf.PI;
        else if (zenith < zh) v = (1f - Mathf.Sqrt(1f - zenith / zh)) * 0.5f;
        else v = Mathf.Sqrt(Mathf.Clamp01((zenith - zh) / beta)) * 0.5f + 0.5f;
        float c = CosAround(view, light);
        float u = bunched ? Mathf.Sqrt(Mathf.Clamp01(-c * 0.5f + 0.5f)) : Mathf.Acos(c) / Mathf.PI;
        return new Vector2(u, v);
    }

    static Vector3 FromTable(float u, float v, Vector3 light, bool bunched)
    {
        float zh = HorizonZenith(), beta = Mathf.PI - zh;
        float zenith;
        if (!bunched) zenith = v * Mathf.PI;
        else if (v < 0.5f)
        {
            float k = 1f - v * 2f;
            zenith = zh * (1f - k * k);
        }
        else
        {
            float k = v * 2f - 1f;
            zenith = zh + beta * k * k;
        }
        float c = bunched ? -(u * u * 2f - 1f) : Mathf.Cos(u * Mathf.PI);
        float around = Mathf.Acos(Mathf.Clamp(c, -1f, 1f));
        var flat = Flat(light);
        var side = Vector3.Cross(Vector3.up, flat);
        var horizontal = flat * Mathf.Cos(around) + side * Mathf.Sin(around);
        return (horizontal * Mathf.Sin(zenith) + Vector3.up * Mathf.Cos(zenith)).normalized;
    }

    static Vector3 Flat(Vector3 light)
    {
        var f = new Vector3(light.x, 0f, light.z);
        return f.sqrMagnitude > 1e-8f ? f.normalized : Vector3.right;
    }

    static float CosAround(Vector3 view, Vector3 light)
    {
        var f = new Vector3(view.x, 0f, view.z);
        if (f.sqrMagnitude < 1e-10f) return 1f;
        return Mathf.Clamp(Vector3.Dot(f.normalized, Flat(light)), -1f, 1f);
    }

    static Table Fill(string name, int w, int h, bool bunched, Vector3 light)
    {
        var t = new Table { name = name, w = w, h = h, bunched = bunched, texels = new Vector3[w * h] };
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
                t.texels[j * w + i] = Atmosphere.Sky(FromTable((i + 0.5f) / w, (j + 0.5f) / h, light, bunched), light, EyeKm, Steps);
        return t;
    }

    static Vector3 Read(Table t, Vector3 view, Vector3 light)
    {
        var uv = ToTable(view, light, t.bunched);
        float x = Mathf.Clamp(uv.x * t.w - 0.5f, 0f, t.w - 1f), y = Mathf.Clamp(uv.y * t.h - 0.5f, 0f, t.h - 1f);
        int x0 = (int)x, y0 = (int)y, x1 = Mathf.Min(x0 + 1, t.w - 1), y1 = Mathf.Min(y0 + 1, t.h - 1);
        float fx = x - x0, fy = y - y0;
        var a = Vector3.LerpUnclamped(t.texels[y0 * t.w + x0], t.texels[y0 * t.w + x1], fx);
        var b = Vector3.LerpUnclamped(t.texels[y1 * t.w + x0], t.texels[y1 * t.w + x1], fx);
        return Vector3.LerpUnclamped(a, b, fy);
    }

    static Vector3 View(float aroundDegrees, float upDegrees, Vector3 light)
    {
        var flat = Flat(light);
        var side = Vector3.Cross(Vector3.up, flat);
        float a = aroundDegrees * Mathf.Deg2Rad, e = upDegrees * Mathf.Deg2Rad;
        return ((flat * Mathf.Cos(a) + side * Mathf.Sin(a)) * Mathf.Cos(e) + Vector3.up * Mathf.Sin(e)).normalized;
    }

    static float Srgb(float linear)
    {
        float c = Mathf.Clamp01(linear);
        return 255f * (c <= 0.0031308f ? 12.92f * c : 1.055f * Mathf.Pow(c, 1f / 2.4f) - 0.055f);
    }

    static Vector3 Shown(Vector3 sky, Vector3 gain) => new Vector3(Srgb(sky.x * gain.x), Srgb(sky.y * gain.y), Srgb(sky.z * gain.z));

    static float Worst(Vector3 a, Vector3 b) => Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Max(Mathf.Abs(a.y - b.y), Mathf.Abs(a.z - b.z)));

    static Score Compare(Scene scene, Table table, Action<int, int, Vector3, Vector3, float> each)
    {
        var gain = Ground(scene);
        var s = new Score();
        var all = new List<float>();
        double sum = 0;
        const int W = 360, H = 186;
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                float around = -180f + (x + 0.5f) * 360f / W, up = 90f - (y + 0.5f) * 93f / H;
                var view = View(around, up, scene.light);
                var march = Atmosphere.Sky(view, scene.light, EyeKm, Steps);
                var read = Read(table, view, scene.light);
                float d = Worst(Shown(march, gain), Shown(read, gain));
                if (up < 0f) continue;
                all.Add(d);
                sum += d;
                s.max = Mathf.Max(s.max, d);
                if (up <= 5f) s.band = Mathf.Max(s.band, d);
                if (Vector3.Angle(view, scene.light) < 5f) s.nearSun = Mathf.Max(s.nearSun, d);
                float lm = Luminance(march);
                if (lm * Luminance(gain) > 0.002f) s.relative = Mathf.Max(s.relative, Mathf.Abs(Luminance(read) - lm) / lm);
            }
        for (int y = 0; y < 80; y++)
            for (int x = 0; x < 720; x++)
            {
                float around = -180f + (x + 0.5f) * 0.5f, up = 5f - (y + 0.5f) * 5f / 80f;
                var view = View(around, up, scene.light);
                float d = Worst(Shown(Atmosphere.Sky(view, scene.light, EyeKm, Steps), gain), Shown(Read(table, view, scene.light), gain));
                s.band = Mathf.Max(s.band, d);
                s.max = Mathf.Max(s.max, d);
            }
        all.Sort();
        s.p99 = all[(int)(all.Count * 0.99f)];
        s.mean = (float)(sum / all.Count);
        return s;
    }

    static void Sheet(Scene scene, Table table, string path)
    {
        var gain = Ground(scene);
        int rows = 3;
        var png = new Png(PanoW, (PanoH + BandH) * rows + 14 * rows);
        string[] label = { "MARCH 24 STEPS", "TABLE 192X108", "DIFFERENCE X20 (RED OVER 3)" };
        for (int r = 0; r < rows; r++)
        {
            int top = r * (PanoH + BandH + 14);
            Font.Write(png, 4, top + 3, scene.name + "  " + label[r] + "  TOP: SKY -3 TO 90 DEG  BELOW: 0 TO 10 DEG", 2, 255, 255, 255);
            for (int y = 0; y < PanoH + BandH; y++)
                for (int x = 0; x < PanoW; x++)
                {
                    float around = -180f + (x + 0.5f) * 360f / PanoW;
                    float up = y < PanoH ? 90f - (y + 0.5f) * (90f - PanoBottom) / PanoH : BandTop - (y - PanoH + 0.5f) * BandTop / BandH;
                    var view = View(around, up, scene.light);
                    Vector3 c;
                    if (r == 0) c = Shown(Atmosphere.Sky(view, scene.light, EyeKm, Steps), gain);
                    else if (r == 1) c = Shown(Read(table, view, scene.light), gain);
                    else
                    {
                        float d = Worst(Shown(Atmosphere.Sky(view, scene.light, EyeKm, Steps), gain), Shown(Read(table, view, scene.light), gain));
                        float g = Mathf.Min(255f, d * 20f);
                        c = d > 3f ? new Vector3(255f, 40f, 40f) : new Vector3(g, g, g);
                    }
                    png.Set(x, top + 14 + y, (byte)c.x, (byte)c.y, (byte)c.z);
                }
        }
        png.Save(path);
    }

    static void Cost()
    {
        long skyPixels = 2560L * 1440L / 2L, texels = 192L * 108L, readsAStep = 2L;
        long march = skyPixels * Steps * readsAStep, fill = texels * Steps * readsAStep, table = fill + skyPixels;
        Console.WriteLine();
        Console.WriteLine("# Cost, counted (the GPU's time needs Unity)");
        Console.WriteLine($"marches a frame at 1440p with half the screen sky: {skyPixels} by the pixel, {texels} with the table ({(double)skyPixels / texels:F0}x fewer)");
        Console.WriteLine($"table reads a frame: march {march} ({Steps} steps x {readsAStep}), table {table} (its fill {fill} + one read a pixel), {(double)march / table:F0}x fewer");
        Console.WriteLine($"steps of the air's sums (exp, phase, the air at a height) a frame: march {skyPixels * Steps}, table {texels * Steps} ({(double)skyPixels / texels:F0}x fewer)");
    }
}
