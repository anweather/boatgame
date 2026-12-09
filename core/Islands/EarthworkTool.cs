// A test ground's earthwork seen from above without the Editor (C144): a window of a ground by its key (TestGrounds), lit from the north-west, in its own cover's colours, with a contour every metre, each pad's outline white and each retaining wall red; and the pads, walls and highest cuts and fills said.
using System;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

public static class EarthworkTool
{
    public static int Run(string[] args)
    {
        if (args.Length > 1 && args[1] == "--time")
        {
            var g = TestGrounds.Of(args[2]);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            float sum = 0f;
            g.Height(1f, 1f);
            Console.WriteLine($"made {watch.ElapsedMilliseconds} ms, size {g.Size}");
            watch.Restart();
            for (int i = 0; i < 200000; i++) sum += g.Height(140f + (i % 400) * 0.5f, 180f + (i / 400) * 0.25f);
            Console.WriteLine($"200k heights {watch.ElapsedMilliseconds} ms");
            watch.Restart();
            for (int i = 0; i < 50000; i++) sum += g.Look(140f + (i % 400) * 0.5f, 180f + (i / 400) * 0.5f, 3f, 0.1f, 0f).earth;
            Console.WriteLine($"50k looks {watch.ElapsedMilliseconds} ms {sum}");
            return 0;
        }
        string key = args.Length > 1 ? args[1] : "valley-earthwork";
        string into = args.Length > 2 ? args[2] : "earthwork.png";
        float F(int i, float d) => args.Length > i ? float.Parse(args[i], CultureInfo.InvariantCulture) : d;
        float x0 = F(3, 100f), z0 = F(4, 200f), x1 = F(5, 300f), z1 = F(6, 330f), step = F(7, 0.25f);
        var ground = TestGrounds.Of(key) ?? throw new ArgumentException($"no ground {key}");
        int w = Mathf.RoundToInt((x1 - x0) / step), h = Mathf.RoundToInt((z1 - z0) / step);
        var heights = new float[(w + 1) * (h + 1)];
        Parallel.For(0, h + 1, j =>
        {
            for (int i = 0; i <= w; i++) heights[j * (w + 1) + i] = ground.Height(x0 + i * step, z0 + j * step);
        });
        var picture = new Picture(w, h);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        var palette = ground.Palette;
        Parallel.For(0, h, j =>
        {
            for (int i = 0; i < w; i++)
            {
                float y = heights[j * (w + 1) + i];
                float dx = (heights[j * (w + 1) + i + 1] - y) / step, dz = (heights[(j + 1) * (w + 1) + i] - y) / step;
                var normal = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(normal, light)) * 0.8f + 0.2f;
                float x = x0 + i * step, z = z0 + j * step;
                var c = y < ground.Water ? new Color(0.25f, 0.35f, 0.55f) : palette.Of(ground.Look(x, z, y, new Vector2(dx, dz).magnitude, 0f));
                bool contour = Mathf.FloorToInt(y) != Mathf.FloorToInt(heights[j * (w + 1) + i + 1]) || Mathf.FloorToInt(y) != Mathf.FloorToInt(heights[(j + 1) * (w + 1) + i]);
                float k = contour ? 0.7f : 1f;
                picture.Set(i, h - 1 - j, c.r * lit * k * 1.6f, c.g * lit * k * 1.6f, c.b * lit * k * 1.6f);
            }
        });
        if (ground is WorkedGround worked)
        {
            var works = worked.Works;
            void Line(Vector2 a, Vector2 b, float r, float g, float bl)
            {
                int n = Mathf.CeilToInt(Vector2.Distance(a, b) / (step * 0.5f)) + 1;
                for (int s = 0; s <= n; s++)
                {
                    var p = Vector2.Lerp(a, b, s / (float)n);
                    int i = Mathf.RoundToInt((p.x - x0) / step), j = Mathf.RoundToInt((p.y - z0) / step);
                    if (i >= 0 && i < w && j >= 0 && j < h) picture.Set(i, h - 1 - j, r, g, bl);
                }
            }
            float mostCut = 0f, mostFill = 0f;
            for (int p = 0; p < works.Pads.Count; p++)
            {
                var pad = works.Pads[p];
                for (int c = 0; c < 4; c++) Line(pad.Corner(c), pad.Corner((c + 1) % 4), 1f, 1f, 1f);
                for (float a = -0.5f; a <= 0.5f; a += 0.1f)
                    for (float b = -0.5f; b <= 0.5f; b += 0.1f)
                    {
                        var q = pad.World(new Vector2(a * pad.wide, b * pad.deep));
                        float before = works.Before(p, q.x, q.y);
                        mostCut = Mathf.Max(mostCut, before - pad.floor);
                        mostFill = Mathf.Max(mostFill, pad.floor - before);
                    }
                Console.WriteLine($"pad {p}: at {pad.centre.x:0.0},{pad.centre.y:0.0} {pad.wide:0.0} x {pad.deep:0.0} turned {pad.turn:0}, floor {pad.floor:0.00} m");
            }
            float wallMetres = 0f;
            foreach (var wall in works.walls)
            {
                Line(wall.from, wall.to, 1f, 0.1f, 0.1f);
                Line(wall.from + wall.outward * GroundWorks.WallThick, wall.to + wall.outward * GroundWorks.WallThick, 1f, 0.1f, 0.1f);
                wallMetres += wall.Length;
                Console.WriteLine($"wall of pad {wall.pad}: {wall.Length:0.0} m, up to {wall.Highest:0.00} m high, from {wall.from.x:0.0},{wall.from.y:0.0} to {wall.to.x:0.0},{wall.to.y:0.0} out {wall.outward.x:0.00},{wall.outward.y:0.00}");
            }
            Console.WriteLine($"{works.Pads.Count} pads, {works.walls.Count} walls ({wallMetres:0} m), the deepest cut {mostCut:0.00} m, the deepest fill {mostFill:0.00} m");
        }
        picture.Save(into);
        Console.WriteLine($"{into}: {w} x {h}");
        return 0;
    }
}
