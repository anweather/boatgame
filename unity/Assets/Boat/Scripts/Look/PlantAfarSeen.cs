using System.Collections.Generic;
using UnityEngine;

// A crowded plant's form for the middle distance (450): its own faces, those that are seen from round about and from above and no others. The least seen are taken off a few at a time and the rest looked at anew, for what stood behind one that is gone comes into sight; so the outline, the leaves that stick out of it and the dark between the heaps stay the plant's own.
public static partial class PlantAfar
{
    const int SeenAcross = 72, SeenRound = 9, SeenRounds = 7, SeenWays = SeenRound + 4;
    const float SeenLevel = 0.1f, SeenFromAbove = 0.75f;

    public static ForestShapes.Shape Seen(ForestShapes.Shape whole, int most)
    {
        var faces = new List<int>();
        for (int t = 0; t < whole.tris.Count; t += 3) faces.Add(t);
        var views = new List<Vector3[]>();
        for (int k = 0; k < SeenWays; k++) views.Add(SeenFrom(whole, k * 2f * Mathf.PI / SeenRound + 0.2f, k < SeenRound ? SeenLevel : SeenFromAbove));
        for (int round = 0; round < SeenRounds; round++)
        {
            var dots = new int[whole.tris.Count];
            foreach (var view in views) CountSeen(whole, faces, view, dots);
            faces.Sort((a, b) => dots[a] != dots[b] ? dots[b].CompareTo(dots[a]) : a.CompareTo(b));
            int seen = faces.FindIndex(t => dots[t] == 0), left = round == SeenRounds - 1 ? most : most + (faces.Count - most) / 2;
            if (seen >= 0) left = Mathf.Min(left, seen);
            if (left < faces.Count) faces.RemoveRange(left, faces.Count - left);
        }
        faces.Sort();
        return Only(whole, faces);
    }

    static Vector3[] SeenFrom(ForestShapes.Shape s, float turn, float down)
    {
        Vector3 right = new(Mathf.Cos(turn), 0f, -Mathf.Sin(turn)), ahead = new(Mathf.Sin(turn) * Mathf.Cos(down), -Mathf.Sin(down), Mathf.Cos(turn) * Mathf.Cos(down)), up = Vector3.Cross(ahead, right);
        var at = new Vector3[s.verts.Count];
        Vector3 low = Vector3.one * float.MaxValue, high = Vector3.one * float.MinValue;
        for (int i = 0; i < at.Length; i++)
        {
            at[i] = new Vector3(Vector3.Dot(s.verts[i], right), Vector3.Dot(s.verts[i], up), Vector3.Dot(s.verts[i], ahead));
            (low, high) = (Vector3.Min(low, at[i]), Vector3.Max(high, at[i]));
        }
        float per = (SeenAcross - 1) / Mathf.Max(1e-4f, Mathf.Max(high.x - low.x, high.y - low.y));
        for (int i = 0; i < at.Length; i++) at[i] = new Vector3((at[i].x - low.x) * per, (at[i].y - low.y) * per, at[i].z);
        return at;
    }

    static void CountSeen(ForestShapes.Shape s, List<int> faces, Vector3[] at, int[] dots)
    {
        var depth = new float[SeenAcross * SeenAcross];
        var shown = new int[depth.Length];
        System.Array.Fill(depth, float.MaxValue);
        System.Array.Fill(shown, -1);
        foreach (int t in faces) Laid(t, at[s.tris[t]], at[s.tris[t + 1]], at[s.tris[t + 2]], depth, shown);
        foreach (int t in shown)
            if (t >= 0) dots[t]++;
    }

    static void Laid(int face, Vector3 a, Vector3 b, Vector3 c, float[] depth, int[] shown)
    {
        Vector3 ab = b - a, ac = c - a;
        float area = ab.x * ac.y - ac.x * ab.y;
        if (Mathf.Abs(area) < 1e-5f) return;
        Vector3 low = Vector3.Min(a, Vector3.Min(b, c)), high = Vector3.Max(a, Vector3.Max(b, c));
        for (int y = Mathf.Max(0, Mathf.CeilToInt(low.y)); y <= Mathf.Min(SeenAcross - 1, Mathf.FloorToInt(high.y)); y++)
            for (int x = Mathf.Max(0, Mathf.CeilToInt(low.x)); x <= Mathf.Min(SeenAcross - 1, Mathf.FloorToInt(high.x)); x++)
            {
                float px = x - a.x, py = y - a.y, v = (px * ac.y - ac.x * py) / area, w = (ab.x * py - px * ab.y) / area, z = a.z + ab.z * v + ac.z * w;
                int dot = y * SeenAcross + x;
                if (v < 0f || w < 0f || v + w > 1f || z >= depth[dot]) continue;
                (depth[dot], shown[dot]) = (z, face);
            }
    }

    static ForestShapes.Shape Only(ForestShapes.Shape whole, List<int> faces)
    {
        var made = new ForestShapes.Shape { cutSheet = whole.cutSheet };
        var under = whole.unders.Count > 0 ? whole.Unders() : null;
        var known = new Dictionary<int, int>();
        int Corner(int v)
        {
            if (known.TryGetValue(v, out int here)) return here;
            Put(made, whole.verts[v], whole.normals[v], whole.colors[v], v < whole.sway.Count ? whole.sway[v] : Vector4.zero);
            if (under != null) made.unders.Add(under[v]);
            if (whole.Cut) made.cut.Add(whole.cut[v]);
            return known[v] = made.verts.Count - 1;
        }
        foreach (int t in faces)
            for (int k = 0; k < 3; k++) made.tris.Add(Corner(whole.tris[t + k]));
        made.CutLast();
        return made;
    }
}
