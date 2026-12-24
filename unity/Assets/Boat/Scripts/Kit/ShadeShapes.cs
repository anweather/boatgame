using System;
using System.Collections.Generic;
using UnityEngine;

// The few plain shapes that stand in for what throws a shade by lamplight (-shade-by-lamplight, #1739, ShadeShape), found in the meshes themselves so that nothing has to be told twice: triangles that hang together are a piece, pieces that touch and fill their own outline from above and from two sides are one thing (a chest, a jar), and what is left is a limb (long and thin), a round (a jar, a pot) or a box. Left out are what is too small to miss, floors and what lies flat, and what is as large as a wall. Worked out once, on a worker, for what stands near a lamp.
public static class ShadeShapes
{
    public const float Least = 0.16f, Most = 2.4f, LyingMost = 1.3f, PlankWide = 0.12f, SheetMost = 0.6f, SheetThick = 0.2f, SheetHigh = 0.6f, PostMost = 40f, Flat = 0.045f, FloorOver = 5f, FloorCell = 0.25f, FloorLevel = 0.03f, Touch = 0.012f, Within = 0.9f, RoundWithin = 0.8f, NearLamp = 5.5f;
    const float Weld = 0.002f, Limb = 3.2f, Filled = 0.72f, Whole = 1.5f;
    const int Cells = 10;

    sealed class Piece
    {
        public Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        public readonly List<Vector3> corners = new();
        public float Volume => Mathf.Max((hi.x - lo.x) * (hi.y - lo.y) * (hi.z - lo.z), 0f);

        public void Take(Vector3 v)
        {
            corners.Add(v);
            lo = Vector3.Min(lo, v);
            hi = Vector3.Max(hi, v);
        }
    }

    public static List<ShadeShape> Of(IReadOnlyList<(IReadOnlyList<Vector3> vertices, IReadOnlyList<int> triangles)> skins, IReadOnlyList<Vector3> lamps, Func<Vector3, Vector3> laid = null)
    {
        var kept = new List<Vector3>();
        var parent = new List<int>();
        var at = new Dictionary<(int, int, int), int>();
        int Root(int i)
        {
            while (parent[i] != i) i = parent[i] = parent[parent[i]];
            return i;
        }
        int Corner(Vector3 v)
        {
            var key = (Mathf.RoundToInt(v.x / Weld), Mathf.RoundToInt(v.y / Weld), Mathf.RoundToInt(v.z / Weld));
            if (at.TryGetValue(key, out int i)) return i;
            at[key] = i = kept.Count;
            kept.Add(v);
            parent.Add(i);
            return i;
        }
        var near = new Near(lamps);
        foreach (var (vertices, triangles) in skins)
            for (int t = 0; t < triangles.Count; t += 3)
            {
                Vector3 a = vertices[triangles[t]], b = vertices[triangles[t + 1]], c = vertices[triangles[t + 2]];
                if (laid != null) (a, b, c) = (laid(a), laid(b), laid(c));
                if (!near.Holds(a)) continue;
                int i = Root(Corner(a)), j = Root(Corner(b)), k = Root(Corner(c));
                parent[j] = i;
                parent[Root(k)] = i;
            }
        var pieces = new Dictionary<int, Piece>();
        for (int i = 0; i < kept.Count; i++)
        {
            int r = Root(i);
            if (!pieces.TryGetValue(r, out var p)) pieces[r] = p = new Piece();
            p.Take(kept[i]);
        }
        var all = new List<Piece>();
        foreach (var p in pieces.Values)
        {
            var size = p.hi - p.lo;
            float most = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
            if (p.corners.Count >= 4 && (most <= Most || size.y <= PostMost && size.y > 2f * Mathf.Max(size.x, size.z))) all.Add(p);
        }
        Floors(all);
        var shapes = new List<ShadeShape>();
        foreach (var thing in Together(all)) Shaped(thing, shapes);
        return Lone(shapes);
    }

