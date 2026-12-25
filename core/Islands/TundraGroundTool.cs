// The tundra ground seen from straight above without the Editor (C143's biome test grounds): its heights lit from the north-west as a hillshade, tinted by its cover, its stones and shrubs as dots, half a metre a pixel; ground-tundra <png> [<folder>] also writes the heights, water and cover at a quarter metre, the far ground at 2 m and the scatter into the folder for the eye-height pictures (tools/measure/city/tundra-eye.py).
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class TundraGroundTool
{
    static readonly (TundraCover cover, float r, float g, float b)[] Tints =
    {
        (TundraCover.Moss, 0.42f, 0.47f, 0.25f),
        (TundraCover.Lichen, 0.66f, 0.64f, 0.5f),
        (TundraCover.Sedge, 0.5f, 0.55f, 0.3f),
        (TundraCover.Shingle, 0.6f, 0.58f, 0.54f),
        (TundraCover.Sand, 0.7f, 0.65f, 0.52f),
        (TundraCover.Earth, 0.45f, 0.36f, 0.27f),
        (TundraCover.Mud, 0.3f, 0.25f, 0.2f),
        (TundraCover.Snow, 0.93f, 0.95f, 0.98f),
        (TundraCover.Water, 0.2f, 0.3f, 0.4f),
    };

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "tundra.png";
        string folder = args.Length > 2 ? args[2] : null;
        var timer = Stopwatch.StartNew();
        const float step = 0.5f;
        int n = (int)(TundraGround.Size / step);
        var (h, water, cover) = Grid(0f, 0f, step, n + 1);
        Console.WriteLine($"heights ready in {timer.Elapsed.TotalSeconds:0.00} s");
        var picture = new Picture(n, n);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                int k = j * (n + 1) + i;
                float y = h[k];
                float dx = (h[k + 1] - y) / step, dz = (h[k + n + 1] - y) / step;
                var normal = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(normal, light)) * 0.85f + 0.15f;
                var t = Tints[cover[k]];
                picture.Set(i, n - 1 - j, t.r * lit, t.g * lit, t.b * lit);
            }
        });
        var scatter = TundraGroundScatter.Make();
        foreach (var s in scatter.stones)
            if (s.size > 0.35f) Dot(picture, s.at.x / step, s.at.z / step, s.size / step * 0.5f, 0.5f, 0.5f, 0.48f, n);
        foreach (var p in scatter.plants)
            if (p.kind == TundraPlantKind.Willow) Dot(picture, p.at.x / step, p.at.z / step, p.wide / step * 0.5f, 0.3f, 0.36f, 0.15f, n);
        picture.Save(into);
        int[] counts = new int[Tints.Length];
        foreach (byte c in cover) counts[c]++;
        var said = new StringBuilder();
        for (int c = 0; c < counts.Length; c++) said.Append($" {Tints[c].cover} {100f * counts[c] / cover.Length:0.0}%");
        Console.WriteLine($"{into}: {n} x {n}, {scatter.stones.Count} stones, {scatter.plants.Count} plants;{said}; {timer.Elapsed.TotalSeconds:0.00} s");
        if (folder != null) Write(folder, scatter);
        Console.WriteLine($"done in {timer.Elapsed.TotalSeconds:0.00} s");
        return 0;
    }

    static void Dot(Picture picture, float cx, float cz, float radius, float r, float g, float b, int n)
    {
        radius = Mathf.Max(radius, 0.6f);
        for (int dz = -(int)radius - 1; dz <= radius + 1; dz++)
            for (int dx = -(int)radius - 1; dx <= radius + 1; dx++)
                if (dx * dx + dz * dz <= radius * radius) picture.Set((int)cx + dx, n - 1 - ((int)cz + dz), r, g, b);
    }

    public static (float[] height, float[] water, byte[] cover) Grid(float x0, float z0, float step, int n)
    {
        var h = new float[n * n];
        var w = new float[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float x = x0 + i * step, z = z0 + j * step;
                var p = TundraGround.Place(x, z);
                float snow = p.water > p.ground - 0.05f || p.zone == TundraZone.Floor ? 0f : TundraGround.SnowDepth(x, z, p);
                h[j * n + i] = p.ground + snow;
                w[j * n + i] = p.water > p.ground ? p.water : float.NaN;
            }
        });
        var cover = new byte[n * n];
        int reach = Mathf.Max(1, Mathf.RoundToInt(3f / step));
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                int il = Math.Max(0, i - 1), ir = Math.Min(n - 1, i + 1), jd = Math.Max(0, j - 1), ju = Math.Min(n - 1, j + 1);
                float dx = (h[j * n + ir] - h[j * n + il]) / ((ir - il) * step), dz = (h[ju * n + i] - h[jd * n + i]) / ((ju - jd) * step);
                int a = Math.Max(0, i - reach), b = Math.Min(n - 1, i + reach), c = Math.Max(0, j - reach), d = Math.Min(n - 1, j + reach);
                float hollow = (h[j * n + a] + h[j * n + b] + h[c * n + i] + h[d * n + i]) * 0.25f - h[k];
                float x = x0 + i * step, z = z0 + j * step;
                cover[k] = (byte)TundraGround.Look(x, z, h[k], Mathf.Sqrt(dx * dx + dz * dz), hollow).Most;
            }
        });
        return (h, w, cover);
    }

    static void Write(string folder, TundraGroundScatter scatter)
    {
        Directory.CreateDirectory(folder);
        void Save(string name, float x0, float step, int n)
        {
            var (h, w, c) = Grid(x0, x0, step, n);
            var bytes = new byte[n * n * 4];
            Buffer.BlockCopy(h, 0, bytes, 0, bytes.Length);
            File.WriteAllBytes(Path.Combine(folder, name + "-height.f32"), bytes);
            Buffer.BlockCopy(w, 0, bytes, 0, bytes.Length);
            File.WriteAllBytes(Path.Combine(folder, name + "-water.f32"), bytes);
            File.WriteAllBytes(Path.Combine(folder, name + "-cover.u8"), c);
            File.WriteAllText(Path.Combine(folder, name + ".txt"), string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}\n", x0, step, n));
        }
        Save("near", 0f, 0.25f, 1601);
        Save("far", -600f, 2f, 801);
        var text = new StringBuilder();
        var ci = CultureInfo.InvariantCulture;
        foreach (var s in scatter.stones) text.AppendLine(string.Format(ci, "stone {0:0.00} {1:0.000} {2:0.00} {3:0.000} {4:0.00} {5:0.0} {6:0.00}", s.at.x, s.at.y, s.at.z, s.size, s.flat, s.tilt, s.tone));
        foreach (var p in scatter.plants) text.AppendLine(string.Format(ci, "{0} {1:0.00} {2:0.000} {3:0.00} {4:0.000} {5:0.000} 0 {6:0.00}", p.kind.ToString().ToLowerInvariant(), p.at.x, p.at.y, p.at.z, p.wide, p.high, p.tone));
        File.WriteAllText(Path.Combine(folder, "scatter.txt"), text.ToString());
    }
}
