// A square of an island's fine ground (brief 683): the Valley Island's river lies in 232 thousand half-metre triangles, and as one mesh all of them went into the picture and into each of the sun's four shadow squares from wherever one stood. Cut to squares of Wide metres by where each triangle's middle lies, with the same points along a cut on both its sides, so only the squares in sight and in the shade's reach are handed over; each with its own cells for the look underfoot.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class FineSquare
{
    public const float Wide = 2f * UnderfootCells.Wide;

    public int[] corners, tris;
    public UnderfootCells cells;
    public Vector3 lo, hi;

    public static FineSquare[] Of(IReadOnlyList<Vector3> at, int[] tris, bool celled, Func<int, int, int, UnderfootLies> lies = null, Func<int, int, bool> streamed = null)
    {
        var bySquare = new Dictionary<(int, int), List<int>>();
        var order = new List<List<int>>();
        for (int t = 0; t < tris.Length; t += 3)
        {
            var middle = (at[tris[t]] + at[tris[t + 1]] + at[tris[t + 2]]) / 3f;
            var key = (Mathf.FloorToInt(middle.x / Wide), Mathf.FloorToInt(middle.z / Wide));
            if (!bySquare.TryGetValue(key, out var its))
            {
                bySquare[key] = its = new List<int>();
                order.Add(its);
            }
            its.Add(tris[t]);
            its.Add(tris[t + 1]);
            its.Add(tris[t + 2]);
        }
        var squares = new FineSquare[order.Count];
        GridRows.Each(squares.Length, k => squares[k] = One(at, order[k].ToArray(), celled, lies, streamed));
        return squares;
    }

    static FineSquare One(IReadOnlyList<Vector3> at, int[] tris, bool celled, Func<int, int, int, UnderfootLies> lies, Func<int, int, bool> streamed)
    {
        var places = new Dictionary<int, int>();
        var corners = new List<int>();
        var own = new int[tris.Length];
        for (int k = 0; k < tris.Length; k++)
        {
            if (!places.TryGetValue(tris[k], out int place))
            {
                places[tris[k]] = place = corners.Count;
                corners.Add(tris[k]);
            }
            own[k] = place;
        }
        var square = new FineSquare { corners = corners.ToArray(), tris = own };
        var points = Array.ConvertAll(square.corners, c => at[c]);
        Vector3 lo = points[0], hi = points[0];
        foreach (var p in points) (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
        (square.lo, square.hi) = (lo, hi);
        if (celled) square.cells = UnderfootCells.Sort(points, own, lies == null ? null : (a, b, c) => lies(square.corners[a], square.corners[b], square.corners[c]), streamed);
        return square;
    }
}
