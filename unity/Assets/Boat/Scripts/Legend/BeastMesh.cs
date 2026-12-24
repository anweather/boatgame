using System.Collections.Generic;
using UnityEngine;

// A dinosaur's body as triangles, made once from its flesh (K44, BeastFlesh): the skin found on a grid and drawn smooth over it, finer where a face or a foot needs it, each corner carrying the four bones that move it, how deep in shade it lies, and its paint (BeastPaint); and the things that are not flesh laid on it: eyes, lids, claws, feathers. The bones move it in the shader, so nothing of it is touched again.
public sealed class BeastMesh
{
    public readonly List<Vector3> verts = new(), normals = new();
    public readonly List<Color> colours = new();
    public readonly List<Vector4> marks = new(), bones = new(), weights = new();
    public readonly List<int> tris = new();

    public int Tris => tris.Count / 3;

    public delegate void HidePainter(Vector3 at, Vector3 normal, out Color colour, out Vector4 mark);

    const int Block = 6;

    public void Skin(BeastFlesh flesh, int boneCount, float cell, float soft, System.Func<Vector3, bool> keep, HidePainter paint, Vector3 low, Vector3 high)
    {
        low = Vector3.Max(low, flesh.low - Vector3.one * cell * 2f);
        high = Vector3.Min(high, flesh.high + Vector3.one * cell * 2f);
        int nx = Cells(high.x - low.x, cell), ny = Cells(high.y - low.y, cell), nz = Cells(high.z - low.z, cell);
        var field = Field(flesh, low, cell, nx, ny, nz);
        int At(int x, int y, int z) => (z * ny + y) * nx + x;
        var cornerOf = new Dictionary<int, int>();
        int first = verts.Count;
        for (int z = 0; z + 1 < nz; z++)
            for (int y = 0; y + 1 < ny; y++)
                for (int x = 0; x + 1 < nx; x++)
                {
                    int inside = 0, crossings = 0;
                    var sum = Vector3.zero;
                    for (int c = 0; c < 8; c++)
                        if (field[At(x + (c & 1), y + (c >> 1 & 1), z + (c >> 2))] < 0f) inside++;
                    if (inside is 0 or 8) continue;
                    for (int e = 0; e < 12; e++)
                    {
                        int axis = e >> 2, u = e & 1, v = e >> 1 & 1;
                        int ax = axis == 0 ? 0 : u, ay = axis == 1 ? 0 : axis == 0 ? u : v, az = axis == 2 ? 0 : v;
                        float a = field[At(x + ax, y + ay, z + az)], b = field[At(x + ax + (axis == 0 ? 1 : 0), y + ay + (axis == 1 ? 1 : 0), z + az + (axis == 2 ? 1 : 0))];
                        if (a < 0f == b < 0f) continue;
                        float t = a / (a - b);
                        sum += new Vector3(ax + (axis == 0 ? t : 0f), ay + (axis == 1 ? t : 0f), az + (axis == 2 ? t : 0f));
                        crossings++;
                    }
                    var p = low + (new Vector3(x, y, z) + sum / crossings) * cell;
                    if (!keep(p)) continue;
                    cornerOf[At(x, y, z)] = verts.Count;
                    verts.Add(p);
                }
        Quads(field, cornerOf, nx, ny, nz);
        Finished(flesh, boneCount, cell, soft, paint, first);
    }

    static int Cells(float wide, float cell) => Mathf.Max(3, Mathf.CeilToInt(wide / cell) + 1);

    static float[] Field(BeastFlesh flesh, Vector3 low, float cell, int nx, int ny, int nz)
    {
        var field = new float[nx * ny * nz];
        int layers = (nz + Block - 1) / Block;
        float round = Block * cell * 0.87f;
        GridRows.Each(layers, k =>
        {
            var all = new int[flesh.Count];
            for (int i = 0; i < all.Length; i++) all[i] = i;
            var near = new int[flesh.Count];
            for (int by = 0; by < ny; by += Block)
                for (int bx = 0; bx < nx; bx += Block)
                {
                    var middle = low + new Vector3(bx + Block * 0.5f, by + Block * 0.5f, k * Block + Block * 0.5f) * cell;
                    int count = flesh.Near(middle, round + cell * 2f, near);
                    float d = count == 0 ? 1e3f : flesh.At(middle, near, count);
                    bool far = Mathf.Abs(d) > round * 1.6f + cell * 2f;
                    for (int z = k * Block; z < Mathf.Min(nz, (k + 1) * Block); z++)
                        for (int y = by; y < Mathf.Min(ny, by + Block); y++)
                            for (int x = bx; x < Mathf.Min(nx, bx + Block); x++) field[(z * ny + y) * nx + x] = far ? d : flesh.At(low + new Vector3(x, y, z) * cell, near, count);
                }
        });
        return field;
    }

