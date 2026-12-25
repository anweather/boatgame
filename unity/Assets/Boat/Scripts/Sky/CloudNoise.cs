using UnityEngine;

// The clouds' noise tables (B172, out of Sky), as plain arrays the sky puts in its textures: the shape's billows (Perlin-Worley, Nubis: smooth lumps dilated by inverted cellular noise, with a little of the cellular noise itself) and the detail's finer cells, each a tiling cube of bytes stretched from its 2nd to its 98th percentile; and the footprints where clouds stand (r round cells, 1 at each middle falling to 0 at its rim; g broad smooth lumps for clouds in groups), stretched from the 1st to the 99th. All from Seeded.Sky, so every machine makes the same.
public static class CloudNoise
{
    public const int ShapeSize = 64, DetailSize = 32, FootprintSize = 256;

    static float H(int seed, int k, int salt) => Seeded.Sky(seed, k, salt);

    public static float Shape(Vector3 p)
    {
        float worley = Worley(p, 3, 0.625f, 0.25f, 0.125f);
        float lumps = Value(p, 4);
        float pw = Mathf.Clamp01((lumps - (1f - worley)) / Mathf.Max(worley, 1e-3f));
        return Mathf.Clamp01(0.7f * pw + 0.3f * worley);
    }

    public static float Detail(Vector3 p) => Worley(p, 4, 0.6f, 0.3f, 0.1f);

    public static byte[] Volume(int size, System.Func<Vector3, float> f)
    {
        var values = new float[size * size * size];
        System.Threading.Tasks.Parallel.For(0, size, z =>
        {
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    values[(z * size + y) * size + x] = f(new Vector3(x, y, z) / size);
        });
        var sorted = (float[])values.Clone();
        System.Array.Sort(sorted);
        float lo = sorted[sorted.Length * 2 / 100], hi = sorted[sorted.Length * 98 / 100];
        var px = new byte[values.Length];
        for (int i = 0; i < values.Length; i++) px[i] = (byte)(Mathf.Clamp01((values[i] - lo) / Mathf.Max(hi - lo, 1e-4f)) * 255f);
        return px;
    }

    public static void Footprints(int n, out byte[] r, out byte[] g)
    {
        var fr = new float[n * n];
        var fg = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, y =>
        {
            for (int x = 0; x < n; x++)
            {
                var p = new Vector2(x, y) / n;
                fr[y * n + x] = 0.8f * Cells2(p, 8) + 0.2f * Cells2(p, 16);
                fg[y * n + x] = Value(new Vector3(p.x, p.y, 0.4f), 3);
            }
        });
        Stretch(fr);
        Stretch(fg);
        r = new byte[n * n];
        g = new byte[n * n];
        for (int i = 0; i < r.Length; i++)
        {
            r[i] = (byte)(fr[i] * 255f);
            g[i] = (byte)(fg[i] * 255f);
        }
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
