// A square of an island's ground, rocks or path stones with its shapes from near to far (#1647), each a choice of the whole mesh's own corners: which one an eye so far off is shown, held a little past its line so that standing on the line changes nothing. An empty shape is not drawn at all.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class CornerPiece
{
    public int[] corners, tris;

    public static T[] Taken<T>(IReadOnlyList<T> from, int[] corners)
    {
        var own = new T[corners.Length];
        for (int k = 0; k < own.Length; k++) own[k] = from[corners[k]];
        return own;
    }
}

public sealed class LandLevels
{
    public const float LetGoShare = 0.9f;

    public Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
    public readonly List<CornerPiece> levels = new();
    public readonly float[] from;

    public LandLevels(float[] from) => this.from = from;

    public int Triangles(int level) => levels[level].tris.Length / 3;

    public void Bound(IReadOnlyList<Vector3> at)
    {
        foreach (int v in levels[0].corners)
        {
            lo = Vector3.Min(lo, at[v]);
            hi = Vector3.Max(hi, at[v]);
        }
    }

    public float Away(Vector3 eye) => (Vector3.Max(lo, Vector3.Min(hi, eye)) - eye).magnitude;

    public int At(float away, int now)
    {
        int level = 0;
        for (int k = 0; k < from.Length; k++)
            if (away > from[k] * (now > k ? LetGoShare : 1f)) level = k + 1;
        return level;
    }

    public static int[] NoPlaces(int points)
    {
        var place = new int[points];
        Array.Fill(place, -1);
        return place;
    }

    public static CornerPiece Own(int[] tris, int points) => Own(tris, NoPlaces(points));

    public static CornerPiece Own(int[] tris, int[] place)
    {
        var corners = new List<int>();
        var own = new int[tris.Length];
        for (int k = 0; k < tris.Length; k++)
        {
            int v = tris[k];
            if (place[v] < 0)
            {
                place[v] = corners.Count;
                corners.Add(v);
            }
            own[k] = place[v];
        }
        foreach (int v in corners) place[v] = -1;
        return new CornerPiece { corners = corners.ToArray(), tris = own };
    }

    public static LandLevels Whole(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, float[] from, float[] least) => Of(LooseParts.Of(at, tris), at, NoPlaces(at.Count), from, least);

    static LandLevels Of(List<LooseParts.Part> parts, IReadOnlyList<Vector3> at, int[] place, float[] from, float[] least)
    {
        var one = new LandLevels(from);
        for (int l = 0; l <= from.Length; l++)
        {
            var own = new List<int>();
            foreach (var part in parts)
                if (l == 0 || part.Size >= least[l - 1]) own.AddRange(part.tris);
            one.levels.Add(Own(own.ToArray(), place));
        }
        one.Bound(at);
        return one;
    }

    public static List<LandLevels> BySize(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, float square, float[] from, float[] least)
    {
        var parts = LooseParts.Of(at, tris);
        var squares = new Dictionary<(int, int), List<LooseParts.Part>>();
        var order = new List<(int, int)>();
        foreach (var part in parts)
        {
            var middle = (part.lo + part.hi) * 0.5f;
            var key = (Mathf.FloorToInt(middle.x / square), Mathf.FloorToInt(middle.z / square));
            if (!squares.TryGetValue(key, out var some))
            {
                squares[key] = some = new List<LooseParts.Part>();
                order.Add(key);
            }
            some.Add(part);
        }
        var laid = new List<LandLevels>();
        var place = NoPlaces(at.Count);
        foreach (var key in order)
        {
            laid.Add(Of(squares[key], at, place, from, least));
        }
        return laid;
    }
}
