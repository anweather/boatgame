// The priority flood of Gorge.River on any height grid (#1118, #1119): every cell drained to the sea or the grid's edge, the cell each drains into, the order the flood reached them, each cell's filled height and how much ground drains through it.
using System.Collections.Generic;
using UnityEngine;

public sealed class Flood
{
    public readonly int w, h;
    public readonly float cell;
    public readonly float[] ground, filled, area;
    public readonly int[] flow;
    public readonly List<int> order = new();

    public Flood(float[] ground, int w, int h, float cell)
    {
        this.ground = ground;
        this.w = w;
        this.h = h;
        this.cell = cell;
        flow = new int[w * h];
        filled = new float[w * h];
        area = new float[w * h];
        var done = new bool[w * h];
        var open = new SortedSet<(float h, int c)>();
        for (int c = 0; c < w * h; c++)
        {
            flow[c] = -1;
            int x = c % w, y = c / w;
            if (ground[c] <= 0f || x == 0 || y == 0 || x == w - 1 || y == h - 1)
            {
                done[c] = true;
                filled[c] = ground[c];
                open.Add((ground[c], c));
            }
        }
        while (open.Count > 0)
        {
            var low = open.Min;
            open.Remove(low);
            order.Add(low.c);
            int x = low.c % w, y = low.c / w;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int ox = x + dx, oy = y + dy;
                    if ((dx == 0 && dy == 0) || ox < 0 || oy < 0 || ox >= w || oy >= h) continue;
                    int o = oy * w + ox;
                    if (done[o]) continue;
                    done[o] = true;
                    flow[o] = low.c;
                    filled[o] = Mathf.Max(ground[o], low.h);
                    open.Add((filled[o], o));
                }
        }
        for (int k = order.Count - 1; k >= 0; k--)
        {
            int c = order[k];
            if (ground[c] <= 0f) continue;
            area[c] += cell * cell;
            if (flow[c] >= 0) area[flow[c]] += area[c];
        }
    }

    public Vector2 At(int c, Vector2 origin) => origin + new Vector2(c % w * cell, c / w * cell);
}
