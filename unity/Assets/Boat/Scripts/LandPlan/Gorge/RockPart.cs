// A part of a rock's chunk as it is gathered (the worn gorge's, the peak's): its corners and triangles, and the curtain hung under every open edge (Hang), so that no sky shows between chunks of two finenesses.
using System.Collections.Generic;
using UnityEngine;

public sealed class RockPart
{
    public readonly List<CliffPiece.Corner> corners = new();
    public readonly List<int> tris = new();
    public int curtain;

    Vector3 Way(int k) => new Vector3(corners[k].way.r - 127.5f, corners[k].way.g - 127.5f, corners[k].way.b - 127.5f).normalized;

    public void Hang(float cell)
    {
        var open = new HashSet<(int, int)>();
        for (int t = 0; t < tris.Count; t++)
        {
            int a = tris[t], b = tris[t - t % 3 + (t + 1) % 3];
            if (!open.Remove((b, a))) open.Add((a, b));
        }
        var under = new Dictionary<int, int>();
        int Under(int k)
        {
            if (under.TryGetValue(k, out int known)) return known;
            var c = corners[k];
            c.at -= Way(k) * (cell * 0.7f);
            corners.Add(c);
            return under[k] = corners.Count - 1;
        }
        foreach (var (a, b) in open)
        {
            int c = Under(a), d = Under(b);
            tris.Add(b); tris.Add(a); tris.Add(c);
            tris.Add(b); tris.Add(c); tris.Add(d);
        }
    }

    public CliffPiece.Part Done() => new() { corners = corners.ToArray(), tris = tris.ToArray(), curtain = curtain };
}
