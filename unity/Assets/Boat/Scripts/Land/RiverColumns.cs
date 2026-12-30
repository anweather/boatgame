// A wall of rock by a river as the columns of the basalt behind it (#1770, RiverWall.columned): those RiverColumnsLaid says stand, each broken across into drums, its edges worn round, some leaning. Only what is open to the air is made: a side goes down to the head of the column beside it, or to the foot where that one leans another way. What has fallen before a fall is RiverColumnsFallen's. RiverWallShape hands over the line, its tops and its feet.
using System.Collections.Generic;
using UnityEngine;

public static class RiverColumns
{
    public const float Worn = 0.055f, DrumLeast = 0.6f, DrumMore = 1.9f, Seam = 0.03f, Under = 0.12f, Tips = 0.45f, Spalls = 0.26f, Edge = 0.05f, Lip = 0.045f, Shut = 0.34f, Low = 0.55f, FallenSpray = 0.45f;
    const float Apart = RiverColumnsLaid.Apart;
    const int Corners = 24;

    static float U(int i, int j, int what) => RiverColumnsLaid.U(i, j, what);

    static Vector2 Middle(int i, int j) => RiverColumnsLaid.Middle(i, j);

    public static void Into(RiverPieces.Piece piece, RiverWallShape.Told told)
    {
        var on = RiverColumnsLaid.Of(told.on);
        foreach (var (i, j) in on.Standing()) Stand(piece, told, on, i, j);
        told.sprayKept = FallenSpray;
        foreach (var lies in RiverColumnsLaid.Fallen(told.on)) RiverColumnsFallen.Into(piece, told, lies);
    }

    static List<(Vector2 at, int i, int j)> Cell(int i, int j)
    {
        var c = Middle(i, j);
        var ring = new List<(Vector2 at, int i, int j)>(Corners);
        for (int k = 0; k < 4; k++) ring.Add((c + new Vector2(k == 0 || k == 3 ? 2f : -2f, k < 2 ? 2f : -2f) * Apart, i, j));
        for (int k = 0; k < 25; k++)
            if (k != 12) ring = Cut(ring, c, i + k % 5 - 2, j + k / 5 - 2);
        for (int k = ring.Count - 1; k >= 0 && ring.Count > 3; k--)
            if ((ring[k].at - ring[(k + 1) % ring.Count].at).sqrMagnitude < 0.0036f) ring.RemoveAt(k);
        return ring;
    }

    static List<(Vector2 at, int i, int j)> Cut(List<(Vector2 at, int i, int j)> ring, Vector2 c, int i, int j)
    {
        Vector2 o = Middle(i, j), way = o - c, middle = (o + c) * 0.5f;
        float Over(Vector2 p) => Vector2.Dot(p - middle, way);
        var next = new List<(Vector2 at, int i, int j)>(Corners);
        for (int k = 0; k < ring.Count; k++)
        {
            var (from, to) = (ring[k], ring[(k + 1) % ring.Count]);
            float u = Over(from.at), v = Over(to.at);
            if (u <= 0f) next.Add(from);
            if (u <= 0f && v > 0f) next.Add((Vector2.Lerp(from.at, to.at, u / (u - v)), i, j));
            if (u > 0f && v <= 0f) next.Add((Vector2.Lerp(from.at, to.at, u / (u - v)), from.i, from.j));
        }
        return next;
    }

    static void Stand(RiverPieces.Piece piece, RiverWallShape.Told t, RiverColumnsLaid on, int i, int j)
    {
        var ring = Cell(i, j);
        var c = on.At(i, j);
        int n = ring.Count;
        float tone = U(i, j, 8), tipX = Tips * (U(i, j, 9) - 0.5f), tipZ = Tips * (U(i, j, 10) - 0.5f);
        var lows = new float[n];
        var ways = new Vector2[n];
        for (int k = 0; k < n; k++)
        {
            var beside = on.At(ring[k].i, ring[k].j);
            lows[k] = c.Shuts(beside) ? Mathf.Max(beside.top - Under, c.foot) : c.foot;
            var along = ring[(k + 1) % n].at - ring[k].at;
            var way = new Vector2(along.y, -along.x).normalized;
            ways[k] = Vector2.Dot(way, ring[k].at - c.at) < 0f ? -way : way;
        }
        float Head(Vector2 p) => c.top + tipX * (p.x - c.at.x) + tipZ * (p.y - c.at.y);
        var corner = new Vector2[n];
        var turned = new Vector2[n];
        var shade = new float[n];
        for (int k = 0; k < n; k++)
        {
            int before = (k + n - 1) % n;
            turned[k] = (ways[k] + ways[before]).normalized;
            bool open = lows[k] < Mathf.Lerp(c.foot, c.top, 0.3f) && lows[before] < Mathf.Lerp(c.foot, c.top, 0.3f);
            corner[k] = ring[k].at - turned[k] * (open ? Worn : 0f);
            shade[k] = open ? 1.12f : Shut;
        }
        int first = piece.at.Count;
        Cap(piece, t, c, corner, turned, Head, tone);
        for (int k = 0; k < n; k++)
            if (lows[k] < c.top - Under) Side(piece, t, c, i, j, corner[k], corner[(k + 1) % n], turned[k], ways[k], turned[(k + 1) % n], (shade[k], shade[(k + 1) % n]), lows[k], Head, tone);
        if (c.leans != Vector2.zero) Lean(piece, first, c);
    }

