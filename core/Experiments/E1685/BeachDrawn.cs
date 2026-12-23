// The trial beach as the sea bench draws it for one eye (#1685, tools/sea-bench --land): the ground fine near the eye and coarser out, palms and bushes behind the sand, its colours and covers as two pictures, the sea's bed and shore way by the game's own ShoreField with the rip's strength in the way's unread fourth number, and where the gap lies across the picture. The game's own ground shading is not here: land.hlsl stands in.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public sealed class BeachDrawn
{
    public static readonly Vector2 Centre = new(30000f, 9000f);
    const int Mips = 5;

    readonly RipBeach beach;
    readonly float outside;
    readonly bool rip;
    readonly Vector2 flat;
    readonly float eye, yaw, pitch;
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();

    public BeachDrawn(RipBeach beach, string from, float sea, bool rip, float face)
    {
        this.beach = beach;
        this.rip = rip;
        outside = Mathf.Max(sea * Surf.BreakDepthPerHeight / RipBeach.Slope, RipBeach.BarOut + 6f);
        (float inland, float up, float back) = from switch
        {
            "sand" => (9f, 1.6f, 0f),
            "rise" => (63f, 15f, 0f),
            "raft" => (-outside - 60f, 2f, 180f),
            _ => throw new ArgumentException($"no eye {from}: sand, rise or raft"),
        };
        flat = RipBeach.World(0f, inland);
        eye = from == "sand" ? up + beach.Height(new Vector2(0f, inland)) : up;
        yaw = RipBeach.Facing + 180f + back + face;
        pitch = from == "rise" ? -8f : -2f;
        Grounds();
        Grows();
    }

    public float Rip(Vector2 local)
    {
        if (!rip || !beach.gap) return 0f;
        float off = beach.Edge(local.x) - local.y, past = Mathf.Max(0f, off - outside);
        float half = beach.width * 0.5f + 0.35f * past, across = Mathf.Abs(local.x - beach.at) / half;
        return Shaping.Between(6f, 22f, off) * Shaping.Between(50f, 10f, past) * Shaping.Between(1.15f, 0.75f, across);
    }

    int Vertex(Vector3 p, Vector3 n, float a, float kind)
    {
        vertices.AddRange(new[] { p.x + Centre.x, p.y, p.z + Centre.y, n.x, n.y, n.z, a, kind });
        return vertices.Count / 8 - 1;
    }

    void Face(int a, int b, int c) => triangles.AddRange(new[] { (uint)a, (uint)b, (uint)c });

    float High(Vector2 p)
    {
        var local = RipBeach.Local(p);
        float h = beach.Height(local);
        return h > 0.4f ? h + 0.05f * Shaping.Rough(p, 1.7f, 2, 503) + 0.04f * Shaping.Rough(p, 6f, 1, 504) : h;
    }

    void Grounds()
    {
        foreach (var (from, to, step, under) in new[] { (0f, 16f, 0.25f, 0f), (15.5f, 90f, 0.75f, 0.02f), (89f, 1500f, 3f, 0.06f) })
        {
            float most = RipBeach.HalfSide - 12f;
            int i0 = Mathf.CeilToInt(Mathf.Max(-most, flat.x - to) / step), i1 = Mathf.FloorToInt(Mathf.Min(most, flat.x + to) / step), j0 = Mathf.CeilToInt(Mathf.Max(-most, flat.y - to) / step), j1 = Mathf.FloorToInt(Mathf.Min(most, flat.y + to) / step);
            int wide = i1 - i0 + 1, deep = j1 - j0 + 1;
            var h = new float[wide * deep];
            Parallel.For(0, deep, j =>
            {
                for (int i = 0; i < wide; i++) h[j * wide + i] = High(new Vector2((i0 + i) * step, (j0 + j) * step)) - under;
            });
            var index = new int[wide * deep];
            Array.Fill(index, -1);
            int At(int i, int j)
            {
                int k = j * wide + i;
                if (index[k] >= 0) return index[k];
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, wide - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, deep - 1);
                var n = new Vector3(-(h[j * wide + r] - h[j * wide + l]) / ((r - l) * step), 1f, -(h[u * wide + i] - h[d * wide + i]) / ((u - d) * step)).normalized;
                return index[k] = Vertex(new Vector3((i0 + i) * step, h[k], (j0 + j) * step), n, 0f, LandDrawn.Ground);
            }
            for (int j = 0; j < deep - 1; j++)
                for (int i = 0; i < wide - 1; i++)
                {
                    float off = (new Vector2((i0 + i + 0.5f) * step, (j0 + j + 0.5f) * step) - flat).magnitude;
                    if (off < from || off > to || h[j * wide + i] < -18f) continue;
                    int a = At(i, j), b = At(i + 1, j), c = At(i, j + 1), d = At(i + 1, j + 1);
                    Face(a, c, b);
                    Face(b, c, d);
                }
        }
    }

    void Grows()
    {
        for (int k = 0; k < 420; k++)
        {
            float along = (Shaping.Unit(k, 1, 901) - 0.5f) * 640f, inland = 25f + 90f * Shaping.Unit(k, 2, 902);
            var p = RipBeach.World(along, inland + beach.Edge(along));
            if ((p - flat).magnitude < 26f || eye > 10f && inland > 50f && Mathf.Abs(along) < 90f) continue;
            bool palm = Shaping.Unit(k, 3, 903) < 0.45f;
            var plant = palm ? Plant.Palm : Plant.Bush;
            float high = palm ? 7f + 5f * Shaping.Unit(k, 4, 904) : 0.8f + 1.3f * Shaping.Unit(k, 4, 904), tone = 0.8f + 0.4f * Shaping.Unit(k, 5, 905);
            Put(Shapes.Of(plant, k % (palm ? 3 : 2), (p - flat).magnitude < 90f ? 0 : 1), new Vector3(p.x, High(p) - 0.1f, p.y), high, 6.283f * Shaping.Unit(k, 6, 906), palm ? new Color(tone, tone, tone) : new Color(0.62f * tone, 0.68f * tone, 0.7f * tone));
        }
    }

    void Put(Solid s, Vector3 foot, float high, float turn, Color tint)
    {
        static int Byte(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        float c = Mathf.Cos(turn), n = Mathf.Sin(turn);
        int first = vertices.Count / 8;
        for (int k = 0; k < s.at.Length; k++)
        {
            Vector3 v = s.at[k] * high, m = s.normal[k];
            var col = s.colour[k];
            Vertex(foot + new Vector3(v.x * c + v.z * n, v.y, v.z * c - v.x * n), new Vector3(m.x * c + m.z * n, m.y, m.z * c - m.x * n), Byte(col.r * tint.r) * 65536 + Byte(col.g * tint.g) * 256 + Byte(col.b * tint.b), s.leaf[k] ? LandDrawn.Leaf : LandDrawn.Plain);
        }
        foreach (int t in s.tris) triangles.Add((uint)(first + t));
    }

    (float from, float to) Across()
    {
        float Tangent(float along)
        {
            var to = RipBeach.World(along, beach.Edge(along) - RipBeach.BarOut) - flat;
            float a = Mathf.Atan2(to.x, to.y) - yaw * Mathf.Deg2Rad;
            return Mathf.Cos(a) > 0.05f ? Mathf.Tan(a) : Mathf.Sin(a) > 0f ? 99f : -99f;
        }
        float a = Tangent(beach.at - beach.width * 0.5f), b = Tangent(beach.at + beach.width * 0.5f);
        return (Mathf.Min(a, b), Mathf.Max(a, b));
    }

    public void Write(string folder)
    {
        Directory.CreateDirectory(folder);
        Raw(folder, "land-vertices.bin", vertices.ToArray());
        var bytes = new byte[triangles.Count * 4];
        Buffer.BlockCopy(triangles.ToArray(), 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), bytes);
        Pictures(folder);
        var (cells, ways) = ShoreField.Make(beach.Grid(), RipBeach.Cells, RipBeach.Cell, false);
        for (int k = 0; k < ways.Length; k++) ways[k].w = Rip(RipBeach.Local(RipBeach.Middle(k % RipBeach.Cells, k / RipBeach.Cells)));
        Raw(folder, "bed.f32", Laid(cells));
        Raw(folder, "ways.f32", Laid(ways));
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        var (from, to) = Across();
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {triangles.Count}, \"cells\": {RipBeach.Cells}, \"mips\": {Mips}, \"bed\": {RipBeach.Cells},\n  \"corner\": [{N(Centre.x - RipBeach.HalfSide)}, {N(Centre.y - RipBeach.HalfSide)}], \"side\": {N(2f * RipBeach.HalfSide)}, \"x\": {N(Centre.x + flat.x)}, \"z\": {N(Centre.y + flat.y)}, \"eye\": {N(eye)}, \"yaw\": {N(yaw)}, \"pitch\": {N(pitch)},\n  \"gap\": {(beach.gap ? $"[{N(from)}, {N(to)}]" : "null")},\n  \"stone\": [0.3, 0.27, 0.22, 0], \"stoneDark\": [0.12, 0.11, 0.1, 1], \"fire\": [0, 0, 0, 0] }}\n");
    }

    void Pictures(string folder)
    {
        Color sand = new(0.66f, 0.54f, 0.33f), under = new(0.6f, 0.56f, 0.4f), lush = new(0.05f, 0.125f, 0.022f), bright = new(0.115f, 0.185f, 0.036f);
        int n = RipBeach.Cells;
        float[] soft = new float[n * n * 4], cover = new float[n * n * 4];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var p = RipBeach.Middle(i, j);
                float up = RipBeach.Local(p).y - beach.Edge(RipBeach.Local(p).x), bare = Shaping.Between(34f, 24f, up + 5f * Shaping.Rough(p, 18f, 2, 403));
                var green = Color.Lerp(lush, bright, Shaping.Between(-0.4f, 0.4f, Shaping.Rough(p, 34f, 3, 407)));
                var c = up < 0f ? under : Color.Lerp(green, sand, bare);
                int k = (j * n + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (c.r, c.g, c.b, 1f);
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (0f, bare, 1f - bare, 0f);
            }
        });
        Halved(folder, "soft.f32", soft, n);
        Halved(folder, "cover.f32", cover, n);
    }

    static void Halved(string folder, string name, float[] top, int n)
    {
        var all = new List<float>();
        for (int m = 0; m < Mips; m++)
        {
            all.AddRange(top);
            int half = n / 2;
            var next = new float[half * half * 4];
            for (int k = 0; k < next.Length; k++)
            {
                int c = k % 4, i = k / 4 % half, j = k / 4 / half, at = (2 * j * n + 2 * i) * 4 + c;
                next[k] = 0.25f * (top[at] + top[at + 4] + top[at + n * 4] + top[at + n * 4 + 4]);
            }
            (top, n) = (next, half);
        }
        Raw(folder, name, all.ToArray());
    }

    static float[] Laid(Unity.Mathematics.float4[] v)
    {
        var f = new float[v.Length * 4];
        for (int k = 0; k < v.Length; k++) (f[k * 4], f[k * 4 + 1], f[k * 4 + 2], f[k * 4 + 3]) = (v[k].x, v[k].y, v[k].z, v[k].w);
        return f;
    }

    static void Raw(string folder, string file, float[] data)
    {
        var bytes = new byte[data.Length * 4L];
        Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, file), bytes);
    }
}
