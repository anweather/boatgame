using System;
using UnityEngine;

// Where a torn thing may lie among what stands and what lies already (S10): the village's ground as small squares, each taken or free. What stands takes its feet, what lies its own length and width (a line and a half width), and Near walks out from the place the wind would have left a thing to the nearest place it fits whole, turning it a little at each step as it goes, so nothing lies through anything else.
public sealed class HomeClear
{
    public const float Step = 0.125f, HalfU = 82f, HalfV = 66f, Apart = 0.13f;
    readonly int wide = Mathf.RoundToInt(2f * HalfU / Step), deep = Mathf.RoundToInt(2f * HalfV / Step);
    readonly bool[] taken;
    readonly Func<Vector2, bool> ground;

    public HomeClear(Func<Vector2, bool> ground)
    {
        this.ground = ground;
        taken = new bool[wide * deep];
    }

    int Cell(Vector2 p)
    {
        int i = Mathf.FloorToInt((p.x + HalfU) / Step), j = Mathf.FloorToInt((p.y + HalfV) / Step);
        return i < 0 || j < 0 || i >= wide || j >= deep ? -1 : j * wide + i;
    }

    public bool Taken(Vector2 p) => Cell(p) is var c && (c < 0 || taken[c]);

    void Over(Vector2 a, Vector2 b, float half, Func<int, bool> each)
    {
        Vector2 lo = Vector2.Min(a, b) - Vector2.one * half, hi = Vector2.Max(a, b) + Vector2.one * half;
        for (float y = lo.y; y <= hi.y + Step; y += Step)
            for (float x = lo.x; x <= hi.x + Step; x += Step)
            {
                var p = new Vector2(x, y);
                if (HomeWay.Segment(p, a, b) <= half && !each(Cell(p))) return;
            }
    }

    public void Take(Vector2 a, Vector2 b, float half) => Over(a, b, half, c =>
    {
        if (c >= 0) taken[c] = true;
        return true;
    });

    public void Take(Vector2 p, float round) => Take(p, p, round);

    public bool Free(Vector2 a, Vector2 b, float half)
    {
        bool free = ground(a) && ground(b) && ground((a + b) * 0.5f);
        if (free)
            Over(a, b, half + Apart, c =>
            {
                free = c >= 0 && !taken[c];
                return free;
            });
        return free;
    }

    public bool Near(ref Vector2 at, ref float turn, float length, float half, float within, int seed)
    {
        Vector2 from = at;
        float was = turn, line = Mathf.Max(0f, length * 0.5f - half);
        for (int k = 0; ; k++)
        {
            float d = 0.22f * Mathf.Sqrt(k);
            if (d > within) return false;
            var p = from + HomeVillageSite.Compass(137.508f * k + seed * 40f) * d;
            float t = was + (k % 5 - 2) * 9f * Mathf.Min(1f, k * 0.2f);
            var way = HomeVillageSite.Compass(t) * line;
            if (!Free(p - way, p + way, half)) continue;
            at = p;
            turn = t;
            Take(p - way, p + way, half);
            return true;
        }
    }
}
