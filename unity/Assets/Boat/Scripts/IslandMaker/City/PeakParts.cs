using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the hanging side of the city above the clouds is made of (PeakHangingKit, PeakHangingWorks), as building kit recipe parts: squared timbers and bamboo poles between two points, rope that sags, walls of dry stone, of upright boards or of plaited mat and cloth with their holes left open, floors one sees cloud through, slates under stones and rope, and the struts and beams that carry each floor back to the rock (PeakRock says where that is).
public enum PeakWalling { Stone, Boards, Mat }

public readonly struct PeakHole
{
    public readonly float from, to, low, high;

    public PeakHole(float from, float to, float low, float high)
    {
        this.from = from;
        this.to = to;
        this.low = low;
        this.high = high;
    }
}

public static class PeakParts
{
    public const string Board = CityLooks.OldPlank, Pale = CityLooks.WornPlank, Dark = CityLooks.ShelfBoards, Timber = CityLooks.GreyLog, Cane = CityLooks.StiltPost, Young = CityLooks.StiltLeaf, Stone = CityLooks.DryStone, Rubble = CityLooks.Rubble, Bare = CityLooks.CliffBare, Deep = CityLooks.CliffDeep;
    public const string Slate = CityLooks.Slate, Slated = CityLooks.SlateRoof, Cloth = CityLooks.Linen, Grey = CityLooks.Cloth, Blue = CityLooks.Indigo, Rope = CityLooks.Rope, Mat = CityLooks.Plait, OldMat = CityLooks.OldPlait, Flame = CityLooks.LampFlame, Soot = CityLooks.Soot;

    public static float U(int k, int n, int salt) => 0.5f + 0.5f * KitNoise.Hash(k, n, salt);

    public static void Beam(KitRecipe r, Vector3 a, Vector3 b, float wide, float high, string look = Timber)
    {
        var way = b - a;
        if (way.sqrMagnitude < 1e-5f) return;
        r.near.Add(new KitSolid(SolidShape.Box, look, -1, (a + b) * 0.5f, new Vector3(wide, high, way.magnitude), Quaternion.LookRotation(way.normalized, Mathf.Abs(way.normalized.y) > 0.97f ? Vector3.right : Vector3.up), 0));
    }

    public static void Pole(Grown g, Vector3 a, Vector3 b, float thick, string look = Cane, int sides = 6) => g.Tube(new[] { a, b }, t => thick * (1.04f - 0.12f * t), sides, (_, _) => look);

    public static void Knotted(Grown g, Vector3 a, Vector3 b, float thick, int knots, string look = Cane)
    {
        var along = new List<(float t, float by)> { (0f, 1f) };
        for (int k = 1; k <= knots; k++)
        {
            float t = k / (knots + 1f) + 0.03f * (U(k, knots, 9761) - 0.5f);
            along.AddRange(new[] { (t - 0.012f, 1f), (t, 1.24f), (t + 0.012f, 1f) });
        }
        along.Add((1f, 0.94f));
        var by = along.Select(p => p.by).ToArray();
        g.Tube(along.Select(p => Vector3.Lerp(a, b, p.t)).ToArray(), t => thick * by[Mathf.Clamp(Mathf.RoundToInt(t * (by.Length - 1)), 0, by.Length - 1)], 7, (_, _) => look);
    }

    public static void Line(Grown g, Vector3 a, Vector3 b, float sag, float thick = 0.022f, int parts = 5, string look = Rope)
    {
        if (sag <= 0f) parts = 1;
        g.Tube(Enumerable.Range(0, parts + 1).Select(i => Vector3.Lerp(a, b, i / (float)parts) - Vector3.up * (4f * sag * (i / (float)parts) * (1f - i / (float)parts))).ToArray(), _ => thick, thick > 0.05f ? 6 : 4, (_, _) => look, null, false);
    }

    public static void Lashed(Grown g, Vector3 at, float round, float high = 0.16f) => g.Tube(new[] { at - Vector3.up * high * 0.5f, at + Vector3.up * high * 0.5f }, _ => round, 7, (_, _) => Rope);

