// What lights a surface at one moment (#1136): the sun's colour and way, and the light from everywhere else as a function of the way a surface faces, both in the unit in which a white surface lit by them shines at 1. Game is the game's own: the sky's cube drawn by the sky bench, projected as SkyAmbient.compute does (Below, Kept), and the sun as Sky.cs sets it. Air is the same air by its own sums with nothing brightened or deepened. Photo is a measured sky, a Poly Haven HDRI with its sun not clipped. In all three what is under the horizon counts at SkyAmbient's Below of the sky just over it, so only the sun and the sky differ.
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public sealed class Light
{
    public const float Below = 0.15f, SunIntensity = 1.25f;
    static readonly Vector3 SunBase = V(new Color(1f, 0.95f, 0.86f).linear);

    public string name;
    public float hour, adapt = 1f, kept = 1f;
    public Vector3 way, sun;
    public Func<Vector3, Vector3> shade;

    public float High => Mathf.Asin(Mathf.Clamp(way.y, -1f, 1f)) * Mathf.Rad2Deg;

    public Vector3 On(Vector3 normal, bool sunlit = true) => shade(normal) + (sunlit ? sun * Mathf.Max(0f, Vector3.Dot(normal, way)) : Vector3.zero);

    public Light With(string named, float sunBy, float shadeBy)
    {
        var was = shade;
        return new Light { name = named, hour = hour, adapt = adapt, kept = kept, way = way, sun = sun * sunBy, shade = n => was(n) * shadeBy };
    }

    static Vector3 V(Color c) => new(c.r, c.g, c.b);

    public static float Lum(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    public static Vector3 Times(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);

    static readonly Vector3[] Forward = { new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1) };
    static readonly Vector3[] Right = { new(0, 0, -1), new(0, 0, 1), new(1, 0, 0), new(1, 0, 0), new(1, 0, 0), new(-1, 0, 0) };
    static readonly float[] Basis2 = { 0.2820f, 0.3256f, 0.3256f, 0.3256f, 0.2730f, 0.2730f, 0.0788f, 0.2730f, 0.1365f };

    static float[] Basis(Vector3 d) => new[]
    {
        0.282095f, 0.488603f * d.y, 0.488603f * d.z, 0.488603f * d.x, 1.092548f * d.x * d.y, 1.092548f * d.y * d.z,
        0.315392f * (3f * d.z * d.z - 1f), 1.092548f * d.x * d.z, 0.546274f * (d.x * d.x - d.y * d.y),
    };

    static float[] Shown(Vector3 d) => new[] { 1f, d.y, d.z, d.x, d.x * d.y, d.y * d.z, 3f * d.z * d.z - 1f, d.x * d.z, d.x * d.x - d.y * d.y };

    public static Light Game(string folder)
    {
        using var made = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "made.json")));
        var r = made.RootElement;
        var to = r.GetProperty("sun");
        var l = new Light
        {
            name = r.GetProperty("look").GetString(),
            hour = r.GetProperty("hour").GetSingle(),
            adapt = r.GetProperty("adapt").GetSingle(),
            way = new Vector3(to[0].GetSingle(), to[1].GetSingle(), to[2].GetSingle()),
        };
        int side = r.GetProperty("side").GetInt32();
        var px = new float[6][];
        for (int f = 0; f < 6; f++)
        {
            var bytes = File.ReadAllBytes(Path.Combine(folder, $"face{f}.f32"));
            px[f] = new float[bytes.Length / 4];
            Buffer.BlockCopy(bytes, 0, px[f], 0, bytes.Length);
        }
        l.shade = Projected(px, side, Below, out l.kept);
        l.sun = Times(Times(SunBase, Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, l.way.y)), Sky.SunWarmth(l.way.y)) * (SunIntensity * l.adapt);
        return l;
    }

    static Func<Vector3, Vector3> Projected(float[][] px, int side, float under, out float kept)
    {
        var sum = new Vector3[9];
        Vector3 below = Vector3.zero;
        float weight = 0f;
        for (int f = 0; f < 6; f++)
        {
            var up = Vector3.Cross(Forward[f], Right[f]);
            for (int y = 0; y < side; y += 2)
                for (int x = 0; x < side; x += 2)
                {
                    float u = (x + 1f) / side * 2f - 1f, v = 1f - (y + 1f) / side * 2f;
                    var d = Forward[f] + Right[f] * u + up * v;
                    float w = 1f / Mathf.Pow(Vector3.Dot(d, d), 1.5f);
                    d = d.normalized;
                    var c = Vector3.zero;
                    foreach (int at in new[] { y * side + x, y * side + x + 1, (y + 1) * side + x, (y + 1) * side + x + 1 })
                        c += new Vector3(px[f][at * 4], px[f][at * 4 + 1], px[f][at * 4 + 2]) * (0.25f * w);
                    if (d.y < 0f)
                    {
                        below += c;
                        c *= under;
                    }
                    var b = Basis(d);
                    for (int k = 0; k < 9; k++) sum[k] += c * b[k];
                    weight += w;
                }
        }
        var whole = sum[0] + below * (0.282095f * (1f - under));
        kept = Lum(whole) / Mathf.Max(Lum(sum[0]), 1e-6f);
        float norm = 4f * Mathf.PI / weight * kept;
        for (int k = 0; k < 9; k++) sum[k] *= norm * Basis2[k];
        return n =>
        {
            var s = Shown(n);
            var got = Vector3.zero;
            for (int k = 0; k < 9; k++) got += sum[k] * s[k];
            return new Vector3(Mathf.Max(0f, got.x), Mathf.Max(0f, got.y), Mathf.Max(0f, got.z));
        };
    }

    public static Vector3 Uniform(bool byTheGame)
    {
        const int side = 16, Rows = 45, Cols = 90;
        var up = new Vector3(0.3f, 0.8f, 0.5f).normalized;
        if (byTheGame) return Projected(Enumerable.Range(0, 6).Select(_ => Enumerable.Repeat(1f, side * side * 4).ToArray()).ToArray(), side, 1f, out _)(up);
        return Gathered(Enumerable.Repeat(Vector3.one, Rows * Cols).ToArray(), Rows, Cols, 1f)(up);
    }

    public static Light Air(Vector3 way, float hour)
    {
        const int Rows = 45, Cols = 90;
        var seen = new Vector3[Rows * Cols];
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++) seen[r * Cols + c] = Atmosphere.Sky(Toward((r + 0.5f) / Rows * 90f, c * 360f / Cols), way);
        return new Light
        {
            name = "our air, straight",
            hour = hour,
            way = way,
            sun = Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, way.y) / Mathf.PI,
            shade = Gathered(seen, Rows, Cols),
        };
    }

    static Vector3 Toward(float high, float bearing)
    {
        float h = high * Mathf.Deg2Rad, b = bearing * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(h) * Mathf.Sin(b), Mathf.Sin(h), Mathf.Cos(h) * Mathf.Cos(b));
    }

    static Func<Vector3, Vector3> Gathered(Vector3[] upper, int rows, int cols, float under = Below)
    {
        var ways = new Vector3[rows * cols * 2];
        var light = new Vector3[rows * cols * 2];
        float cell = Mathf.PI * 0.5f / rows * (2f * Mathf.PI / cols) / Mathf.PI;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                float high = (r + 0.5f) / rows * 90f, w = cell * Mathf.Cos(high * Mathf.Deg2Rad);
                int at = r * cols + c;
                ways[at] = Toward(high, c * 360f / cols);
                light[at] = upper[at] * w;
                ways[at + rows * cols] = Toward(-high, c * 360f / cols);
                light[at + rows * cols] = upper[c] * (under * w);
            }
        return n =>
        {
            var got = Vector3.zero;
            for (int i = 0; i < ways.Length; i++)
            {
                float facing = ways[i].x * n.x + ways[i].y * n.y + ways[i].z * n.z;
                if (facing > 0f) got += light[i] * facing;
            }
            return got;
        };
    }

    public const float DiscWithin = 3f, RingWithin = 6f;

    public static Light Photo(string file)
    {
        var px = Hdr.Read(file, out int w, out int h);
        Vector3 WayOf(int x, int y) => Toward(90f - (y + 0.5f) / h * 180f, (x + 0.5f) / w * 360f);
        int brightest = 0;
        for (int i = 0; i < w * h / 2; i++)
            if (Lum(px[i]) > Lum(px[brightest])) brightest = i;
        float peak = Lum(px[brightest]);
        var way = Vector3.zero;
        for (int y = 0; y < h / 2; y++)
            for (int x = 0; x < w; x++)
                if (Lum(px[y * w + x]) > peak * 0.1f) way += WayOf(x, y) * (Lum(px[y * w + x]) * Mathf.Cos((90f - (y + 0.5f) / h * 180f) * Mathf.Deg2Rad));
        way = way.normalized;
        Vector3 ring = Vector3.zero, disc = Vector3.zero;
        float ringSolid = 0f, discSolid = 0f, cell = Mathf.PI / h * (2f * Mathf.PI / w);
        for (int y = 0; y < h / 2; y++)
            for (int x = 0; x < w; x++)
            {
                float off = Vector3.Angle(WayOf(x, y), way), solid = cell * Mathf.Cos((90f - (y + 0.5f) / h * 180f) * Mathf.Deg2Rad);
                if (off <= DiscWithin)
                {
                    disc += px[y * w + x] * solid;
                    discSolid += solid;
                }
                else if (off <= RingWithin)
                {
                    ring += px[y * w + x] * solid;
                    ringSolid += solid;
                }
            }
        ring /= ringSolid;
        const int Rows = 45, Cols = 90;
        var seen = new Vector3[Rows * Cols];
        var count = new float[Rows * Cols];
        for (int y = 0; y < h / 2; y++)
            for (int x = 0; x < w; x++)
            {
                int r = Mathf.Min(Rows - 1, (int)((90f - (y + 0.5f) / h * 180f) / 90f * Rows)), c = (int)((x + 0.5f) / w * Cols + 0.5f) % Cols;
                seen[r * Cols + c] += Vector3.Angle(WayOf(x, y), way) <= DiscWithin ? ring : px[y * w + x];
                count[r * Cols + c]++;
            }
        for (int i = 0; i < seen.Length; i++) seen[i] /= Mathf.Max(count[i], 1f);
        return new Light { name = Path.GetFileNameWithoutExtension(file).Replace("_puresky", "").Replace("_clear", "").Replace("_1k", ""), way = way, sun = (disc - ring * discSolid) / Mathf.PI, shade = Gathered(seen, Rows, Cols) };
    }
}
