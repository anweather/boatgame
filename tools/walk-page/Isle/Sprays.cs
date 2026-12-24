using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A made thing's own cut leaves (a village's bushes and flame tree, a fall's ferns) laid as plants of the walk page: what stands in one square together, whole near by, and from some way off one spray in three, larger.
public static class Sprays
{
    public const float Cell = 26f;
    const float FinerTo = 55f, FewerGrown = 1.65f;
    const int FewerEach = 3;

    static ForestShapes.Shape Fewer(ForestShapes.Shape s)
    {
        var root = Enumerable.Range(0, s.verts.Count).ToArray();
        int Root(int i)
        {
            while (root[i] != i) i = root[i] = root[root[i]];
            return i;
        }
        for (int t = 0; t < s.tris.Count; t += 3) for (int k = 1; k < 3; k++) root[Root(s.tris[t + k])] = Root(s.tris[t]);
        var pieces = Enumerable.Range(0, s.verts.Count).GroupBy(Root).ToList();
        var made = new ForestShapes.Shape { cutSheet = s.cutSheet, cutFrom = 0 };
        var at = new Dictionary<int, int>();
        for (int p = 0; p < pieces.Count; p += FewerEach)
        {
            var middle = pieces[p].Aggregate(Vector3.zero, (sum, v) => sum + s.verts[v]) / pieces[p].Count();
            foreach (int v in pieces[p])
            {
                at[v] = made.verts.Count;
                made.verts.Add(middle + (s.verts[v] - middle) * FewerGrown);
                made.normals.Add(s.normals[v]);
                made.colors.Add(s.colors[v]);
                made.sway.Add(s.sway[v]);
                made.cut.Add(s.cut[v]);
            }
        }
        foreach (int v in s.tris) if (at.TryGetValue(v, out int i)) made.tris.Add(i);
        return made;
    }

    public static void Lay(List<Stand> stands, string name, int sheet, List<Vector3> at, List<Vector3> normals, List<Vector2> cut, List<int> triangles, float to, float cell)
    {
        var cells = new Dictionary<(int, int), List<int>>();
        for (int t = 0; t + 2 < triangles.Count; t += 3)
        {
            var p = at[triangles[t]];
            var key = (Mathf.FloorToInt(p.x / cell), Mathf.FloorToInt(p.z / cell));
            if (!cells.TryGetValue(key, out var own)) cells[key] = own = new List<int>();
            for (int k = 0; k < 3; k++) own.Add(triangles[t + k]);
        }
        int n = 0;
        foreach (var (key, own) in cells.OrderBy(c => c.Key))
        {
            var foot = new Vector3((key.Item1 + 0.5f) * cell, Mathf.Round(own.Min(k => at[k].y)), (key.Item2 + 0.5f) * cell);
            var s = new ForestShapes.Shape { cutSheet = sheet, cutFrom = 0 };
            var known = new Dictionary<int, int>();
            foreach (int k in own)
            {
                if (!known.TryGetValue(k, out int i))
                {
                    known[k] = i = s.verts.Count;
                    s.verts.Add(at[k] - foot);
                    s.normals.Add(normals[k]);
                    s.colors.Add(Color.white);
                    s.sway.Add(Vector4.zero);
                    s.cut.Add(cut[k]);
                }
                s.tris.Add(i);
            }
            var stand = new Stand($"{name} {sheet}.{n++}", (s, FinerTo), (Fewer(s), to)) { shadow = true, foot = 1f };
            stand.places.Add(Matrix4x4.TRS(foot, Quaternion.identity, Vector3.one));
            stands.Add(stand);
        }
    }
}
