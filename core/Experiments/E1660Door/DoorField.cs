// How far any place is from the Evening Door's stone (#1660), in metres and true near the face: the big shapes and the arch's opening laid on a grid two metres wide, a notch worn at the water, and the distances run out from where stone meets air. Kept in a file, for it is asked for by every step after.
using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public sealed class DoorField
{
    public const float Cell = 2f, Most = 28f, Low = -28f, Top = 356f;
    const float Unit = 1f / 1024f, SoftDeeper = 4.6f;
    static readonly int nx = 561, ny = (int)((Top - Low) / Cell) + 1, nz = 561;
    static readonly Vector3 lo = new(-568f, Low, -560f);

    public readonly DoorBig big;
    readonly short[] far;

    public DoorField(DoorBig big, string kept)
    {
        this.big = big;
        if (File.Exists(kept))
        {
            var held = File.ReadAllBytes(kept);
            far = new short[held.Length / 2];
            Buffer.BlockCopy(held, 0, far, 0, held.Length);
            return;
        }
        var f = Made();
        far = new short[f.Length];
        for (int k = 0; k < f.Length; k++) far[k] = (short)Mathf.RoundToInt(Mathf.Clamp(f[k], -Most, Most) / Unit);
        var bytes = new byte[far.Length * 2];
        Buffer.BlockCopy(far, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(kept, bytes);
    }

    static float Opened(Vector3 p, float f)
    {
        if (p.x > -200f || p.x < -560f || Mathf.Abs(p.z - DoorIsland.DoorNorth) > 90f) return f;
        float x = Mathf.Clamp(p.x, -519f, -216f);
        if (!DoorIsland.Opening(new Vector2(x, p.z), out float under, out float aside)) return f;
        float inside = Mathf.Abs(aside) < 1f ? Mathf.Min((under - p.y) * 0.5f, (1f - Mathf.Abs(aside)) * 44f) : (1f - Mathf.Abs(aside)) * 44f;
        return Mathf.Max(f, inside + 0.4f);
    }

    float[] Made()
    {
        var f = new float[nx * ny * nz];
        Parallel.For(0, nz, k =>
        {
            for (int i = 0; i < nx; i++)
            {
                float x = lo.x + i * Cell, z = lo.z + k * Cell, h = big.Height(x, z), most = 0f;
                for (int a = -1; a <= 1; a++)
                    for (int b = -1; b <= 1; b++) most = Mathf.Max(most, Mathf.Abs(big.Height(x + 2f * a, z + 2f * b) - h) / (2f * Mathf.Sqrt(Mathf.Max(1, a * a + b * b))));
                float share = 1f / Mathf.Sqrt(1f + most * most), sea = Mathf.Clamp01((most - 1.2f) / 1.5f) * Shaping.Between(4f, -30f, x);
                float soft = DoorBig.SoftAtTheSea(new Vector2(x, z)) * Mathf.Clamp01((Mathf.Abs(z - DoorIsland.DoorNorth) - 58f) / 20f);
                for (int j = 0; j < ny; j++)
                {
                    var p = new Vector3(x, lo.y + j * Cell, z);
                    float worn = Mathf.Clamp01(1f - Mathf.Abs(p.y - Mathf.Lerp(1.4f, 2.4f, soft)) / Mathf.Lerp(3.6f, 5f, soft));
                    f[(k * ny + j) * nx + i] = Opened(p, (p.y - h) * share + sea * worn * (2.6f + 1.8f * Shaping.Noise(x / 17f, z / 17f, 1680) + SoftDeeper * soft));
                }
            }
        });
        var d = new float[f.Length];
        int sx = 1, sy = nx, sz = nx * ny;
        Parallel.For(0, nz, k =>
        {
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                {
                    int at = (k * ny + j) * nx + i;
                    float v = f[at];
                    bool stone = v < 0f;
                    float Way(int c, int n, int s)
                    {
                        float least = 9f;
                        if (c > 0 && f[at - s] < 0f != stone) least = v / (v - f[at - s]);
                        if (c < n - 1 && f[at + s] < 0f != stone) least = Mathf.Min(least, v / (v - f[at + s]));
                        return least * Cell;
                    }
                    float a = Way(i, nx, sx), b = Way(j, ny, sy), c2 = Way(k, nz, sz);
                    if (Mathf.Min(a, Mathf.Min(b, c2)) > 2.01f * Cell) d[at] = 999f;
                    else d[at] = 1f / Mathf.Sqrt(1f / Mathf.Max(a * a, 1e-6f) * (a < 5f ? 1f : 0f) + 1f / Mathf.Max(b * b, 1e-6f) * (b < 5f ? 1f : 0f) + 1f / Mathf.Max(c2 * c2, 1e-6f) * (c2 < 5f ? 1f : 0f));
                }
        });
        for (int turn = 0; turn < 8; turn++)
        {
            int s = (turn & 1) == 0 ? 1 : -1, t = (turn & 2) == 0 ? 1 : -1, w = (turn & 4) == 0 ? 1 : -1;
            for (int c = 1; c < nz; c++)
                for (int b = 1; b < ny; b++)
                {
                    int k = w > 0 ? c : nz - 1 - c, j = t > 0 ? b : ny - 1 - b, row = (k * ny + j) * nx;
                    for (int a = 1; a < nx; a++)
                    {
                        int at = row + (s > 0 ? a : nx - 1 - a);
                        float x = d[at - s * sx], y = d[at - t * sy], z = d[at - w * sz], v = d[at];
                        if (x > y) (x, y) = (y, x);
                        if (y > z) (y, z) = (z, y);
                        if (x > y) (x, y) = (y, x);
                        if (x >= v || x > Most) continue;
                        float n = x + Cell;
                        if (n > y)
                        {
                            float e = 2f * Cell * Cell - (x - y) * (x - y);
                            n = 0.5f * (x + y + Mathf.Sqrt(Mathf.Max(e, 0f)));
                            if (n > z)
                            {
                                float sum = x + y + z;
                                n = (sum + Mathf.Sqrt(Mathf.Max(sum * sum - 3f * (x * x + y * y + z * z - Cell * Cell), 0f))) / 3f;
                            }
                        }
                        if (n < v) d[at] = n;
                    }
                }
        }
        for (int k = 0; k < f.Length; k++) f[k] = f[k] < 0f ? -d[k] : d[k];
        return f;
    }

    public float Old(Vector3 p)
    {
        float x = Math.Clamp((p.x - lo.x) / Cell, 0f, nx - 1.01f), y = Math.Clamp((p.y - lo.y) / Cell, 0f, ny - 1.01f), z = Math.Clamp((p.z - lo.z) / Cell, 0f, nz - 1.01f);
        int i = (int)x, j = (int)y, k = (int)z, at = (k * ny + j) * nx + i, o = at + nx * ny;
        x -= i;
        y -= j;
        z -= k;
        float a = far[at] + (far[at + 1] - far[at]) * x, b = far[at + nx] + (far[at + nx + 1] - far[at + nx]) * x;
        float c = far[o] + (far[o + 1] - far[o]) * x, d = far[o + nx] + (far[o + nx + 1] - far[o + nx]) * x;
        a += (b - a) * y;
        c += (d - c) * y;
        return (a + (c - a) * z) * Unit;
    }

    public Vector3 Out(Vector3 p, float e = 1.5f) => new Vector3(Old(p + Vector3.right * e) - Old(p - Vector3.right * e), Old(p + Vector3.up * e) - Old(p - Vector3.up * e), Old(p + Vector3.forward * e) - Old(p - Vector3.forward * e)).normalized;
}
