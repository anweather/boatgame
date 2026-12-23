// The drawn skin of an island's broken cliffs (#1660), a chunk at a time: a point in every cell of a grid the stone's surface passes through, put where the flat planes found on the cell's edges meet (dual contouring, Ju 2002), so a scar is flat and its edges sharp whatever the grid. A grid edge belongs to one chunk, so chunks laid side by side join; places are snapped to 1/256 m. A bit of rock that touches nothing (a chip left in the air when what held it fell) is left out, followed across the chunk's border so that both chunks it lies in say the same. Each triangle keeps what it is made of.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct StoneFace
{
    public RockSide side;
    public byte young, tone;
    public bool soft, scar, column;
}

public sealed class BrokenSkin
{
    public const int Cells = 32;

    public readonly List<Vector3> at = new();
    public readonly List<int> tris = new();
    public readonly List<StoneFace> faces = new();
    public int asked;

    readonly BrokenCliffs of;
    readonly BrokenCliffs.Seen seen;
    readonly float cell;

    BrokenSkin(BrokenCliffs of, float cell)
    {
        this.of = of;
        this.cell = cell;
        seen = new BrokenCliffs.Seen(cell >= 2f);
    }

    public static float Size(float cell) => Cells * cell;

    public static List<(int x, int y, int z)> Chunks(BrokenCliffs of, float cell)
    {
        float size = Size(cell);
        var spans = new SortedDictionary<(int x, int z), (float lo, float hi)>();
        int q = of.n - 1;
        var low = LowestBeside(of);
        for (int k = 0; k < q * q; k++)
        {
            if (!of.hole[k]) continue;
            int i = k % q, j = k / q;
            float lo = low[j * of.n + i], hi = float.MinValue;
            for (int c = 0; c < 4; c++)
            {
                int o = (j + c / 2) * of.n + i + c % 2;
                hi = Mathf.Max(hi, Mathf.Max(of.heights[o], of.heap[o]));
            }
            int x0 = Mathf.FloorToInt((i * of.step - of.half - cell) / size), x1 = Mathf.FloorToInt(((i + 1) * of.step - of.half + cell) / size), z0 = Mathf.FloorToInt((j * of.step - of.half - cell) / size), z1 = Mathf.FloorToInt(((j + 1) * of.step - of.half + cell) / size);
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++) spans[(x, z)] = spans.TryGetValue((x, z), out var had) ? (Mathf.Min(had.lo, lo), Mathf.Max(had.hi, hi)) : (lo, hi);
        }
        var all = new List<(int, int, int)>();
        foreach (var s in spans)
            for (int y = Mathf.FloorToInt((s.Value.lo - BrokenCliffs.CutsTo) / size); y <= Mathf.FloorToInt((s.Value.hi + cell) / size); y++) all.Add((s.Key.x, y, s.Key.z));
        return all;
    }

    const float Undercut = BrokenCliffs.CutsTo + BrokenCliffs.Gully + 2f;

    static float[] LowestBeside(BrokenCliffs of)
    {
        int n = of.n, around = Mathf.CeilToInt(Undercut / of.step) + 1;
        float[] along = new float[n * n], low = new float[n * n];
        for (int k = 0; k < low.Length; k++)
        {
            int i = k % n, row = k - i;
            along[k] = of.heights[k];
            for (int a = Mathf.Max(0, i - around); a <= Mathf.Min(n - 1, i + around); a++) along[k] = Mathf.Min(along[k], of.heights[row + a]);
        }
        for (int k = 0; k < low.Length; k++)
        {
            int i = k % n, j = k / n;
            low[k] = along[k];
            if (j == n - 1 || i == n - 1 || !of.hole[j * (n - 1) + i]) continue;
            for (int b = Mathf.Max(0, j - around); b <= Mathf.Min(n - 1, j + around); b++) low[k] = Mathf.Min(low[k], along[b * n + i]);
        }
        return low;
    }

    readonly List<bool> sides = new();
    float[] ground, heaped;
    KeptHere[] spares;
    bool[] solid;
    readonly Dictionary<int, int> crossed = new();
    readonly List<(Vector3 at, Vector3 n, StoneFace face)> crossings = new();

    const int S = Cells + 2;

    public const float Slack = 0.035f;

    public static BrokenSkin Made(BrokenCliffs of, float cell, int cx, int cy, int cz, bool merged = true)
    {
        var skin = new BrokenSkin(of, cell);
        skin.Make(cx * Cells - 1, cy * Cells - 1, cz * Cells - 1);
        skin.LetGo();
        if (merged) FlatFaces.Merge(skin.at, skin.tris, skin.faces, skin.sides, Slack * (0.5f + 0.5f * cell));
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

    int originX, originZ;

    void Make(int ox, int oy, int oz)
    {
        (originX, originZ) = (ox, oz);
        ground = new float[S * S];
        heaped = new float[S * S];
        spares = new KeptHere[S * S];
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
        DropChips(oy, oz, ox);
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
                            if (!crossed.TryGetValue(p * 3 + axis, out int known))
                            {
                                Cross(solid[p] ? a : b, solid[p] ? b : a, out var hit, out var slope, out var made);
                                crossed[p * 3 + axis] = known = crossings.Count;
                                crossings.Add((hit, slope, made));
                            }
                            (hits[count], slopes[count], _) = crossings[known];
                            count++;
                        }
                    index[me] = at.Count;
                    sides.Add(x == 0 || y == 0 || z == 0 || x == S - 2 || y == S - 2 || z == S - 2);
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
                    if (here != solid[me + S]) Quad(here, index[me - 1 - S * S], index[me - S * S], index[me], index[me - 1], me * 3);
                    if (here != solid[me + 1]) Quad(here, index[me - S - S * S], index[me - S], index[me], index[me - S * S], me * 3 + 1);
                    if (here != solid[me + S * S]) Quad(here, index[me - S - 1], index[me - 1], index[me], index[me - S], me * 3 + 2);
                }
    }

    public const int ChipCells = 40;

    static readonly (int x, int y, int z)[] around = Around();

    static (int, int, int)[] Around()
    {
        var all = new List<(int, int, int)>();
        for (int k = 0; k < 27; k++)
            if (k != 13) all.Add((k % 3 - 1, k / 3 % 3 - 1, k / 9 - 1));
        return all.ToArray();
    }

    void DropChips(int oy, int oz, int ox)
    {
        var known = new bool[solid.Length];
        var line = new List<int>();
        for (int from = 0; from < solid.Length; from++)
        {
            if (!solid[from] || known[from]) continue;
            line.Clear();
            line.Add(from);
            known[from] = true;
            bool side = false;
            for (int at = 0; at < line.Count; at++)
            {
                int k = line[at], y = k % S, x = k / S % S, z = k / (S * S);
                foreach (var (dx, dy, dz) in around)
                {
                    int a = x + dx, b = y + dy, c = z + dz;
                    if (a < 0 || b < 0 || c < 0 || a >= S || b >= S || c >= S)
                    {
                        side = true;
                        continue;
                    }
                    int o = (c * S + a) * S + b;
                    if (!solid[o] || known[o]) continue;
                    known[o] = true;
                    line.Add(o);
                }
            }
            if (line.Count > ChipCells || side && !Alone(line, ox, oy, oz)) continue;
            foreach (int k in line) solid[k] = false;
        }
    }

    bool Alone(List<int> chip, int ox, int oy, int oz)
    {
        var known = new HashSet<(int, int, int)>();
        var line = new List<(int x, int y, int z)>();
        foreach (int k in chip)
        {
            var at = (ox + k / S % S, oy + k % S, oz + k / (S * S));
            known.Add(at);
            line.Add(at);
        }
        for (int at = 0; at < line.Count; at++)
        {
            if (line.Count > ChipCells) return false;
            var (x, y, z) = line[at];
            foreach (var (dx, dy, dz) in around)
            {
                var o = (x + dx, y + dy, z + dz);
                if (known.Add(o) && SolidAt(o.Item1, o.Item2, o.Item3)) line.Add(o);
            }
        }
        return true;
    }

    bool SolidAt(int gx, int gy, int gz)
    {
        float px = gx * cell, pz = gz * cell, y = gy * cell, low = of.Ground(px, pz), heap = of.Heap(px, pz);
        if (y >= low && y >= heap) return false;
        int one = Mathf.RoundToInt(cell * BrokenCliffs.Unit);
        return of.At(gx * one, gy * one, gz * one, low, heap, of.Spare(px, pz), seen, out _) != RockSide.Air;
    }

    void LetGo()
    {
        int n = at.Count;
        var up = new int[n];
        for (int k = 0; k < n; k++) up[k] = k;
        int Root(int k)
        {
            while (up[k] != k) k = up[k] = up[up[k]];
            return k;
        }
        for (int k = 0; k < tris.Count; k += 3)
        {
            int a = Root(tris[k]);
            up[Root(tris[k + 1])] = a;
            up[Root(tris[k + 2])] = a;
        }
        var held = new bool[n];
        bool all = true;
        for (int k = 0; k < n; k++) held[Root(k)] |= sides[k];
        for (int k = 0; k < tris.Count && all; k += 3) all = held[Root(tris[k])];
        if (all) return;
        int kept = 0;
        for (int f = 0; f < faces.Count; f++)
        {
            if (!held[Root(tris[3 * f])]) continue;
            for (int c = 0; c < 3; c++) tris[3 * kept + c] = tris[3 * f + c];
            faces[kept++] = faces[f];
        }
        tris.RemoveRange(3 * kept, tris.Count - 3 * kept);
        faces.RemoveRange(kept, faces.Count - kept);
    }

    static float Snap(float v) => Mathf.Floor(v * 256f + 0.5f) / 256f;

    void Quad(bool here, int a, int b, int c, int d, int edge)
    {
        if (a < 0 || b < 0 || c < 0 || d < 0) return;
        var face = crossings[crossed[edge]].face;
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
        bool upright = rock.x == air.x && rock.z == air.z;
        int column = (Mathf.RoundToInt(rock.z / cell) - originZ) * S + Mathf.RoundToInt(rock.x / cell) - originX;
        float gr = ground[column], hr = heaped[column];
        var sr = spares[column];
        RockSide At(Vector3 p, out BrokenCliffs.Place place) => upright ? of.At(p, gr, hr, sr, seen, out place) : of.At(p, seen, out place);
        for (int k = 0; k < 5; k++)
        {
            var half = (rock + air) * 0.5f;
            if (At(half, out _) != RockSide.Air) rock = half;
            else air = half;
        }
        var way = (air - rock).normalized;
        At(rock, out var inside);
        At(air, out var outside);
        hit = (rock + air) * 0.5f;
        face = new StoneFace { side = inside.side };
        if (inside.piece != null)
        {
            ref readonly var l = ref inside.piece.Leaf(inside.leaf);
            face.soft = l.soft;
            face.tone = (byte)(l.tone >> 2);
        }
        if (inside.side == RockSide.Heap)
        {
            n = of.HeapSlope(hit.x, hit.z, way, out var stone, out bool old);
            face.tone = stone.tone;
            face.young = (byte)(old ? 0 : 1 + (stone.stone & 3));
            return;
        }
        if (outside.piece == null)
        {
            n = of.DrawnSlope(hit.x, hit.z);
            return;
        }
        if (inside.piece == null)
        {
            n = Vector3.zero;
            return;
        }
        ref readonly var gone = ref outside.piece.Leaf(outside.leaf);
        if (gone.gone)
        {
            face.scar = true;
            face.young = gone.young;
        }
        if (outside.piece.cut == WallCut.Shells)
        {
            n = Vector3.zero;
            return;
        }
        if (inside.drum.high > 0 && outside.drum.high > 0)
        {
            face.tone = inside.drum.Tone;
            face.column = true;
            if (inside.drum.OneColumn(outside.drum)) n = way;
            else n = new Vector3(outside.drum.x - inside.drum.x, 0f, outside.drum.z - inside.drum.z).normalized;
            return;
        }
        if (inside.cell != outside.cell)
        {
            n = Beside(inside, outside, air - rock);
            return;
        }
        int x = Mathf.RoundToInt(hit.x * BrokenCliffs.Unit), y = Mathf.RoundToInt(hit.y * BrokenCliffs.Unit), z = Mathf.RoundToInt(hit.z * BrokenCliffs.Unit);
        var inward = of.Inward(x, y, z, seen);
        if (inside.leaf != outside.leaf && !BrokenCliffs.WornAway(outside, inside) && inside.piece.Between(inside.s, inside.y, inside.deep, outside.s, outside.y, outside.deep, out var cut))
        {
            n = of.InWorld(inside, cut, inward).normalized;
            if (Vector3.Dot(n, air - rock) < 0f) n = -n;
            return;
        }
        n = of.WornSlope(inside, inward);
    }

    static Vector3 Beside(in BrokenCliffs.Place a, in BrokenCliffs.Place b, Vector3 way)
    {
        if (a.cx == b.cx && a.cz == b.cz)
        {
            if (a.part == b.part) return way.normalized;
            var side = new Vector3(-a.oz, 0f, a.ox).normalized;
            return Vector3.Dot(side, way) < 0f ? -side : side;
        }
        var n = new Vector3(b.cx - a.cx, 0f, b.cz - a.cz).normalized;
        return Vector3.Dot(n, way) > 0f ? n : way.normalized;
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
