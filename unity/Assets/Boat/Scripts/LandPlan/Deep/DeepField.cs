// The whole quarter of the city under the sea as one solid (brief 316), asked fast: the rock kept on a grid of half metres, each house on a finer one of its own, and which houses are near a place; what a body, a ray of light and a growing coral ask how far they are from anything.
using System.Collections.Generic;
using UnityEngine;

public sealed class DeepField
{
    public const float Cell = 0.5f, Fine = 0.2f, Square = 4f, Most = 6f;
    public readonly DeepTown town;
    public readonly float[] rock;
    public readonly int nx, ny, nz;
    public readonly Kept[] homes;
    readonly Dictionary<int, List<int>> near = new();

    public sealed class Kept
    {
        public DeepHome home;
        public Vector3 lo;
        public int nx, ny, nz;
        public float[] d;

        public float At(Vector3 local)
        {
            var q = (local - lo) / Fine;
            if (q.x < 0f || q.y < 0f || q.z < 0f || q.x >= nx - 1 || q.y >= ny - 1 || q.z >= nz - 1) return Most;
            return Between(d, nx, ny, q);
        }
    }

    public DeepField(DeepTown town)
    {
        this.town = town;
        var size = DeepRock.Hi - DeepRock.Lo;
        nx = Mathf.RoundToInt(size.x / Cell) + 1;
        ny = Mathf.RoundToInt(size.y / Cell) + 1;
        nz = Mathf.RoundToInt(size.z / Cell) + 1;
        rock = new float[nx * ny * nz];
        const int b = 8;
        LowWork.For(0, (nz + b - 1) / b, bk =>
        {
            for (int bj = 0; bj < ny; bj += b)
                for (int bi = 0; bi < nx; bi += b)
                {
                    float mid = DeepRock.Off(DeepRock.Lo + new Vector3(bi + 3.5f, bj + 3.5f, bk * b + 3.5f) * Cell);
                    bool far = Mathf.Abs(mid) > 8f;
                    for (int k = bk * b; k < Mathf.Min(nz, bk * b + b); k++)
                        for (int j = bj; j < Mathf.Min(ny, bj + b); j++)
                            for (int i = bi; i < Mathf.Min(nx, bi + b); i++)
                                rock[(k * ny + j) * nx + i] = far ? Mathf.Sign(mid) * Most : Mathf.Clamp(DeepRock.Off(DeepRock.Lo + new Vector3(i, j, k) * Cell), -Most, Most);
                }
        });
        homes = new Kept[town.homes.Count];
        LowWork.For(0, homes.Length, h => homes[h] = Keep(town.homes[h]));
        for (int h = 0; h < homes.Length; h++)
        {
            var o = homes[h].home;
            float r = 0f;
            for (int c = 0; c < 4; c++) r = Mathf.Max(r, new Vector2((c & 1) == 0 ? o.lo.x : o.hi.x, c < 2 ? o.lo.z : o.hi.z).magnitude);
            for (int k = Square_(o.at.z - r); k <= Square_(o.at.z + r); k++)
                for (int j = Square_(o.at.y + o.lo.y); j <= Square_(o.at.y + o.hi.y); j++)
                    for (int i = Square_(o.at.x - r); i <= Square_(o.at.x + r); i++)
                    {
                        if (!near.TryGetValue(Named(i, j, k), out var list)) near[Named(i, j, k)] = list = new List<int>();
                        list.Add(h);
                    }
        }
    }

    static int Square_(float v) => Mathf.FloorToInt(v / Square);

    static int Named(int i, int j, int k) => (i + 512) * 1024 * 1024 + (j + 512) * 1024 + k + 512;

    static Kept Keep(DeepHome home)
    {
        var k = new Kept { home = home, lo = home.lo };
        var size = home.hi - home.lo;
        k.nx = Mathf.CeilToInt(size.x / Fine) + 2;
        k.ny = Mathf.CeilToInt(size.y / Fine) + 2;
        k.nz = Mathf.CeilToInt(size.z / Fine) + 2;
        k.d = new float[k.nx * k.ny * k.nz];
        for (int c = 0; c < k.nz; c++)
            for (int b = 0; b < k.ny; b++)
                for (int a = 0; a < k.nx; a++) k.d[(c * k.ny + b) * k.nx + a] = home.Off(k.lo + new Vector3(a, b, c) * Fine);
        return k;
    }

    static float Between(float[] d, int nx, int ny, Vector3 q)
    {
        int i = (int)q.x, j = (int)q.y, k = (int)q.z, at = (k * ny + j) * nx + i;
        float u = q.x - i, v = q.y - j, w = q.z - k;
        float a = (d[at] * (1f - u) + d[at + 1] * u) * (1f - v) + (d[at + nx] * (1f - u) + d[at + nx + 1] * u) * v;
        at += nx * ny;
        float b = (d[at] * (1f - u) + d[at + 1] * u) * (1f - v) + (d[at + nx] * (1f - u) + d[at + nx + 1] * u) * v;
        return a * (1f - w) + b * w;
    }

    public float Rock(Vector3 p)
    {
        var q = (p - DeepRock.Lo) / Cell;
        if (q.y >= ny - 1) return Most;
        q = Vector3.Max(Vector3.zero, Vector3.Min(q, new Vector3(nx - 1.01f, ny - 1.01f, nz - 1.01f)));
        return Between(rock, nx, ny, q);
    }

    public float Homes(Vector3 p, out int which)
    {
        which = -1;
        float d = Most;
        if (!near.TryGetValue(Named(Square_(p.x), Square_(p.y), Square_(p.z)), out var list)) return d;
        foreach (int h in list)
        {
            float o = homes[h].At(homes[h].home.Local(p));
            if (o >= d) continue;
            d = o;
            which = h;
        }
        return d;
    }

    public float Off(Vector3 p) => Mathf.Min(Rock(p), Homes(p, out _));

    public float Clear(Vector3 from, Vector3 way, float most, float start = 0.04f)
    {
        float t = start;
        for (int n = 0; n < 34 && t < most; n++)
        {
            float d = Off(from + way * t);
            if (d < 0.02f) return 0f;
            t += Mathf.Clamp(d * 0.85f, 0.09f, Square * 0.9f);
        }
        return 1f;
    }
}
