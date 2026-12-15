// The fire baker (X37): bakes each fire recipe into its flipbook sheets for Unity, and pictures them coloured by a blackbody ramp onto black, with each frame for a film.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEngine;

static class Program
{
    static int Main(string[] args)
    {
        string sheets = null, preview = null;
        int grid = 0;
        var names = new List<string>();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--sheets") sheets = args[++i];
            else if (args[i] == "--preview") preview = args[++i];
            else if (args[i] == "--grid") grid = int.Parse(args[++i]);
            else names.Add(args[i]);
        }
        if (sheets == null && preview == null)
        {
            Console.Error.WriteLine("firebake [torch|bonfire|meadow|ship ...] [--sheets <folder>] [--preview <folder>] [--grid <n>]");
            return 2;
        }
        var recipes = FireRecipe.All().Where(r => names.Count == 0 || names.Contains(r.Name)).ToList();
        foreach (var recipe in recipes)
        {
            var r = grid > 0 ? recipe.Sized(grid, recipe.Frames, recipe.BlendFrames) : recipe;
            var frames = FireFrames.Bake(r);
            var sheet = FireSheet.Of(frames);
            float seam = frames.Difference(frames.Count - 1, 0), step = frames.MeanStep();
            Console.WriteLine($"{r.Name}: {sheet.Size} px, {frames.Count} frames of {r.Grid}, loop {r.LoopSeconds} s, seam {seam:0.0000} against a step's {step:0.0000}, heat top {Top(frames.Heat):0.00}, soot top {Top(frames.Soot):0.00}");
            if (sheets != null)
            {
                Directory.CreateDirectory(sheets);
                Png.Save(Path.Combine(sheets, $"Fire {r.Name}.png"), sheet.Size, sheet.Size, sheet.Fire);
                Png.Save(Path.Combine(sheets, $"Fire {r.Name} motion.png"), sheet.Size, sheet.Size, sheet.Motion);
            }
            if (preview != null) Picture(preview, r, frames, sheet);
        }
        return 0;
    }

    static float Top(float[][] fields) => fields.Max(f => f.Max());

    static void Picture(string folder, FireRecipe r, FireFrames frames, FireSheet sheet)
    {
        Directory.CreateDirectory(folder);
        int half = sheet.Size / 2, n = frames.Size, big = half / 2;
        int width = half + half, height = half;
        var rgb = new byte[width * height * 3];
        for (int y = 0; y < half; y++)
            for (int x = 0; x < half; x++)
            {
                int f = (y * 2 / n) * sheet.Columns + x * 2 / n;
                int fx = x * 2 % n, fy = n - 1 - y * 2 % n;
                Put(rgb, width, x, y, Colour(frames, f, fy * n + fx));
            }
        int[] shown = { 0, frames.Count / 4, frames.Count / 2, frames.Count * 3 / 4 };
        for (int k = 0; k < 4; k++)
            for (int y = 0; y < big; y++)
                for (int x = 0; x < big; x++)
                {
                    int fx = x * n / big, fy = n - 1 - y * n / big;
                    Put(rgb, width, half + k % 2 * big + x, k / 2 * big + y, Colour(frames, shown[k], fy * n + fx));
                }
        Png.Save(Path.Combine(folder, $"preview-{r.Name}.png"), width, height, rgb);

        string film = Path.Combine(folder, "film", r.Name);
        Directory.CreateDirectory(film);
        var one = new byte[n * n * 3];
        for (int f = 0; f < frames.Count; f++)
        {
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++) Put(one, n, x, y, Colour(frames, f, (n - 1 - y) * n + x));
            Png.Save(Path.Combine(film, $"{f:000}.png"), n, n, one);
        }
    }

    static void Put(byte[] rgb, int width, int x, int y, Color c)
    {
        int p = (y * width + x) * 3;
        rgb[p] = FireSheet.Byte(c.r);
        rgb[p + 1] = FireSheet.Byte(c.g);
        rgb[p + 2] = FireSheet.Byte(c.b);
    }

    static Color Colour(FireFrames frames, int f, int i)
    {
        float heat = frames.Heat[f][i], soot = frames.Soot[f][i];
        var hot = Blackbody(900f + 2100f * heat);
        float glow = heat * heat * heat * 14f;
        float r = 1f - Mathf.Exp(-hot.r * glow), g = 1f - Mathf.Exp(-hot.g * glow), b = 1f - Mathf.Exp(-hot.b * glow);
        float smoke = soot * 0.12f * (1f - Mathf.Clamp(glow, 0f, 1f));
        return new Color(r + smoke, g + smoke, b + smoke);
    }

    static Color Blackbody(float kelvin)
    {
        float t = kelvin / 100f;
        float g = Mathf.Clamp((99.4708f * Mathf.Log(t) - 161.1196f) / 255f, 0f, 1f);
        float b = t <= 19f ? 0f : Mathf.Clamp((138.5177f * Mathf.Log(t - 10f) - 305.0448f) / 255f, 0f, 1f);
        return new Color(1f, g, b);
    }
}

static class Png
{
    public static void Save(string path, int width, int height, byte[] rgb)
    {
        using var file = File.Create(path);
        file.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var head = new MemoryStream();
        Big(head, width);
        Big(head, height);
        head.Write(new byte[] { 8, 2, 0, 0, 0 });
        Chunk(file, "IHDR", head.ToArray());
        var raw = new MemoryStream();
        using (var z = new ZLibStream(raw, CompressionLevel.SmallestSize, true))
        {
            var line = new byte[width * 3 + 1];
            for (int y = 0; y < height; y++)
            {
                line[0] = 1;
                int row = y * width * 3;
                for (int x = 0; x < width * 3; x++) line[x + 1] = (byte)(rgb[row + x] - (x >= 3 ? rgb[row + x - 3] : 0));
                z.Write(line, 0, line.Length);
            }
        }
        Chunk(file, "IDAT", raw.ToArray());
        Chunk(file, "IEND", new byte[0]);
    }

    static void Big(Stream s, int v)
    {
        s.WriteByte((byte)(v >> 24));
        s.WriteByte((byte)(v >> 16));
        s.WriteByte((byte)(v >> 8));
        s.WriteByte((byte)v);
    }

    static void Chunk(Stream s, string type, byte[] data)
    {
        Big(s, data.Length);
        var body = new byte[4 + data.Length];
        for (int i = 0; i < 4; i++) body[i] = (byte)type[i];
        Array.Copy(data, 0, body, 4, data.Length);
        s.Write(body, 0, body.Length);
        Big(s, (int)Crc(body));
    }

    static uint Crc(byte[] data)
    {
        uint c = 0xFFFFFFFFu;
        foreach (byte b in data)
        {
            c ^= b;
            for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
        }
        return c ^ 0xFFFFFFFFu;
    }
}
