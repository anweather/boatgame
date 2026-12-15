// A branching ridge network grown by diffusion-limited aggregation from an island's summit (#1117): walkers fixed by the island's seed wander inside its coast until they touch the tree and stick; the tree is doubled in size with each link redrawn through a jiggled midpoint and grown again, then each point's height is its longest way to a tip, eased and blurred at five sizes into one field from 0 to 1.
using System.Collections.Generic;
using UnityEngine;

public sealed class RidgeTree
{
    public int n;
    public float cell;
    public readonly Vector2 origin;
    public float[] field;
    public int[] parent;
    public List<int> order;
    public int walkers, steps;
    readonly IslandShape shape;
    readonly int seed;
    readonly float reach, margin;
    public float density = 0.1f, ease = 3f;
    public int start = 24;

    public RidgeTree(IslandShape shape, float reach, float finest, float density = 0.1f)
    {
        this.shape = shape;
        this.reach = reach;
        this.density = density;
        seed = shape.recipe.seed;
        origin = new Vector2(-reach, -reach);
        margin = shape.recipe.radius * 0.02f;
        n = start;
        cell = 2f * reach / n;
        parent = new int[n * n];
        for (int k = 0; k < parent.Length; k++) parent[k] = -2;
        order = new List<int>();
        Roots();
        int level = 0;
        Grow(level);
        while (cell > finest && n < 512)
        {
            Double(++level);
            Grow(level);
        }
        var crisp = Crisp();
        var raw = new float[n * n];
        float[] weights = { 0.1f, 0.2f, 0.3f, 0.4f };
        for (int s = 0; s < weights.Length; s++)
        {
            var bl = Blur(crisp, Mathf.Max(1, n * (1 << s) / 384));
            for (int c = 0; c < raw.Length; c++) raw[c] += weights[s] * bl[c];
        }
        float top = 1e-6f;
        foreach (var v in raw) top = Mathf.Max(top, v);
        var envelope = Blur(raw, Mathf.Max(2, n / 16));
        field = new float[n * n];
        for (int c = 0; c < field.Length; c++) field[c] = Mathf.Clamp01(raw[c] / (envelope[c] + top * 0.04f) / Contrast);
    }

    public float Contrast = 2f;

    float[] Up(float[] a)
    {
        int m = n * 2;
        var b = new float[m * m];
        for (int y = 0; y < m; y++)
            for (int x = 0; x < m; x++)
            {
                float fx = (x + 0.5f) * 0.5f - 0.5f, fy = (y + 0.5f) * 0.5f - 0.5f;
                int x0 = Mathf.Clamp(Mathf.FloorToInt(fx), 0, n - 2), y0 = Mathf.Clamp(Mathf.FloorToInt(fy), 0, n - 2);
                float tx = Mathf.Clamp01(fx - x0), ty = Mathf.Clamp01(fy - y0);
                b[y * m + x] = Mathf.Lerp(Mathf.Lerp(a[y0 * n + x0], a[y0 * n + x0 + 1], tx), Mathf.Lerp(a[(y0 + 1) * n + x0], a[(y0 + 1) * n + x0 + 1], tx), ty);
            }
        return b;
    }

    Vector2 Centre(int c) => origin + new Vector2((c % n + 0.5f) * cell, (c / n + 0.5f) * cell);

    bool[] mask;

    bool[] Inside(int size)
    {
        float c = 2f * reach / size;
        var m = new bool[size * size];
        for (int k = 0; k < m.Length; k++) m[k] = shape.Inland(origin + new Vector2((k % size + 0.5f) * c, (k / size + 0.5f) * c), out _) > margin;
        return m;
    }

    void Roots()
    {
        mask = Inside(n);
        float best = float.MinValue;
        int top = -1;
        for (int c = 0; c < n * n; c++)
            if (mask[c])
            {
                float h = shape.Natural(Centre(c));
                if (h > best)
                {
                    best = h;
                    top = c;
                }
            }
        parent[top] = -1;
        order.Add(top);
        if (shape.recipe.form != Landform.Ridge) return;
        float a = Seeded.Plan(seed, 102) * Mathf.PI, turn = shape.recipe.turn;
        var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        way = new Vector2(way.x * shape.recipe.stretch, way.y);
        way = new Vector2(way.x * Mathf.Cos(turn) - way.y * Mathf.Sin(turn), way.x * Mathf.Sin(turn) + way.y * Mathf.Cos(turn)).normalized;
        foreach (int side in new[] { 1, -1 })
        {
            int last = top;
            for (int s = 1; s < n; s++)
            {
                var p = Centre(top) + way * (side * s * cell);
                int x = Mathf.FloorToInt((p.x - origin.x) / cell), y = Mathf.FloorToInt((p.y - origin.y) / cell);
                if (x < 0 || y < 0 || x >= n || y >= n || !mask[y * n + x] || shape.Inland(p, out float size) < size * 0.35f) break;
                int c = y * n + x;
                if (parent[c] != -2) continue;
                parent[c] = last;
                order.Add(c);
                last = c;
            }
        }
    }

    static readonly int[] Dx = { 1, -1, 0, 0, 1, 1, -1, -1 }, Dy = { 0, 0, 1, -1, 1, -1, 1, -1 };

