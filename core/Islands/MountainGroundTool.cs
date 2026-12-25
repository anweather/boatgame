// The mountain test ground seen from straight above without the Editor (C143's biome grounds): its heights lit from the north-west, tinted by what covers each point, the trees as dark dots, half a metre a pixel, and the time it took; ground-mountain <png> [folder], where the folder, when given, takes the raw ground a metre a point (heights, water, cover) the ground round it 4 m a point from 480 m beyond each edge, and the scatter for tools/measure/city/mountain-view.py.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class MountainGroundTool
{
    static readonly float[][] Tints =
    {
        new[] { 0.50f, 0.60f, 0.34f },
        new[] { 0.40f, 0.52f, 0.30f },
        new[] { 0.50f, 0.42f, 0.32f },
        new[] { 0.56f, 0.55f, 0.53f },
        new[] { 0.66f, 0.64f, 0.60f },
        new[] { 0.62f, 0.60f, 0.55f },
        new[] { 0.95f, 0.96f, 0.98f },
        new[] { 0.38f, 0.33f, 0.26f },
        new[] { 0.22f, 0.32f, 0.42f },
    };

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "mountain.png";
        string folder = args.Length > 2 ? args[2] : null;
        var timer = Stopwatch.StartNew();
        MountainGround.Height(300f, 300f);
        Console.WriteLine($"heights ready in {timer.Elapsed.TotalSeconds:0.00} s");
        int w = MountainGround.Wide;
        var h = new float[w * w];
        var water = new float[w * w];
        var cover = new byte[w * w];
        Parallel.For(0, w, j =>
        {
            for (int i = 0; i < w; i++)
            {
                int k = j * w + i;
                h[k] = MountainGround.Height(i, j);
                water[k] = MountainGround.WaterAt(i, j);
                cover[k] = (byte)MountainGround.Cover(i, j);
            }
        });
        Console.WriteLine($"cover ready in {timer.Elapsed.TotalSeconds:0.00} s");
        var scatter = MountainGroundScatter.Make();
        Console.WriteLine($"scatter ready in {timer.Elapsed.TotalSeconds:0.00} s: {scatter.stones.Count} stones, {scatter.tufts.Count} tufts, {scatter.trees.Count} trees");

        const float step = 0.5f;
        int n = (int)(MountainGround.Size / step);
        var picture = new Picture(n, n);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float x = i * step, z = j * step;
                float y = MountainGround.Height(x, z);
                float dx = (MountainGround.Height(x + step, z) - y) / step, dz = (MountainGround.Height(x, z + step) - y) / step;
                var normal = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(normal, light)) * 0.85f + 0.15f;
                int c = cover[Mathf.Min(w - 1, Mathf.RoundToInt(z)) * w + Mathf.Min(w - 1, Mathf.RoundToInt(x))];
                var t = Tints[c];
                if (c == (int)MountainCover.Water) lit = 0.8f + 0.2f * lit;
                picture.Set(i, n - 1 - j, t[0] * lit, t[1] * lit, t[2] * lit);
            }
        });
        foreach (var tree in scatter.trees)
        {
            int r = Mathf.Max(1, Mathf.RoundToInt(tree.crown / step * 0.8f));
            float shade = tree.kind == MountainTreeKind.Krummholz ? 0.16f : 0.1f;
            picture.Dot(Mathf.RoundToInt(tree.at.x / step), n - 1 - Mathf.RoundToInt(tree.at.z / step), r, shade, shade + 0.1f, shade + 0.04f);
        }
        picture.Save(into);
        Console.WriteLine($"{into}: {n} x {n}, {timer.Elapsed.TotalSeconds:0.00} s");
        if (folder == null) return 0;
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(Path.Combine(folder, "height.f32"), Bytes(h));
        File.WriteAllBytes(Path.Combine(folder, "water.f32"), Bytes(water));
        File.WriteAllBytes(Path.Combine(folder, "cover.u8"), cover);
        const int far = 401;
        var around = new float[far * far];
        Parallel.For(0, far, j =>
        {
            for (int i = 0; i < far; i++) around[j * far + i] = MountainGround.Height(-480f + i * 4f, -480f + j * 4f);
        });
        File.WriteAllBytes(Path.Combine(folder, "around.f32"), Bytes(around));
        var csv = new StringBuilder();
        var inv = CultureInfo.InvariantCulture;
        foreach (var s in scatter.stones) csv.AppendLine(string.Format(inv, "stone,{0:0.00},{1:0.00},{2:0.00},{3:0.00},{4:0.00},{5:0.00}", s.at.x, s.at.y, s.at.z, s.size, s.flat, s.tone));
        foreach (var t in scatter.tufts) csv.AppendLine(string.Format(inv, "tuft{6},{0:0.00},{1:0.00},{2:0.00},{3:0.00},{4:0.00},{5:0.00}", t.at.x, t.at.y, t.at.z, t.wide, t.high, t.tone, (int)t.kind));
        foreach (var t in scatter.trees) csv.AppendLine(string.Format(inv, "tree{6},{0:0.00},{1:0.00},{2:0.00},{3:0.00},{4:0.00},{5:0.00}", t.at.x, t.at.y, t.at.z, t.high, t.crown, t.tone, (int)t.kind));
        File.WriteAllText(Path.Combine(folder, "scatter.csv"), csv.ToString());
        Console.WriteLine($"{folder}: {w} x {w} a metre a point, scatter.csv");
        return 0;
    }

    static byte[] Bytes(float[] f)
    {
        var b = new byte[f.Length * 4];
        Buffer.BlockCopy(f, 0, b, 0, b.Length);
        return b;
    }
}
