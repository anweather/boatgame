// A drawn skin read back as cubes of rock and air (#1660), a column at a time from the top: past a face that looks up is rock, past one that looks down is air. What the eye sees is what is asked, not the sums it was made from.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class SkinCubes
{
    readonly Vector3 lo;
    readonly float cell;
    public readonly int nx, ny, nz;
    readonly List<(float y, bool up)>[] met;

    public SkinCubes(Vector3 lo, int nx, int ny, int nz, float cell)
    {
        (this.lo, this.nx, this.ny, this.nz, this.cell) = (lo, nx, ny, nz, cell);
        met = new List<(float, bool)>[nx * nz];
    }

    public void Add(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris)
    {
        for (int t = 0; t < tris.Count; t += 3)
        {
            Vector3 a = at[tris[t]], b = at[tris[t + 1]], c = at[tris[t + 2]];
            float ux = b.x - a.x, uz = b.z - a.z, vx = c.x - a.x, vz = c.z - a.z, det = uz * vx - ux * vz;
            if (Mathf.Abs(det) < 1e-9f) continue;
            float x0 = Mathf.Min(a.x, Mathf.Min(b.x, c.x)), x1 = Mathf.Max(a.x, Mathf.Max(b.x, c.x)), z0 = Mathf.Min(a.z, Mathf.Min(b.z, c.z)), z1 = Mathf.Max(a.z, Mathf.Max(b.z, c.z));
            for (int k = Mathf.Max(0, Mathf.CeilToInt((z0 - lo.z) / cell)); k < nz && lo.z + k * cell <= z1; k++)
                for (int i = Mathf.Max(0, Mathf.CeilToInt((x0 - lo.x) / cell)); i < nx && lo.x + i * cell <= x1; i++)
                {
                    float px = lo.x + i * cell - a.x, pz = lo.z + k * cell - a.z, u = (pz * vx - px * vz) / det, v = (uz * px - ux * pz) / det;
                    if (u < 0f || v < 0f || u + v > 1f) continue;
                    (met[k * nx + i] ??= new List<(float, bool)>(4)).Add((a.y + (b.y - a.y) * u + (c.y - a.y) * v, det > 0f));
                }
        }
    }

    public ulong[] Grid()
    {
        int words = ny / 64;
        var grid = new ulong[nx * nz * words];
        Parallel.For(0, nx * nz, c =>
        {
            var some = met[c];
            if (some == null) return;
            some.Sort((a, b) => b.y.CompareTo(a.y));
            int from = ny - 1;
            bool rock = false;
            void Down(float to)
            {
                for (; from >= 0 && lo.y + from * cell > to; from--)
                    if (rock) grid[c * words + (from >> 6)] |= 1UL << (from & 63);
            }
            foreach (var (y, up) in some)
            {
                Down(y);
                rock = up;
            }
            Down(float.MinValue);
        });
        return grid;
    }
}
