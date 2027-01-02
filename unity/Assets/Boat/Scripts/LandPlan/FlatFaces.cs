// Fewer triangles where stone is flat (#1660): a point goes into one of its neighbours when that neighbour lies in every plane the point's own triangles lie in, within a slack, and no triangle turns over. The points round a chunk's sides never move, so chunks still join. The same order every time.
using System.Collections.Generic;
using UnityEngine;

public static class FlatFaces
{
    public const int Passes = 7;

    public static void Merge(List<Vector3> at, List<int> tris, List<StoneFace> faces, List<bool> fixedAt, float slack)
    {
        int n = at.Count, m = faces.Count;
        var bench = SkinBench.Here;
        var p = SkinBench.AtLeast(ref bench.points, n);
        for (int k = 0; k < n; k++) p[k] = at[k];
        var t = SkinBench.AtLeast(ref bench.corners, 3 * m);
        for (int k = 0; k < tris.Count; k++) t[k] = tris[k];
        var gone = SkinBench.AtLeast(ref bench.gone, m);
        var normal = SkinBench.AtLeast(ref bench.normals, m);
        for (int k = 0; k < m; k++) normal[k] = Vector3.Cross(p[t[3 * k + 1]] - p[t[3 * k]], p[t[3 * k + 2]] - p[t[3 * k]]).normalized;
        var round = bench.Round(n);
        for (int k = 0; k < 3 * m; k++) round[t[k]].Add(k / 3);
        var beside = new List<int>(16);
        for (int pass = 0; pass < Passes; pass++)
        {
            int merged = 0;
            for (int v = 0; v < n; v++)
            {
                var mine = round[v];
                if (mine.Count < 3 || fixedAt[v]) continue;
                beside.Clear();
                foreach (int k in mine)
                    for (int c = 0; c < 3; c++)
                        if (t[3 * k + c] != v && !beside.Contains(t[3 * k + c])) beside.Add(t[3 * k + c]);
                if (beside.Count != mine.Count) continue;
                int best = -1;
                float least = float.MaxValue;
                foreach (int u in beside)
                {
                    float far = (p[u] - p[v]).sqrMagnitude;
                    if (far >= least || !Fits(v, u)) continue;
                    least = far;
                    best = u;
                }
                if (best < 0) continue;
                foreach (int k in mine)
                {
                    if (t[3 * k] == best || t[3 * k + 1] == best || t[3 * k + 2] == best)
                    {
                        gone[k] = true;
                        for (int c = 0; c < 3; c++)
                            if (t[3 * k + c] != v) round[t[3 * k + c]].Remove(k);
                        continue;
                    }
                    for (int c = 0; c < 3; c++)
                        if (t[3 * k + c] == v) t[3 * k + c] = best;
                    round[best].Add(k);
                }
                mine.Clear();
                merged++;
            }
            if (merged * 50 < n) break;
        }
        var place = SkinBench.AtLeast(ref bench.places, n);
        at.Clear();
        for (int v = 0; v < n; v++)
        {
            if (round[v].Count == 0) continue;
            place[v] = at.Count;
            at.Add(p[v]);
        }
        tris.Clear();
        int kept = 0;
        for (int k = 0; k < m; k++)
        {
            if (gone[k]) continue;
            for (int c = 0; c < 3; c++) tris.Add(place[t[3 * k + c]]);
            faces[kept++] = faces[k];
        }
        faces.RemoveRange(kept, m - kept);

        bool Fits(int v, int u)
        {
            var to = p[u] - p[v];
            int shared = 0;
            foreach (int k in round[v])
            {
                if (Mathf.Abs(Vector3.Dot(normal[k], to)) > slack) return false;
                if (t[3 * k] == u || t[3 * k + 1] == u || t[3 * k + 2] == u) shared++;
            }
            if (shared != 2) return false;
            int common = 0;
            foreach (int w in beside)
            {
                if (w == u) continue;
                bool joined = false;
                foreach (int k in round[u])
                    if (t[3 * k] == w || t[3 * k + 1] == w || t[3 * k + 2] == w) joined = true;
                if (joined) common++;
            }
            if (common != 2) return false;
            foreach (int k in round[v])
            {
                int a = t[3 * k], b = t[3 * k + 1], c = t[3 * k + 2];
                if (a == u || b == u || c == u) continue;
                Vector3 x = a == v ? p[u] : p[a], y = b == v ? p[u] : p[b], z = c == v ? p[u] : p[c], turned = Vector3.Cross(y - x, z - x);
                float size = turned.magnitude;
                if (size < 1e-4f || Vector3.Dot(turned, normal[k]) < 0.94f * size) return false;
            }
            return true;
        }
    }
}