    static void Lean(RiverPieces.Piece piece, int first, in RiverColumn c)
    {
        for (int k = first; k < piece.at.Count; k++)
        {
            var (p, n) = (piece.at[k], piece.normal[k]);
            var to = c.At(new Vector2(p.x, p.z), p.y);
            piece.at[k] = new Vector3(to.x, p.y, to.y);
            piece.normal[k] = new Vector3(n.x, n.y - c.leans.x * n.x - c.leans.y * n.z, n.z).normalized;
        }
    }

    static void Cap(RiverPieces.Piece piece, RiverWallShape.Told t, in RiverColumn c, Vector2[] corner, Vector2[] turned, System.Func<Vector2, float> head, float tone)
    {
        int first = piece.at.Count, n = corner.Length;
        t.Corner(new Vector3(c.at.x, head(c.at) + 0.02f, c.at.y), Vector3.up, tone, RiverThings.Column);
        for (int k = 0; k < n; k++)
        {
            var inner = corner[k] - turned[k] * 0.06f;
            t.Corner(new Vector3(inner.x, head(inner), inner.y), new Vector3(0.25f * turned[k].x, 1f, 0.25f * turned[k].y).normalized, tone, RiverThings.Column);
            t.Corner(new Vector3(corner[k].x, head(corner[k]) - Lip, corner[k].y), new Vector3(turned[k].x, 0.8f, turned[k].y).normalized, tone, RiverThings.Column);
        }
        for (int k = 0; k < n; k++)
        {
            int a = first + 1 + 2 * k, b = first + 1 + 2 * ((k + 1) % n);
            Facing(piece, first, a, b, Vector3.up);
            Facing(piece, a, a + 1, b + 1, Vector3.up);
            Facing(piece, a, b + 1, b, Vector3.up);
        }
    }

    static List<(float up, float drawn, float leans, bool seam)> Rows(RiverWallShape.Told t, int i, int j, float top, float from, float low)
    {
        var rows = new List<(float up, float drawn, float leans, bool seam)>();
        float drum = 0f;
        rows.Add((float.MaxValue, 0f, 0.35f, false));
        if (from - 0.15f > low) rows.Add((from - 0.08f, 0f, 0f, false));
        float up = top - DrumLeast - DrumMore * U(i, j, 11);
        for (int k = 0; t.level == 0 && up > low + 0.3f && k < 12; k++)
        {
            if (up < from - 0.3f)
            {
                float next = Spalls * U(i * 16 + k, j, 13) * U(i * 16 + k, j, 14);
                rows.AddRange(new[] { (up + Seam, drum, 0f, false), (up + 0.3f * Seam, drum + 0.015f, 0f, true), (up - 0.3f * Seam, next + 0.015f, 0f, true), (up - Seam, next, 0f, false) });
                drum = next;
            }
            up -= DrumLeast + DrumMore * U(i * 16 + k, j, 12);
        }
        rows.Add((low, drum, 0f, false));
        return rows;
    }

    static void Side(RiverPieces.Piece piece, RiverWallShape.Told t, in RiverColumn c, int i, int j, Vector2 a, Vector2 b, Vector2 wayA, Vector2 way, Vector2 wayB, (float a, float b) shade, float low, System.Func<Vector2, float> head, float tone)
    {
        var rows = Rows(t, i, j, c.top, Mathf.Min(head(a), head(b)) - Lip, low);
        float wide = (b - a).magnitude, edge = Mathf.Min(Edge, 0.3f * wide);
        int across = t.level < 2 ? 4 : 2, first = piece.at.Count;
        var facing = new Vector3(way.x, 0f, way.y);
        foreach (var (at, drawn, leans, seam) in rows)
            for (int k = 0; k < across; k++)
            {
                float u = across == 2 ? k : k == 0 ? 0f : k == 1 ? edge / wide : k == 2 ? 1f - edge / wide : 1f, end = k == 0 ? shade.a : k == across - 1 ? shade.b : 1f;
                bool shut = end < 1f;
                var p = Vector2.Lerp(a, b, u) - way * (shut ? 0f : drawn);
                var n = k == 0 && !shut ? wayA : k == across - 1 && !shut ? wayB : way;
                t.Corner(new Vector3(p.x, at == float.MaxValue ? head(p) - Lip : at, p.y), new Vector3(n.x, leans, n.y).normalized, tone, RiverThings.Column, end * (at == low ? Low : seam ? 0.45f : 1f));
            }
        for (int r = 0; r + 1 < rows.Count; r++)
            for (int k = 0; k + 1 < across; k++)
            {
                int o = first + r * across + k;
                Facing(piece, o, o + 1, o + across + 1, facing);
                Facing(piece, o, o + across + 1, o + across, facing);
            }
    }

    internal static void Facing(RiverPieces.Piece piece, int a, int b, int c, Vector3 toward)
    {
        if (Vector3.Dot(Vector3.Cross(piece.at[b] - piece.at[a], piece.at[c] - piece.at[a]), toward) < 0f) (b, c) = (c, b);
        piece.tris.Add(a);
        piece.tris.Add(b);
        piece.tris.Add(c);
    }
}
