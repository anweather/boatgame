using System.Collections.Generic;
using UnityEngine;

// One lake up on an island's hill (#1593): a hollow of the island's own ground filled to its lip, read again at 2 m so its water is flat, held by its banks all round and leaves over the lowest place in them. It says where its water is, how far off its shore a point is, and the way its water runs across it, over the lip and down the bank.
public sealed class HillLake
{
    public const float Fine = 2f, FineOnAGreat = 4f, GreatStep = 15f, Margin = 24f, WidestMargin = 96f, Bank = 4f, Clear = 12f;

    public readonly float surface, area, deepest;
    public readonly Vector2 lip;
    readonly Vector2 origin;
    readonly float fine;
    readonly int wide, tall, spill;
    readonly float[] off;
    readonly int[] flow;
    readonly Vector2[] shore;

    HillLake(Vector2 origin, float fine, int wide, int tall, float[] off, int[] flow, float surface, int spill, int wet, float deepest)
    {
        this.origin = origin;
        this.fine = fine;
        this.wide = wide;
        this.tall = tall;
        this.off = off;
        this.flow = flow;
        this.surface = surface;
        this.deepest = deepest;
        area = wet * fine * fine;
        this.spill = spill;
        lip = At(spill);
        var edge = new List<Vector2>();
        for (int c = 0; c < off.Length; c++)
            if (off[c] == 0f && (off[c - 1] > 0f || off[c + 1] > 0f || off[c - wide] > 0f || off[c + wide] > 0f)) edge.Add(At(c));
        shore = edge.ToArray();
    }

    public static HillLake In(Flood flood, List<int> cells, System.Func<Vector2, float> height)
    {
        for (float margin = Margin; margin <= WidestMargin; margin *= 2f)
        {
            var lake = In(flood, cells, height, margin, out bool cramped);
            if (!cramped) return lake;
        }
        return null;
    }

    static HillLake In(Flood flood, List<int> cells, System.Func<Vector2, float> height, float margin, out bool cramped)
    {
        cramped = false;
        float fine = flood.step > GreatStep ? FineOnAGreat : Fine;
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        int deep = cells[0];
        foreach (int c in cells)
        {
            lo = Vector2.Min(lo, flood.At(c));
            hi = Vector2.Max(hi, flood.At(c));
            if (flood.filled[c] - flood.ground[c] > flood.filled[deep] - flood.ground[deep]) deep = c;
        }
        lo -= new Vector2(margin, margin);
        hi += new Vector2(margin, margin);
        int wide = Mathf.CeilToInt((hi.x - lo.x) / fine) + 1, tall = Mathf.CeilToInt((hi.y - lo.y) / fine) + 1;
        var (ground, filled, flow) = Flooded(flood, height, lo, fine, wide, tall);
        var middle = flood.At(deep) - lo;
        int start = Mathf.RoundToInt(middle.y / fine) * wide + Mathf.RoundToInt(middle.x / fine);
        float surface = filled[start];
        if (ground[start] >= surface) return null;
        var off = Pool(ground, filled, start, fine, wide, tall, out int wet, out float deepest);
        cramped = off == null;
        if (cramped) return null;
        int spill = start;
        while (off[spill] == 0f) spill = flow[spill];
        Spread(off, fine, wide, tall);
        return new HillLake(lo, fine, wide, tall, off, flow, surface, spill, wet, deepest);
    }

    static (float[] ground, float[] filled, int[] flow) Flooded(Flood flood, System.Func<Vector2, float> height, Vector2 lo, float fine, int wide, int tall)
    {
        int n = wide * tall;
        var ground = new float[n];
        var filled = new float[n];
        var flow = new int[n];
        var done = new bool[n];
        var open = new FloodHeap(n);
        for (int c = 0; c < n; c++)
        {
            int x = c % wide, y = c / wide;
            var p = lo + new Vector2(x * fine, y * fine);
            ground[c] = height(p);
            flow[c] = -1;
            if (x > 0 && y > 0 && x < wide - 1 && y < tall - 1) continue;
            done[c] = true;
            filled[c] = Mathf.Max(ground[c], flood.FilledAt(p));
            open.Push(filled[c], c);
        }
        Flood.Run(wide, tall, ground, filled, flow, done, open);
        return (ground, filled, flow);
    }

