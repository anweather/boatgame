// The test ground seen from straight above without the Editor (C143's overnight rounds): its heights lit from the north-west as a hillshade, tinted by what covers it (its rock grey) and with the water blue, half a metre a pixel, and the time its heights took; testground <png> [folder], where the folder, when given, takes the raw ground a metre a point from 160 m beyond each edge (heights, water, colour) and the scatter for tools/measure/city/ground_eye.py.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class TestGroundTool
{
    const float DumpFrom = -160f, DumpTo = TestGround.Size + 160f, DumpStep = 1f;

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "testground.png";
        string folder = args.Length > 2 ? args[2] : null;
        var timer = Stopwatch.StartNew();
        TestGround.Height(200f, 300f);
        Console.WriteLine($"heights ready in {timer.Elapsed.TotalSeconds:0.00} s");
        const float step = 0.5f;
        int n = (int)(TestGround.Size / step);
        var h = new float[(n + 1) * (n + 1)];
        Parallel.For(0, n + 1, j =>
        {
            for (int i = 0; i <= n; i++) h[j * (n + 1) + i] = TestGround.Height(i * step, j * step);
        });
        var picture = new Picture(n, n);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        float deepest = 0f;
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float y = h[j * (n + 1) + i];
                float dx = (h[j * (n + 1) + i + 1] - y) / step, dz = (h[(j + 1) * (n + 1) + i] - y) / step;
                var normal = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(normal, light)) * 0.85f + 0.15f;
                float cut = TestGround.Gullied(i * step, j * step);
                if (cut < deepest) deepest = cut;
                var c = Above(i * step, j * step, y);
                picture.Set(i, n - 1 - j, c.r * lit, c.g * lit, c.b * lit);
            }
        });
        picture.Save(into);
        Console.WriteLine($"{into}: {n} x {n}, the deepest cut {deepest:0.00} m, {timer.Elapsed.TotalSeconds:0.00} s");
        if (folder != null) Dump(folder);
        return 0;
    }

    static Color Above(float x, float z, float y)
    {
        if (y < TestGround.Water) return new Color(0.25f, 0.35f, 0.55f);
        float rock = TestGround.Rock01(x, z);
        return Color.Lerp(new Color(0.55f, 0.62f, 0.4f), new Color(0.6f, 0.58f, 0.55f), rock);
    }

    static Color Cover(float x, float z, float y)
    {
        if (y < TestGround.Water) return new Color(0.36f, 0.32f, 0.24f);
        var look = TestGround.Look(x, z, y, TestGround.Slope(x, z), TestGround.Hollow(x, z));
        var grass = Color.Lerp(new Color(0.42f, 0.44f, 0.22f), new Color(0.26f, 0.4f, 0.14f), look.lush);
        float r = grass.r * look.Grass + 0.42f * look.earth + 0.38f * look.mud + 0.58f * look.shingle + 0.36f * look.bed;
        float g = grass.g * look.Grass + 0.33f * look.earth + 0.33f * look.mud + 0.56f * look.shingle + 0.32f * look.bed;
        float b = grass.b * look.Grass + 0.24f * look.earth + 0.25f * look.mud + 0.52f * look.shingle + 0.24f * look.bed;
        var c = new Color(r, g, b);
        float rock = TestGround.Rock01(x, z);
        return Color.Lerp(c, new Color(0.5f, 0.49f, 0.46f), rock);
    }

    static void Dump(string folder)
    {
        Directory.CreateDirectory(folder);
        int n = (int)((DumpTo - DumpFrom) / DumpStep) + 1;
        var h = new float[n * n];
        var colour = new Color[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float x = DumpFrom + i * DumpStep, z = DumpFrom + j * DumpStep;
                float y = TestGround.Height(x, z);
                h[j * n + i] = y;
                colour[j * n + i] = Cover(x, z, y);
            }
        });
        using (var w = new BinaryWriter(File.Create(Path.Combine(folder, "ground.bin"))))
        {
            w.Write(n);
            w.Write(DumpFrom);
            w.Write(DumpStep);
            foreach (var v in h) w.Write(v);
            foreach (var v in h) w.Write(v < TestGround.Water ? TestGround.Water : -1000f);
            foreach (var c in colour)
            {
                w.Write((byte)Mathf.Clamp(c.r * 255f, 0f, 255f));
                w.Write((byte)Mathf.Clamp(c.g * 255f, 0f, 255f));
                w.Write((byte)Mathf.Clamp(c.b * 255f, 0f, 255f));
            }
        }
        var scatter = TestGroundScatter.Make();
        var csv = new StringBuilder("kind,x,y,z,size,high,turn,tone,shape\n");
        foreach (var s in scatter.stones)
            csv.Append(string.Format(CultureInfo.InvariantCulture, "{0},{1:0.###},{2:0.###},{3:0.###},{4:0.###},{5:0.###},{6:0.#},{7:0.##},{8}\n", s.size < 0.25f ? 1 : 0, s.at.x, s.at.y, s.at.z, s.size, s.flat, s.turn, s.tone, s.shape));
        foreach (var t in scatter.tufts)
            csv.Append(string.Format(CultureInfo.InvariantCulture, "{0},{1:0.###},{2:0.###},{3:0.###},{4:0.###},{5:0.###},{6:0.#},{7:0.##},{8}\n", t.kind == TestTuftKind.Rush ? 6 : 5, t.at.x, t.at.y, t.at.z, t.wide, t.high, t.turn, t.tone, 0));
        File.WriteAllText(Path.Combine(folder, "things.csv"), csv.ToString());
        Console.WriteLine($"{folder}: {n} x {n} from {DumpFrom} m, {scatter.stones.Count} stones, {scatter.tufts.Count} tufts");
    }
}
