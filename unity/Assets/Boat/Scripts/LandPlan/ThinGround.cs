// A tile of the near ground with as few triangles as keep it looking the same from a distance (#1647): the tile's own points and no others, joined in right triangles halved again and again (the restricted halving of Evans, Kirkpatrick and Townsend) until no point left out lies farther off in height, in the way it faces or in colour than the distance forgives; closer still at the sea's edge, where a hand's breadth of height is metres of beach. The tile's sides keep every point, so a thin tile meets a whole one with no crack, and steep ground and the squares round a hole stay just as the whole tile has them.
using System;
using System.Collections.Generic;
using UnityEngine;

public readonly struct GroundSlack
{
    public readonly float from, height, way, colour;

    public GroundSlack(float from, float height, float way, float colour)
    {
        this.from = from;
        this.height = height;
        this.way = way;
        this.colour = colour;
    }
}

public sealed class ThinGround
{
    public static readonly GroundSlack[] Slacks = { new(220f, 0.1f, 0.05f, 0.05f), new(480f, 0.22f, 0.09f, 0.08f), new(900f, 0.4f, 0.14f, 0.12f) };
    public const float ShoreShare = 0.15f, ShoreWithin = 1.5f, SteepBelow = 0.68f;
    public static readonly float[] From = Array.ConvertAll(Slacks, s => s.from);
    const float Never = float.MaxValue;

    readonly int w, h, side;
    readonly Vector3[] at, ways;
    readonly Color[] colours;
    readonly Func<int, int, bool> hole;
    readonly bool[] kept, open;
    readonly float[] past;
    GroundSlack slack;
    readonly List<int> tris = new();

    public ThinGround(int w, int h, Vector3[] at, Vector3[] ways, Color[] colours, Func<int, int, bool> hole = null)
    {
        (this.w, this.h, this.at, this.ways, this.colours, this.hole) = (w, h, at, ways, colours, hole);
        side = 1;
        while (side < Mathf.Max(w, h) - 1) side *= 2;
        kept = new bool[side * side];
        open = new bool[side * side];
        past = new float[(side + 1) * (side + 1)];
        for (int j = 0; j < side; j++)
            for (int i = 0; i < side; i++)
            {
                int k = j * side + i;
                open[k] = i >= w - 1 || j >= h - 1 || hole != null && hole(i, j);
                if (open[k]) continue;
                Vector3 a = at[j * w + i], b = at[j * w + i + 1], c = at[(j + 1) * w + i], d = at[(j + 1) * w + i + 1];
                kept[k] = Vector3.Cross(c - a, b - a).normalized.y < SteepBelow || Vector3.Cross(c - b, d - b).normalized.y < SteepBelow;
            }
    }

    public int[] At(GroundSlack slack)
    {
        this.slack = slack;
        Array.Clear(past, 0, past.Length);
        int s = side + 1, count = 2 * side * side - 2, parents = count - side * side;
        for (int k = count - 1; k >= 0; k--)
        {
            Corners(k + 2, out int ax, out int ay, out int bx, out int by, out int cx, out int cy);
            int mx = (ax + bx) / 2, my = (ay + by) / 2, m = my * s + mx;
            if ((ax + bx) % 2 != 0 || (ay + by) % 2 != 0) continue;
            float most = past[m];
            if (k < parents) most = Mathf.Max(most, Mathf.Max(past[(ay + cy) / 2 * s + (ax + cx) / 2], past[(by + cy) / 2 * s + (bx + cx) / 2]));
            if (most <= 1f) most = Mathf.Max(most, Off(ax, ay, bx, by, cx, cy));
            past[m] = most;
        }
        tris.Clear();
        Halved(0, 0, side, side, side, 0);
        Halved(side, side, 0, 0, 0, side);
        for (int j = 0; j + 1 < h; j++)
            for (int i = 0; i + 1 < w; i++)
            {
                if (!kept[j * side + i]) continue;
                int a = j * w + i, b = a + 1, c = a + w, d = c + 1;
                tris.AddRange(new[] { a, c, b, b, c, d });
            }
        return tris.ToArray();
    }

