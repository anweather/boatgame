// What the page of the ice cave is given (#1761): the game's ice wall as it draws it, the piece of it at the mouth with the cave cut in, each corner with the daylight that falls on it and comes through it in three lights, the light on the water, the drifting ice the game lays there with a way kept open by the meltwater, the milky water's map, where it drips, and how far any water is from ice.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class IceTold
{
    public const float Fine = 0.42f, WallHalf = 1500f, WallFar = 9000f, OffStep = 0.5f, Bright = 2f;
    public const int OffWide = 480, OffLong = 360;
    public static readonly Vector2 OffCorner = new(-120f, -60f);

    public static readonly Daylight[] Lights =
    {
        Of(58f, 205f, new(1.85f, 1.77f, 1.62f), new(0.28f, 0.36f, 0.48f), new(0.14f, 0.2f, 0.31f)),
        Of(11f, 214f, new(2.1f, 1.22f, 0.6f), new(0.25f, 0.28f, 0.37f), new(0.05f, 0.09f, 0.17f)),
        Of(50f, 205f, new(0.34f, 0.34f, 0.33f), new(0.62f, 0.67f, 0.72f), new(0.2f, 0.21f, 0.22f)),
    };

    static Daylight Of(float high, float from, Vector3 sun, Vector3 mean, Vector3 rise)
    {
        float h = high * Mathf.Deg2Rad, a = from * Mathf.Deg2Rad;
        return new Daylight { sunWay = new Vector3(Mathf.Sin(a) * Mathf.Cos(h), Mathf.Sin(h), Mathf.Cos(a) * Mathf.Cos(h)), sun = sun, mean = mean, rise = rise };
    }

    static byte Way(float v) => (byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f);

    static byte Share(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static void Lit(BinaryWriter w, Vector3 c)
    {
        w.Write(Share(Mathf.Sqrt(c.x / Bright)));
        w.Write(Share(Mathf.Sqrt(c.y / Bright)));
        w.Write(Share(Mathf.Sqrt(c.z / Bright)));
        w.Write((byte)255);
    }

    static void Corner(BinaryWriter w, Vector3 p, Vector3 n, float row, float set, float shade, Vector3 shelter)
    {
        foreach (float v in new[] { p.x, p.y, p.z }) w.Write(v);
        w.Write(Way(n.x));
        w.Write(Way(n.y));
        w.Write(Way(n.z));
        w.Write((byte)0);
        foreach (float v in new[] { row, set, shade, shelter.x, shelter.y, shelter.z }) w.Write(v);
    }

    public static (int corners, int tris) Wall(string folder, IceFront front)
    {
        var xs = new List<float>();
        for (float x = -WallFar; x < -WallHalf; x += IceStrip.Step) xs.Add(x);
        for (float x = -WallHalf; x <= WallHalf; x += IceStrip.FineStep) xs.Add(x);
        for (float x = WallHalf + IceStrip.Step; x <= WallFar; x += IceStrip.Step) xs.Add(x);
        var at = new List<Vector3>();
        var look = new List<(float row, float set, float shade)>();
        foreach (float x in xs)
        {
            var (outward, up, set, shade) = front.Column(x);
            float line = front.Line(x);
            for (int row = 0; row < IceStrip.Rows; row++)
            {
                at.Add(new Vector3(x, up[row], line - outward[row]));
                look.Add((row, set[row], shade));
            }
        }
        var shelter = new List<Vector3>();
        IceStrip.Shelter(at, shelter);
        var ways = new Vector3[at.Count];
        IceStrip.Normals(at.ToArray(), xs.Count, 0, xs.Count - 1, ways);
        using var a = new BinaryWriter(File.Create(Path.Combine(folder, "wall.bin")));
        using var b = new BinaryWriter(File.Create(Path.Combine(folder, "wall-tris.bin")));
        for (int v = 0; v < at.Count; v++) Corner(a, at[v], ways[v], look[v].row, look[v].set, look[v].shade, shelter[v]);
        int tris = 0;
        for (int c = 1; c < xs.Count; c++)
            for (int row = 0; row + 1 < IceStrip.Rows; row++)
            {
                if (row < IceCave.WornRows && xs[c - 1] > IceCave.WornWest - 0.1f && xs[c] < IceCave.WornEast + 0.1f) continue;
                int p = (c - 1) * IceStrip.Rows + row, q = c * IceStrip.Rows + row;
                foreach (int t in new[] { p, p + 1, q, q, p + 1, q + 1 }) b.Write((uint)t);
                tris += 2;
            }
        return (at.Count, tris);
    }

    public static (List<Vector3> at, List<Vector3> ways, List<int> tris) Cut(IceCave cave, float step)
    {
        bool Worn(Vector3 p) => p.z < 14f && p.x > IceCave.WornWest - step && p.x < IceCave.WornEast + step && p.y < cave.front.Top(p.x, IceCave.WornRows) + step;
        var made = new RockSkin(cave).Made(new Vector3(-31f, -IceCave.Deep - 1.4f, -24f), new Vector3(31f, 25.5f, 108f), step, p => Worn(p) || cave.Hollow(p) > -1.5f);
        foreach (var (root, wide, tall) in cave.Icicles()) Icicle(made, root, wide, tall, cave.front.seed);
        var ways = new Vector3[made.at.Count];
        var tris = made.tris;
        for (int t = 0; t < tris.Count; t += 3)
        {
            var n = Vector3.Cross(made.at[tris[t + 1]] - made.at[tris[t]], made.at[tris[t + 2]] - made.at[tris[t]]);
            for (int c = 0; c < 3; c++) ways[tris[t + c]] += n;
        }
        return (made.at, ways.Select(n => n.normalized).ToList(), tris);
    }

    static void Icicle(RockSkin made, Vector3 root, float wide, float tall, int seed)
    {
        const int Round = 7, Down = 7;
        int first = made.at.Count, id = Mathf.RoundToInt(root.x * 100f);
        for (int j = 0; j < Down; j++)
            for (int i = 0; i < Round; i++)
            {
                float s = (float)j / (Down - 1), a = i * 2f * Mathf.PI / Round + 0.4f * j, r = wide * Mathf.Pow(1f - s, 0.8f) * (1f + 0.35f * (Seeded.Unit(seed, 17650 + j, id) - 0.5f)) * (j == 0 ? 1.7f : 1f) + 0.006f;
                made.at.Add(root + new Vector3(Mathf.Cos(a) * r, -(tall + 0.35f) * s, Mathf.Sin(a) * r));
            }
        for (int j = 0; j + 1 < Down; j++)
            for (int i = 0; i < Round; i++)
            {
                int p = first + j * Round + i, q = first + j * Round + (i + 1) % Round;
                made.tris.AddRange(new[] { p, q, p + Round, q, q + Round, p + Round });
            }
    }

    const float SeenUnder = -2.6f;

    static (List<int> kept, List<int> tris) Seen(List<Vector3> at, List<int> tris)
    {
        var turned = new Dictionary<int, int>();
        var kept = new List<int>();
        var left = new List<int>();
        for (int t = 0; t < tris.Count; t += 3)
        {
            if (at[tris[t]].y < SeenUnder && at[tris[t + 1]].y < SeenUnder && at[tris[t + 2]].y < SeenUnder) continue;
            for (int c = 0; c < 3; c++)
            {
                int v = tris[t + c];
                if (!turned.TryGetValue(v, out int now))
                {
                    turned[v] = now = kept.Count;
                    kept.Add(v);
                }
                left.Add(now);
            }
        }
        return (kept, left);
    }

    public static float Inside(IceCave cave, Vector3 p) => Mathf.Max(0.94f * cave.AtMouth(p), cave.Hollow(p) > -2.2f ? Shaping.Between(4f, 11f, p.z) : 0f);

    public static (int corners, int tris) Cave(string folder, IceCave cave, CaveLight light, List<int> all)
    {
        var (kept, tris) = Seen(light.at, all);
        using var a = new BinaryWriter(File.Create(Path.Combine(folder, "cave.bin")));
        using var b = new BinaryWriter(File.Create(Path.Combine(folder, "cave-tris.bin")));
        using var c = new BinaryWriter(File.Create(Path.Combine(folder, "cave-light.bin")));
        foreach (int v in kept)
        {
            var p = light.at[v];
            var (row, set, shade, shelter, way) = cave.front.Look(p.x, p.y);
            float own = p.z > 12f || cave.Hollow(p) > -2f ? 1f : Shaping.Between(0f, 0.3f, cave.Worn(p));
            Corner(a, p, Vector3.Lerp(way, light.ways[v], own).normalized, row, set, shade, shelter);
            c.Write(Way(light.from[v].x));
            c.Write(Way(light.from[v].y));
            c.Write(Way(light.from[v].z));
            c.Write((byte)Mathf.RoundToInt(127f * Inside(cave, p)));
            for (int l = 0; l < Lights.Length; l++)
            {
                Lit(c, light.falls[l][v]);
                Lit(c, light.through[l][v]);
            }
        }
        foreach (int t in tris) b.Write((uint)t);
        return (kept.Count, tris.Count / 3);
    }

    public static object OnWater(string folder, IceCave cave, CaveLight light, int skin)
    {
        const int wide = 34, tall = 67;
        using var w = new BinaryWriter(File.Create(Path.Combine(folder, "onwater.bin")));
        for (int l = 0; l < Lights.Length; l++)
        {
            var told = new Vector3?[wide * tall];
            for (int k = 0; k < light.water.Count; k++) told[Mathf.RoundToInt((light.water[k].y + 30f) / CaveLight.WaterStep) * wide + Mathf.RoundToInt((light.water[k].x + 34f) / CaveLight.WaterStep)] = light.falls[l][skin + k];
            for (int grow = 0; grow < 4; grow++)
            {
                var was = (Vector3?[])told.Clone();
                for (int j = 0; j < tall; j++)
                    for (int i = 0; i < wide; i++)
                    {
                        if (was[j * wide + i] != null) continue;
                        var near = new[] { (i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1) }.Where(q => q.Item1 >= 0 && q.Item2 >= 0 && q.Item1 < wide && q.Item2 < tall).Select(q => was[q.Item2 * wide + q.Item1]).Where(q => q != null).Select(q => q.Value).ToArray();
                        if (near.Length > 0) told[j * wide + i] = near.Aggregate(Vector3.zero, (a, b) => a + b) / near.Length;
                    }
            }
            for (int j = 0; j < tall; j++)
                for (int i = 0; i < wide; i++)
                {
                    var c = told[j * wide + i] ?? Vector3.zero;
                    foreach (float v in new[] { c.x, c.y, c.z }) w.Write(Share(Mathf.Sqrt(v / Bright)));
                    w.Write(Share(Shaping.Between(-1f, 5f, -cave.front.Before(new Vector3(-34f + 2f * i, 0.6f, -30f + 2f * j)))));
                }
        }
        return new { wide, tall, x = -35f, z = -31f, step = CaveLight.WaterStep };
    }

    public static byte[] Off(string folder, IceCave cave)
    {
        var told = new byte[OffWide * OffLong];
        System.Threading.Tasks.Parallel.For(0, OffLong, j =>
        {
            for (int i = 0; i < OffWide; i++)
            {
                var p = OffCorner + new Vector2(i + 0.5f, j + 0.5f) * OffStep;
                told[j * OffWide + i] = Share((cave.Off(new Vector3(p.x, 0.1f, p.y)) + 1f) / 13f);
            }
        });
        File.WriteAllBytes(Path.Combine(folder, "off.bin"), told);
        return told;
    }

    static bool Stays(Silt silt, Vector2 m, float size, float pick, Vector2 line)
    {
        float within = silt.At(m).inside;
        if (m.y < -4200f || (m - line).magnitude < 12f + size || (Mathf.Abs(m.x) < 9f && m.y > -1200f && within > 0f) || (size > 3f && Mathf.Abs(m.x + 0.07f * m.y) < 22f + size && m.y > -1100f)) return false;
        return within < -1f || (within < 7f && size < 2.5f) || ((m.y < -90f || size < 2.2f && Mathf.Abs(m.x) > 12f) && pick < (size < 2f ? 0.12f : 0.3f));
    }

    public static (int tris, List<float[]> solid, int pieces) Drift(string folder, IceFront front, Silt silt)
    {
        const double Now = 5000.0;
        Vector2 middle = new(front.worldX, front.worldZ - 260f), line = silt.LineAhead(0f);
        var laid = new List<IceDrift.Piece>();
        IceDrift.Near(front.seed, middle, Now, IceDrift.BergReach, new List<Vector3>(), laid);
        var solid = new List<float[]>();
        using var a = new BinaryWriter(File.Create(Path.Combine(folder, "drift.bin")));
        using var b = new BinaryWriter(File.Create(Path.Combine(folder, "drift-tris.bin")));
        int first = 0, sum = 0, pieces = 0;
        var shape = new List<Vector3>();
        var tris = new List<int>();
        for (int k = 0; k < laid.Count; k++)
        {
            var p = laid[k];
            var m = new Vector2(p.x - front.worldX, p.z - front.worldZ);
            if (IceDrift.Shown(p.clear) < 0.6f || !Stays(silt, m, p.size, Seeded.Unit(front.seed, 17680, k), line)) continue;
            pieces++;
            if (IceDrift.Solid(p)) solid.Add(new[] { m.x, m.y, p.size * 0.55f });
            shape.Clear();
            tris.Clear();
            IceShape.Shape(front.seed, p, shape, tris, m.magnitude > IceShape.CoarseFrom(p.kind));
            var ways = new Vector3[shape.Count];
            for (int t = 0; t < tris.Count; t += 3)
            {
                var n = Vector3.Cross(shape[tris[t + 1]] - shape[tris[t]], shape[tris[t + 2]] - shape[tris[t]]);
                for (int c = 0; c < 3; c++) ways[tris[t + c]] += n;
            }
            float widest = shape.Max(q => new Vector2(q.x, q.z).magnitude);
            for (int v = 0; v < shape.Count; v++)
            {
                var q = shape[v];
                var n = ways[v].normalized;
                foreach (float f in new[] { m.x + q.x, q.y, m.y + q.z }) a.Write(f);
                a.Write(Way(n.x));
                a.Write(Way(n.y));
                a.Write(Way(n.z));
                a.Write((byte)0);
                foreach (float f in new[] { p.size, 2f * (int)p.kind + p.shade * 0.98f, 1f - new Vector2(q.x, q.z).magnitude / widest }) a.Write(f);
            }
            foreach (int t in tris) b.Write((uint)(first + t));
            first += shape.Count;
            sum += tris.Count / 3;
        }
        return (sum, solid, pieces);
    }

    public static List<float[]> Drips(IceCave cave)
    {
        var drips = new List<float[]>();
        for (int k = 0; drips.Count < 16 && k < 200; k++)
        {
            float U(int what) => Seeded.Unit(cave.front.seed, 17690 + what, k);
            float s = Mathf.Lerp(1f, cave.Long - 6f, U(0));
            Vector2 on = cave.On(s), at = on + new Vector2(U(1) - 0.5f, U(2) - 0.5f) * cave.HalfAt(s);
            float y = 0.5f;
            while (y < 14f && !cave.Solid(new Vector3(at.x, y, at.y))) y += 0.1f;
            if (y < 2f || y >= 14f) continue;
            drips.Add(new[] { at.x, at.y, y, Mathf.Lerp(1.7f, 5.3f, U(3)) });
        }
        return drips;
    }
}
