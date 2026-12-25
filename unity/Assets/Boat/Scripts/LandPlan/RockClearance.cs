// How far any place is from the nearest stone, roughly and never too much (#1661): the solid rock asked once on a grid a metre wide and the distances run through it, so a falling piece need not ask the rock itself until it is close.
using System;
using System.Threading.Tasks;
using UnityEngine;

public sealed class RockClearance
{
    const float Slack = 1.8f;

    readonly Vector3 lo;
    readonly int nx, ny, nz;
    readonly float[] far;

    public RockClearance(Vector3 lo, Vector3 hi, Func<Vector3, bool> solid)
    {
        this.lo = lo;
        nx = Mathf.CeilToInt(hi.x - lo.x) + 1;
        ny = Mathf.CeilToInt(hi.y - lo.y) + 1;
        nz = Mathf.CeilToInt(hi.z - lo.z) + 1;
        far = new float[nx * ny * nz];
        Parallel.For(0, nz, k =>
        {
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++) far[(k * ny + j) * nx + i] = solid(lo + new Vector3(i, j, k)) ? 0f : 99f;
        });
        for (int turn = 0; turn < 2; turn++)
        {
            int s = turn == 0 ? 1 : -1;
            for (int c = 0; c < nz; c++)
                for (int b = 0; b < ny; b++)
                    for (int a = 0; a < nx; a++)
                    {
                        int i = s > 0 ? a : nx - 1 - a, j = s > 0 ? b : ny - 1 - b, k = s > 0 ? c : nz - 1 - c, at = (k * ny + j) * nx + i;
                        float v = far[at];
                        if (v == 0f) continue;
                        bool x = i - s >= 0 && i - s < nx, y = j - s >= 0 && j - s < ny, z = k - s >= 0 && k - s < nz, w = i + s >= 0 && i + s < nx;
                        int up = s * nx, on = s * nx * ny;
                        if (x) v = Mathf.Min(v, far[at - s] + 1f);
                        if (y) v = Mathf.Min(v, far[at - up] + 1f);
                        if (z) v = Mathf.Min(v, far[at - on] + 1f);
                        if (x && y) v = Mathf.Min(v, far[at - s - up] + 1.4f);
                        if (w && y) v = Mathf.Min(v, far[at + s - up] + 1.4f);
                        if (x && z) v = Mathf.Min(v, far[at - s - on] + 1.4f);
                        if (w && z) v = Mathf.Min(v, far[at + s - on] + 1.4f);
                        if (y && z) v = Mathf.Min(v, far[at - up - on] + 1.4f);
                        far[at] = v;
                    }
        }
    }

    public float At(Vector3 p)
    {
        int i = Mathf.RoundToInt(p.x - lo.x), j = Mathf.RoundToInt(p.y - lo.y), k = Mathf.RoundToInt(p.z - lo.z);
        if (i < 0 || j < 0 || k < 0 || i >= nx || j >= ny || k >= nz) return 0f;
        return Mathf.Max(0f, far[(k * ny + j) * nx + i] * 0.9f - Slack);
    }
}