    static float[] Pool(float[] ground, float[] filled, int start, float fine, int wide, int tall, out int wet, out float deepest)
    {
        int n = wide * tall;
        float surface = filled[start];
        wet = 0;
        deepest = 0f;
        var off = new float[n];
        for (int c = 0; c < n; c++) off[c] = float.MaxValue;
        int room = Mathf.CeilToInt(Clear / fine);
        var stack = new Stack<int>();
        off[start] = 0f;
        stack.Push(start);
        while (stack.Count > 0)
        {
            int c = stack.Pop();
            wet++;
            deepest = Mathf.Max(deepest, surface - ground[c]);
            int x = c % wide, y = c / wide;
            if (x < room || y < room || x >= wide - room || y >= tall - room) return null;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int o = c + dy * wide + dx;
                    if (off[o] == 0f || filled[o] != surface || ground[o] >= surface) continue;
                    off[o] = 0f;
                    stack.Push(o);
                }
        }
        return off;
    }

    static void Spread(float[] off, float fine, int wide, int tall)
    {
        float across = fine * 1.41421356f;
        void Take(int c, int x, int y, float far)
        {
            if (x >= 0 && y >= 0 && x < wide && y < tall && off[y * wide + x] + far < off[c]) off[c] = off[y * wide + x] + far;
        }
        for (int c = 0; c < off.Length; c++)
        {
            int x = c % wide, y = c / wide;
            Take(c, x - 1, y, fine);
            Take(c, x, y - 1, fine);
            Take(c, x - 1, y - 1, across);
            Take(c, x + 1, y - 1, across);
        }
        for (int c = off.Length - 1; c >= 0; c--)
        {
            int x = c % wide, y = c / wide;
            Take(c, x + 1, y, fine);
            Take(c, x, y + 1, fine);
            Take(c, x + 1, y + 1, across);
            Take(c, x - 1, y + 1, across);
        }
    }

    Vector2 At(int c) => origin + new Vector2(c % wide * fine, c / wide * fine);

    int Nearest(Vector2 p)
    {
        int x = Mathf.RoundToInt((p.x - origin.x) / fine), y = Mathf.RoundToInt((p.y - origin.y) / fine);
        return x < 0 || y < 0 || x >= wide || y >= tall ? -1 : y * wide + x;
    }

    public bool Holds(Vector2 p, float ground)
    {
        if (ground >= surface) return false;
        int x = Mathf.FloorToInt((p.x - origin.x) / fine), y = Mathf.FloorToInt((p.y - origin.y) / fine);
        if (x < 0 || y < 0 || x >= wide - 1 || y >= tall - 1) return false;
        int c = y * wide + x;
        return off[c] == 0f || off[c + 1] == 0f || off[c + wide] == 0f || off[c + wide + 1] == 0f;
    }

    public float Off(Vector2 p)
    {
        int c = Nearest(p);
        return c < 0 ? float.MaxValue : off[c];
    }

    public bool Within(Vector2 p, float far)
    {
        int c = Nearest(p);
        if (c >= 0 && off[c] <= far) return true;
        if (far < Clear) return false;
        if (p.x < origin.x - far || p.y < origin.y - far || p.x > origin.x + wide * fine + far || p.y > origin.y + tall * fine + far) return false;
        foreach (var s in shore)
            if ((s - p).sqrMagnitude <= far * far) return true;
        return false;
    }

    public List<Vector2> Course(Vector2 from, out int over)
    {
        var way = new List<Vector2>();
        over = 0;
        int c = Nearest(from);
        if (c >= 0 && c != spill && off[c] > 0f)
            for (int k = 0; k < 9; k++)
                if (off[c + (k / 3 - 1) * wide + k % 3 - 1] == 0f)
                {
                    c += (k / 3 - 1) * wide + k % 3 - 1;
                    break;
                }
        for (int k = 0; c >= 0; c = flow[c], k++)
        {
            var p = At(c);
            if (c == spill)
            {
                over = way.Count;
                k = 0;
            }
            if (k % 4 == 0 || flow[c] < 0) way.Add(p);
        }
        return way;
    }

    public Vector2 Outlet(float clear)
    {
        for (int c = spill; c >= 0; c = flow[c])
            if (off[c] > clear) return At(c);
        return lip;
    }
}