    static List<ShadeShape> Lone(List<ShadeShape> shapes)
    {
        const float cell = 3f;
        static (int, int, int) At(Vector3 v) => (Mathf.FloorToInt(v.x / cell), Mathf.FloorToInt(v.y / cell), Mathf.FloorToInt(v.z / cell));
        shapes.Sort((p, q) => q.Broad.CompareTo(p.Broad));
        var kept = new List<ShadeShape>();
        var by = new Dictionary<(int, int, int), List<ShadeShape>>();
        foreach (var s in shapes)
        {
            var (x, y, z) = At(s.Middle);
            bool held = false;
            for (int i = 0; i < 27 && !held; i++)
                if (by.TryGetValue((x + i % 3 - 1, y + i / 3 % 3 - 1, z + i / 9 - 1), out var near))
                    held = near.Exists(k => k.Apart(s.Middle) < 0.02f && k.Round > s.Round * 0.9f);
            if (held) continue;
            kept.Add(s);
            if (!by.TryGetValue((x, y, z), out var here)) by[(x, y, z)] = here = new();
            here.Add(s);
        }
        return kept;
    }

    public static ShadeShape[] Of(IReadOnlyList<KitMesh.Skin> skins, IReadOnlyList<Vector3> lamps)
    {
        var all = new List<(IReadOnlyList<Vector3>, IReadOnlyList<int>)>();
        foreach (var k in skins) all.Add((k.vertices, k.triangles));
        return Of(all, lamps).ToArray();
    }

    readonly struct Near
    {
        readonly HashSet<(int, int, int)> cells;

        public Near(IReadOnlyList<Vector3> lamps)
        {
            cells = lamps == null ? null : new();
            if (lamps == null) return;
            foreach (var l in lamps)
                for (int i = 0; i < 27; i++) cells.Add(Cell(l + new Vector3(i % 3 - 1, i / 3 % 3 - 1, i / 9 - 1) * NearLamp));
        }

        static (int, int, int) Cell(Vector3 v) => (Mathf.FloorToInt(v.x / NearLamp), Mathf.FloorToInt(v.y / NearLamp), Mathf.FloorToInt(v.z / NearLamp));

        public bool Holds(Vector3 v) => cells == null || cells.Contains(Cell(v));
    }

    static bool Lies(Piece p) => p.hi.y - p.lo.y < 0.09f && Mathf.Max(p.hi.x - p.lo.x, p.hi.z - p.lo.z) > 0.25f;

    static List<(int x, int up, int z)> Under(Piece p)
    {
        var cells = new List<(int x, int up, int z)>();
        int up = Mathf.RoundToInt(p.hi.y / FloorLevel);
        for (int x = Mathf.FloorToInt(p.lo.x / FloorCell); x <= Mathf.FloorToInt(p.hi.x / FloorCell); x++)
            for (int z = Mathf.FloorToInt(p.lo.z / FloorCell); z <= Mathf.FloorToInt(p.hi.z / FloorCell); z++) cells.Add((x, up, z));
        return cells;
    }

    static void Floors(List<Piece> all)
    {
        var lying = new Dictionary<(int x, int up, int z), int>();
        foreach (var p in all)
            if (Lies(p)) foreach (var c in Under(p)) lying[c] = -1;
        var sizes = new List<int>();
        var cells = new List<(int x, int up, int z)>();
        foreach (var c in lying.Keys) cells.Add(c);
        foreach (var from in cells)
            if (lying[from] < 0) sizes.Add(Spread(lying, from, sizes.Count));
        var kept = new List<Piece>();
        foreach (var p in all)
            if (p.hi.y - p.lo.y >= Flat && !(Lies(p) && OnAFloor(p, lying, sizes))) kept.Add(p);
        all.Clear();
        all.AddRange(kept);
    }

    static bool OnAFloor(Piece p, Dictionary<(int x, int up, int z), int> lying, List<int> sizes)
    {
        foreach (var c in Under(p))
            if (sizes[lying[c]] * FloorCell * FloorCell > FloorOver) return true;
        return false;
    }

    static int Spread(Dictionary<(int x, int up, int z), int> lying, (int x, int up, int z) from, int region)
    {
        int size = 0;
        var open = new List<(int x, int up, int z)>();
        lying[from] = region;
        open.Add(from);
        while (open.Count > 0)
        {
            var c = open[^1];
            open.RemoveAt(open.Count - 1);
            size++;
            for (int k = 0; k < 12; k++)
            {
                int side = k / 3;
                var next = (c.x + (side == 0 ? 1 : side == 1 ? -1 : 0), c.up + k % 3 - 1, c.z + (side == 2 ? 1 : side == 3 ? -1 : 0));
                if (!lying.TryGetValue(next, out int had) || had >= 0) continue;
                lying[next] = region;
                open.Add(next);
            }
        }
        return size;
    }

