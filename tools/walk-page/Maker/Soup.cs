using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Triangles that share their corners, each with what it is made of, whether it is a curved skin (to be shaded smooth) and whether it is seen only from inside a room: what the walk page's maker thins (Thinner) and packs (Packed).
public sealed class Soup
{
    public const byte Curved = 1, Indoors = 2;

    public readonly List<Vector3> corners = new();
    public readonly List<int> triangles = new();
    public readonly List<int> looks = new();
    public readonly List<byte> kinds = new();
    readonly Dictionary<(int, int, int), int> at = new();
    const float Weld = 2500f, Aligned = 0.9995f;

    public int Triangles => looks.Count;

    int Corner(Vector3 p)
    {
        var key = (Mathf.RoundToInt(p.x * Weld), Mathf.RoundToInt(p.y * Weld), Mathf.RoundToInt(p.z * Weld));
        if (at.TryGetValue(key, out int i)) return i;
        at[key] = i = corners.Count;
        corners.Add(p);
        return i;
    }

    static bool Whole(Vector3 v) => !float.IsNaN(v.x + v.y + v.z) && !float.IsInfinity(v.x + v.y + v.z);

    public void Add(Vector3 a, Vector3 b, Vector3 c, int look, byte kind)
    {
        if (!Whole(a) || !Whole(b) || !Whole(c)) return;
        int i = Corner(a), j = Corner(b), k = Corner(c);
        if (i == j || j == k || k == i) return;
        triangles.Add(i);
        triangles.Add(j);
        triangles.Add(k);
        looks.Add(look);
        kinds.Add(kind);
    }

    public void Add(IReadOnlyList<Vector3> v, IReadOnlyList<Vector3> n, IReadOnlyList<int> t, int look, byte kind)
    {
        for (int i = 0; i + 2 < t.Count; i += 3)
        {
            Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
            var face = Vector3.Cross(b - a, c - a).normalized;
            bool flat = Mathf.Abs(Vector3.Dot(face, n[t[i]])) > Aligned && Mathf.Abs(Vector3.Dot(face, n[t[i + 1]])) > Aligned && Mathf.Abs(Vector3.Dot(face, n[t[i + 2]])) > Aligned;
            Add(a, b, c, look, (byte)(kind | (flat ? 0 : Curved)));
        }
    }

    public void Add(Soup o)
    {
        for (int t = 0; t < o.Triangles; t++) Add(o.corners[o.triangles[t * 3]], o.corners[o.triangles[t * 3 + 1]], o.corners[o.triangles[t * 3 + 2]], o.looks[t], o.kinds[t]);
    }

    public Soup Where(Func<int, bool> kept)
    {
        var s = new Soup();
        var to = new int[corners.Count];
        for (int t = 0; t < looks.Count; t++)
        {
            if (!kept(t)) continue;
            for (int c = 0; c < 3; c++)
            {
                int v = triangles[t * 3 + c];
                if (to[v] == 0)
                {
                    s.corners.Add(corners[v]);
                    to[v] = s.corners.Count;
                }
                s.triangles.Add(to[v] - 1);
            }
            s.looks.Add(looks[t]);
            s.kinds.Add(kinds[t]);
        }
        return s;
    }

    public int[] Pieces(out float[] sizes)
    {
        var up = Enumerable.Range(0, corners.Count).ToArray();
        int Top(int i)
        {
            while (up[i] != i) i = up[i] = up[up[i]];
            return i;
        }
        for (int t = 0; t < triangles.Count; t += 3)
        {
            up[Top(triangles[t])] = Top(triangles[t + 1]);
            up[Top(triangles[t + 1])] = Top(triangles[t + 2]);
        }
        var number = new Dictionary<int, int>();
        var of = new int[corners.Count];
        var lo = new List<Vector3>();
        var hi = new List<Vector3>();
        for (int i = 0; i < corners.Count; i++)
        {
            int top = Top(i);
            if (!number.TryGetValue(top, out int k))
            {
                number[top] = k = lo.Count;
                lo.Add(corners[i]);
                hi.Add(corners[i]);
            }
            of[i] = k;
            lo[k] = Vector3.Min(lo[k], corners[i]);
            hi[k] = Vector3.Max(hi[k], corners[i]);
        }
        sizes = lo.Select((l, k) => (hi[k] - l).magnitude).ToArray();
        return of;
    }

    public ulong Print()
    {
        ulong h = 1469598103934665603;
        void In(int v) => h = (h ^ (uint)v) * 1099511628211;
        foreach (var p in corners)
        {
            In(Mathf.RoundToInt(p.x * 500f));
            In(Mathf.RoundToInt(p.y * 500f));
            In(Mathf.RoundToInt(p.z * 500f));
        }
        foreach (int t in triangles) In(t);
        foreach (int l in looks) In(l);
        return h;
    }
}