    static IEnumerable<(float low, float high)> Left(float s0, float s1, float low, float high, IReadOnlyList<PeakHole> holes)
    {
        float middle = (s0 + s1) * 0.5f, at = low;
        foreach (var h in holes.Where(h => h.from < middle && h.to > middle).OrderBy(h => h.low))
        {
            if (h.low > at + 0.03f) yield return (at, Mathf.Min(high, h.low));
            at = Mathf.Max(at, h.high);
        }
        if (high > at + 0.03f) yield return (at, high);
    }

    static IEnumerable<(float from, float to)> Cut(float from, float to, IReadOnlyList<PeakHole> holes, float low, float high)
    {
        float at = from;
        foreach (var h in holes.Where(h => h.low < high - 0.02f && h.high > low + 0.02f).OrderBy(h => h.from))
        {
            if (h.from > at + 0.03f) yield return (at, h.from);
            at = Mathf.Max(at, h.to);
        }
        if (to > at + 0.03f) yield return (at, to);
    }

    sealed class PeakFace
    {
        readonly KitRecipe r;
        readonly Vector3 a, way, out_;
        readonly Quaternion turn;
        public readonly float along;

        public PeakFace(KitRecipe r, Vector3 a, Vector3 b, Vector3 out_)
        {
            (this.r, this.a, this.out_) = (r, a, out_);
            along = (b - a).magnitude;
            way = (b - a) / along;
            turn = Quaternion.LookRotation(out_, Vector3.up);
        }

        public Vector3 At(float s, float y, float proud) => a + way * s + Vector3.up * y + out_ * proud;

        public void Block(string look, float s0, float s1, float y0, float y1, float thick, float proud) => r.near.Add(new KitSolid(SolidShape.Box, look, -1, At((s0 + s1) * 0.5f, (y0 + y1) * 0.5f, proud - thick * 0.5f), new Vector3(s1 - s0, y1 - y0, thick), turn, 0));
    }

    public static void Wall(KitRecipe r, Grown g, PeakWalling of, Vector3 a, Vector3 b, Vector3 out_, float low, Func<float, float> top, IReadOnlyList<PeakHole> holes, int seed)
    {
        var face = new PeakFace(r, a, b, out_);
        if (of == PeakWalling.Stone) StoneWall(face, low, top, holes, seed);
        else if (of == PeakWalling.Boards) BoardWall(face, low, top, holes, seed);
        else MatWall(face, g, low, top, holes, seed);
    }

    static void StoneWall(PeakFace face, float low, Func<float, float> top, IReadOnlyList<PeakHole> holes, int seed)
    {
        float along = face.along;
        float y = low;
        for (int row = 0; y < Mathf.Max(top(0f), top(along)) - 0.04f; row++)
        {
            float next = y + 0.2f + 0.16f * U(seed, row, 9701);
            foreach (float edge in holes.SelectMany(hole => new[] { hole.low, hole.high }))
                if (Mathf.Abs(next - edge) < 0.12f) next = edge;
            foreach (var (from, to) in Cut(0f, along, holes, y, next))
                Course(face, from, to, y, next, row, top, seed);
            y = next;
        }
    }

    static void Course(PeakFace face, float from, float to, float y, float next, int row, Func<float, float> top, int seed)
    {
        for (float s = from; s < to - 0.02f;)
        {
            int k = Mathf.RoundToInt(s * 31f) + row * 977;
            float end = Mathf.Min(to, s + 0.36f + 0.55f * U(seed, k, 9702));
            if (to - end < 0.22f) end = to;
            float most = top((s + end) * 0.5f);
            if (y < most - 0.03f) face.Block(U(seed, k, 9703) switch { < 0.42f => Stone, < 0.68f => Rubble, < 0.88f => Bare, _ => Deep }, s + 0.008f, end - 0.008f, y, Mathf.Min(next, most) - 0.012f, 0.36f + 0.07f * U(seed, k, 9704), 0.07f * U(seed, k, 9705));
            s = end;
        }
    }