    static List<List<Piece>> Together(List<Piece> all)
    {
        all.Sort((p, q) => p.lo.x.CompareTo(q.lo.x));
        var parent = new int[all.Count];
        var lo = new Vector3[all.Count];
        var hi = new Vector3[all.Count];
        for (int i = 0; i < parent.Length; i++) (parent[i], lo[i], hi[i]) = (i, all[i].lo, all[i].hi);
        int Root(int i)
        {
            while (parent[i] != i) i = parent[i] = parent[parent[i]];
            return i;
        }
        for (int i = 0; i < all.Count; i++)
            for (int j = i + 1; j < all.Count && all[j].lo.x <= all[i].hi.x + Touch; j++)
            {
                Piece p = all[i], q = all[j];
                if (q.lo.y > p.hi.y + Touch || p.lo.y > q.hi.y + Touch || q.lo.z > p.hi.z + Touch || p.lo.z > q.hi.z + Touch) continue;
                int a = Root(i), b = Root(j);
                if (a == b) continue;
                Vector3 l = Vector3.Min(lo[a], lo[b]), h = Vector3.Max(hi[a], hi[b]), size = h - l;
                if (Mathf.Max(size.x, Mathf.Max(size.y, size.z)) > Whole) continue;
                (parent[b], lo[a], hi[a]) = (a, l, h);
            }
        var things = new Dictionary<int, List<Piece>>();
        for (int i = 0; i < all.Count; i++)
        {
            int r = Root(i);
            if (!things.TryGetValue(r, out var t)) things[r] = t = new();
            t.Add(all[i]);
        }
        var apart = new List<List<Piece>>();
        foreach (var t in things.Values) apart.Add(t);
        return apart;
    }

    static void Shaped(List<Piece> thing, List<ShadeShape> into)
    {
        if (thing.Count > 1)
        {
            var whole = new Piece();
            foreach (var p in thing) foreach (var v in p.corners) whole.Take(v);
            if (Fills(thing, whole))
            {
                if (One(whole.corners) is { } s) into.Add(s);
                return;
            }
        }
        var lying = new List<Piece>();
        foreach (var p in thing)
        {
            if (!Lies(p))
            {
                if (One(p.corners) is { } s) into.Add(s);
                continue;
            }
            var top = lying.Find(t => Mathf.Abs(t.hi.y - p.hi.y) < FloorLevel && t.lo.x < p.hi.x + Touch && p.lo.x < t.hi.x + Touch && t.lo.z < p.hi.z + Touch && p.lo.z < t.hi.z + Touch);
            if (top == null) lying.Add(top = new Piece());
            foreach (var v in p.corners) top.Take(v);
        }
        foreach (var t in lying)
            if (One(t.corners) is { } s) into.Add(s);
    }

    static bool Fills(List<Piece> thing, Piece whole)
    {
        for (int side = 0; side < 3; side++)
            if (Covered(thing, whole, side == 0 ? 1 : 0, side == 2 ? 1 : 2) < Filled * Cells * Cells) return false;
        return true;
    }

    static int Covered(List<Piece> thing, Piece whole, int u, int w)
    {
        int full = 0;
        var size = whole.hi - whole.lo;
        for (int i = 0; i < Cells * Cells; i++)
        {
            float a = whole.lo[u] + size[u] * (i % Cells + 0.5f) / Cells, b = whole.lo[w] + size[w] * (i / Cells + 0.5f) / Cells;
            foreach (var p in thing)
            {
                if (a < p.lo[u] || a > p.hi[u] || b < p.lo[w] || b > p.hi[w]) continue;
                full++;
                break;
            }
        }
        return full;
    }

