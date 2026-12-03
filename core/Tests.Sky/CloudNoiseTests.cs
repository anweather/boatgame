// CloudNoise against Sky's own noise code before B172, kept here word for word (Old) but for the textures it filled (the footprints' pixels as two bytes, the core having no Color32): the shape's and the detail's cubes and the footprints' two channels, byte for byte, and the noise itself at points off the texels, bit for bit.
using System;
using NUnit.Framework;
using UnityEngine;

public class CloudNoiseTests
{
    static class Old
    {
        static float H(int seed, int k, int salt) => Seeded.Sky(seed, k, salt);

        public static float Shape(Vector3 p)
        {
            float worley = Worley(p, 3, 0.625f, 0.25f, 0.125f);
            float lumps = Value(p, 4);
            float pw = Mathf.Clamp01((lumps - (1f - worley)) / Mathf.Max(worley, 1e-3f));
            return Mathf.Clamp01(0.7f * pw + 0.3f * worley);
        }

        public static (byte r, byte g)[] Footprints()
        {
            const int n = 256;
            var r = new float[n * n];
            var g = new float[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var p = new Vector2(x, y) / n;
                    r[y * n + x] = 0.8f * Cells2(p, 8) + 0.2f * Cells2(p, 16);
                    g[y * n + x] = Value(new Vector3(p.x, p.y, 0.4f), 3);
                }
            Stretch(r);
            Stretch(g);
            var px = new (byte r, byte g)[n * n];
            for (int i = 0; i < px.Length; i++) px[i] = ((byte)(r[i] * 255f), (byte)(g[i] * 255f));
            return px;
        }

        static void Stretch(float[] v)
        {
            var sorted = (float[])v.Clone();
            System.Array.Sort(sorted);
            float lo = sorted[sorted.Length / 100], hi = sorted[sorted.Length * 99 / 100];
            for (int i = 0; i < v.Length; i++) v[i] = Mathf.Clamp01((v[i] - lo) / Mathf.Max(hi - lo, 1e-4f));
        }

        static float Cells2(Vector2 p, int n)
        {
            var q = p * n;
            int cx = Mathf.FloorToInt(q.x), cy = Mathf.FloorToInt(q.y);
            float best = 9f;
            for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    int ix = cx + x, iy = cy + y;
                    int k = (((iy % n) + n) % n) * n + ((ix % n) + n) % n;
                    var point = new Vector2(ix + H(n, k, 31), iy + H(n, k, 32));
                    float d = (point - q).sqrMagnitude;
                    if (d < best) best = d;
                }
            return 1f - Mathf.Clamp01(Mathf.Sqrt(best));
        }

        public static float Detail(Vector3 p) => Worley(p, 4, 0.6f, 0.3f, 0.1f);

        public static byte[] Noise3D(int size, System.Func<Vector3, float> f)
        {
            var values = new float[size * size * size];
            for (int z = 0; z < size; z++)
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                        values[(z * size + y) * size + x] = f(new Vector3(x, y, z) / size);
            var sorted = (float[])values.Clone();
            System.Array.Sort(sorted);
            float lo = sorted[sorted.Length * 2 / 100], hi = sorted[sorted.Length * 98 / 100];
            var px = new byte[values.Length];
            for (int i = 0; i < values.Length; i++) px[i] = (byte)(Mathf.Clamp01((values[i] - lo) / Mathf.Max(hi - lo, 1e-4f)) * 255f);
            return px;
        }

        static float Worley(Vector3 p, int cells, float a, float b, float c) =>
            a * Cells(p, cells) + b * Cells(p, cells * 2) + c * Cells(p, cells * 4);

        static float Cells(Vector3 p, int n)
        {
            var q = p * n;
            int cx = Mathf.FloorToInt(q.x), cy = Mathf.FloorToInt(q.y), cz = Mathf.FloorToInt(q.z);
            float best = 9f;
            for (int z = -1; z <= 1; z++)
                for (int y = -1; y <= 1; y++)
                    for (int x = -1; x <= 1; x++)
                    {
                        int ix = cx + x, iy = cy + y, iz = cz + z;
                        int wx = ((ix % n) + n) % n, wy = ((iy % n) + n) % n, wz = ((iz % n) + n) % n;
                        int k = (wz * n + wy) * n + wx;
                        var point = new Vector3(ix + H(n, k, 11), iy + H(n, k, 12), iz + H(n, k, 13));
                        float d = (point - q).sqrMagnitude;
                        if (d < best) best = d;
                    }
            return 1f - Mathf.Clamp01(Mathf.Sqrt(best));
        }

