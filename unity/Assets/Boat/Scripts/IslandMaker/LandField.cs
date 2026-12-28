using System;
using System.Collections.Generic;
using UnityEngine;

// A square of numbers over the land (#1792), one a cell, read between its cells: a height, a slope, how far a walk is. Every step of the fresh city reads and gives these, so each can be drawn alone.
public sealed class LandField
{
    public readonly int wide;
    public readonly float cell;
    public readonly Vector2 from;
    public readonly float[] v;

    public LandField(int wide, float cell, Vector2 from)
    {
        this.wide = wide;
        this.cell = cell;
        this.from = from;
        v = new float[wide * wide];
    }

    public LandField Like() => new(wide, cell, from);

    public static LandField Of(int wide, float cell, Vector2 from, Func<Vector2, float> value)
    {
        var f = new LandField(wide, cell, from);
        for (int c = 0; c < f.v.Length; c++) f.v[c] = value(f.At(c));
        return f;
    }

    public Vector2 At(int c) => from + new Vector2(c % wide, c / wide) * cell;

    public int CellOf(Vector2 p) => Mathf.Clamp(Mathf.RoundToInt((p.y - from.y) / cell), 0, wide - 1) * wide + Mathf.Clamp(Mathf.RoundToInt((p.x - from.x) / cell), 0, wide - 1);

    public bool Holds(Vector2 p) => p.x >= from.x && p.y >= from.y && p.x <= from.x + (wide - 1) * cell && p.y <= from.y + (wide - 1) * cell;

    public float this[Vector2 p]
    {
        get
        {
            float x = Mathf.Clamp((p.x - from.x) / cell, 0f, wide - 1.001f), y = Mathf.Clamp((p.y - from.y) / cell, 0f, wide - 1.001f);
            int i = (int)x, j = (int)y, c = j * wide + i;
            return Mathf.Lerp(Mathf.Lerp(v[c], v[c + 1], x - i), Mathf.Lerp(v[c + wide], v[c + wide + 1], x - i), y - j);
        }
    }

    public Vector2 Uphill(Vector2 p, float reach)
    {
        Vector2 e = new(reach, 0f), n = new(0f, reach);
        return new Vector2(this[p + e] - this[p - e], this[p + n] - this[p - n]) / (2f * reach);
    }

    public Vector2 Rises(Vector2 p, float reach)
    {
        var sum = Vector2.zero;
        for (int k = 0; k < 24; k++)
        {
            float a = k * Mathf.PI / 12f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            sum += way * (Mathf.Clamp(this[p + way * reach], -6f, 12f) + Mathf.Clamp(this[p + way * reach * 0.5f], -6f, 12f));
        }
        return sum;
    }

    public LandField Blurred(float metres)
    {
        int r = Mathf.Max(1, Mathf.RoundToInt(metres / cell));
        var a = this;
        for (int pass = 0; pass < 2; pass++) a = a.Boxed(r, 1).Boxed(r, wide);
        return a;
    }

    LandField Boxed(int r, int step)
    {
        var to = Like();
        int across = step == 1 ? wide : 1;
        for (int line = 0; line < wide; line++)
        {
            int first = line * across;
            double sum = 0.0;
            for (int k = -r; k <= r; k++) sum += v[first + Mathf.Clamp(k, 0, wide - 1) * step];
            for (int k = 0; k < wide; k++)
            {
                to.v[first + k * step] = (float)(sum / (2 * r + 1));
                sum += v[first + Mathf.Min(k + r + 1, wide - 1) * step] - v[first + Mathf.Max(k - r, 0) * step];
            }
        }
        return to;
    }

    public static readonly int[] StepX = { 1, 0, -1, 0, 1, -1, -1, 1, 2, 1, -1, -2, -2, -1, 1, 2 }, StepY = { 0, 1, 0, -1, 1, 1, -1, -1, 1, 2, 2, 1, -1, -2, -2, -1 };

    public LandField Walked(IEnumerable<(int cell, float before)> starts, Func<int, int, float, float> cost, int[] came = null, float most = float.MaxValue, Func<int, bool> until = null)
    {
        var far = Like();
        Array.Fill(far.v, float.MaxValue);
        var open = new NearestFirst(v.Length);
        foreach (var (c, before) in starts)
        {
            if (before >= far.v[c]) continue;
            far.v[c] = before;
            open.Push(before, c);
        }
        while (open.Count > 0)
        {
            int c = open.Pop(out float at);
            if (at > far.v[c]) continue;
            if (at > most || until != null && until(c)) break;
            int x = c % wide, y = c / wide;
            for (int k = 0; k < StepX.Length; k++)
            {
                int i = x + StepX[k], j = y + StepY[k];
                if (i < 0 || j < 0 || i >= wide || j >= wide) continue;
                int o = j * wide + i;
                float step = cost(c, o, Mathf.Sqrt(StepX[k] * StepX[k] + StepY[k] * StepY[k]) * cell);
                float reached = (float)(at + step);
                if (step == float.MaxValue || reached >= far.v[o]) continue;
                far.v[o] = reached;
                if (came != null) came[o] = c;
                open.Push(reached, o);
            }
        }
        return far;
    }
}

public sealed class NearestFirst
{
    float[] keys;
    int[] cells;

    public int Count { get; private set; }

    public NearestFirst(int room)
    {
        keys = new float[Math.Max(16, room)];
        cells = new int[Math.Max(16, room)];
    }

    static bool Before(float a, int x, float b, int y) => a < b || a == b && x < y;

    public void Push(float key, int cell)
    {
        if (Count == keys.Length)
        {
            Array.Resize(ref keys, Count * 2);
            Array.Resize(ref cells, Count * 2);
        }
        int k = Count++;
        while (k > 0 && Before(key, cell, keys[(k - 1) / 2], cells[(k - 1) / 2]))
        {
            keys[k] = keys[(k - 1) / 2];
            cells[k] = cells[(k - 1) / 2];
            k = (k - 1) / 2;
        }
        keys[k] = key;
        cells[k] = cell;
    }

    public int Pop(out float key)
    {
        int top = cells[0], k = 0;
        key = keys[0];
        float last = keys[--Count];
        int moved = cells[Count];
        while (true)
        {
            int next = k * 2 + 1;
            if (next >= Count) break;
            if (next + 1 < Count && Before(keys[next + 1], cells[next + 1], keys[next], cells[next])) next++;
            if (!Before(keys[next], cells[next], last, moved)) break;
            keys[k] = keys[next];
            cells[k] = cells[next];
            k = next;
        }
        keys[k] = last;
        cells[k] = moved;
        return top;
    }
}
