// A town drawn from above with what hands can do on it (TownHands): its land and what stands on it in pale relief, ladders orange with an arrow up, door leaves red at their hinge with the arc they swing, seats blue with a tick the way one looks, beds violet, what sounds yellow, what can be taken green; what does not work is grey.
using System;
using System.Linq;
using UnityEngine;

public static class TownHandsMap
{
    public const float Metre = 14f, Margin = 8f;

    static readonly Vector3 Orange = new(0.95f, 0.45f, 0.05f), Red = new(0.8f, 0.05f, 0.08f), Blue = new(0.05f, 0.25f, 0.8f), Violet = new(0.5f, 0.12f, 0.65f), Yellow = new(1f, 0.82f, 0f), Green = new(0f, 0.55f, 0.2f), Grey = new(0.45f, 0.45f, 0.45f), Black = new(0.08f, 0.08f, 0.08f);

    public static Picture Draw(TownKept town, TownHands h)
    {
        var all = h.ladders.Select(l => l.foot).Concat(h.doors.Select(d => d.hinge)).Concat(h.seats.Select(s => s.at)).Concat(h.goods.Select(g => g.at)).ToList();
        var lo = new Vector2(all.Min(p => p.x) - Margin, all.Min(p => p.z) - Margin);
        var hi = new Vector2(all.Max(p => p.x) + Margin, all.Max(p => p.z) + Margin);
        var p = new Picture(Mathf.CeilToInt((hi.x - lo.x) * Metre), Mathf.CeilToInt((hi.y - lo.y) * Metre));
        var high = new float[p.width * p.height];
        for (int y = 0; y < p.height; y++)
            for (int x = 0; x < p.width; x++)
            {
                float wx = lo.x + (x + 0.5f) / Metre, wz = hi.y - (y + 0.5f) / Metre, land = town.land.Height(wx, wz);
                bool wet = land < town.land.sea;
                high[y * p.width + x] = Mathf.Max(land, town.land.sea);
                float s = 0.8f + 1.2f * (land - town.land.Height(wx + 0.5f, wz - 0.5f));
                if (wet) p.Set(x, y, 0.7f, 0.82f, 0.88f);
                else p.Set(x, y, Mathf.Clamp01(0.95f * s), Mathf.Clamp01(0.97f * s), Mathf.Clamp01(0.86f * s));
            }
        foreach (var c in town.cells)
            for (int t = 0; t + 2 < c.solidTriangles.Length; t += 3) Face(p, high, lo, hi, c.solid[c.solidTriangles[t]] + c.foot, c.solid[c.solidTriangles[t + 1]] + c.foot, c.solid[c.solidTriangles[t + 2]] + c.foot);
        (float x, float y) At(Vector3 v) => ((v.x - lo.x) * Metre, (hi.y - v.z) * Metre);
        void Line(Vector3 a, Vector3 b, Vector3 look, int thick)
        {
            var (ax, ay) = At(a);
            var (bx, by) = At(b);
            int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(Mathf.Abs(bx - ax), Mathf.Abs(by - ay))));
            for (int i = 0; i <= n; i++) p.Dot(Mathf.RoundToInt(Mathf.Lerp(ax, bx, i / (float)n)), Mathf.RoundToInt(Mathf.Lerp(ay, by, i / (float)n)), thick, look.x, look.y, look.z);
        }
        void Spot(Vector3 v, Vector3 look, int round)
        {
            var (x, y) = At(v);
            p.Dot(Mathf.RoundToInt(x), Mathf.RoundToInt(y), round + 1, Black.x, Black.y, Black.z);
            p.Dot(Mathf.RoundToInt(x), Mathf.RoundToInt(y), round, look.x, look.y, look.z);
        }
        foreach (var g in h.goods) Spot(g.at, g.Taken ? Green : Grey, 2);
        foreach (var s in h.seats)
        {
            var look = !s.Free ? Grey : s.Lying ? Violet : Blue;
            if (s.Lying) Line(s.at - s.Way * 0.8f, s.at + s.Way * 0.8f, look, 4);
            else
            {
                Line(s.at, s.at + s.Way * 0.55f, look, 1);
                Spot(s.at, look, 3);
            }
        }
        foreach (var d in h.doors)
        {
            var look = d.Opens ? Red : Grey;
            Line(d.hinge, d.hinge + d.Along(0f) * d.wide, look, 1);
            for (float a = 0f; a < 1f; a += 0.05f) Line(d.hinge + d.Along(a) * d.wide, d.hinge + d.Along(a + 0.05f) * d.wide, look, 0);
            Spot(d.hinge, look, 2);
        }
        foreach (var l in h.ladders)
        {
            var look = l.Climbed ? Orange : Grey;
            var side = l.Line.Side * 0.35f;
            Line(l.before, l.past, look, 2);
            Line(l.past, l.past - l.faces * 0.5f + side, look, 2);
            Line(l.past, l.past - l.faces * 0.5f - side, look, 2);
        }
        foreach (var s in h.sounds) Spot(s.at, s.Reached ? Yellow : Grey, 6);
        return p;
    }

    static void Face(Picture p, float[] high, Vector2 lo, Vector2 hi, Vector3 a, Vector3 b, Vector3 c)
    {
        float ax = (a.x - lo.x) * Metre, ay = (hi.y - a.z) * Metre, bx = (b.x - lo.x) * Metre, by = (hi.y - b.z) * Metre, cx = (c.x - lo.x) * Metre, cy = (hi.y - c.z) * Metre;
        float area = (bx - ax) * (cy - ay) - (cx - ax) * (by - ay);
        if (Mathf.Abs(area) < 1e-3f) return;
        var n = Vector3.Cross(b - a, c - a).normalized;
        float s = 0.72f + 0.2f * Mathf.Abs(n.y) + 0.12f * (n.x - n.z) * Mathf.Sign(n.y);
        for (int y = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(ay, Mathf.Min(by, cy)))); y <= Mathf.Min(p.height - 1, Mathf.CeilToInt(Mathf.Max(ay, Mathf.Max(by, cy)))); y++)
            for (int x = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(ax, Mathf.Min(bx, cx)))); x <= Mathf.Min(p.width - 1, Mathf.CeilToInt(Mathf.Max(ax, Mathf.Max(bx, cx)))); x++)
            {
                float px = x + 0.5f, py = y + 0.5f, u = ((bx - px) * (cy - py) - (cx - px) * (by - py)) / area, v = ((cx - px) * (ay - py) - (ax - px) * (cy - py)) / area, w = 1f - u - v;
                if (u < 0f || v < 0f || w < 0f) continue;
                float up = u * a.y + v * b.y + w * c.y;
                int at = y * p.width + x;
                if (up <= high[at]) continue;
                high[at] = up;
                p.Set(x, y, 0.93f * s, 0.88f * s, 0.8f * s);
            }
    }
}
