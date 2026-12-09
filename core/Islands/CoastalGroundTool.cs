// The coastal test ground seen from straight above without the Editor (C143's biome grounds): its heights lit from the north-west, coloured by what covers each point, the water blue, its scatter dotted, half a metre a pixel; with --dump <folder> it also writes the heights, the water's surface, the colours and the scatter of a wider square for the eye-height renderer (tools/measure/city/ground_eye.py); ground-coastal <png> [--dump <folder>].
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class CoastalGroundTool
{
    public const float DumpFrom = -200f, DumpTo = 600f, DumpStep = 0.5f;

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "coastal.png";
        string dump = null;
        for (int a = 2; a < args.Length - 1; a++)
            if (args[a] == "--dump") dump = args[a + 1];
        var timer = Stopwatch.StartNew();
        CoastalGround.Height(200f, 300f);
        Console.WriteLine($"heights ready in {timer.Elapsed.TotalSeconds:0.00} s");
        var scatter = CoastalGroundScatter.Make();
        Console.WriteLine($"scatter {scatter.things.Count} things in {timer.Elapsed.TotalSeconds:0.00} s: " + string.Join(", ", Enum.GetNames(typeof(CoastalThingKind)).Select(k => $"{k} {scatter.Count(Enum.Parse<CoastalThingKind>(k))}")));
        Above(into, scatter);
        if (dump != null) Dump(dump, scatter);
        Console.WriteLine($"done in {timer.Elapsed.TotalSeconds:0.00} s");
        return 0;
    }

    static void Above(string into, CoastalGroundScatter scatter)
    {
        const float step = 0.5f;
        int n = (int)(CoastalGround.Size / step);
        var (h, colour) = Grid(0f, n + 1, step);
        var water = Waters(0f, n + 1, step);
        var picture = new Picture(n, n);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                int k = j * (n + 1) + i;
                float dx = (h[k + 1] - h[k]) / step, dz = (h[k + n + 1] - h[k]) / step;
                var normal = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(normal, light)) * 0.8f + 0.25f;
                var c = colour[k];
                float deep = Mathf.Clamp01((water[k] - h[k]) / 3f);
                if (water[k] > h[k]) c = Color.Lerp(new Color(0.3f, 0.45f, 0.5f), new Color(0.1f, 0.2f, 0.32f), deep);
                picture.Set(i, n - 1 - j, c.r * lit, c.g * lit, c.b * lit);
            }
        });
        foreach (var t in scatter.things)
        {
            if (t.kind == CoastalThingKind.Pebble) continue;
            int px = (int)(t.at.x / step), py = n - 1 - (int)(t.at.z / step);
            var c = Dot(t.kind);
            int r = Mathf.Max(0, Mathf.RoundToInt(t.size / step * 0.5f) - 1);
            picture.Dot(px, py, Mathf.Min(r, 5), c.r, c.g, c.b);
        }
        picture.Save(into);
        Console.WriteLine($"{into}: {n} x {n}");
    }

    static float[] Waters(float from, int n, float step)
    {
        var water = new float[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) water[j * n + i] = CoastalGround.At(from + i * step, from + j * step).water;
        });
        return water;
    }

    static (float[] h, Color[] colour) Grid(float from, int n, float step)
    {
        var h = new float[n * n];
        var points = new CoastalPoint[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var p = CoastalGround.At(from + i * step, from + j * step);
                points[j * n + i] = p;
                h[j * n + i] = p.height;
            }
        });
        var colour = new Color[n * n];
        int hollowReach = Mathf.Max(1, Mathf.RoundToInt(5f / step));
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                int l = Math.Max(0, i - 1), r = Math.Min(n - 1, i + 1), d = Math.Max(0, j - 1), u = Math.Min(n - 1, j + 1);
                float dx = (h[j * n + r] - h[j * n + l]) / ((r - l) * step), dz = (h[u * n + i] - h[d * n + i]) / ((u - d) * step);
                float slope = Mathf.Sqrt(dx * dx + dz * dz);
                int hl = Math.Max(0, i - hollowReach), hr = Math.Min(n - 1, i + hollowReach), hd = Math.Max(0, j - hollowReach), hu = Math.Min(n - 1, j + hollowReach);
                float hollow = (h[j * n + hl] + h[j * n + hr] + h[hd * n + i] + h[hu * n + i]) * 0.25f - h[k];
                float x = from + i * step, z = from + j * step;
                colour[k] = Albedo(CoastalGround.Look(x, z, points[k], slope, hollow), x, z, h[k], slope);
            }
        });
        return (h, colour);
    }

    public static Color Albedo(CoastalLook l, float x, float z, float h, float slope)
    {
        float n1 = TestGround.Noise(x / 3f, z / 3f, 901) * 0.5f + 0.5f, n2 = TestGround.Noise(x / 0.8f, z / 0.8f, 902) * 0.5f + 0.5f;
        var grass = Vector3.Lerp(new Vector3(0.47f, 0.49f, 0.26f), new Vector3(0.26f, 0.38f, 0.15f), l.lush);
        float band = Mathf.Lerp(0.6f, 0.5f + 0.5f * Mathf.Sin(h * 2.3f + 1.6f * TestGround.Noise(x / 30f, z / 30f, 903)), Mathf.Clamp01((slope - 1.8f) / 0.8f) * l.rock);
        var rock = Vector3.Lerp(new Vector3(0.42f, 0.4f, 0.37f), new Vector3(0.52f, 0.49f, 0.44f), n1) * (0.8f + 0.25f * band);
        var shingle = Vector3.Lerp(new Vector3(0.5f, 0.48f, 0.45f), new Vector3(0.62f, 0.58f, 0.52f), n2);
        var c = grass * l.grass + new Vector3(0.48f, 0.5f, 0.34f) * l.dune + new Vector3(0.4f, 0.32f, 0.23f) * l.earth + rock * l.rock
            + new Vector3(0.53f, 0.5f, 0.46f) * l.scree + new Vector3(0.83f, 0.75f, 0.58f) * l.sand + shingle * l.shingle
            + new Vector3(0.3f, 0.26f, 0.2f) * l.mud + new Vector3(0.36f, 0.33f, 0.27f) * l.water;
        c = Vector3.Lerp(c, c * 0.62f, l.wet * (l.sand + l.shingle + l.rock + l.mud + l.water));
        c = Vector3.Lerp(c, new Vector3(0.22f, 0.2f, 0.09f), l.weed * 0.8f);
        c *= 0.9f + 0.2f * n1;
        return new Color(c.x, c.y, c.z);
    }

    static Color Dot(CoastalThingKind kind) => kind switch
    {
        CoastalThingKind.Stone => new Color(0.62f, 0.6f, 0.56f),
        CoastalThingKind.Wrack => new Color(0.2f, 0.17f, 0.07f),
        CoastalThingKind.Driftwood => new Color(0.75f, 0.7f, 0.62f),
        CoastalThingKind.Marram => new Color(0.6f, 0.62f, 0.38f),
        CoastalThingKind.Rush => new Color(0.18f, 0.3f, 0.12f),
        CoastalThingKind.Thrift => new Color(0.85f, 0.55f, 0.65f),
        CoastalThingKind.Gorse => new Color(0.2f, 0.27f, 0.08f),
        CoastalThingKind.Thorn => new Color(0.15f, 0.2f, 0.08f),
        _ => new Color(0.32f, 0.4f, 0.18f),
    };

    static void Dump(string folder, CoastalGroundScatter scatter)
    {
        Directory.CreateDirectory(folder);
        int n = (int)((DumpTo - DumpFrom) / DumpStep) + 1;
        var (h, colour) = Grid(DumpFrom, n, DumpStep);
        var water = Waters(DumpFrom, n, DumpStep);
        using (var w = new BinaryWriter(File.Create(Path.Combine(folder, "ground.bin"))))
        {
            w.Write(n);
            w.Write(DumpFrom);
            w.Write(DumpStep);
            foreach (var v in h) w.Write(v);
            foreach (var v in water) w.Write(float.IsNegativeInfinity(v) ? -1000f : v);
            foreach (var c in colour)
            {
                w.Write((byte)Mathf.Clamp(c.r * 255f, 0f, 255f));
                w.Write((byte)Mathf.Clamp(c.g * 255f, 0f, 255f));
                w.Write((byte)Mathf.Clamp(c.b * 255f, 0f, 255f));
            }
        }
        var csv = new StringBuilder("kind,x,y,z,size,high,turn,tone,shape\n");
        foreach (var t in scatter.things)
            csv.Append(string.Format(CultureInfo.InvariantCulture, "{0},{1:0.###},{2:0.###},{3:0.###},{4:0.###},{5:0.###},{6:0.#},{7:0.##},{8}\n", (int)t.kind, t.at.x, t.at.y, t.at.z, t.size, t.high, t.turn, t.tone, t.shape));
        File.WriteAllText(Path.Combine(folder, "things.csv"), csv.ToString());
        Console.WriteLine($"{folder}: {n} x {n} from {DumpFrom} m, {scatter.things.Count} things");
    }
}
