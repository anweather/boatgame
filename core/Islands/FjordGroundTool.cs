// The fjord test ground seen from straight above without the Editor (C143's biome grounds): its heights lit from the north-west as a hillshade, tinted by what covers it, two metres a pixel; with a second path, its heights, covers and scatter as raw numbers for tools/measure/city/fjord-view.py; ground-fjord <png> [raw].
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class FjordGroundTool
{
    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "fjord.png";
        var timer = Stopwatch.StartNew();
        FjordGround.Height(400f, 400f);
        Console.WriteLine($"heights ready in {timer.Elapsed.TotalSeconds:0.00} s");
        foreach (var c in FjordGround.Cones) Console.WriteLine($"cone at {c.apex.x:0},{c.apex.y:0}, its top {c.top:0} m, its toe {c.toe:0} m out, its couloir {c.couloir.Length * 3} m from {c.couloir[0].x:0},{c.couloir[0].y:0}");
        Console.WriteLine($"the fall from {FjordGround.FallTop.x:0},{FjordGround.FallTop.y:0} at {FjordGround.Height(FjordGround.FallTop.x, FjordGround.FallTop.y):0} m to {FjordGround.FallFoot.x:0},{FjordGround.FallFoot.y:0} at {FjordGround.FanTop:0} m");
        var site = FjordGround.Site;
        Console.WriteLine($"the site at {site.x:0},{site.y:0}: {FjordGround.Height(site.x, site.y):0.00} m");
        const float step = 2f;
        int n = (int)(FjordGround.Size / step);
        var picture = new Picture(n, n);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float x = (i + 0.5f) * step, z = (j + 0.5f) * step;
                float y = FjordGround.Height(x, z);
                float dx = (FjordGround.Height(x + 1f, z) - FjordGround.Height(x - 1f, z)) / 2f, dz = (FjordGround.Height(x, z + 1f) - FjordGround.Height(x, z - 1f)) / 2f;
                var normal = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(normal, light)) * 0.8f + 0.2f;
                var c = Tint(FjordGround.Cover(x, z));
                if (y < FjordGround.Water)
                {
                    float deep = Mathf.Clamp01(-y / 30f);
                    c = Color.Lerp(new Color(0.35f, 0.5f, 0.55f), new Color(0.08f, 0.16f, 0.25f), deep);
                    lit = 0.6f + 0.4f * lit;
                }
                picture.Set(i, n - 1 - j, c.r * lit, c.g * lit, c.b * lit);
            }
        });
        picture.Save(into);
        Console.WriteLine($"{into}: {n} x {n}, {timer.Elapsed.TotalSeconds:0.00} s");
        if (args.Length > 2) Raw(args[2]);
        Console.WriteLine($"done in {timer.Elapsed.TotalSeconds:0.00} s");
        return 0;
    }

    public static Color Tint(FjordCover cover) => cover switch
    {
        FjordCover.Water => new Color(0.2f, 0.32f, 0.42f),
        FjordCover.Mud => new Color(0.36f, 0.32f, 0.26f),
        FjordCover.Sand => new Color(0.72f, 0.66f, 0.5f),
        FjordCover.Shingle => new Color(0.58f, 0.56f, 0.52f),
        FjordCover.Grass => new Color(0.47f, 0.58f, 0.3f),
        FjordCover.Heather => new Color(0.42f, 0.36f, 0.3f),
        FjordCover.Moss => new Color(0.36f, 0.48f, 0.24f),
        FjordCover.Scree => new Color(0.62f, 0.6f, 0.57f),
        FjordCover.Rock => new Color(0.46f, 0.46f, 0.47f),
        FjordCover.Slab => new Color(0.56f, 0.55f, 0.53f),
        _ => new Color(0.93f, 0.95f, 0.98f),
    };

    static void Raw(string path)
    {
        const float from = -1200f, step = 1f;
        const int n = 3201;
        var h = new float[n * n];
        var c = new byte[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float x = from + i * step, z = from + j * step;
                h[j * n + i] = FjordGround.Height(x, z);
                c[j * n + i] = (byte)FjordGround.Cover(x, z);
            }
        });
        var scatter = FjordGroundScatter.Make();
        using var w = new BinaryWriter(File.Create(path));
        w.Write(n);
        w.Write(from);
        w.Write(step);
        foreach (var v in h) w.Write(v);
        w.Write(c);
        w.Write(scatter.trees.Count);
        foreach (var t in scatter.trees)
        {
            w.Write(t.at.x);
            w.Write(t.at.y);
            w.Write(t.at.z);
            w.Write(t.high);
            w.Write(t.crown);
            w.Write(t.tone);
        }
        w.Write(scatter.stones.Count);
        foreach (var s in scatter.stones)
        {
            w.Write(s.at.x);
            w.Write(s.at.y);
            w.Write(s.at.z);
            w.Write(s.size);
            w.Write(s.flat);
            w.Write(s.tone);
        }
        w.Write(scatter.plants.Count);
        foreach (var p in scatter.plants)
        {
            w.Write(p.at.x);
            w.Write(p.at.y);
            w.Write(p.at.z);
            w.Write(p.wide);
            w.Write(p.high);
            w.Write((float)p.kind);
        }
        var fall = FjordGround.FallLine;
        w.Write(fall.Length);
        foreach (var f in fall)
        {
            w.Write(f.x);
            w.Write(FjordGround.Height(f.x, f.y));
            w.Write(f.y);
            w.Write(0f);
            w.Write(0f);
            w.Write(0f);
        }
        Console.WriteLine($"{path}: {n} x {n} from {from} m, {scatter.trees.Count} trees, {scatter.stones.Count} stones, {scatter.plants.Count} plants");
    }
}
