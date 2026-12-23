// The drawn skin of an island's broken cliffs (#1660), a chunk at a time: a point in every cell of a grid the stone's surface passes through, put where the flat planes found on the cell's edges meet (dual contouring, Ju 2002), so a scar is flat and its edges sharp whatever the grid. A grid edge belongs to one chunk, so chunks laid side by side join; places are snapped to 1/256 m. Each triangle keeps what it is made of.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct StoneFace
{
    public RockSide side;
    public byte young, tone;
    public bool soft, scar;
}

public sealed class BrokenSkin
{
    public const int Cells = 32;

    public readonly List<Vector3> at = new();
    public readonly List<int> tris = new();
    public readonly List<StoneFace> faces = new();
    public int asked;

    readonly BrokenCliffs of;
    readonly BrokenCliffs.Seen seen = new();
    readonly float cell;

    BrokenSkin(BrokenCliffs of, float cell)
    {
        this.of = of;
        this.cell = cell;
    }

    public static float Size(float cell) => Cells * cell;

    public static List<(int x, int y, int z)> Chunks(BrokenCliffs of, float cell)
    {
        float size = Size(cell);
        var spans = new SortedDictionary<(int x, int z), (float lo, float hi)>();
        int q = of.n - 1;
        for (int k = 0; k < q * q; k++)
        {
            if (!of.hole[k]) continue;
            int i = k % q, j = k / q;
            float lo = float.MaxValue, hi = float.MinValue;
            for (int c = 0; c < 4; c++)
            {
                int o = (j + c / 2) * of.n + i + c % 2;
                lo = Mathf.Min(lo, of.heights[o]);
                hi = Mathf.Max(hi, Mathf.Max(of.heights[o], of.heap[o]));
            }
            int x0 = Mathf.FloorToInt((i * of.step - of.half - cell) / size), x1 = Mathf.FloorToInt(((i + 1) * of.step - of.half + cell) / size), z0 = Mathf.FloorToInt((j * of.step - of.half - cell) / size), z1 = Mathf.FloorToInt(((j + 1) * of.step - of.half + cell) / size);
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++) spans[(x, z)] = spans.TryGetValue((x, z), out var had) ? (Mathf.Min(had.lo, lo), Mathf.Max(had.hi, hi)) : (lo, hi);
        }
        var all = new List<(int, int, int)>();
        foreach (var s in spans)
            for (int y = Mathf.FloorToInt((s.Value.lo - BrokenCliffs.Reach) / size); y <= Mathf.FloorToInt((s.Value.hi + cell) / size); y++) all.Add((s.Key.x, y, s.Key.z));
        return all;
    }

    float[] ground, heaped;
    Vector2[] spares;
    bool[] solid;

    const int S = Cells + 2;

    public static BrokenSkin Made(BrokenCliffs of, float cell, int cx, int cy, int cz)
    {
        var skin = new BrokenSkin(of, cell);
        skin.Make(cx * Cells - 1, cy * Cells - 1, cz * Cells - 1);
        return skin;
    }

    bool Asked(int gx, int gy, int gz, int column)
    {
        float y = gy * cell;
        if (y >= ground[column] && y >= heaped[column]) return false;
        asked++;
        int one = Mathf.RoundToInt(cell * BrokenCliffs.Unit);
        return of.At(gx * one, gy * one, gz * one, ground[column], heaped[column], spares[column], seen, out _) != RockSide.Air;
    }

    void Make(int ox, int oy, int oz)
    {
        ground = new float[S * S];
        heaped = new float[S * S];
        spares = new Vector2[S * S];
        solid = new bool[S * S * S];
        bool any = false;
        for (int z = 0; z < S; z++)
            for (int x = 0; x < S; x++)
            {
                float px = (ox + x) * cell, pz = (oz + z) * cell;
                int c = z * S + x;
                ground[c] = of.Ground(px, pz);
                heaped[c] = of.Heap(px, pz);
                spares[c] = of.Spare(px, pz);
                for (int y = 0; y < S; y++) any |= solid[c * S + y] = Asked(ox + x, oy + y, oz + z, c);
            }
        if (!any) return;
        var index = new int[S * S * S];
        Span<Vector3> hits = stackalloc Vector3[12], slopes = stackalloc Vector3[12];
        for (int z = 0; z + 1 < S; z++)
            for (int x = 0; x + 1 < S; x++)
                for (int y = 0; y + 1 < S; y++)
                {
                    int me = (z * S + x) * S + y, sum = 0;
                    index[me] = -1;
                    for (int c = 0; c < 8; c++)
                        if (solid[me + (c & 1) + (c >> 1 & 1) * S + (c >> 2) * S * S]) sum++;
                    if (sum == 0 || sum == 8) continue;
                    float mx = (ox + x + 0.5f) * cell, mz = (oz + z + 0.5f) * cell;
                    if (!of.InHole(mx, mz) && !of.InHole(mx - cell, mz) && !of.InHole(mx + cell, mz) && !of.InHole(mx, mz - cell) && !of.InHole(mx, mz + cell)) continue;
                    int count = 0;
                    for (int axis = 0; axis < 3; axis++)
                        for (int e = 0; e < 4; e++)
                        {
                            int u = e & 1, w = e >> 1, x0 = x + (axis == 0 ? 0 : u), y0 = y + (axis == 1 ? 0 : axis == 0 ? u : w), z0 = z + (axis == 2 ? 0 : w);
                            int p = (z0 * S + x0) * S + y0, r = p + (axis == 0 ? S : axis == 1 ? 1 : S * S);
                            if (solid[p] == solid[r]) continue;
                            Vector3 a = new Vector3(ox + x0, oy + y0, oz + z0) * cell, b = a + new Vector3(axis == 0 ? cell : 0f, axis == 1 ? cell : 0f, axis == 2 ? cell : 0f);
                            Cross(solid[p] ? a : b, solid[p] ? b : a, out hits[count], out slopes[count], out _);
                            count++;
                        }
                    index[me] = at.Count;
                    var corner = new Vector3(ox + x, oy + y, oz + z) * cell;
                    var met = Meet(hits, slopes, count, corner, cell);
                    at.Add(new Vector3(Snap(met.x), Snap(met.y), Snap(met.z)));
                }
        for (int z = 1; z + 1 < S; z++)
            for (int x = 1; x + 1 < S; x++)
                for (int y = 1; y + 1 < S; y++)
                {
                    int me = (z * S + x) * S + y;
                    bool here = solid[me];
                    if (here != solid[me + S]) Quad(here, index[me - 1 - S * S], index[me - S * S], index[me], index[me - 1], me, me + S, ox, oy, oz);
                    if (here != solid[me + 1]) Quad(here, index[me - S - S * S], index[me - S], index[me], index[me - S * S], me, me + 1, ox, oy, oz);
                    if (here != solid[me + S * S]) Quad(here, index[me - S - 1], index[me - 1], index[me], index[me - S], me, me + S * S, ox, oy, oz);
                }
    }

    static float Snap(float v) => Mathf.Floor(v * 256f + 0.5f) / 256f;

    Vector3 Place(int k, int ox, int oy, int oz) => new Vector3(ox + k / S % S, oy + k % S, oz + k / S / S) * cell;

    void Quad(bool here, int a, int b, int c, int d, int from, int to, int ox, int oy, int oz)
    {
        if (a < 0 || b < 0 || c < 0 || d < 0) return;
        Vector3 p = Place(from, ox, oy, oz), q = Place(to, ox, oy, oz);
        Cross(here ? p : q, here ? q : p, out _, out _, out var face);
        if (!here) (b, d) = (d, b);
        if ((at[a] - at[c]).sqrMagnitude <= (at[b] - at[d]).sqrMagnitude) (a, b, c, d) = (b, c, d, a);
        Three(b, c, d, face);
        Three(b, d, a, face);
    }

    void Three(int a, int b, int c, StoneFace face)
    {
        if (Vector3.Cross(at[b] - at[a], at[c] - at[a]).sqrMagnitude < 1e-8f) return;
        tris.Add(a);
        tris.Add(b);
        tris.Add(c);
        faces.Add(face);
    }

    void Cross(Vector3 rock, Vector3 air, out Vector3 hit, out Vector3 n, out StoneFace face)
    {
        BrokenCliffs.Place inside = default, outside = default;
        for (int k = 0; k < 7; k++)
        {
            var half = (rock + air) * 0.5f;
            if (of.At(half, seen, out _) != RockSide.Air) rock = half;
            else air = half;
        }
        of.At(rock, seen, out inside);
        of.At(air, seen, out outside);
        hit = (rock + air) * 0.5f;
        face = new StoneFace { side = inside.side };
        if (inside.piece != null)
        {
            ref readonly var l = ref inside.piece.Leaf(inside.leaf);
            face.soft = l.soft;
            face.tone = (byte)(l.tone >> 2);
        }
        if (outside.piece == null)
        {
            n = of.DrawnSlope(hit.x, hit.z, inside.side == RockSide.Heap);
            return;
        }
        ref readonly var gone = ref outside.piece.Leaf(outside.leaf);
        int x = Mathf.RoundToInt(hit.x * BrokenCliffs.Unit), y = Mathf.RoundToInt(hit.y * BrokenCliffs.Unit), z = Mathf.RoundToInt(hit.z * BrokenCliffs.Unit);
        if (inside.side == RockSide.Heap)
        {
            n = of.DrawnSlope(hit.x, hit.z, true);
            return;
        }
        if (inside.piece == null)
        {
            n = (air - rock).normalized;
            return;
        }
        var inward = of.Inward(x, y, z, seen);
        if (gone.gone)
        {
            face.scar = true;
            face.young = gone.young;
            if (inside.cell == outside.cell && inside.piece.Between(inside.s, inside.y, inside.deep, outside.s, outside.y, outside.deep, out var cut))
            {
                n = of.InWorld(inside, cut, inward).normalized;
                if (Vector3.Dot(n, air - rock) < 0f) n = -n;
                return;
            }
            n = inside.cell != outside.cell ? (air - rock).normalized : of.WornSlope(inside, inward);
            return;
        }
        n = inside.leaf == outside.leaf || inside.cell == outside.cell ? of.WornSlope(inside, inward) : (air - rock).normalized;
    }

    static Vector3 Meet(Span<Vector3> hits, Span<Vector3> slopes, int count, Vector3 corner, float step)
    {
        var mass = Vector3.zero;
        for (int k = 0; k < count; k++) mass += hits[k];
        mass /= count;
        const float soft = 0.05f;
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
        return Vector3.Max(corner, Vector3.Min(corner + Vector3.one * step, p));
    }
}
