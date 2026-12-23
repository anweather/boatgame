using System;
using System.Collections.Generic;
using UnityEngine;

// Where a torn thing may lie among what stands and what lies already (S10): the village's ground as small squares, each taken or free. What stands takes its feet, what lies its own length and width (a line and a half width), and Near walks out from the place the wind would have left a thing to the nearest place it fits whole, turning it a little at each step as it goes, so nothing lies through anything else. Way finds how a body walks round what is taken, straight where it can.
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

    public bool Open(Vector2 p, float round)
    {
        for (float a = 0f; a < 360f; a += 45f)
            if (Taken(p + HomeVillageSite.Compass(a) * round)) return false;
        return !Taken(p) && ground(p);
    }

    const float Stride = 0.5f;

    public List<Vector2> Way(Vector2 from, Vector2 to, float body)
    {
        (int, int) Cell(Vector2 p) => (Mathf.RoundToInt(p.x / Stride), Mathf.RoundToInt(p.y / Stride));
        Vector2 At((int i, int j) c) => new(c.i * Stride, c.j * Stride);
        var goal = Cell(to);
        var start = Cell(from);
        var came = new Dictionary<(int, int), (int, int)>();
        var cost = new Dictionary<(int, int), float> { [start] = 0f };
        var open = new SortedSet<(float f, int i, int j)> { (0f, start.Item1, start.Item2) };
        while (open.Count > 0)
        {
            var (f, i, j) = open.Min;
            open.Remove(open.Min);
            if ((i, j) == goal) break;
            if (cost.Count > 60000) break;
            for (int a = -1; a <= 1; a++)
                for (int b = -1; b <= 1; b++)
                {
                    var next = (i + a, j + b);
                    if (a == 0 && b == 0 || next != goal && !Open(At(next), body) && (At(next) - from).magnitude > 1.2f && (At(next) - to).magnitude > 1.2f) continue;
                    float c = cost[(i, j)] + Mathf.Sqrt(a * a + b * b) * Stride;
                    if (cost.TryGetValue(next, out float was) && was <= c) continue;
                    if (was > 0f) open.Remove((was + (At(next) - to).magnitude, next.Item1, next.Item2));
                    cost[next] = c;
                    came[next] = (i, j);
                    open.Add((c + (At(next) - to).magnitude, next.Item1, next.Item2));
                }
        }
        var way = new List<Vector2> { to };
        if (came.ContainsKey(goal))
            for (var c = came[goal]; c != start && came.ContainsKey(c); c = came[c]) way.Add(At(c));
        way.Add(from);
        way.Reverse();
        for (int k = way.Count - 2; k > 0; k--)
        {
            bool straight = true;
            float l = (way[k + 1] - way[k - 1]).magnitude;
            for (float d = 0.2f; d < l && straight; d += 0.2f)
            {
                var p = Vector2.Lerp(way[k - 1], way[k + 1], d / l);
                straight = Open(p, body) || (p - from).magnitude < 1.2f || (p - to).magnitude < 1.2f;
            }
            if (straight) way.RemoveAt(k);
        }
        return way;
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
