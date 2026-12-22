using System;
using UnityEngine;

// Where an island's rain runs (C184): its ground on a grid, the hollows filled from the sea inward (priority flood), each cell draining to its steepest lower neighbour (D8), and the rain gathered down that tree, so a cell's area is the rain that passes it; what the cliffs read for their gullies, seeps and the waterfall's water.
public sealed class IslandFlow
{
    public const float Lift = 0.001f;

    public readonly int across, up;
    public readonly float step;
    public readonly Vector2 origin, ax, ay;
    public readonly float[] height, filled, area;
    public readonly int[] to;

    public IslandFlow(Func<Vector2, float> ground, Func<Vector2, float> rain, Vector2 origin, Vector2 ax, Vector2 ay, int across, int up, float step)
    {
        this.origin = origin;
        this.ax = ax;
        this.ay = ay;
        this.across = across;
        this.up = up;
        this.step = step;
        int count = across * up;
        height = new float[count];
        filled = new float[count];
        area = new float[count];
        to = new int[count];
        for (int j = 0; j < up; j++)
            for (int i = 0; i < across; i++) height[j * across + i] = ground(At(i, j));
        var order = Flood();
        for (int c = 0; c < count; c++)
        {
            to[c] = -1;
            if (height[c] < 0f) continue;
            int ci = c % across, cj = c / across;
            float best = 0f;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue;
                    int ni = ci + di, nj = cj + dj;
                    if (ni < 0 || nj < 0 || ni >= across || nj >= up) continue;
                    int nb = nj * across + ni;
                    float drop = (filled[c] - filled[nb]) / (di != 0 && dj != 0 ? 1.41421356f : 1f);
                    if (drop > best)
                    {
                        best = drop;
                        to[c] = nb;
                    }
                }
        }
        for (int c = 0; c < count; c++) area[c] = height[c] >= 0f ? step * step * rain(At(c % across, c / across)) : 0f;
        for (int k = order.Length - 1; k >= 0; k--)
        {
            int c = order[k];
            if (to[c] >= 0) area[to[c]] += area[c];
        }
    }

    public Vector2 At(int i, int j) => origin + ax * (i * step) + ay * (j * step);

    public int Cell(Vector2 xz)
    {
        var d = xz - origin;
        int i = Mathf.RoundToInt(Vector2.Dot(d, ax) / step), j = Mathf.RoundToInt(Vector2.Dot(d, ay) / step);
        if (i < 0 || j < 0 || i >= across || j >= up) return -1;
        return j * across + i;
    }

    public float AreaNear(Vector2 xz, float within)
    {
        int reach = Mathf.CeilToInt(within / step);
        int c = Cell(xz);
        if (c < 0) return 0f;
        int ci = c % across, cj = c / across;
        float most = 0f;
        for (int dj = -reach; dj <= reach; dj++)
            for (int di = -reach; di <= reach; di++)
            {
                int ni = ci + di, nj = cj + dj;
                if (ni < 0 || nj < 0 || ni >= across || nj >= up || di * di + dj * dj > reach * reach) continue;
                most = Mathf.Max(most, area[nj * across + ni]);
            }
        return most;
    }

    int[] Flood()
    {
        int count = across * up;
        var order = new int[count];
        var done = new bool[count];
        var heap = new int[count];
        var key = new float[count];
        int size = 0, taken = 0;
        void Push(int c, float level)
        {
            key[c] = level;
            int i = size++;
            heap[i] = c;
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (Less(heap[parent], heap[i])) break;
                (heap[parent], heap[i]) = (heap[i], heap[parent]);
                i = parent;
            }
        }
        bool Less(int a, int b) => key[a] < key[b] || (key[a] == key[b] && a < b);
        int Pop()
        {
            int top = heap[0];
            heap[0] = heap[--size];
            int i = 0;
            while (true)
            {
                int l = 2 * i + 1, r = l + 1, least = i;
                if (l < size && Less(heap[l], heap[least])) least = l;
                if (r < size && Less(heap[r], heap[least])) least = r;
                if (least == i) break;
                (heap[least], heap[i]) = (heap[i], heap[least]);
                i = least;
            }
            return top;
        }
        for (int j = 0; j < up; j++)
            for (int i = 0; i < across; i++)
            {
                int c = j * across + i;
                if (height[c] < 0f || i == 0 || j == 0 || i == across - 1 || j == up - 1)
                {
                    done[c] = true;
                    filled[c] = height[c];
                    Push(c, height[c]);
                }
            }
        while (size > 0)
        {
            int c = Pop();
            order[taken++] = c;
            int ci = c % across, cj = c / across;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int ni = ci + di, nj = cj + dj;
                    if (ni < 0 || nj < 0 || ni >= across || nj >= up) continue;
                    int nb = nj * across + ni;
                    if (done[nb]) continue;
                    done[nb] = true;
                    filled[nb] = Mathf.Max(height[nb], filled[c] + Lift);
                    Push(nb, filled[nb]);
                }
        }
        return order;
    }
}