    void Corners(int id, out int ax, out int ay, out int bx, out int by, out int cx, out int cy)
    {
        ax = ay = bx = by = cx = cy = 0;
        if ((id & 1) != 0) bx = by = cx = side;
        else ax = ay = cy = side;
        while ((id >>= 1) > 1)
        {
            int mx = (ax + bx) / 2, my = (ay + by) / 2;
            if ((id & 1) != 0) (bx, by, ax, ay) = (ax, ay, cx, cy);
            else (ax, ay, bx, by) = (bx, by, cx, cy);
            (cx, cy) = (mx, my);
        }
    }

    float Off(int ax, int ay, int bx, int by, int cx, int cy)
    {
        int x0 = Mathf.Min(ax, Mathf.Min(bx, cx)), x1 = Mathf.Max(ax, Mathf.Max(bx, cx)), y0 = Mathf.Min(ay, Mathf.Min(by, cy)), y1 = Mathf.Max(ay, Mathf.Max(by, cy));
        int area = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax);
        bool sided = ax == bx || ay == by;
        if (sided && (ax == bx && (ax == 0 || ax == w - 1) || ay == by && (ay == 0 || ay == h - 1))) return Never;
        for (int y = y0; y < y1; y++)
            for (int x = x0; x < x1; x++)
            {
                int k = y * side + x;
                if (!open[k] && !kept[k]) continue;
                float px = x + 0.5f, py = y + 0.5f, u = ((bx - px) * (cy - py) - (by - py) * (cx - px)) / area, v = ((cx - px) * (ay - py) - (cy - py) * (ax - px)) / area;
                if (u >= 0f && v >= 0f && u + v <= 1f) return Never;
            }
        Vector3 pa = at[ay * w + ax], pb = at[by * w + bx], pc = at[cy * w + cx], na = ways[ay * w + ax], nb = ways[by * w + bx], nc = ways[cy * w + cx];
        Color ca = colours[ay * w + ax], cb = colours[by * w + bx], cc = colours[cy * w + cx];
        float most = 0f;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float u = ((bx - x) * (cy - y) - (by - y) * (cx - x)) / (float)area, v = ((cx - x) * (ay - y) - (cy - y) * (ax - x)) / (float)area, t = 1f - u - v;
                if (u < 0f || v < 0f || t < -1e-5f) continue;
                int k = y * w + x;
                float up = at[k].y, height = slack.height * (Mathf.Abs(up) < ShoreWithin ? ShoreShare : Mathf.Abs(up) < 2f * ShoreWithin ? Mathf.Lerp(ShoreShare, 1f, Mathf.Abs(up) / ShoreWithin - 1f) : 1f);
                most = Mathf.Max(most, Mathf.Abs(up - (u * pa.y + v * pb.y + t * pc.y)) / height);
                most = Mathf.Max(most, (ways[k] - (na * u + nb * v + nc * t).normalized).magnitude / slack.way);
                var c = colours[k];
                float hue = Mathf.Max(Mathf.Max(Mathf.Abs(c.r - (u * ca.r + v * cb.r + t * cc.r)), Mathf.Abs(c.g - (u * ca.g + v * cb.g + t * cc.g))), Mathf.Abs(c.a - (u * ca.a + v * cb.a + t * cc.a)));
                most = Mathf.Max(most, hue / slack.colour);
                if (most > 1f) return most;
            }
        return most;
    }

    void Halved(int ax, int ay, int bx, int by, int cx, int cy)
    {
        int mx = (ax + bx) / 2, my = (ay + by) / 2;
        if (Mathf.Abs(ax - cx) + Mathf.Abs(ay - cy) > 1 && past[my * (side + 1) + mx] > 1f)
        {
            Halved(cx, cy, ax, ay, mx, my);
            Halved(bx, by, cx, cy, mx, my);
            return;
        }
        int i = Mathf.Min(ax, Mathf.Min(bx, cx)), j = Mathf.Min(ay, Mathf.Min(by, cy));
        bool small = Mathf.Abs(ax - cx) + Mathf.Abs(ay - cy) == 1;
        if (small && (open[j * side + i] || kept[j * side + i])) return;
        tris.Add(ay * w + ax);
        tris.Add(by * w + bx);
        tris.Add(cy * w + cx);
        int n = tris.Count;
        if ((bx - ax) * (cy - ay) - (by - ay) * (cx - ax) > 0) (tris[n - 1], tris[n - 2]) = (tris[n - 2], tris[n - 1]);
    }
}