    public static ShadeShape? One(IReadOnlyList<Vector3> corners)
    {
        var mean = Vector3.zero;
        foreach (var v in corners) mean += v;
        mean /= corners.Count;
        var way = Longest(corners, mean);
        float from = float.MaxValue, to = float.MinValue, thick = 0f, up = float.MaxValue, down = float.MinValue;
        var over = Vector3.Cross(way, Vector3.Cross(Vector3.up, way)).normalized;
        foreach (var v in corners)
        {
            float t = Vector3.Dot(v - mean, way), h = Vector3.Dot(v - mean, over);
            from = Mathf.Min(from, t);
            to = Mathf.Max(to, t);
            up = Mathf.Min(up, h);
            down = Mathf.Max(down, h);
            thick = Mathf.Max(thick, (v - mean - way * t).magnitude);
        }
        bool plank = Mathf.Abs(way.y) < 0.6f && thick > PlankWide && down - up < thick * 0.7f;
        if (to - from < Least) return null;
        if (!plank && to - from > Limb * 2f * thick)
        {
            if (Mathf.Abs(way.y) < 0.6f && to - from > LyingMost) return null;
            float r = thick * 0.82f;
            return ShadeShape.Limb(mean + way * (from + r), mean + way * (to - r), r);
        }
        float turn = Turned(corners, mean);
        var by = Quaternion.Euler(0f, turn, 0f);
        var back = Quaternion.Inverse(by);
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        foreach (var v in corners)
        {
            var q = back * (v - mean);
            lo = Vector3.Min(lo, q);
            hi = Vector3.Max(hi, q);
        }
        Vector3 half = (hi - lo) * 0.5f, middle = mean + by * ((lo + hi) * 0.5f);
        if (2f * Mathf.Min(half.x, half.z) < SheetThick && 2f * half.y > SheetHigh && 2f * Mathf.Max(half.x, half.z) > SheetMost) return null;
        float corner = 0f;
        foreach (var v in corners)
        {
            var q = back * (v - middle);
            float x = q.x / Mathf.Max(half.x, 1e-3f), z = q.z / Mathf.Max(half.z, 1e-3f);
            corner = Mathf.Max(corner, x * x + z * z);
        }
        bool round = corner < 1.4f && Mathf.Max(half.x, half.z) < 1.35f * Mathf.Min(half.x, half.z);
        float wide = (half.x + half.z) * 0.5f * RoundWithin;
        if (round && half.y > wide * 0.75f)
        {
            float rise = Mathf.Max(half.y - wide, 0f);
            return ShadeShape.Limb(middle + Vector3.down * half.y, middle + Vector3.up * rise, wide);
        }
        if (round) half = new Vector3(half.x * 0.886f, half.y, half.z * 0.886f);
        return ShadeShape.BoxOf(middle, new Vector3(Mathf.Max(half.x * Within, 0.01f), Mathf.Max(half.y * Within, 0.01f), Mathf.Max(half.z * Within, 0.01f)), by);
    }

    static Vector3 Longest(IReadOnlyList<Vector3> corners, Vector3 mean)
    {
        float xx = 0f, yy = 0f, zz = 0f, xy = 0f, xz = 0f, yz = 0f;
        foreach (var v in corners)
        {
            var d = v - mean;
            xx += d.x * d.x;
            yy += d.y * d.y;
            zz += d.z * d.z;
            xy += d.x * d.y;
            xz += d.x * d.z;
            yz += d.y * d.z;
        }
        var way = new Vector3(xx + 0.01f, yy + 0.013f, zz + 0.007f).normalized;
        for (int i = 0; i < 16; i++) way = new Vector3(xx * way.x + xy * way.y + xz * way.z, xy * way.x + yy * way.y + yz * way.z, xz * way.x + yz * way.y + zz * way.z).normalized;
        return way;
    }

    static float Turned(IReadOnlyList<Vector3> corners, Vector3 mean)
    {
        float best = 0f, least = float.MaxValue;
        for (int turn = 0; turn < 90; turn += 5)
        {
            float a = turn * Mathf.Deg2Rad, cos = Mathf.Cos(a), sin = Mathf.Sin(a), x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
            foreach (var v in corners)
            {
                float x = v.x - mean.x, z = v.z - mean.z, u = x * cos - z * sin, w = x * sin + z * cos;
                x0 = Mathf.Min(x0, u);
                x1 = Mathf.Max(x1, u);
                z0 = Mathf.Min(z0, w);
                z1 = Mathf.Max(z1, w);
            }
            float over = (x1 - x0) * (z1 - z0) * (turn == 0 ? 0.98f : 1f);
            if (over < least) (best, least) = (turn, over);
        }
        return best;
    }
}
