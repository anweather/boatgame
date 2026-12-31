// The animals' bodies alone, in seconds, with no driver and no place: `dotnet run --project tools/kit-bench/Bodies -- <out.png> <cell pixels> <columns> "<kind> field=number ...|from,high,metres[,look up[,metres seen]]" ...`, a cell a body in a pose (AshorePose's own fields, or do=Sleep into=6 left=40 for how BeastMoves has it) seen from so many degrees round its nose, so many metres up and so far off; grounds, shadow and light are plain stand-ins. Prints each cell's triangles.
using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class Program
{
    static float N(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static readonly Vector3 sun = new Vector3(-0.42f, 0.8f, 0.35f).normalized;

    public static int Main(string[] args)
    {
        int size = int.Parse(args[1]), columns = int.Parse(args[2]);
        var cells = args.Skip(3).ToArray();
        var pic = new Picture(size * columns, size * ((cells.Length + columns - 1) / columns));
        for (int i = 0; i < cells.Length; i++) Cell(cells[i], pic, i % columns * size, i / columns * size, size);
        pic.Save(args[0]);
        return 0;
    }

    static AshorePose Posed(string words)
    {
        var w = words.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var kind = Enum.Parse<AshoreKind>(w[0]);
        var set = w.Skip(1).Select(x => x.Split('=')).ToDictionary(x => x[0], x => x[1]);
        float Of(string k, float other) => set.Remove(k, out var v) ? N(v) : other;
        object p = new AshorePose { kind = kind, up = Vector3.up, size = 1f, beat = 1f, tint = 0.3f };
        if (set.Remove("do", out var does))
        {
            float into = Of("into", 60f), left = Of("left", 600f), t = Of("t", 100f);
            var stay = new BeastStay { from = t - into, to = t + left, does = Enum.Parse<BeastDoes>(does), path = new[] { Vector3.zero }, along = new[] { 0f } };
            p = BeastMoves.Dressed(kind, new BeastAt { stay = stay, was = stay, next = stay, into = into, left = left }, t, Of("salt", 0.37f), 0.3f, 1f);
        }
        foreach (var (k, v) in set) typeof(AshorePose).GetField(k).SetValue(p, typeof(AshorePose).GetField(k).FieldType == typeof(int) ? (object)(int)N(v) : N(v));
        return (AshorePose)p;
    }

    static void Cell(string cell, Picture pic, int ox, int oy, int size)
    {
        var parts = cell.Split('|');
        var v = parts[1].Split(',').Select(N).ToArray();
        var body = new AshoreBody();
        float turn = v[0] * Mathf.Deg2Rad;
        var eye = new Vector3(Mathf.Sin(turn) * v[2], v[1], Mathf.Cos(turn) * v[2]);
        AshoreShapes.Put(body, Posed(parts[0]), eye);
        Console.WriteLine($"{parts[0]}: {body.Tris}");
        var at = new Vector3(0f, v.Length > 3 ? v[3] : 0.2f, 0f);
        Vector3 ahead = (at - eye).normalized, right = Vector3.Cross(Vector3.up, ahead).normalized, up = Vector3.Cross(ahead, right);
        const int Fine = 3;
        int n = size * Fine;
        float focal = n * 0.5f / Mathf.Tan(Mathf.Atan((v.Length > 4 ? v[4] : 0.78f) / (at - eye).magnitude));
        var depth = new float[n * n];
        var colour = new Color[n * n];
        var shade = Shadow(body);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var ray = ahead + right * ((x + 0.5f - n * 0.5f) / focal) - up * ((y + 0.5f - n * 0.5f) / focal);
                depth[y * n + x] = float.MaxValue;
                var c = new Color(0.45f, 0.6f, 0.75f);
                if (ray.y < 0f)
                {
                    var g = eye - ray * (eye.y / ray.y);
                    depth[y * n + x] = eye.y / -ray.y;
                    float plank = Mathf.Repeat(g.z * 3f, 1f) < 0.05f ? 0.6f : 1f;
                    c = new Color(0.36f, 0.29f, 0.21f) * (plank * (shade(g) ? 0.42f : 1f));
                }
                colour[y * n + x] = c;
            }
        for (int i = 0; i < body.indices; i += 3) Triangle(body, i, eye, right, up, ahead, focal, n, depth, colour);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float r = 0f, g = 0f, b = 0f;
                for (int k = 0; k < Fine * Fine; k++)
                {
                    var c = colour[(y * Fine + k / Fine) * n + x * Fine + k % Fine];
                    (r, g, b) = (r + c.r, g + c.g, b + c.b);
                }
                float S(float q) => Mathf.Pow(Mathf.Clamp01(q / (Fine * Fine)), 1f / 2.2f);
                pic.Set(ox + x, oy + y, S(r), S(g), S(b));
            }
    }

    static Func<Vector3, bool> Shadow(AshoreBody b)
    {
        const int M = 260;
        const float Wide = 2.6f;
        var dark = new bool[M * M];
        for (int i = 0; i < b.indices; i += 3)
        {
            Vector2 F(int k)
            {
                var p = b.verts[b.tris[i + k]];
                p -= sun * (p.y / sun.y);
                return new Vector2((p.x / Wide + 0.5f) * M, (p.z / Wide + 0.5f) * M);
            }
            Fill(F(0), F(1), F(2), M, (x, y, _, _, _) => dark[y * M + x] = true);
        }
        return g =>
        {
            int x = (int)((g.x / Wide + 0.5f) * M), y = (int)((g.z / Wide + 0.5f) * M);
            return x >= 0 && y >= 0 && x < M && y < M && dark[y * M + x];
        };
    }

    static void Fill(Vector2 a, Vector2 b, Vector2 c, int n, Action<int, int, float, float, float> put)
    {
        float Edge(Vector2 p, Vector2 q, float x, float y) => (q.x - p.x) * (y - p.y) - (q.y - p.y) * (x - p.x);
        float area = Edge(a, b, c.x, c.y);
        if (Mathf.Abs(area) < 1e-6f) return;
        int x0 = Mathf.Max(0, (int)Mathf.Min(a.x, Mathf.Min(b.x, c.x))), x1 = Mathf.Min(n - 1, (int)Mathf.Max(a.x, Mathf.Max(b.x, c.x)) + 1);
        int y0 = Mathf.Max(0, (int)Mathf.Min(a.y, Mathf.Min(b.y, c.y))), y1 = Mathf.Min(n - 1, (int)Mathf.Max(a.y, Mathf.Max(b.y, c.y)) + 1);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float u = Edge(b, c, x + 0.5f, y + 0.5f) / area, v = Edge(c, a, x + 0.5f, y + 0.5f) / area, w = 1f - u - v;
                if (u >= 0f && v >= 0f && w >= 0f) put(x, y, u, v, w);
            }
    }

    static void Triangle(AshoreBody b, int i, Vector3 eye, Vector3 right, Vector3 up, Vector3 ahead, float focal, int n, float[] depth, Color[] colour)
    {
        int[] t = { b.tris[i], b.tris[i + 1], b.tris[i + 2] };
        var z = t.Select(k => Vector3.Dot(b.verts[k] - eye, ahead)).ToArray();
        if (z.Any(q => q < 0.05f)) return;
        var s = t.Select((k, j) => new Vector2(n * 0.5f + Vector3.Dot(b.verts[k] - eye, right) / z[j] * focal, n * 0.5f - Vector3.Dot(b.verts[k] - eye, up) / z[j] * focal)).ToArray();
        Fill(s[0], s[1], s[2], n, (x, y, u, v, w) =>
        {
            float far = 1f / (u / z[0] + v / z[1] + w / z[2]);
            if (far >= depth[y * n + x]) return;
            depth[y * n + x] = far;
            var normal = (b.normals[t[0]] * u + b.normals[t[1]] * v + b.normals[t[2]] * w).normalized;
            Color p = b.colours[t[0]], q = b.colours[t[1]], o = b.colours[t[2]], c = new(p.r * u + q.r * v + o.r * w, p.g * u + q.g * v + o.g * w, p.b * u + q.b * v + o.b * w);
            float light = 0.95f * Mathf.Max(0f, Vector3.Dot(normal, sun)) + 0.3f + 0.14f * normal.y;
            colour[y * n + x] = new Color(c.r * light, c.g * light, c.b * light * 1.03f);
        });
    }
}

public sealed class YardGround
{
    public const float Hops = 0.6f;

    public System.Collections.Generic.List<Vector2> Way(Vector2 from, Vector2 to, float hops = Hops) => new() { from, to };

    public System.Collections.Generic.List<Vector2> Way(Vector2 from, Vector2 to, float hops, out bool hopsTooHigh)
    {
        hopsTooHigh = false;
        return Way(from, to, hops);
    }

    public bool ThroughAStep(System.Collections.Generic.List<Vector2> line, float most) => false;

    public Vector3 On(Vector2 p) => new(p.x, 0f, p.y);

    public float height(Vector2 p) => 0f;
}
