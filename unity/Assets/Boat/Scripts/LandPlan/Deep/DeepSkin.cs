// A skin over any solid given as a distance (brief 316): one corner in every small box the solid's face goes through, laid at the middle of its crossings, and two triangles over every edge crossed; whole boxes far from the face are skipped by the distance at their middle.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class DeepSkin
{
    public readonly List<Vector3> at = new(), out_ = new();
    public readonly List<int> faces = new();

    public static DeepSkin Of(Func<Vector3, float> off, Vector3 lo, Vector3Int32 cells, float step)
    {
        int nx = cells.x + 1, ny = cells.y + 1, nz = cells.z + 1;
        var d = new float[nx * ny * nz];
        const int b = 4;
        for (int bk = 0; bk < nz; bk += b)
            for (int bj = 0; bj < ny; bj += b)
                for (int bi = 0; bi < nx; bi += b)
                {
                    float mid = off(lo + new Vector3(bi + 1.5f, bj + 1.5f, bk + 1.5f) * step);
                    bool far = Mathf.Abs(mid) > step * b * 1.9f;
                    for (int k = bk; k < Mathf.Min(nz, bk + b); k++)
                        for (int j = bj; j < Mathf.Min(ny, bj + b); j++)
                            for (int i = bi; i < Mathf.Min(nx, bi + b); i++) d[(k * ny + j) * nx + i] = far ? mid : off(lo + new Vector3(i, j, k) * step);
                }
        return Of(d, lo, cells, step, off);
    }

    public static DeepSkin Of(float[] d, Vector3 lo, Vector3Int32 cells, float step, Func<Vector3, float> off)
    {
        int nx = cells.x + 1, ny = cells.y + 1;
        var skin = new DeepSkin();
        var named = new int[cells.x * cells.y * cells.z];
        int At(int i, int j, int k) => (k * ny + j) * nx + i;
        int Cell(int i, int j, int k) => (k * cells.y + j) * cells.x + i;
        var corner = new float[8];
        for (int k = 0; k < cells.z; k++)
            for (int j = 0; j < cells.y; j++)
                for (int i = 0; i < cells.x; i++)
                {
                    int inside = 0;
                    for (int c = 0; c < 8; c++)
                    {
                        corner[c] = d[At(i + (c & 1), j + ((c >> 1) & 1), k + (c >> 2))];
                        if (corner[c] < 0f) inside++;
                    }
                    named[Cell(i, j, k)] = -1;
                    if (inside == 0 || inside == 8) continue;
                    var sum = Vector3.zero;
                    int n = 0;
                    for (int c = 0; c < 8; c++)
                        for (int axis = 1; axis < 8; axis <<= 1)
                        {
                            if ((c & axis) != 0) continue;
                            float a = corner[c], b = corner[c | axis];
                            if (a < 0f == b < 0f) continue;
                            float t = a / (a - b);
                            sum += new Vector3((c & 1) + (axis == 1 ? t : 0f), ((c >> 1) & 1) + (axis == 2 ? t : 0f), (c >> 2) + (axis == 4 ? t : 0f));
                            n++;
                        }
                    var p = lo + (new Vector3(i, j, k) + sum / n) * step;
                    named[Cell(i, j, k)] = skin.at.Count;
                    skin.at.Add(p);
                    float e = step * 0.6f;
                    skin.out_.Add(new Vector3(off(p + Vector3.right * e) - off(p - Vector3.right * e), off(p + Vector3.up * e) - off(p - Vector3.up * e), off(p + Vector3.forward * e) - off(p - Vector3.forward * e)).normalized);
                }
        for (int k = 1; k < cells.z; k++)
            for (int j = 1; j < cells.y; j++)
                for (int i = 1; i < cells.x; i++)
                {
                    float a = d[At(i, j, k)];
                    Side(skin, a, d[At(i + 1, j, k)], named[Cell(i, j - 1, k - 1)], named[Cell(i, j, k - 1)], named[Cell(i, j, k)], named[Cell(i, j - 1, k)]);
                    Side(skin, a, d[At(i, j + 1, k)], named[Cell(i - 1, j, k - 1)], named[Cell(i - 1, j, k)], named[Cell(i, j, k)], named[Cell(i, j, k - 1)]);
                    Side(skin, a, d[At(i, j, k + 1)], named[Cell(i - 1, j - 1, k)], named[Cell(i, j - 1, k)], named[Cell(i, j, k)], named[Cell(i - 1, j, k)]);
                }
        return skin;
    }

    static void Side(DeepSkin skin, float a, float b, int p, int q, int r, int s)
    {
        if (a < 0f == b < 0f || p < 0 || q < 0 || r < 0 || s < 0) return;
        if (a < 0f) skin.faces.AddRange(new[] { p, q, r, p, r, s });
        else skin.faces.AddRange(new[] { p, r, q, p, s, r });
    }
}

public readonly struct Vector3Int32
{
    public readonly int x, y, z;
    public Vector3Int32(int x, int y, int z) { this.x = x; this.y = y; this.z = z; }
}
