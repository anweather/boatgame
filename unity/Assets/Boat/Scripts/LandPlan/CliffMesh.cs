// A signed-distance field meshed by surface nets a chunk at a time (C185): each grid edge belongs to one chunk, so chunks laid side by side join with no gap; blocks the bounded field shows hold no surface are never sampled.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class CliffMesh
{
    public const int Block = 4;

    public readonly List<Vector3> verts = new();
    public readonly List<Vector3> normals = new();
    public readonly List<int> tris = new();
    public readonly List<int> kinds = new();
    public int samples;

    public static CliffMesh Build(Func<Vector3, float> field, Vector3 min, int nx, int ny, int nz, float cell, Func<Vector3, int> kindAt = null, bool project = true, Func<Vector3, bool> keep = null)
    {
        var mesh = new CliffMesh();
        mesh.Make(field, min, nx, ny, nz, cell, kindAt, project, keep);
        return mesh;
    }

    void Make(Func<Vector3, float> field, Vector3 min, int nx, int ny, int nz, float cell, Func<Vector3, int> kindAt, bool project, Func<Vector3, bool> keep)
    {
        int cx = nx + 3, cy = ny + 3, cz = nz + 3;
        var value = new float[cx * cy * cz];
        for (int c = 0; c < value.Length; c++) value[c] = float.NaN;
        int Corner(int i, int j, int k) => ((i + 1) * cy + (j + 1)) * cz + (k + 1);
        Vector3 At(int i, int j, int k) => min + new Vector3(i * cell, j * cell, k * cell);

        float reach = cell * Block * 0.8661f + cell * 0.01f;
        for (int bi = -1; bi < nx + 1; bi += Block)
            for (int bj = -1; bj < ny + 1; bj += Block)
                for (int bk = -1; bk < nz + 1; bk += Block)
                {
                    int ei = Mathf.Min(bi + Block, nx + 1), ej = Mathf.Min(bj + Block, ny + 1), ek = Mathf.Min(bk + Block, nz + 1);
                    var middle = min + new Vector3((bi + ei) * 0.5f * cell, (bj + ej) * 0.5f * cell, (bk + ek) * 0.5f * cell);
                    float d = field(middle);
                    samples++;
                    bool uniform = Mathf.Abs(d) > reach;
                    float sign = d > 0f ? 1e9f : -1e9f;
                    for (int i = bi; i <= ei; i++)
                        for (int j = bj; j <= ej; j++)
                            for (int k = bk; k <= ek; k++)
                            {
                                int c = Corner(i, j, k);
                                if (uniform)
                                {
                                    if (float.IsNaN(value[c])) value[c] = sign;
                                }
                                else if (float.IsNaN(value[c]) || Mathf.Abs(value[c]) >= 1e9f)
                                {
                                    value[c] = field(At(i, j, k));
                                    samples++;
                                }
                            }
                }

        int vx = nx + 2, vy = ny + 2, vz = nz + 2;
        var vertexOf = new int[vx * vy * vz];
        int Cell(int i, int j, int k) => ((i + 1) * vy + (j + 1)) * vz + (k + 1);
        for (int i = -1; i <= nx; i++)
            for (int j = -1; j <= ny; j++)
                for (int k = -1; k <= nz; k++)
                {
                    vertexOf[Cell(i, j, k)] = -1;
                    var sum = Vector3.zero;
                    int crossings = 0;
                    for (int e = 0; e < 12; e++)
                    {
                        var (a, b) = Edges[e];
                        float da = value[Corner(i + a.x, j + a.y, k + a.z)], db = value[Corner(i + b.x, j + b.y, k + b.z)];
                        if ((da < 0f) == (db < 0f)) continue;
                        float t = Mathf.Abs(da) >= 1e9f || Mathf.Abs(db) >= 1e9f ? 0.5f : da / (da - db);
                        sum += Vector3.Lerp(new Vector3(a.x, a.y, a.z), new Vector3(b.x, b.y, b.z), t);
                        crossings++;
                    }
                    if (crossings == 0) continue;
                    var p = At(i, j, k) + sum / crossings * cell;
                    var grad = Gradient(field, p, cell * 0.25f);
                    if (project)
                    {
                        float d = field(p);
                        samples++;
                        float g2 = grad.sqrMagnitude;
                        if (g2 > 1e-6f)
                        {
                            var moved = p - grad * (d / g2);
                            var low = At(i, j, k);
                            p = new Vector3(Mathf.Clamp(moved.x, low.x, low.x + cell), Mathf.Clamp(moved.y, low.y, low.y + cell), Mathf.Clamp(moved.z, low.z, low.z + cell));
                            grad = Gradient(field, p, cell * 0.25f);
                        }
                    }
                    samples += 6;
                    vertexOf[Cell(i, j, k)] = verts.Count;
                    verts.Add(p);
                    normals.Add(grad.sqrMagnitude > 1e-12f ? grad.normalized : Vector3.up);
                    kinds.Add(kindAt == null ? 0 : kindAt(p));
                }

        for (int i = 0; i < nx; i++)
            for (int j = 0; j < ny; j++)
                for (int k = 0; k < nz; k++)
                {
                    float d0 = value[Corner(i, j, k)];
                    if (keep != null && !keep(At(i, j, k))) continue;
                    Quad(d0, value[Corner(i + 1, j, k)], new Vector3(1f, 0f, 0f), vertexOf[Cell(i, j, k)], vertexOf[Cell(i, j - 1, k)], vertexOf[Cell(i, j - 1, k - 1)], vertexOf[Cell(i, j, k - 1)]);
                    Quad(d0, value[Corner(i, j + 1, k)], Vector3.up, vertexOf[Cell(i, j, k)], vertexOf[Cell(i - 1, j, k)], vertexOf[Cell(i - 1, j, k - 1)], vertexOf[Cell(i, j, k - 1)]);
                    Quad(d0, value[Corner(i, j, k + 1)], new Vector3(0f, 0f, 1f), vertexOf[Cell(i, j, k)], vertexOf[Cell(i - 1, j, k)], vertexOf[Cell(i - 1, j - 1, k)], vertexOf[Cell(i, j - 1, k)]);
                }
    }

    void Quad(float d0, float d1, Vector3 axis, int a, int b, int c, int d)
    {
        if ((d0 < 0f) == (d1 < 0f)) return;
        if (a < 0 || b < 0 || c < 0 || d < 0) return;
        var outward = d0 < 0f ? axis : -axis;
        var pa = verts[a];
        bool flip = Vector3.Dot(Vector3.Cross(verts[b] - pa, verts[c] - pa) + Vector3.Cross(verts[c] - pa, verts[d] - pa), outward) < 0f;
        if (flip) (b, d) = (d, b);
        if ((verts[a] - verts[c]).sqrMagnitude <= (verts[b] - verts[d]).sqrMagnitude)
        {
            tris.Add(a); tris.Add(b); tris.Add(c);
            tris.Add(a); tris.Add(c); tris.Add(d);
        }
        else
        {
            tris.Add(a); tris.Add(b); tris.Add(d);
            tris.Add(b); tris.Add(c); tris.Add(d);
        }
    }

    static Vector3 Gradient(Func<Vector3, float> field, Vector3 p, float h)
    {
        float x = field(p + new Vector3(h, 0f, 0f)) - field(p - new Vector3(h, 0f, 0f));
        float y = field(p + new Vector3(0f, h, 0f)) - field(p - new Vector3(0f, h, 0f));
        float z = field(p + new Vector3(0f, 0f, h)) - field(p - new Vector3(0f, 0f, h));
        return new Vector3(x, y, z) / (2f * h);
    }

    static readonly ((int x, int y, int z), (int x, int y, int z))[] Edges =
    {
        ((0, 0, 0), (1, 0, 0)), ((0, 1, 0), (1, 1, 0)), ((0, 0, 1), (1, 0, 1)), ((0, 1, 1), (1, 1, 1)),
        ((0, 0, 0), (0, 1, 0)), ((1, 0, 0), (1, 1, 0)), ((0, 0, 1), (0, 1, 1)), ((1, 0, 1), (1, 1, 1)),
        ((0, 0, 0), (0, 0, 1)), ((1, 0, 0), (1, 0, 1)), ((0, 1, 0), (0, 1, 1)), ((1, 1, 0), (1, 1, 1)),
    };
}
