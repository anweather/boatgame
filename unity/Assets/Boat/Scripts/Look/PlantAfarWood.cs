using System.Collections.Generic;
using UnityEngine;

// The wood of a plant's form for farther off (PlantAfar, 450): its trunk along the real one's bend or as two crossed boards, its thickest limbs a blade each, or the wood its plain form has already.
public static partial class PlantAfar
{
    static void Kept(ForestShapes.Shape into, ForestShapes.Shape plain, bool unders)
    {
        foreach (var piece in Pieces(plain))
        {
            if (piece.leaf) continue;
            var to = new Dictionary<int, int>();
            foreach (int v in piece.corners)
            {
                to[v] = into.verts.Count;
                into.verts.Add(plain.verts[v]);
                into.normals.Add(plain.normals[v]);
                into.colors.Add(plain.colors[v]);
                into.sway.Add(v < plain.sway.Count ? plain.sway[v] : Vector4.zero);
            }
            foreach (int v in piece.tris) into.tris.Add(to[v]);
        }
        if (unders) into.unders.AddRange(into.colors);
    }

    static (Vector3 at, float round, Color colour, Vector4 sway) Ring(ForestShapes.Shape s, Piece p, Vector3 low, Vector3 way, float at, float reach)
    {
        Vector3 middle = Vector3.zero;
        Vector4 colour = Vector4.zero, sway = Vector4.zero;
        var near = new List<int>();
        float length = way.magnitude;
        for (float wide = reach; near.Count < 3 && wide < 4f; wide *= 1.6f)
        {
            near.Clear();
            foreach (int v in p.corners)
                if (Mathf.Abs(Vector3.Dot(s.verts[v] - low, way) / (length * length) - at) <= wide) near.Add(v);
        }
        foreach (int v in near)
        {
            middle += s.verts[v] / near.Count;
            colour += (Vector4)s.colors[v] / near.Count;
            if (v < s.sway.Count) sway += s.sway[v] / near.Count;
        }
        float round = 0f;
        foreach (int v in near)
        {
            var off = s.verts[v] - middle;
            round += (off - way * (Vector3.Dot(off, way) / (length * length))).magnitude / near.Count;
        }
        middle += way * (at - Vector3.Dot(middle - low, way) / (length * length));
        return (middle, Mathf.Max(round, LeastRing), colour, sway);
    }

    static void Wood(ForestShapes.Shape into, ForestShapes.Shape s, List<Piece> wood, int limbs, bool straight, bool unders, Vector3? crown)
    {
        var sticks = new List<(float seen, Piece piece, Vector3 low, Vector3 way)>();
        foreach (var p in wood)
        {
            var way = Longest(s, p, out var low, out _);
            for (int k = 0; k < Straightened && way.sqrMagnitude > 1e-8f; k++)
            {
                Vector3 foot = Ring(s, p, low, way, 0f, 0.12f).at, end = Ring(s, p, low, way, 1f, 0.12f).at;
                (low, way) = (foot, end - foot);
            }
            if (way.sqrMagnitude > 1e-8f) sticks.Add((p.area, p, low, way));
        }
        sticks.Sort((a, b) => b.seen != a.seen ? b.seen.CompareTo(a.seen) : a.low.y.CompareTo(b.low.y));
        for (int k = 0; k < sticks.Count && k <= limbs; k++)
        {
            var (_, piece, low, way) = sticks[k];
            Vector3 across = Vector3.Cross(way, Mathf.Abs(way.normalized.y) > 0.9f ? Vector3.right : Vector3.up).normalized, other = Vector3.Cross(across, way.normalized);
            if (k == 0 && straight) Crossed(into, s, piece, low, way, across, other, limbs == 0 ? crown : null);
            else if (k == 0) Trunk(into, s, piece, low, way, across, other, limbs == 0 ? crown : null);
            else Limb(into, s, piece, low, way, k % 2 == 0 ? across : other);
        }
        if (unders) into.unders.AddRange(into.colors);
    }

    static void Trunk(ForestShapes.Shape into, ForestShapes.Shape s, Piece piece, Vector3 low, Vector3 way, Vector3 across, Vector3 other, Vector3? crown)
    {
        int first = into.verts.Count;
        foreach (float t in new[] { 0f, TrunkWaist, 1f })
        {
            var ring = Ring(s, piece, low, way, t, 0.08f);
            for (int k = 0; k < 3; k++)
            {
                float a = k * 2.0944f;
                var n = across * Mathf.Cos(a) + other * Mathf.Sin(a);
                Put(into, ring.at + n * (ring.round * 1.15f), n, ring.colour, ring.sway);
            }
        }
        for (int j = 0; j < 2; j++)
            for (int k = 0; k < 3; k++)
            {
                int a = first + j * 3 + k, b = first + j * 3 + (k + 1) % 3;
                foreach (int v in new[] { a, a + 3, b, b, a + 3, b + 3 }) into.tris.Add(v);
            }
        if (crown is not { } on || Vector3.Dot(on - low - way, way) <= 0f) return;
        int top = into.verts.Count - 1, last = top - 2;
        Put(into, on, way, into.colors[top], into.sway[top]);
        for (int k = 0; k < 3; k++)
            foreach (int v in new[] { last + k, top + 1, last + (k + 1) % 3 }) into.tris.Add(v);
    }

    static void Crossed(ForestShapes.Shape into, ForestShapes.Shape s, Piece piece, Vector3 low, Vector3 way, Vector3 across, Vector3 other, Vector3? crown)
    {
        var foot = Ring(s, piece, low, way, 0.12f, 0.12f);
        var top = Ring(s, piece, low, way, 1f, 0.08f);
        if (crown is { } on && Vector3.Dot(on - low - way, way) > 0f) (top.at, top.round) = (Vector3.Lerp(top.at, on, IntoCrown), top.round * 0.7f);
        var ground = foot.at + (top.at - foot.at) * -0.14f;
        foreach (var (side, n) in new[] { (across, other), (other, across) })
        {
            int first = into.verts.Count;
            Put(into, ground - side * foot.round, n - side, foot.colour, foot.sway);
            Put(into, ground + side * foot.round, n + side, foot.colour, foot.sway);
            Put(into, top.at - side * top.round, n - side, top.colour, top.sway);
            Put(into, top.at + side * top.round, n + side, top.colour, top.sway);
            foreach (int v in new[] { 0, 2, 1, 1, 2, 3 }) into.tris.Add(first + v);
        }
    }

    static void Limb(ForestShapes.Shape into, ForestShapes.Shape s, Piece piece, Vector3 low, Vector3 way, Vector3 side)
    {
        var foot = Ring(s, piece, low, way, 0f, 0.15f);
        var end = Ring(s, piece, low, way, 1f, 0.15f);
        int first = into.verts.Count;
        var n = Vector3.Cross(side, way).normalized + Vector3.up * 0.5f;
        Put(into, foot.at - side * foot.round, n, foot.colour, foot.sway);
        Put(into, foot.at + side * foot.round, n, foot.colour, foot.sway);
        Put(into, end.at, n, end.colour, end.sway);
        foreach (int v in new[] { first, first + 1, first + 2 }) into.tris.Add(v);
    }
}
