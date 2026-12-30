using System.Collections.Generic;
using UnityEngine;

// The way water runs over an island's ground (D35, #1593): a priority flood over a square grid of heights from the sea and the grid's edge inward, so every cell drains to the sea and none sticks in a hollow. It keeps the cell each cell drains into, the height each is filled to (over its own ground, a hollow) and how much ground drains through it. Read by the rivers on the worked ground and by the hill lakes and springs on the island's own.
public sealed class Flood
{
    public const float Cell = 8f;
    public const int LeastWide = 32, MostWide = 360, WideOnAGreat = 220;

    public readonly int wide;
    public readonly float reach, step;
    public readonly float[] ground, filled, drains;
    public readonly int[] flow, order;

    public Flood(float reach, System.Func<Vector2, float> height, int most = MostWide)
    {
        this.reach = reach;
        wide = Mathf.Clamp(Mathf.CeilToInt(2f * reach / Cell), LeastWide, most);
        step = 2f * reach / (wide - 1);
        int n = wide * wide;
        ground = new float[n];
        for (int c = 0; c < n; c++) ground[c] = height(At(c));
        filled = new float[n];
        drains = new float[n];
        flow = new int[n];
        order = new int[n];
        var done = new bool[n];
        var open = new FloodHeap(n);
        for (int c = 0; c < n; c++)
        {
            flow[c] = -1;
            int x = c % wide, y = c / wide;
            if (ground[c] > 0f && x > 0 && y > 0 && x < wide - 1 && y < wide - 1) continue;
            done[c] = true;
            filled[c] = ground[c];
            open.Push(ground[c], c);
        }
        Run(wide, wide, ground, filled, flow, done, open, order);
        for (int k = n - 1; k >= 0; k--)
        {
            int c = order[k];
            if (ground[c] <= 0f) continue;
            drains[c] += step * step;
            if (flow[c] >= 0) drains[flow[c]] += drains[c];
        }
    }

    public Vector2 At(int c) => new Vector2(-reach + c % wide * step, -reach + c / wide * step);

    public float Land
    {
        get
        {
            int n = 0;
            foreach (float h in ground)
                if (h > 0f) n++;
            return n * step * step;
        }
    }

    public int LowestRound(Vector2 p)
    {
        int x = Mathf.Clamp(Mathf.FloorToInt((p.x + reach) / step), 0, wide - 2), y = Mathf.Clamp(Mathf.FloorToInt((p.y + reach) / step), 0, wide - 2);
        int best = y * wide + x;
        for (int k = 1; k < 4; k++)
        {
            int c = (y + k / 2) * wide + x + k % 2;
            if (filled[c] < filled[best]) best = c;
        }
        return best;
    }

    public float FilledAt(Vector2 p) => Between(filled, wide, reach, step, p);

    public static float Between(float[] v, int wide, float reach, float step, Vector2 p)
    {
        float fx = Mathf.Clamp((p.x + reach) / step, 0f, wide - 1.001f), fy = Mathf.Clamp((p.y + reach) / step, 0f, wide - 1.001f);
        int x = (int)fx, y = (int)fy, c = y * wide + x;
        return Mathf.Lerp(Mathf.Lerp(v[c], v[c + 1], fx - x), Mathf.Lerp(v[c + wide], v[c + wide + 1], fx - x), fy - y);
    }

    public static void Run(int wide, int tall, float[] ground, float[] filled, int[] flow, bool[] done, FloodHeap open, int[] order = null)
    {
        int reached = 0;
        while (open.Count > 0)
        {
            int c = open.Pop(out float h);
            if (order != null) order[reached++] = c;
            int x = c % wide, y = c / wide;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int ox = x + dx, oy = y + dy;
                    if ((dx == 0 && dy == 0) || ox < 0 || oy < 0 || ox >= wide || oy >= tall) continue;
                    int o = oy * wide + ox;
                    if (done[o]) continue;
                    done[o] = true;
                    flow[o] = c;
                    filled[o] = Mathf.Max(ground[o], h);
                    open.Push(filled[o], o);
                }
        }
    }
}

public sealed class FloodHeap
{
    readonly (float h, int c)[] items;

    public FloodHeap(int most) => items = new (float, int)[most];

    public int Count { get; private set; }

    static bool Below((float h, int c) a, (float h, int c) b) => a.h < b.h || (a.h == b.h && a.c < b.c);

    public void Push(float h, int c)
    {
        var item = (h, c);
        int k = Count++;
        while (k > 0)
        {
            int up = (k - 1) / 2;
            if (!Below(item, items[up])) break;
            items[k] = items[up];
            k = up;
        }
        items[k] = item;
    }

    public int Pop(out float h)
    {
        var top = items[0];
        var last = items[--Count];
        int k = 0;
        while (true)
        {
            int l = k * 2 + 1;
            if (l >= Count) break;
            if (l + 1 < Count && Below(items[l + 1], items[l])) l++;
            if (!Below(items[l], last)) break;
            items[k] = items[l];
            k = l;
        }
        items[k] = last;
        h = top.h;
        return top.c;
    }
}
