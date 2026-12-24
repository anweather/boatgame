using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Triangles that share their corners (two corners in one place that lie apart on a painting stay two), each with what it is made of, whether it is a curved skin (to be shaded smooth) whether it is seen only from inside a room, and whether it is only there to bend its neighbours' light (a ghost: the next piece's edge, never drawn): what the walk page's maker thins (Thinner) and packs (Packed).
public sealed class Soup
{
    public const byte Curved = 1, Indoors = 2, Painted = 4, Ghost = 8;

    public readonly List<Vector3> corners = new();
    public readonly List<Vector2> places = new();
    public readonly List<int> triangles = new();
    public readonly List<int> looks = new();
    public readonly List<byte> kinds = new();
    readonly Dictionary<(int, int, int, int, int), int> at = new();
    public const float PlaceStep = 1024f;
    const float Weld = 2500f, Aligned = 0.9995f, Turns = 24f;

    public int Triangles => looks.Count;

    int Corner(Vector3 p, Vector2 place)
    {
        var key = (Mathf.RoundToInt(p.x * Weld), Mathf.RoundToInt(p.y * Weld), Mathf.RoundToInt(p.z * Weld), Mathf.RoundToInt(place.x * PlaceStep), Mathf.RoundToInt(place.y * PlaceStep));
        if (at.TryGetValue(key, out int i)) return i;
        at[key] = i = corners.Count;
        corners.Add(p);
        places.Add(place);
        return i;
    }

    static bool Whole(Vector3 v) => !float.IsNaN(v.x + v.y + v.z) && !float.IsInfinity(v.x + v.y + v.z);

    public void Add(Vector3 a, Vector3 b, Vector3 c, int look, byte kind) => Add(a, b, c, look, kind, Vector2.zero, Vector2.zero, Vector2.zero);

    public void Add(Vector3 a, Vector3 b, Vector3 c, int look, byte kind, Vector2 onA, Vector2 onB, Vector2 onC)
    {
        if (!Whole(a) || !Whole(b) || !Whole(c)) return;
        int i = Corner(a, onA), j = Corner(b, onB), k = Corner(c, onC);
        if (corners[i] == corners[j] || corners[j] == corners[k] || corners[k] == corners[i]) return;
        triangles.Add(i);
        triangles.Add(j);
        triangles.Add(k);
        looks.Add(look);
        kinds.Add(kind);
    }

    public void Add(IReadOnlyList<Vector3> v, IReadOnlyList<Vector3> n, IReadOnlyList<int> t, int look, byte kind, Func<int, Vector2> place = null)
    {
        for (int i = 0; i + 2 < t.Count; i += 3)
        {
            Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
            var face = Vector3.Cross(b - a, c - a).normalized;
            bool flat = Mathf.Abs(Vector3.Dot(face, n[t[i]])) > Aligned && Mathf.Abs(Vector3.Dot(face, n[t[i + 1]])) > Aligned && Mathf.Abs(Vector3.Dot(face, n[t[i + 2]])) > Aligned;
            if (place == null)
            {
                Add(a, b, c, look, (byte)(kind | (flat ? 0 : Curved)));
                continue;
            }
            Vector2 x = place(t[i]), y = place(t[i + 1]), z = place(t[i + 2]), whole = new(Mathf.Floor((x.x + y.x + z.x) / 3f), Mathf.Floor((x.y + y.y + z.y) / 3f));
            whole = new Vector2(Mathf.Round(whole.x / Turns) * Turns, Mathf.Round(whole.y / Turns) * Turns);
            Add(a, b, c, look, (byte)(kind | Painted | (flat ? 0 : Curved)), x - whole, y - whole, z - whole);
        }
    }

    public void Add(Soup o)
    {
        for (int t = 0; t < o.Triangles; t++) Add(o.corners[o.triangles[t * 3]], o.corners[o.triangles[t * 3 + 1]], o.corners[o.triangles[t * 3 + 2]], o.looks[t], o.kinds[t], o.places[o.triangles[t * 3]], o.places[o.triangles[t * 3 + 1]], o.places[o.triangles[t * 3 + 2]]);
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
                    s.places.Add(places[v]);
                    to[v] = s.corners.Count;
                }
                s.triangles.Add(to[v] - 1);
            }
            s.looks.Add(looks[t]);
            s.kinds.Add(kinds[t]);
        }
        return s;
    }

    public Soup Split(Func<int, float> longest, int rounds = 3)
    {
        var s = this;
        for (int round = 0; round < rounds; round++)
        {
            var marked = new HashSet<(int, int)>();
            for (int t = 0; t < s.looks.Count; t++)
            {
                float most = round == 0 || s == this ? longest(t) : s.wants[t];
                for (int k = 0; k < 3 && most > 0f; k++)
                {
                    int a = s.triangles[t * 3 + k], b = s.triangles[t * 3 + (k + 1) % 3];
                    if ((s.corners[a] - s.corners[b]).magnitude > most) marked.Add((Math.Min(a, b), Math.Max(a, b)));
                }
            }
            if (marked.Count == 0) return s;
            var next = new Soup { wants = new List<float>() };
            var middle = new Dictionary<(int, int), int>();
            next.corners.AddRange(s.corners);
            next.places.AddRange(s.places);
            int Middle(int a, int b)
            {
                var key = (Math.Min(a, b), Math.Max(a, b));
                if (!marked.Contains(key)) return -1;
                if (middle.TryGetValue(key, out int m)) return m;
                middle[key] = m = next.corners.Count;
                next.corners.Add((s.corners[a] + s.corners[b]) * 0.5f);
                next.places.Add((s.places[a] + s.places[b]) * 0.5f);
                return m;
            }
            for (int t = 0; t < s.looks.Count; t++)
            {
                float most = s == this ? longest(t) : s.wants[t];
                void Put(int a, int b, int c)
                {
                    next.triangles.Add(a);
                    next.triangles.Add(b);
                    next.triangles.Add(c);
                    next.looks.Add(s.looks[t]);
                    next.kinds.Add(s.kinds[t]);
                    next.wants.Add(most);
                }
                int i = s.triangles[t * 3], j = s.triangles[t * 3 + 1], k = s.triangles[t * 3 + 2], ij = Middle(i, j), jk = Middle(j, k), ki = Middle(k, i), many = (ij >= 0 ? 1 : 0) + (jk >= 0 ? 1 : 0) + (ki >= 0 ? 1 : 0);
                if (many == 0) Put(i, j, k);
                else if (many == 3)
                {
                    Put(i, ij, ki);
                    Put(ij, j, jk);
                    Put(ki, jk, k);
                    Put(ij, jk, ki);
                }
                else
                {
                    while (many == 1 ? ij < 0 : ki >= 0) (i, j, k, ij, jk, ki) = (j, k, i, jk, ki, ij);
                    if (many == 1)
                    {
                        Put(i, ij, k);
                        Put(ij, j, k);
                    }
                    else
                    {
                        Put(ij, j, jk);
                        Put(i, ij, jk);
                        Put(i, jk, k);
                    }
                }
            }
            s = next;
        }
        return s;
    }

    List<float> wants;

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
        foreach (var p in places)
        {
            In(Mathf.RoundToInt(p.x * PlaceStep));
            In(Mathf.RoundToInt(p.y * PlaceStep));
        }
        foreach (int t in triangles) In(t);
        foreach (int l in looks) In(l);
        return h;
    }
}
