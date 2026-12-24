using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What is seen from a place and never walked to, home on the horizon or the far side of a ring of rock, for the walk page: triangles with a colour each corner, in whole steps from one corner of them all, their flat faces found again by the page. Thinned here when they come as a fine grid.
public sealed class Vista
{
    readonly List<Vector3> corners = new();
    readonly List<Color> colours = new();
    readonly List<int> triangles = new();
    readonly Dictionary<(int, int, int, int), int> known = new();
    Vector3 from;
    float step = 0.1f;

    public int Triangles => triangles.Count / 3;

    public static Vista Of(IEnumerable<(Vector3 a, Vector3 b, Vector3 c, Color colour)> all, float apart = 3f)
    {
        var tints = new List<Color>();
        var soup = new Soup();
        foreach (var (a, b, c, colour) in all)
        {
            int look = tints.FindIndex(t => t.Equals(colour));
            if (look < 0)
            {
                look = tints.Count;
                tints.Add(colour);
            }
            bool up = Vector3.Cross(b - a, c - a).y >= 0f;
            soup.Add(a, up ? b : c, up ? c : b, look, 0);
        }
        if (apart > 0f) soup = Thinner.Thinned(soup, 0f, apart, apart);
        var v = new Vista();
        for (int t = 0; t < soup.Triangles; t++) v.Add(soup.corners[soup.triangles[t * 3]], soup.corners[soup.triangles[t * 3 + 1]], soup.corners[soup.triangles[t * 3 + 2]], tints[soup.looks[t]], tints[soup.looks[t]], tints[soup.looks[t]]);
        return v;
    }

    public void Add(Vector3 a, Vector3 b, Vector3 c, Color ca, Color cb, Color cc)
    {
        triangles.Add(Corner(a, ca));
        triangles.Add(Corner(b, cb));
        triangles.Add(Corner(c, cc));
    }

    int Corner(Vector3 p, Color c)
    {
        int Of(float v) => Mathf.RoundToInt(v * 20f);
        int tint = Mathf.RoundToInt(Mathf.Clamp01(c.r) * 63f) << 12 | Mathf.RoundToInt(Mathf.Clamp01(c.g) * 63f) << 6 | Mathf.RoundToInt(Mathf.Clamp01(c.b) * 63f);
        var key = (Of(p.x), Of(p.y), Of(p.z), tint);
        if (known.TryGetValue(key, out int i)) return i;
        known[key] = i = corners.Count;
        corners.Add(p);
        colours.Add(c);
        return i;
    }

    public IEnumerable<(string, byte[])> Parts()
    {
        from = corners.Aggregate(corners[0], (lo, p) => Vector3.Min(lo, p));
        var to = corners.Aggregate(corners[0], (hi, p) => Vector3.Max(hi, p));
        step = Mathf.Max((to - from).x, Mathf.Max((to - from).y, (to - from).z)) / 65000f;
        var order = new List<int>();
        var name = Enumerable.Repeat(-1, corners.Count).ToArray();
        foreach (int c in triangles)
            if (name[c] < 0)
            {
                name[c] = order.Count;
                order.Add(c);
            }
        var bytes = new List<byte>();
        for (int k = 0; k < 3; k++)
        {
            var told = Told(order.Select(c => Mathf.RoundToInt((corners[c][k] - from[k]) / step))).ToArray();
            bytes.AddRange(told.Select(v => (byte)v));
            bytes.AddRange(told.Select(v => (byte)(v >> 8)));
            bytes.AddRange(told.Select(v => (byte)(v >> 16)));
        }
        foreach (var part in new Func<Color, float>[] { c => c.r, c => c.g, c => c.b }) bytes.AddRange(Told(order.Select(c => Mathf.RoundToInt(Mathf.Clamp01(part(colours[c])) * 63f))).Select(v => (byte)v));
        yield return ("vista-corners", bytes.ToArray());
        int next = 0;
        var back = triangles.Select(c =>
        {
            int v = next - name[c];
            next = Math.Max(next, name[c] + 1);
            return v;
        }).ToArray();
        yield return ("vista-faces", back.Select(v => (byte)v).Concat(back.Select(v => (byte)(v >> 8))).Concat(back.Select(v => (byte)(v >> 16))).ToArray());
        Said = new { from = new[] { from.x, from.y, from.z }, step, corners = order.Count, triangles = triangles.Count / 3, stone };
    }

    public float[] stone;

    public object Said { get; private set; }

    static IEnumerable<int> Told(IEnumerable<int> all)
    {
        int was = 0;
        foreach (int v in all)
        {
            int d = v - was;
            was = v;
            yield return (d << 1) ^ (d >> 31);
        }
    }
}
