// The drawn skin of what is left (#1661): a grid laid over the rock, a point in every cell the surface passes through, put where the flat planes found on the cell's edges meet (dual contouring, Ju 2002). A crossing between two blocks takes the crack's own plane out of the tree, so a scar is flat and its edges sharp whatever the grid; a crossing within one block takes the old face's slope.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class RockSkin
{
    public readonly List<Vector3> at = new();
    public readonly List<int> tris = new();

    readonly RockTree tree;
    readonly Func<Vector3, float> face;
    readonly bool[] gone;
    float small;

    public RockSkin(RockTree tree, bool[] gone, Func<Vector3, float> face)
    {
        this.tree = tree;
        this.gone = gone;
        this.face = face;
    }

    public bool Solid(Vector3 p) => face(p) < 0f && (gone == null || !gone[tree.LeafAt(p)]);

    public Vector3 Slope(Vector3 p)
    {
        const float e = 0.06f;
        return new Vector3(face(p + Vector3.right * e) - face(p - Vector3.right * e), face(p + Vector3.up * e) - face(p - Vector3.up * e), face(p + Vector3.forward * e) - face(p - Vector3.forward * e)).normalized;
    }

    public void Cross(Vector3 rock, Vector3 air, out Vector3 at, out Vector3 n, int halves = 9)
    {
        for (int k = 0; k < halves; k++)
        {
            var half = (rock + air) * 0.5f;
            if (Solid(half)) rock = half;
            else air = half;
        }
        at = (rock + air) * 0.5f;
        if (tree != null && tree.LeafAt(rock) != tree.LeafAt(air))
        {
            if ((gone == null || !gone[tree.LeafAt(air)]) && face(air) < small)
            {
                n = Slope(rock);
                return;
            }
            var cut = tree.Between(rock, air);
            n = Vector3.Dot(cut.n, air - rock) >= 0f ? cut.n : -cut.n;
            return;
        }
        n = Slope(at);
    }

    public RockSkin Made(Vector3 lo, Vector3 hi, float step)
    {
        const int B = 8;
        small = 0.45f * step;
        int nx = Mathf.CeilToInt((hi.x - lo.x) / step / B), ny = Mathf.CeilToInt((hi.y - lo.y) / step / B), nz = Mathf.CeilToInt((hi.z - lo.z) / step / B);
        float wide = B * step, reach = wide * 0.87f;
        var active = new ConcurrentBag<int>();
        Parallel.For(0, nz, k =>
        {
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                {
                    var c = lo + new Vector3((i + 0.5f) * wide, (j + 0.5f) * wide, (k + 0.5f) * wide);
                    float f = face(c);
                    if (f > reach * 1.6f + 0.8f) continue;
                    if (f < -(reach * 1.6f + 0.8f))
                    {
                        if (gone == null || f < -900f) continue;
                        bool any = false;
                        for (int t = 0; t < 27 && !any; t++) any = gone[tree.LeafAt(c + new Vector3(t % 3 - 1, t / 3 % 3 - 1, t / 9 - 1) * (wide * 0.5f))];
                        if (!any) continue;
                    }
                    active.Add((k * ny + j) * nx + i);
                }
        });
        const int S = B + 1;
        bool[] Asked(int id)
        {
            int i = id % nx, j = id / nx % ny, k = id / nx / ny;
            var s = new bool[S * S * S];
            var o = lo + new Vector3(i * wide, j * wide, k * wide);
            for (int z = 0; z < S; z++)
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++) s[(z * S + y) * S + x] = Solid(o + new Vector3(x * step, y * step, z * step));
            return s;
        }
        var asked = new Dictionary<int, bool[]>();
        var fresh = active.ToArray();
        while (fresh.Length > 0)
        {
            var found = new bool[fresh.Length][];
            Parallel.For(0, fresh.Length, a => found[a] = Asked(fresh[a]));
            for (int a = 0; a < fresh.Length; a++) asked[fresh[a]] = found[a];
            var next = new HashSet<int>();
            for (int a = 0; a < fresh.Length; a++)
                for (int side = 0; side < 6; side++)
                {
                    if (!Broken(found[a], side, S)) continue;
                    int i = fresh[a] % nx, j = fresh[a] / nx % ny, k = fresh[a] / nx / ny, way = (side & 1) == 0 ? -1 : 1;
                    if (side < 2) i += way;
                    else if (side < 4) j += way;
                    else k += way;
                    int id = (k * ny + j) * nx + i;
                    if (i >= 0 && j >= 0 && k >= 0 && i < nx && j < ny && k < nz && !asked.ContainsKey(id)) next.Add(id);
                }
            fresh = new int[next.Count];
            next.CopyTo(fresh);
        }
        var ids = new int[asked.Count];
        asked.Keys.CopyTo(ids, 0);
        Array.Sort(ids);
        var where = new Dictionary<int, int>();
        for (int i = 0; i < ids.Length; i++) where[ids[i]] = i;
        var solid = new bool[ids.Length][];
        var points = new Vector3[ids.Length][];
        for (int a = 0; a < ids.Length; a++) solid[a] = asked[ids[a]];
        Parallel.For(0, ids.Length, a =>
        {
            int id = ids[a], i = id % nx, j = id / nx % ny, k = id / nx / ny;
            var s = solid[a];
            var o = lo + new Vector3(i * wide, j * wide, k * wide);
            Vector3 P(int x, int y, int z) => o + new Vector3(x * step, y * step, z * step);
            var v = points[a] = new Vector3[B * B * B];
            Span<Vector3> hits = stackalloc Vector3[12], slopes = stackalloc Vector3[12];
            for (int z = 0; z < B; z++)
                for (int y = 0; y < B; y++)
                    for (int x = 0; x < B; x++)
                    {
                        int count = 0;
                        for (int axis = 0; axis < 3; axis++)
                            for (int e = 0; e < 4; e++)
                            {
                                int u = e & 1, w = e >> 1;
                                int x0 = x + (axis == 0 ? 0 : u), y0 = y + (axis == 1 ? 0 : axis == 0 ? u : w), z0 = z + (axis == 2 ? 0 : w);
                                int x1 = x0 + (axis == 0 ? 1 : 0), y1 = y0 + (axis == 1 ? 1 : 0), z1 = z0 + (axis == 2 ? 1 : 0);
                                bool p = s[(z0 * S + y0) * S + x0], q = s[(z1 * S + y1) * S + x1];
                                if (p == q) continue;
                                Cross(P(p ? x0 : x1, p ? y0 : y1, p ? z0 : z1), P(p ? x1 : x0, p ? y1 : y0, p ? z1 : z0), out hits[count], out slopes[count]);
                                count++;
                            }
                        if (count == 0) continue;
                        v[(z * B + y) * B + x] = Meet(hits, slopes, count, P(x, y, z), step);
                    }
        });
        var index = new int[ids.Length][];
        for (int a = 0; a < ids.Length; a++)
        {
            index[a] = new int[B * B * B];
            for (int c = 0; c < B * B * B; c++)
            {
                if (points[a][c] == default)
                {
                    index[a][c] = -1;
                    continue;
                }
                index[a][c] = at.Count;
                at.Add(points[a][c]);
            }
        }
        int Point(int x, int y, int z)
        {
            if (x < 0 || y < 0 || z < 0 || x >= nx * B || y >= ny * B || z >= nz * B) return -1;
            return where.TryGetValue((z / B * ny + y / B) * nx + x / B, out int a) ? index[a][(z % B * B + y % B) * B + x % B] : -1;
        }
        for (int a = 0; a < ids.Length; a++)
        {
            int id = ids[a], i = id % nx * B, j = id / nx % ny * B, k = id / nx / ny * B;
            var s = solid[a];
            for (int z = 0; z < B; z++)
                for (int y = 0; y < B; y++)
                    for (int x = 0; x < B; x++)
                    {
                        bool here = s[(z * S + y) * S + x];
                        int gx = i + x, gy = j + y, gz = k + z;
                        if (here != s[(z * S + y) * S + x + 1]) Quad(here, Point(gx, gy - 1, gz - 1), Point(gx, gy, gz - 1), Point(gx, gy, gz), Point(gx, gy - 1, gz));
                        if (here != s[(z * S + y + 1) * S + x]) Quad(here, Point(gx - 1, gy, gz - 1), Point(gx - 1, gy, gz), Point(gx, gy, gz), Point(gx, gy, gz - 1));
                        if (here != s[((z + 1) * S + y) * S + x]) Quad(here, Point(gx - 1, gy - 1, gz), Point(gx, gy - 1, gz), Point(gx, gy, gz), Point(gx - 1, gy, gz));
                    }
        }
        return this;
    }

    static bool Broken(bool[] s, int side, int S)
    {
        int at = (side & 1) == 0 ? 0 : S - 1;
        bool first = s[side < 2 ? at : side < 4 ? at * S : at * S * S];
        for (int u = 0; u < S; u++)
            for (int v = 0; v < S; v++)
                if (s[side < 2 ? (u * S + v) * S + at : side < 4 ? (u * S + at) * S + v : (at * S + u) * S + v] != first) return true;
        return false;
    }

    void Quad(bool turned, int a, int b, int c, int d)
    {
        if (a < 0 || b < 0 || c < 0 || d < 0) return;
        if (!turned) (b, d) = (d, b);
        if ((at[a] - at[c]).sqrMagnitude <= (at[b] - at[d]).sqrMagnitude) tris.AddRange(new[] { a, b, c, a, c, d });
        else tris.AddRange(new[] { b, c, d, b, d, a });
    }

    static Vector3 Meet(Span<Vector3> hits, Span<Vector3> slopes, int count, Vector3 corner, float step)
    {
        var mass = Vector3.zero;
        for (int k = 0; k < count; k++) mass += hits[k];
        mass /= count;
        const float soft = 0.02f;
        float xx = soft, yy = soft, zz = soft, xy = 0f, xz = 0f, yz = 0f, bx = 0f, by = 0f, bz = 0f;
        for (int k = 0; k < count; k++)
        {
            var n = slopes[k];
            float d = Vector3.Dot(n, hits[k] - mass);
            xx += n.x * n.x;
            yy += n.y * n.y;
            zz += n.z * n.z;
            xy += n.x * n.y;
            xz += n.x * n.z;
            yz += n.y * n.z;
            bx += n.x * d;
            by += n.y * d;
            bz += n.z * d;
        }
        float a = yy * zz - yz * yz, b = xz * yz - xy * zz, c = xy * yz - xz * yy, det = xx * a + xy * b + xz * c;
        var p = mass;
        if (Mathf.Abs(det) > 1e-9f)
        {
            float e = xx * zz - xz * xz, f = xy * xz - xx * yz, g = xx * yy - xy * xy;
            p += new Vector3(a * bx + b * by + c * bz, b * bx + e * by + f * bz, c * bx + f * by + g * bz) / det;
        }
        return Vector3.Max(corner - Vector3.one * (step * 0.02f), Vector3.Min(corner + Vector3.one * (step * 1.02f), p));
    }
}