    void Grow(int level)
    {
        mask = Inside(n);
        var free = new List<int>();
        int inside = 0;
        for (int c = 0; c < n * n; c++)
            if (mask[c])
            {
                inside++;
                if (parent[c] == -2) free.Add(c);
            }
        int want = Mathf.RoundToInt(inside * density);
        int salt = seed * 31 + level * 7919;
        int most = 6 * n * n;
        for (int w = 0; CountIn() < want && w < want * 4; w++)
        {
            walkers++;
            int at = free[Mathf.Min(free.Count - 1, (int)(Seeded.Unit(salt, w, 0) * free.Count))];
            if (parent[at] != -2) continue;
            for (int s = 1; s < most; s++)
            {
                int x = at % n, y = at / n, stuck = -1;
                for (int d = 0; d < 8 && stuck < 0; d++)
                {
                    int ox = x + Dx[d], oy = y + Dy[d];
                    if (ox >= 0 && oy >= 0 && ox < n && oy < n && parent[oy * n + ox] != -2) stuck = oy * n + ox;
                }
                if (stuck >= 0)
                {
                    parent[at] = stuck;
                    order.Add(at);
                    break;
                }
                int dir = (int)(Seeded.Unit(salt, w, s) * 8f);
                int nx = x + Dx[dir], ny = y + Dy[dir];
                steps++;
                if (nx < 0 || ny < 0 || nx >= n || ny >= n || !mask[ny * n + nx]) continue;
                at = ny * n + nx;
            }
        }
    }

    int counted;

    int CountIn()
    {
        counted = 0;
        foreach (int c in order)
            if (mask[c]) counted++;
        return counted;
    }

    void Double(int level)
    {
        int m = n * 2;
        var next = new int[m * m];
        for (int k = 0; k < next.Length; k++) next[k] = -2;
        var nextOrder = new List<int>();
        foreach (int c in order)
        {
            int x = c % n, y = c / n, a = 2 * y * m + 2 * x;
            int p = parent[c];
            if (p < 0)
            {
                next[a] = -1;
                nextOrder.Add(a);
                continue;
            }
            int px = p % n, py = p / n, b = 2 * py * m + 2 * px;
            int mx = x + px, my = y + py;
            if (px == x || py == y)
            {
                int j = (int)(Seeded.Unit(seed * 17 + level, c, 3) * 3f) - 1;
                if (px == x) mx += j;
                else my += j;
            }
            int mid = my * m + mx;
            if (next[mid] == -2)
            {
                next[mid] = b;
                nextOrder.Add(mid);
                next[a] = mid;
            }
            else next[a] = b;
            nextOrder.Add(a);
        }
        n = m;
        cell = 2f * reach / n;
        parent = next;
        order = nextOrder;
    }

    float[] Crisp()
    {
        var w = new float[n * n];
        foreach (int c in order) w[c] = 1f;
        for (int k = order.Count - 1; k >= 0; k--)
        {
            int c = order[k], p = parent[c];
            if (p >= 0) w[p] = Mathf.Max(w[p], w[c] + 1f);
        }
        float most = 1f;
        foreach (var v in w) most = Mathf.Max(most, v);
        var crisp = new float[n * n];
        for (int c = 0; c < n * n; c++)
            if (w[c] > 0f) crisp[c] = 1f - 1f / (1f + ease * w[c] / most);
        return crisp;
    }

    float[] Blur(float[] a, int r)
    {
        var b = a;
        for (int pass = 0; pass < 2; pass++)
        {
            var t = new float[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float s = 0f;
                    for (int k = -r; k <= r; k++) s += b[y * n + Mathf.Clamp(x + k, 0, n - 1)];
                    t[y * n + x] = s / (2 * r + 1);
                }
            var u = new float[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float s = 0f;
                    for (int k = -r; k <= r; k++) s += t[Mathf.Clamp(y + k, 0, n - 1) * n + x];
                    u[y * n + x] = s / (2 * r + 1);
                }
            b = u;
        }
        return b;
    }

    public float Warp = 0.08f;

    public float At(Vector2 p)
    {
        float r = shape.recipe.radius, l = r * 0.15f;
        p += new Vector2(shape.Noise(p / l + new Vector2(311f, 17f)), shape.Noise(p / l + new Vector2(53f, 271f))) * (r * Warp);
        float fx = (p.x - origin.x) / cell - 0.5f, fy = (p.y - origin.y) / cell - 0.5f;
        int x = Mathf.Clamp(Mathf.FloorToInt(fx), 0, n - 2), y = Mathf.Clamp(Mathf.FloorToInt(fy), 0, n - 2);
        float tx = Mathf.Clamp01(fx - x), ty = Mathf.Clamp01(fy - y);
        float a = field[y * n + x], b = field[y * n + x + 1], c = field[(y + 1) * n + x], d = field[(y + 1) * n + x + 1];
        return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
    }

    public Picture Drawn(int size)
    {
        var pic = new Picture(size, size);
        for (int py = 0; py < size; py++)
            for (int px = 0; px < size; px++)
            {
                int x = px * n / size, y = (size - 1 - py) * n / size;
                float v = field[y * n + x];
                bool on = parent[y * n + x] != -2;
                pic.Set(px, py, on ? 0.6f : v, on ? 0.1f : v, on ? 0.1f : v);
            }
        return pic;
    }
}
