using System;
using System.Collections.Generic;
using UnityEngine;

// A square of numbers over the land (#1792), one a cell, read between its cells: a height, a slope, how far a walk is. Every step of the fresh city reads and gives these, so each can be drawn alone. One read at every cell of a finer one goes row by row (LandRows).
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
        for (int j = 0, c = 0; j < wide; j++)
        {
            float y = from.y + j * cell;
            for (int i = 0; i < wide; i++) f.v[c++] = value(new Vector2(from.x + i * cell, y));
        }
        return f;
    }

    public LandField ReadAt(int wide, float cell, Vector2 from)
    {
        var f = new LandField(wide, cell, from);
        var rows = new LandRows(this, f);
        for (int j = 0; j < wide; j++) rows.Read(j, f.v, j * wide);
        return f;
    }

    public Vector2 At(int c) => from + new Vector2(c % wide, c / wide) * cell;

    public int CellOf(Vector2 p) => Rounded((p.y - from.y) / cell) * wide + Rounded((p.x - from.x) / cell);

    int Rounded(float x) => !(x > 0f) ? 0 : x >= wide - 1 ? wide - 1 : Nearest(x);

    public static int Nearest(float x)
    {
        if (x < 0f) return x < -0.5f ? -1 : 0;
        int i = (int)x;
        float past = x - i;
        return past > 0.5f || past == 0.5f && (i & 1) == 1 ? i + 1 : i;
    }

    public bool Holds(Vector2 p) => p.x >= from.x && p.y >= from.y && p.x <= from.x + (wide - 1) * cell && p.y <= from.y + (wide - 1) * cell;

    public float this[Vector2 p]
    {
        get
        {
            float most = wide - 1.001f, x = (p.x - from.x) / cell, y = (p.y - from.y) / cell;
            if (x < 0f) x = 0f;
            else if (x > most) x = most;
            if (y < 0f) y = 0f;
            else if (y > most) y = most;
            int i = (int)x, j = (int)y, c = j * wide + i;
            float on = x - i, a = v[c], b = v[c + wide];
            a += (v[c + 1] - a) * on;
            b += (v[c + wide + 1] - b) * on;
            return a + (b - a) * (y - j);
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
        var steps = new float[StepX.Length];
        for (int k = 0; k < steps.Length; k++) steps[k] = Mathf.Sqrt(StepX[k] * StepX[k] + StepY[k] * StepY[k]) * cell;
        foreach (var (c, before) in starts)
        {
            if (before >= far.v[c]) continue;
            far.v[c] = before;
            open.Push(before, c);
        }
        int[] right = StepX, up = StepY;
        float[] had = far.v;
        int across = wide;
        while (open.Count > 0)
        {
            int c = open.Pop(out float at);
            if (at > had[c]) continue;
            if (at > most || until != null && until(c)) break;
            int x = c % across, y = c / across;
            for (int k = 0; k < steps.Length; k++)
            {
                int i = x + right[k], j = y + up[k];
                if (i < 0 || j < 0 || i >= across || j >= across) continue;
                int o = j * across + i;
                if (had[o] <= at) continue;
                float step = cost(c, o, steps[k]), reached = (float)(at + step);
                if (step == float.MaxValue || reached >= had[o]) continue;
                had[o] = reached;
                if (came != null) came[o] = c;
                open.Push(reached, o);
            }
        }
        return far;
    }
}

public sealed class LandRows
{
    readonly LandField land, at;
    readonly (int cell, float past)[] across;

    public LandRows(LandField land, LandField at)
    {
        (this.land, this.at) = (land, at);
        across = new (int cell, float past)[at.wide];
        for (int i = 0; i < at.wide; i++) across[i] = Between(at.from.x + i * at.cell - land.from.x);
    }

    (int cell, float past) Between(float off)
    {
        float x = Mathf.Clamp(off / land.cell, 0f, land.wide - 1.001f);
        return ((int)x, x - (int)x);
    }

    public void Read(int row, float[] into, int first)
    {
        var (j, up) = Between(at.from.y + row * at.cell - land.from.y);
        int low = j * land.wide, high = low + land.wide;
        var v = land.v;
        for (int i = 0; i < across.Length; i++)
        {
            var (x, on) = across[i];
            float a = v[low + x], b = v[high + x];
            a += (v[low + x + 1] - a) * on;
            b += (v[high + x + 1] - b) * on;
            into[first + i] = a + (b - a) * up;
        }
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

    public void Push(float key, int cell)
    {
        if (Count == keys.Length)
        {
            Array.Resize(ref keys, Count * 2);
            Array.Resize(ref cells, Count * 2);
        }
        int k = Count++;
        float[] byKey = keys;
        int[] byCell = cells;
        while (k > 0)
        {
            int over = (k - 1) >> 1;
            float its = byKey[over];
            if (!(key < its || key == its && cell < byCell[over])) break;
            byKey[k] = its;
            byCell[k] = byCell[over];
            k = over;
        }
        byKey[k] = key;
        byCell[k] = cell;
    }

    public int Pop(out float key)
    {
        float[] byKey = keys;
        int[] byCell = cells;
        int top = byCell[0], k = 0, many = --Count, moved = byCell[many];
        key = byKey[0];
        float last = byKey[many];
        for (int next = 1; next < many; next = k * 2 + 1)
        {
            float least = byKey[next];
            if (next + 1 < many && (byKey[next + 1] < least || byKey[next + 1] == least && byCell[next + 1] < byCell[next])) least = byKey[++next];
            if (!(least < last || least == last && byCell[next] < moved)) break;
            byKey[k] = least;
            byCell[k] = byCell[next];
            k = next;
        }
        byKey[k] = last;
        byCell[k] = moved;
        return top;
    }
}
