using System.Collections.Generic;
using UnityEngine;

// A plant's shape taken apart for its form farther off (PlantAfar, 450): its wood and its leaves as the pieces whose faces hang together, and a crown of solid clumps answered by fewer.
public static partial class PlantAfar
{
    static List<Piece> Pieces(ForestShapes.Shape s)
    {
        var top = new int[s.verts.Count];
        for (int i = 0; i < top.Length; i++) top[i] = i;
        int Root(int i)
        {
            while (top[i] != i) i = top[i] = top[top[i]];
            return i;
        }
        bool Leafy(int v) => s.Cut && s.cut[v] != Vector2.zero || v < s.sway.Count && s.sway[v].y > 0f;
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            top[Root(s.tris[t + 1])] = Root(s.tris[t]);
            top[Root(s.tris[t + 2])] = Root(s.tris[t]);
        }
        var leafy = new bool[top.Length];
        foreach (int v in s.tris) leafy[Root(v)] |= Leafy(v);
        var welded = new Dictionary<(int, int, int), int>();
        foreach (int v in s.tris)
        {
            if (leafy[Root(v)]) continue;
            var p = s.verts[v];
            var at = (Mathf.RoundToInt(p.x * 2000f), Mathf.RoundToInt(p.y * 2000f), Mathf.RoundToInt(p.z * 2000f));
            if (welded.TryGetValue(at, out int other)) top[Root(v)] = Root(other);
            else welded[at] = v;
        }
        var byRoot = new Dictionary<int, Piece>();
        var all = new List<Piece>();
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            int root = Root(s.tris[t]);
            if (!byRoot.TryGetValue(root, out var piece))
            {
                byRoot[root] = piece = new Piece { leaf = leafy[root], cut = s.Cut && s.cut[s.tris[t]] != Vector2.zero };
                all.Add(piece);
            }
            Vector3 a = s.verts[s.tris[t]], b = s.verts[s.tris[t + 1]], c = s.verts[s.tris[t + 2]];
            float area = Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            piece.area += area;
            piece.middle += (a + b + c) * (area / 3f);
            piece.normal += (s.normals[s.tris[t]] + s.normals[s.tris[t + 1]] + s.normals[s.tris[t + 2]]) * area;
            for (int k = 0; k < 3; k++) piece.tris.Add(s.tris[t + k]);
        }
        foreach (var p in all)
        {
            if (p.area > 0f) p.middle /= p.area;
            if (p.leaf && !p.cut && p.normal.magnitude < FlatEnough * 3f * p.area) (p.area, p.solid) = (p.area * Solid, true);
            var known = new HashSet<int>();
            foreach (int v in p.tris)
                if (known.Add(v)) p.corners.Add(v);
            p.corners.Sort();
        }
        return all;
    }

    static Vector3 Longest(ForestShapes.Shape s, Piece p, out Vector3 low, out Vector3 high)
    {
        Vector3 from = p.middle;
        (low, high) = (from, from);
        for (int round = 0; round < 3; round++)
        {
            float most = -1f;
            var seen = high;
            foreach (int v in p.corners)
            {
                float d = (s.verts[v] - from).sqrMagnitude;
                if (d > most) (most, high) = (d, s.verts[v]);
            }
            low = seen;
            from = high;
        }
        if (low.y > high.y) (low, high) = (high, low);
        return high - low;
    }

    static bool Clumped(List<Piece> leaves)
    {
        float all = 0f, solid = 0f;
        foreach (var p in leaves)
        {
            all += p.area;
            if (p.solid) solid += p.area;
        }
        return solid > MostClumps * all;
    }

    static void Clump(ForestShapes.Shape into, ForestShapes.Shape s, List<Color> under, List<Piece> leaves, List<int> heap, Recipe r)
    {
        Vector3 low = Vector3.one * float.MaxValue, high = Vector3.one * float.MinValue;
        foreach (int i in heap)
            foreach (int v in leaves[i].corners) (low, high) = (Vector3.Min(low, s.verts[v]), Vector3.Max(high, s.verts[v]));
        Vector3 middle = (low + high) * 0.5f, half = (high - low) * (0.5f * r.grow);
        Vector4 lit = Vector4.zero, dark = Vector4.zero, back = Vector4.zero, sway = Vector4.zero;
        int above = 0, below = 0;
        foreach (int i in heap)
            foreach (int v in leaves[i].corners)
            {
                bool upper = s.normals[v].y > 0.3f;
                if (upper) (lit, above) = (lit + (Vector4)s.colors[v], above + 1);
                else (dark, below) = (dark + (Vector4)s.colors[v], below + 1);
                if (under != null) back += (Vector4)under[v];
                if (v < s.sway.Count) sway += s.sway[v];
            }
        int all = above + below;
        lit = above > 0 ? lit / above : dark / below;
        dark = below > 0 ? dark / below : lit;
        sway /= all;
        back /= all;
        Color Mended(Vector4 c) => new Color(c.x * r.mend.r, c.y * r.mend.g, c.z * r.mend.b, c.w);
        void Corner(Vector3 on, float height)
        {
            var n = new Vector3(on.x / Mathf.Max(half.x, 1e-4f), on.y / Mathf.Max(half.y, 1e-4f), on.z / Mathf.Max(half.z, 1e-4f)).normalized + Vector3.up * Skyward;
            Put(into, middle + Vector3.Scale(on, half), n, Mended(Vector4.zero + dark * (1f - height) + lit * height), sway);
            if (under != null) into.unders.Add(Mended(back));
        }
        int first = into.verts.Count;
        Corner(Vector3.up, 1f);
        Corner(Vector3.down, 0f);
        float turned = Seeded.Short(r.seed + 2, heap[0]) * 6.28f;
        for (int k = 0; k < ClumpSides; k++)
        {
            float a = turned + k * 2f * Mathf.PI / ClumpSides;
            bool lower = k % 2 == 1;
            float out_ = 1f - ClumpRagged * Seeded.Short(r.seed + 3 + k, heap[0]);
            Corner(new Vector3(Mathf.Cos(a) * out_, lower ? -ClumpWaist : ClumpWaist, Mathf.Sin(a) * out_), lower ? 0.35f : 0.75f);
        }
        for (int k = 0; k < ClumpSides; k++)
        {
            int a = first + 2 + k, b = first + 2 + (k + 1) % ClumpSides;
            foreach (int v in new[] { first, b, a, first + 1, a, b }) into.tris.Add(v);
        }
    }
}