        static float Value(Vector3 p, int n) => 0.65f * Lattice(p, n) + 0.35f * Lattice(p, n * 2);

        static float Lattice(Vector3 p, int n)
        {
            var q = p * n;
            int x0 = Mathf.FloorToInt(q.x), y0 = Mathf.FloorToInt(q.y), z0 = Mathf.FloorToInt(q.z);
            float fx = Smooth(q.x - x0), fy = Smooth(q.y - y0), fz = Smooth(q.z - z0);
            float V(int x, int y, int z) => H(n, ((((z % n) + n) % n * n + ((y % n) + n) % n) * n + ((x % n) + n) % n), 21);
            float a = Mathf.Lerp(Mathf.Lerp(V(x0, y0, z0), V(x0 + 1, y0, z0), fx), Mathf.Lerp(V(x0, y0 + 1, z0), V(x0 + 1, y0 + 1, z0), fx), fy);
            float b = Mathf.Lerp(Mathf.Lerp(V(x0, y0, z0 + 1), V(x0 + 1, y0, z0 + 1), fx), Mathf.Lerp(V(x0, y0 + 1, z0 + 1), V(x0 + 1, y0 + 1, z0 + 1), fx), fy);
            return Mathf.Lerp(a, b, fz);
        }

        static float Smooth(float t) => t * t * (3f - 2f * t);
    }

    static ulong Fnv(byte[] b)
    {
        ulong h = 14695981039346656037ul;
        foreach (byte x in b) h = (h ^ x) * 1099511628211ul;
        return h;
    }

    static double Mean(byte[] b)
    {
        double s = 0.0;
        foreach (byte x in b) s += x;
        return s / b.Length / 255.0;
    }

    [Test]
    public void TheCubesAreSkysOld()
    {
        var shape = CloudNoise.Volume(CloudNoise.ShapeSize, CloudNoise.Shape);
        var detail = CloudNoise.Volume(CloudNoise.DetailSize, CloudNoise.Detail);
        Assert.AreEqual(64, CloudNoise.ShapeSize);
        Assert.AreEqual(32, CloudNoise.DetailSize);
        CollectionAssert.AreEqual(Old.Noise3D(64, Old.Shape), shape, "the shape's cube");
        CollectionAssert.AreEqual(Old.Noise3D(32, Old.Detail), detail, "the detail's cube");
        TestContext.Out?.WriteLine($"B172 the cloud shape: {shape.Length} bytes alike, hash {Fnv(shape):x16}, mean {Mean(shape):0.0000}; the detail: {detail.Length} bytes alike, hash {Fnv(detail):x16}, mean {Mean(detail):0.0000}");
    }

    [Test]
    public void TheFootprintsAreSkysOld()
    {
        CloudNoise.Footprints(CloudNoise.FootprintSize, out var r, out var g);
        var old = Old.Footprints();
        Assert.AreEqual(old.Length, r.Length);
        for (int i = 0; i < old.Length; i++)
        {
            Assert.AreEqual(old[i].r, r[i], $"the round cells at {i}");
            Assert.AreEqual(old[i].g, g[i], $"the lumps at {i}");
        }
        TestContext.Out?.WriteLine($"B172 the footprints: {r.Length} texels alike, r hash {Fnv(r):x16} mean {Mean(r):0.0000}, g hash {Fnv(g):x16} mean {Mean(g):0.0000}");
    }

    [Test]
    public void TheNoiseBetweenTexelsIsSkysOld()
    {
        int n = 0;
        for (float x = -0.3f; x < 1.3f; x += 0.0613f)
            for (float y = -0.3f; y < 1.3f; y += 0.0717f)
                for (float z = -0.3f; z < 1.3f; z += 0.0831f)
                {
                    var p = new Vector3(x, y, z);
                    Assert.AreEqual(BitConverter.SingleToInt32Bits(Old.Shape(p)), BitConverter.SingleToInt32Bits(CloudNoise.Shape(p)), $"the shape at {p}");
                    Assert.AreEqual(BitConverter.SingleToInt32Bits(Old.Detail(p)), BitConverter.SingleToInt32Bits(CloudNoise.Detail(p)), $"the detail at {p}");
                    n++;
                }
        TestContext.Out?.WriteLine($"B172 the noise between texels: {n} points alike");
    }
}