    void Quads(float[] field, Dictionary<int, int> cornerOf, int nx, int ny, int nz)
    {
        int sx = 1, sy = nx, sz = nx * ny;
        for (int z = 1; z + 1 < nz; z++)
            for (int y = 1; y + 1 < ny; y++)
                for (int x = 1; x + 1 < nx; x++)
                {
                    int at = (z * ny + y) * nx + x;
                    bool inside = field[at] < 0f;
                    if (inside != field[at + sx] < 0f) Quad(cornerOf, at, sy, sz, inside);
                    if (inside != field[at + sy] < 0f) Quad(cornerOf, at, sz, sx, inside);
                    if (inside != field[at + sz] < 0f) Quad(cornerOf, at, sx, sy, inside);
                }
    }

    void Quad(Dictionary<int, int> cornerOf, int at, int u, int v, bool inside)
    {
        if (!cornerOf.TryGetValue(at, out int a) || !cornerOf.TryGetValue(at - u, out int b) || !cornerOf.TryGetValue(at - u - v, out int c) || !cornerOf.TryGetValue(at - v, out int d)) return;
        if (inside) tris.AddRange(new[] { a, b, c, a, c, d });
        else tris.AddRange(new[] { a, c, b, a, d, c });
    }

    void Finished(BeastFlesh flesh, int boneCount, float cell, float soft, HidePainter paint, int first)
    {
        int count = verts.Count - first;
        var at = new Vector3[count];
        for (int i = 0; i < count; i++) at[i] = verts[first + i];
        var ns = new Vector3[count];
        var cs = new Color[count];
        var ms = new Vector4[count];
        var bs = new int[count * 4];
        var ws = new float[count * 4];
        const int Rows = 64;
        GridRows.Each(Rows, row =>
        {
            var near = new int[flesh.Count];
            var sums = new float[boneCount];
            for (int i = row * count / Rows; i < (row + 1) * count / Rows; i++)
            {
                var p = at[i];
                float reach = cell * 5f;
                int n = flesh.Near(p, reach * 1.2f, near);
                float F(Vector3 q) => flesh.At(q, near, n);
                float e = cell * 0.35f;
                for (int turn = 0; turn < 3; turn++)
                {
                    var g = new Vector3(F(p + Vector3.right * e) - F(p - Vector3.right * e), F(p + Vector3.up * e) - F(p - Vector3.up * e), F(p + Vector3.forward * e) - F(p - Vector3.forward * e));
                    ns[i] = g.sqrMagnitude > 1e-12f ? g.normalized : Vector3.up;
                    if (turn < 2) p -= ns[i] * Mathf.Clamp(F(p), -cell * 0.5f, cell * 0.5f);
                }
                at[i] = p;
                float open = 0f;
                for (int k = 1; k <= 3; k++) open += Mathf.Clamp01(F(p + ns[i] * (reach * k / 3f)) / (reach * k / 3f)) * (k == 1 ? 0.5f : k == 2 ? 0.3f : 0.2f);
                paint(p, ns[i], out cs[i], out ms[i]);
                cs[i].a = Mathf.Lerp(0.25f, 1f, open);
                flesh.Bones(p, soft, sums, bs, ws, i);
            }
        });
        for (int i = 0; i < count; i++)
        {
            verts[first + i] = at[i];
            normals.Add(ns[i]);
            colours.Add(cs[i]);
            marks.Add(ms[i]);
            bones.Add(new Vector4(bs[i * 4], bs[i * 4 + 1], bs[i * 4 + 2], bs[i * 4 + 3]));
            weights.Add(new Vector4(ws[i * 4], ws[i * 4 + 1], ws[i * 4 + 2], ws[i * 4 + 3]));
        }
    }

    int Corner(Vector3 at, Vector3 normal, Color colour, Vector4 mark, int bone)
    {
        verts.Add(at);
        normals.Add(normal);
        colours.Add(colour);
        marks.Add(mark);
        bones.Add(new Vector4(bone, 0f, 0f, 0f));
        weights.Add(new Vector4(1f, 0f, 0f, 0f));
        return verts.Count - 1;
    }

