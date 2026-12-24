using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// What a wing of sailcloth sees under the cloud, told in plain files for page/below.js (brief 334): the peak's foot with its bay, shaped here, and islands of the game's own maker about it, each a square of heights over the sea (two bytes, a sixteenth of a metre) and of colours by the ground that lies there. Usage: dotnet wingtold.dll <folder>
public static class Program
{
    const float Peak = 760f, Round = 2350f;
    static readonly Vector2 Middle = new(170f, 190f), Bay = new(-2230f, 430f);
    static readonly (string biome, int seed, IslandScale scale, float x, float z, float turn)[] Isles =
    {
        ("palms", 4101, IslandScale.Medium, -5350f, -1500f, 0f), ("jungle", 811, IslandScale.Large, -9800f, 3900f, 0f), ("cone", 52, IslandScale.Large, -4600f, -11600f, 0f), ("downs", 77, IslandScale.Medium, -3900f, 6400f, 0f), ("downs", 933, IslandScale.Small, -7300f, 900f, 0f), ("pines", 1204, IslandScale.Large, -13600f, -6900f, 0f), ("palms", 67, IslandScale.Small, -6400f, -4600f, 0f), ("moor", 321, IslandScale.Huge, -19000f, 1200f, 0f),
    };

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static float Grain(int a, int b) => Mathf.Repeat(Mathf.Sin(a * 127.1f + b * 311.7f) * 43758.547f, 1f);

    static float Noise(float x, float y)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = S(0f, 1f, x - i), v = S(0f, 1f, y - j);
        return Mathf.Lerp(Mathf.Lerp(Grain(i, j), Grain(i + 1, j), u), Mathf.Lerp(Grain(i, j + 1), Grain(i + 1, j + 1), u), v) * 2f - 1f;
    }

    static float Fbm(float x, float y) => 0.55f * Noise(x, y) + 0.27f * Noise(2.1f * x + 7f, 2.1f * y) + 0.13f * Noise(4.3f * x, 4.3f * y + 3f) + 0.06f * Noise(9f * x, 9f * y);

    static float Foot(Vector2 p)
    {
        var d = p - Middle;
        float r = d.magnitude, way = Mathf.Atan2(d.x, d.y), edge = Round * (1f + 0.13f * Noise(1.7f * Mathf.Cos(way) + 9f, 1.7f * Mathf.Sin(way)) + 0.05f * Noise(6f * Mathf.Cos(way), 6f * Mathf.Sin(way) + 4f));
        float into = 1f - r / edge, bent = way * 3.5f + 3.4f * Fbm(p.x / 1300f + 5f, p.y / 1300f) + 0.8f * Fbm(p.x / 420f, p.y / 420f), ridge = 1f - Mathf.Abs(Mathf.Sin(bent));
        float h = into <= 0f ? into * 260f : Peak * (0.42f * into + 0.58f * into * into * into) * (0.66f + 0.62f * ridge * S(0f, 0.25f, into) + 0.12f * S(0.5f, 0.9f, into));
        h += Fbm(p.x / 260f, p.y / 260f) * 46f * S(0.01f, 0.2f, into) + Fbm(p.x / 60f, p.y / 60f) * 9f * S(0.02f, 0.12f, into);
        h += 26f * S(0f, 0.035f, into) * (1f - S(0.1f, 0.3f, into));
        var b = p - Bay;
        float bay = new Vector2(b.x * 0.75f, b.y).magnitude;
        h = Mathf.Lerp(-7f - 5f * S(170f, 0f, bay), h, S(170f, 300f, bay + 16f * Noise(p.x / 50f, p.y / 50f)));
        float shelf = new Vector2((b.x - 225f) * 1.3f, b.y).magnitude;
        return Mathf.Lerp(2.6f, h, S(75f, 150f, shelf));
    }

    static Color FootLook(Vector2 p, float h, float steep)
    {
        float patch = 0.5f + 0.5f * Fbm(p.x / 130f, p.y / 130f), wet = 0.5f + 0.5f * Noise(p.x / 37f, p.y / 37f);
        var wood = Color.Lerp(new Color(0.036f, 0.062f, 0.026f), new Color(0.07f, 0.1f, 0.035f), patch);
        var rock = Color.Lerp(new Color(0.12f, 0.11f, 0.095f), new Color(0.23f, 0.2f, 0.16f), wet);
        var c = Color.Lerp(wood, rock, S(0.95f, 1.5f, steep + 0.4f * patch));
        c = Color.Lerp(c, new Color(0.12f, 0.15f, 0.05f), S(26f, 8f, h) * (1f - S(0.4f, 0.8f, steep)));
        return Color.Lerp(c, new Color(0.3f, 0.265f, 0.2f), S(3.2f, 1f, h) * (1f - S(0.5f, 1f, steep)));
    }

    static object Told(string folder, int n, string name, Vector2 middle, float half, int wide, Func<Vector2, float> high, Func<Vector2, float, float, Color> look)
    {
        float step = 2f * half / (wide - 1);
        var bytes = new byte[wide * wide * 5];
        LowWork.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = new Vector2(-half + i * step, -half + j * step);
                float h = high(p), dx = high(p + new Vector2(step, 0f)) - h, dz = high(p + new Vector2(0f, step)) - h;
                int at = j * wide + i, v = Mathf.Clamp(Mathf.RoundToInt((h + 40f) * 16f), 0, 65535);
                bytes[at] = (byte)v;
                bytes[wide * wide + at] = (byte)(v >> 8);
                var c = look(p, h, Mathf.Sqrt(dx * dx + dz * dz) / step);
                for (int k = 0; k < 3; k++) bytes[wide * wide * (2 + k) + at] = (byte)Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(k == 0 ? c.r : k == 1 ? c.g : c.b)) * 255f);
            }
        });
        File.WriteAllBytes(Path.Combine(folder, $"isle-{n}.bin"), bytes);
        Console.WriteLine($"wing: {name}: {2f * half:0} m across, a corner each {step:0.0} m");
        return new { name, x = middle.x, z = middle.y, half, wide, step };
    }

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args[0];
        Directory.CreateDirectory(folder);
        var all = new List<object> { Told(folder, 0, "the foot", Middle, 2900f, 400, p => Foot(p + Middle), (p, h, s) => FootLook(p + Middle, h, s)) };
        foreach (var (biome, seed, scale, x, z, _) in Isles)
        {
            var kind = Biomes.All.First(b => b.id == biome);
            var shape = IslandMaker.Fitted(IslandRecipe.Of(kind, seed, scale), out _);
            float half = shape.recipe.radius * shape.recipe.stretch * 1.25f + 60f;
            int wide = all.Count == 1 ? 256 : 160;
            all.Add(Told(folder, all.Count, $"{kind.id} {seed}", new Vector2(x, z), half, wide, shape.Height, (p, h, _) =>
            {
                var c = kind.Look(shape.GroundAt(p, 2f * half / wide)).colour;
                return new Color(Mathf.Pow(c.r, 2.2f), Mathf.Pow(c.g, 2.2f), Mathf.Pow(c.b, 2.2f));
            }));
        }
        File.WriteAllText(Path.Combine(folder, "isles.json"), JsonSerializer.Serialize(new { isles = all, bay = new[] { Bay.x, Bay.y } }));
        return 0;
    }
}
