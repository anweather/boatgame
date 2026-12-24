using System.Collections.Generic;
using UnityEngine;

// Which faces of a boat's look lie in one plane over one another and so flicker as they are drawn (BoatWorkbenchPlan.Fighting): the triangles sorted by their plane, those of a plane and the next compared, a pair of owners told once.
public sealed class FacesFighting
{
    readonly IReadOnlyList<Vector3> corners;
    readonly IReadOnlyList<int> owners;
    readonly float within;
    readonly Vector3[] normals, lows, highs;
    readonly float[] distances;
    readonly Dictionary<(int, int, int, int), List<int>> buckets = new();
    readonly HashSet<(int, int)> seen = new();
    readonly List<(int, int, int)> pairs = new();

    FacesFighting(IReadOnlyList<Vector3> corners, IReadOnlyList<int> owners, float within)
    {
        this.corners = corners;
        this.owners = owners;
        this.within = within;
        int count = corners.Count / 3;
        normals = new Vector3[count];
        lows = new Vector3[count];
        highs = new Vector3[count];
        distances = new float[count];
    }

    public static List<(int a, int b, int at)> Pairs(IReadOnlyList<Vector3> corners, IReadOnlyList<int> owners, float within)
    {
        var faces = new FacesFighting(corners, owners, within);
        faces.Sort();
        faces.Compare();
        return faces.pairs;
    }

    void Sort()
    {
        for (int t = 0; t < normals.Length; t++)
        {
            lows[t] = Vector3.Min(corners[3 * t], Vector3.Min(corners[3 * t + 1], corners[3 * t + 2]));
            highs[t] = Vector3.Max(corners[3 * t], Vector3.Max(corners[3 * t + 1], corners[3 * t + 2]));
            var n = Vector3.Cross(corners[3 * t + 1] - corners[3 * t], corners[3 * t + 2] - corners[3 * t]);
            if (n.sqrMagnitude < 1e-10f) { normals[t] = Vector3.zero; continue; }
            n.Normalize();
            normals[t] = n;
            distances[t] = Vector3.Dot(n, corners[3 * t]);
            var key = (Mathf.RoundToInt(n.x * 40f), Mathf.RoundToInt(n.y * 40f), Mathf.RoundToInt(n.z * 40f), Mathf.FloorToInt(distances[t] / (4f * within)));
            if (!buckets.TryGetValue(key, out var list)) buckets[key] = list = new List<int>();
            list.Add(t);
        }
    }

    void Compare()
    {
        foreach (var kv in buckets)
            for (int near = 0; near <= 1; near++)
            {
                var k = kv.Key;
                if (!buckets.TryGetValue((k.Item1, k.Item2, k.Item3, k.Item4 + near), out var other)) continue;
                foreach (int a in kv.Value)
                    foreach (int b in other)
                        if (near == 1 || b > a) Meet(a, b);
            }
    }

    void Meet(int a, int b)
    {
        if (Vector3.Dot(normals[a], normals[b]) < 0.9995f || Mathf.Abs(distances[a] - distances[b]) > within) return;
        var pair = (Mathf.Min(owners[a], owners[b]), Mathf.Max(owners[a], owners[b]));
        if (seen.Contains(pair) || !BoatWorkbenchPlan.Overlap(lows[a], highs[a], lows[b], highs[b], within)) return;
        if (!Overlapping(corners, a, b, normals[a])) return;
        seen.Add(pair);
        pairs.Add((pair.Item1, pair.Item2, a));
    }

    static bool Overlapping(IReadOnlyList<Vector3> c, int a, int b, Vector3 n)
    {
        var u = Vector3.Cross(n, Mathf.Abs(n.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
        var v = Vector3.Cross(n, u);
        var pa = Flat(c, a, u, v);
        var pb = Flat(c, b, u, v);
        return !Apart(pa, pb) && !Apart(pb, pa);
    }

    static Vector2[] Flat(IReadOnlyList<Vector3> c, int t, Vector3 u, Vector3 v)
    {
        var p = new Vector2[3];
        for (int i = 0; i < 3; i++) p[i] = new Vector2(Vector3.Dot(c[3 * t + i], u), Vector3.Dot(c[3 * t + i], v));
        var mid = (p[0] + p[1] + p[2]) / 3f;
        for (int i = 0; i < 3; i++) p[i] = Vector2.Lerp(p[i], mid, BoatWorkbenchPlan.Shrink);
        return p;
    }

    static bool Apart(Vector2[] a, Vector2[] b)
    {
        for (int i = 0; i < 3; i++)
        {
            var edge = a[(i + 1) % 3] - a[i];
            var axis = new Vector2(-edge.y, edge.x);
            float aLow = float.MaxValue, aHigh = float.MinValue, bLow = float.MaxValue, bHigh = float.MinValue;
            for (int j = 0; j < 3; j++)
            {
                float x = Vector2.Dot(a[j], axis), y = Vector2.Dot(b[j], axis);
                aLow = Mathf.Min(aLow, x); aHigh = Mathf.Max(aHigh, x);
                bLow = Mathf.Min(bLow, y); bHigh = Mathf.Max(bHigh, y);
            }
            if (aHigh <= bLow || bHigh <= aLow) return true;
        }
        return false;
    }
}