    public void Ball(Vector3 at, float size, Vector3 toward, float open, int rings, int sides, Color colour, Vector4 mark, int bone)
    {
        var side = Vector3.Cross(Mathf.Abs(toward.y) > 0.9f ? Vector3.forward : Vector3.up, toward).normalized;
        var up = Vector3.Cross(toward, side);
        int first = verts.Count;
        for (int r = 0; r <= rings; r++)
            for (int s = 0; s < sides; s++)
            {
                float a = open * r / rings, b = s * Mathf.PI * 2f / sides;
                var n = toward * Mathf.Cos(a) + (side * Mathf.Cos(b) + up * Mathf.Sin(b)) * Mathf.Sin(a);
                Corner(at + n * size, n, colour, mark, bone);
            }
        for (int r = 0; r < rings; r++)
            for (int s = 0; s < sides; s++)
            {
                int a = first + r * sides + s, b = first + r * sides + (s + 1) % sides;
                tris.AddRange(new[] { a, a + sides, b, b, a + sides, b + sides });
            }
    }

    public void Claw(Vector3 root, Vector3 tip, Vector3 bulge, float thick, int sides, Color colour, Vector4 mark, int bone)
    {
        int first = verts.Count;
        const int Rings = 4;
        for (int r = 0; r <= Rings; r++)
        {
            float t = r / (float)Rings;
            Vector3 at = Vector3.Lerp(root, tip, t) + bulge * (4f * t * (1f - t)), way = (tip - root + bulge * (4f * (1f - 2f * t))).normalized;
            var side = Vector3.Cross(Mathf.Abs(way.y) > 0.9f ? Vector3.forward : Vector3.up, way).normalized;
            var up = Vector3.Cross(way, side);
            for (int s = 0; s < sides; s++)
            {
                float b = s * Mathf.PI * 2f / sides;
                var n = side * Mathf.Cos(b) + up * Mathf.Sin(b);
                Corner(at + (side * (Mathf.Cos(b) * 0.7f) + up * Mathf.Sin(b)) * (thick * Mathf.Sqrt(1.02f - t)), n, colour, mark, bone);
            }
        }
        for (int r = 0; r < Rings; r++)
            for (int s = 0; s < sides; s++)
            {
                int a = first + r * sides + s, b = first + r * sides + (s + 1) % sides;
                tris.AddRange(new[] { a, b, a + sides, b, b + sides, a + sides });
            }
    }

    public void Feather(Vector3 root, Vector3 tip, Vector3 flat, float wide, Color low, Color end, Vector4 mark, int bone, int tipBone)
    {
        var way = tip - root;
        var side = Vector3.Cross(flat, way).normalized;
        int first = verts.Count;
        for (int r = 0; r < 4; r++)
        {
            float t = r / 3f, w = wide * (r == 0 ? 0.35f : r == 1 ? 1f : r == 2 ? 0.85f : 0.12f);
            var at = root + way * t + flat * (wide * 0.7f * t * t);
            for (int s = -1; s <= 1; s++)
            {
                int c = Corner(at + side * (w * s) - flat * (Mathf.Abs(s) * w * 0.25f), (flat + side * (s * 0.35f)).normalized, Color.Lerp(low, end, t), mark.w == BeastPaint.Vane ? new Vector4(mark.x, s, t, mark.w) : mark, bone);
                bones[c] = new Vector4(bone, tipBone, 0f, 0f);
                weights[c] = new Vector4(1f - t * 0.8f, t * 0.8f, 0f, 0f);
            }
        }
        for (int r = 0; r < 3; r++)
            for (int s = 0; s < 2; s++)
            {
                int a = first + r * 3 + s;
                tris.AddRange(new[] { a, a + 3, a + 1, a + 1, a + 3, a + 4 });
            }
    }

    public void Carried(Matrix4x4[] rows, int from, Vector3[] points, Vector3[] facing)
    {
        for (int i = 0; i < verts.Count; i++)
        {
            Vector3 at = Vector3.zero, n = Vector3.zero;
            for (int k = 0; k < 4; k++)
            {
                float w = k == 0 ? weights[i].x : k == 1 ? weights[i].y : k == 2 ? weights[i].z : weights[i].w;
                if (w <= 0f) continue;
                var m = rows[from + (int)(k == 0 ? bones[i].x : k == 1 ? bones[i].y : k == 2 ? bones[i].z : bones[i].w)];
                at += m.MultiplyPoint3x4(verts[i]) * w;
                n += m.MultiplyVector(normals[i]) * w;
            }
            points[i] = at;
            facing[i] = n.normalized;
        }
    }
}