    static void BoardWall(PeakFace face, float low, Func<float, float> top, IReadOnlyList<PeakHole> holes, int seed)
    {
        float along = face.along;
        var cuts = new List<float> { 0f, along };
        foreach (var h in holes) cuts.AddRange(new[] { h.from, h.to });
        cuts = cuts.Where(c => c >= 0f && c <= along).Distinct().OrderBy(c => c).ToList();
        for (int c = 1; c < cuts.Count; c++)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt((cuts[c] - cuts[c - 1]) / 0.25f));
            for (int i = 0; i < n; i++) Upright(face, cuts[c - 1], cuts[c], i, n, low, top, holes, seed);
        }
    }

    static void Upright(PeakFace face, float from, float to, int i, int n, float low, Func<float, float> top, IReadOnlyList<PeakHole> holes, int seed)
    {
        float s0 = Mathf.Lerp(from, to, i / (float)n), s1 = Mathf.Lerp(from, to, (i + 1f) / n);
        int k = Mathf.RoundToInt(s0 * 40f);
        foreach (var (y0, y1) in Left(s0, s1, low - 0.05f * U(seed, k, 9711), top((s0 + s1) * 0.5f), holes)) face.Block(U(seed, k, 9712) switch { < 0.5f => Board, < 0.82f => Pale, _ => Dark }, s0 + 0.004f, s1 - 0.004f, y0, y1, 0.05f, 0.018f * U(seed, k, 9713));
    }

    static void MatWall(PeakFace face, Grown g, float low, Func<float, float> top, IReadOnlyList<PeakHole> holes, int seed)
    {
        float along = face.along;
        int panels = Mathf.Max(1, Mathf.RoundToInt(along / 1.05f));
        for (int i = 0; i <= panels; i++)
        {
            float s = along * i / panels;
            if (holes.Any(h => s > h.from + 0.05f && s < h.to - 0.05f && h.low < 0.3f)) continue;
            Pole(g, face.At(s, low, 0.03f), face.At(s, top(s) + 0.1f, 0.03f), 0.045f);
        }
        var marks = new List<float> { 0f, along };
        foreach (var h in holes) marks.AddRange(new[] { h.from, h.to });
        for (int i = 1; i < panels; i++) marks.Add(along * i / panels);
        marks = marks.Distinct().OrderBy(m => m).ToList();
        for (int m = 1; m < marks.Count; m++)
        {
            float s0 = marks[m - 1], s1 = marks[m];
            if (s1 - s0 < 0.03f) continue;
            int k = Mathf.RoundToInt((s0 + s1) * 9f);
            foreach (var (y0, y1) in Left(s0, s1, low, Mathf.Min(top(s0), top(s1)), holes))
            {
                float half = y0 + (y1 - y0) * (0.42f + 0.1f * U(seed, k, 9721));
                face.Block(U(seed, k, 9722) < 0.6f ? Mat : OldMat, s0, s1, y0, half, 0.04f, 0f);
                face.Block(U(seed, k, 9723) < 0.72f ? Cloth : Grey, s0, s1, half, y1, 0.04f, 0f);
            }
        }
        foreach (float y in new[] { 0.06f, 1.05f })
            foreach (var (from, to) in Cut(0f, along, holes, low + y, low + y + 0.05f)) Pole(g, face.At(from, low + y, 0.06f), face.At(to, low + y, 0.06f), 0.03f, Cane, 5);
    }

    public static void Shutter(KitRecipe r, Vector3 hinge, Vector3 way, float wide, float high, string look, int seed)
    {
        int n = Mathf.Max(2, Mathf.RoundToInt(wide / 0.22f));
        for (int k = 0; k < n; k++) Beam(r, hinge + way * (wide * (k + 0.5f) / n), hinge + way * (wide * (k + 0.5f) / n) + Vector3.up * high, wide / n - 0.01f, 0.03f, look);
        foreach (float y in new[] { 0.2f, 0.78f }) Beam(r, hinge + Vector3.up * (high * y), hinge + way * wide + Vector3.up * (high * y), 0.05f, 0.06f, Dark);
    }

    public static void Slates(KitRecipe r, Vector3 low0, Vector3 low1, Vector3 high0, Vector3 high1, int seed, float each = 0.52f, string look = null)
    {
        float along = (low1 - low0).magnitude, up = ((high0 + high1) * 0.5f - (low0 + low1) * 0.5f).magnitude;
        int rows = Mathf.Max(2, Mathf.CeilToInt(up / 0.46f)), n = Mathf.Max(2, Mathf.CeilToInt(along / each));
        var face = Vector3.Cross(low1 - low0, high0 - low0).normalized;
        if (face.y < 0f) face = -face;
        for (int row = 0; row < rows; row++)
            for (int i = 0; i < n; i++)
            {
                float shift = row % 2 == 0 ? 0f : 0.5f, u = (i + 0.5f + shift) / n, v = (row + 0.5f) / rows;
                if (u > 1f) u = (i + 0.75f) / n;
                int k = row * 97 + i;
                var at = Vector3.Lerp(Vector3.Lerp(low0, low1, u), Vector3.Lerp(high0, high1, u), v) + face * (0.05f + 0.025f * U(seed, k, 9731));
                var climb = (Vector3.Lerp(high0, high1, u) - Vector3.Lerp(low0, low1, u)).normalized;
                var turn = Quaternion.AngleAxis(5f * (U(seed, k, 9732) - 0.5f), face) * Quaternion.LookRotation(Quaternion.AngleAxis(3.5f, (low1 - low0).normalized) * climb, face);
                r.near.Add(new KitSolid(SolidShape.Box, look ?? (U(seed, k, 9733) switch { < 0.5f => Slate, < 0.85f => Slated, _ => Deep }), -1, at, new Vector3(along / n * (0.97f + 0.12f * U(seed, k, 9734)), 0.035f, up / rows * 1.32f), turn, 0));
            }
        Beam(r, low0, low1, 0.1f, 0.12f);
        if (along < 1.8f) return;
        int rafters = Mathf.Max(3, Mathf.RoundToInt(along / 0.72f));
        for (int i = 0; i <= rafters; i++)
        {
            float u = Mathf.Lerp(0.03f, 0.97f, i / (float)rafters) + 0.012f * U(seed, i, 9735);
            Beam(r, Vector3.Lerp(low0, low1, u) - face * 0.05f, Vector3.Lerp(high0, high1, u) - face * 0.05f, 0.07f, 0.09f);
        }
        foreach (float v in new[] { 0.3f, 0.66f }) Beam(r, Vector3.Lerp(low0, high0, v) - face * 0.005f, Vector3.Lerp(low1, high1, v) - face * 0.005f, 0.06f, 0.035f, Board);
    }

    public static void Weights(KitRecipe r, Grown g, Vector3 low0, Vector3 low1, Vector3 high0, Vector3 high1, int seed)
    {
        int n = Mathf.Max(2, Mathf.RoundToInt((low1 - low0).magnitude / 1.5f));
        for (int i = 0; i < n; i++)
        {
            float u = (i + 0.5f) / n;
            Vector3 low = Vector3.Lerp(low0, low1, u) + Vector3.up * 0.14f, high = Vector3.Lerp(high0, high1, u) + Vector3.up * 0.14f;
            Line(g, low, high, 0f, 0.018f);
            var hung = low - Vector3.up * (0.2f + 0.12f * U(seed, i, 9741));
            Line(g, low, hung, 0f, 0.016f);
            Rock(g, hung - Vector3.up * 0.07f, 0.1f + 0.03f * U(seed, i, 9742), seed + i, Rubble);
            for (int k = 0; k < 2; k++) Rock(g, Vector3.Lerp(low, high, 0.2f + 0.4f * k + 0.25f * U(seed, i + k * 9, 9743)) + Vector3.up * 0.03f, 0.13f + 0.07f * U(seed, i + k * 9, 9744), seed + i + 40 + k * 9);
        }
    }

    public static void Rock(Grown g, Vector3 at, float size, int seed, string look = null)
    {
        look ??= U(seed, 1, 9751) < 0.5f ? Rubble : Bare;
        g.Tube(new[] { at - Vector3.up * size * 0.62f, at - Vector3.up * size * 0.2f, at + Vector3.up * size * 0.3f, at + Vector3.up * size * 0.6f }, t => size * (t < 0.1f ? 0.55f : t < 0.4f ? 1f : t < 0.8f ? 0.88f : 0.42f), 6, (_, _) => look, (a, t) => 0.82f + 0.34f * U(seed, (int)(a * 3f) + (int)(t * 3f) * 7, 9752));
    }

    public static void Floor(KitRecipe r, float x0, float x1, float z0, float z1, float y, int seed, bool open, bool alongX = true)
    {
        float deep = alongX ? z1 - z0 : x1 - x0;
        int n = Mathf.RoundToInt(deep / 0.27f);
        float gap = open ? 0.032f : 0.008f;
        for (int k = 0; k < n; k++)
        {
            float a = Mathf.Lerp(alongX ? z0 : x0, alongX ? z1 : x1, k / (float)n) + gap * 0.5f, b = Mathf.Lerp(alongX ? z0 : x0, alongX ? z1 : x1, (k + 1f) / n) - gap * 0.5f;
            string look = U(seed, k, 9761) switch { < 0.45f => Board, < 0.8f => Pale, _ => Dark };
            if (alongX) r.Box(look, new Vector3(x0, y - 0.05f, a), new Vector3(x1, y, b));
            else r.Box(look, new Vector3(a, y - 0.05f, z0), new Vector3(b, y, z1));
        }
    }

    public static void Strut(KitRecipe r, Grown g, Vector3 under, Vector3 into, float down, float thick = 0.24f)
    {
        var way = into;
        var foot = under;
        bool near = false;
        foreach (float share in new[] { 1f, 0.72f, 0.5f, 0.34f })
        {
            way = (into - Vector3.up * (down * share)).normalized;
            if (near = PeakRock.Meets(under, way, 9.5f, out foot)) break;
        }
        if (!near && !PeakRock.Meets(under, way = (into - Vector3.up * down).normalized, 26f, out foot)) return;
        Beam(r, under, foot + way * 1.1f, thick, thick);
        r.near.Add(new KitSolid(SolidShape.Box, Board, -1, foot + way * 0.22f - Vector3.up * thick * 0.5f, new Vector3(thick * 1.7f, thick * 0.6f, thick * 2.4f), Quaternion.LookRotation(new Vector3(into.x, -0.25f, into.z).normalized, Vector3.up), 0));
        Lashed(g, under - Vector3.up * 0.12f, thick * 0.78f);
    }

    public static void Lamp(KitRecipe r, Grown g, Vector3 at, float size = 1f)
    {
        r.near.Add(new KitSolid(SolidShape.Box, CityLooks.OiledLamp, -1, at, new Vector3(0.17f, 0.25f, 0.17f) * size, Quaternion.identity, 0));
        foreach (float y in new[] { -0.14f, 0.14f }) r.near.Add(new KitSolid(SolidShape.Box, Dark, -1, at + Vector3.up * y * size, new Vector3(0.22f, 0.035f, 0.22f) * size, Quaternion.identity, 0));
        Line(g, at + Vector3.up * 0.15f * size, at + Vector3.up * 0.42f * size, 0f, 0.012f);
        r.glows.Add(new KitSolid(SolidShape.Box, CityLooks.OiledLamp, -1, at, new Vector3(0.17f, 0.25f, 0.17f) * size * 1.12f, Quaternion.identity, 0));
    }

    public static void Basket(Grown g, Vector3 at, float size, int seed, string full = null)
    {
        g.Tube(new[] { at, at + Vector3.up * size * 0.45f, at + Vector3.up * size * 0.85f }, t => size * (0.36f + 0.13f * t), 9, (_, j) => j == 1 ? OldMat : Mat, null, false);
        for (int k = 0; k < 6; k++) Rock(g, at + new Vector3(k == 5 ? 0f : 0.24f * Mathf.Cos(1.2566f * k + seed), k == 5 ? 0.86f : 0.76f, k == 5 ? 0f : 0.24f * Mathf.Sin(1.2566f * k + seed)) * size, size * (0.17f + 0.05f * U(seed, k, 9753)), seed * 7 + k, full ?? OldMat);
    }

    public static void Hanging(Grown g, Vector3 a, Vector3 b, float drop, string look, int seed, float belly = 0.08f)
    {
        var out_ = Vector3.Cross((b - a).normalized, Vector3.up);
        g.Leaf(6, 4, (i, j) =>
        {
            float u = i / 6f, v = j / 4f;
            return Vector3.Lerp(a, b, u) - Vector3.up * (drop * v * (0.96f + 0.08f * U(seed, i, 9771))) + out_ * (belly * Mathf.Sin(3f * Mathf.PI * u + seed) * v);
        }, look);
    }

    public static void Awning(Grown g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag, string look) => g.Leaf(6, 5, (i, j) =>
    {
        float u = i / 6f, v = j / 5f;
        return Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v) - Vector3.up * (sag * 16f * u * (1f - u) * v * (1f - v) * 0.6f + 0.25f * sag * Mathf.Sin(Mathf.PI * u));
    }, look);
}
