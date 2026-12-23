// A made island's ground rained on coarse to fine (#1543): droplets fixed by the island's seed run down its heights on a 16 m grid stretched up, then pressed back to its own peak, then on 8 m and 4 m grids at the true height, each carving where it speeds up and laying soil where it slows, never in the shore ring or below the beach top; what is left is the difference from the ground it was given, read back smoothly at any point.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class RainTrial
{
    public sealed class Pass
    {
        public int doubled, steps, brush;
        public double stretch, drops, capacity, erode, deposit, evaporate, most;
    }

    public static Pass[] Passes()
    {
        return new[]
        {
            new Pass { doubled = 0, stretch = 2.5, drops = 0.5, steps = 64, brush = 1, capacity = 8, erode = 0.5, deposit = 0.05, evaporate = 0.01, most = 0.45 },
            new Pass { doubled = 1, stretch = 1, drops = 0.5, steps = 80, brush = 1, capacity = 8, erode = 0.4, deposit = 0.15, evaporate = 0.015, most = 0.55 },
            new Pass { doubled = 2, stretch = 1, drops = 0.5, steps = 80, brush = 1, capacity = 6, erode = 0.3, deposit = 0.2, evaporate = 0.02, most = 0.6 },
        };
    }

    public const double Coarse = 16, BeachTop = IslandCheck.HighestBeach, FullAbove = 8, RingFrom = 6, RingTo = 22, Inertia = 0.1, Gravity = 4, LeastSlope = 0.01;
    public const int MostAcross = 640, Salt = 15430;

    public readonly double reach;
    public double cell;
    public int n;
    public double[] change;
    public double laid, cut;
    readonly Func<Vector2, float> ground;
    readonly IslandShape shape;
    readonly int seed;

    public RainTrial(IslandShape shape, Func<Vector2, float> ground, Pass[] passes = null, double nudge = 0)
    {
        this.shape = shape;
        this.ground = ground;
        seed = shape.recipe.seed;
        reach = shape.recipe.OwnLandReach + 40.0;
        passes ??= Passes();
        int finest = 1 << passes[^1].doubled;
        double coarse = Coarse;
        while (2 * reach / coarse * finest > MostAcross) coarse *= 1.25;
        int first = (int)Math.Ceiling(2 * reach / coarse) + 1;
        double[] carried = null;
        int was = 0;
        for (int k = 0; k < passes.Length; k++)
        {
            int m = (first - 1 << passes[k].doubled) + 1;
            double c = coarse / (1 << passes[k].doubled);
            var start = new double[m * m];
            var hold = new double[m * m];
            Read(m, c, start, hold, nudge);
            var h = (double[])start.Clone();
            if (carried != null)
                for (int j = 0; j < m; j++)
                    for (int i = 0; i < m; i++)
                    {
                        double d = Smooth(carried, was, i * (was - 1.0) / (m - 1), j * (was - 1.0) / (m - 1));
                        h[j * m + i] = Floored(start[j * m + i], start[j * m + i] + d * hold[j * m + i]);
                    }
            Rain(h, start, hold, m, c, passes[k], k);
            for (int q = 0; q < h.Length; q++) h[q] -= start[q];
            carried = h;
            was = m;
            cell = c;
        }
        n = was;
        change = carried;
    }

    static double Floored(double start, double h) => start <= BeachTop ? start : Math.Max(h, BeachTop);

    static double Edge(double a, double b, double x)
    {
        double t = Math.Min(1, Math.Max(0, (x - a) / (b - a)));
        return t * t * (3 - 2 * t);
    }

    void Read(int m, double c, double[] start, double[] hold, double nudge)
    {
        LowWork.For(0, m, j =>
        {
            for (int i = 0; i < m; i++)
            {
                var p = new Vector2((float)(i * c - reach), (float)(j * c - reach));
                float inland = shape.Inland(p, out _);
                int k = j * m + i;
                start[k] = ground(p) + (nudge == 0 ? 0 : nudge * (Seeded.Grain(77, i, j) - 0.5));
                hold[k] = inland <= 0f ? 0 : Edge(BeachTop, FullAbove, start[k]) * Edge(RingFrom, RingTo, inland);
            }
        });
    }

    void Rain(double[] h, double[] start, double[] hold, int m, double c, Pass pass, int level)
    {
        double up = pass.stretch / c;
        double top = 0;
        foreach (var v in start) top = Math.Max(top, v);
        for (int k = 0; k < h.Length; k++) h[k] *= up;
        var least = new double[h.Length];
        for (int k = 0; k < h.Length; k++) least[k] = start[k] <= BeachTop ? h[k] : Math.Max(BeachTop, start[k] * (1 - pass.most * hold[k])) * up;
        int r = pass.brush;
        var brush = new List<(int di, int dj, double w)>();
        double total = 0;
        for (int dj = -r; dj <= r; dj++)
            for (int di = -r; di <= r; di++)
            {
                double w = r + 1 - Math.Sqrt(di * di + dj * dj);
                if (w <= 0) continue;
                brush.Add((di, dj, w));
                total += w;
            }
        var places = new List<int>();
        for (int k = 0; k < h.Length; k++) if (hold[k] > 0) places.Add(k);
        int rains = (int)(places.Count * pass.drops);
        for (int d = 0; d < rains; d++)
        {
            int at = places[(int)((double)Seeded.Unit(seed, d, Salt + level * 4) * places.Count)];
            double px = at % m + (double)Seeded.Unit(seed, d, Salt + level * 4 + 1) - 0.5, py = at / m + (double)Seeded.Unit(seed, d, Salt + level * 4 + 2) - 0.5;
            double dx = 0, dy = 0, speed = 1, water = 1, soil = 0;
            for (int s = 0; s < pass.steps; s++)
            {
                int i = (int)px, j = (int)py;
                if (i < r || j < r || i >= m - 1 - r || j >= m - 1 - r) break;
                double fx = px - i, fy = py - j;
                int k = j * m + i;
                if (start[k] <= 0) break;
                double a = h[k], b = h[k + 1], e = h[k + m], f = h[k + m + 1];
                double gx = (b - a) * (1 - fy) + (f - e) * fy, gy = (e - a) * (1 - fx) + (f - b) * fx;
                double old = (a * (1 - fx) + b * fx) * (1 - fy) + (e * (1 - fx) + f * fx) * fy;
                dx = dx * Inertia - gx * (1 - Inertia);
                dy = dy * Inertia - gy * (1 - Inertia);
                double len = Math.Sqrt(dx * dx + dy * dy);
                if (len < 1e-9) break;
                dx /= len;
                dy /= len;
                px += dx;
                py += dy;
                int ni = (int)px, nj = (int)py;
                if (ni < 0 || nj < 0 || ni >= m - 1 || nj >= m - 1) break;
                double nx = px - ni, ny = py - nj;
                int q = nj * m + ni;
                double now = (h[q] * (1 - nx) + h[q + 1] * nx) * (1 - ny) + (h[q + m] * (1 - nx) + h[q + m + 1] * nx) * ny;
                double drop = now - old;
                double can = Math.Max(-drop, LeastSlope) * speed * water * pass.capacity;
                if (drop > 0 || soil > can)
                {
                    double lay = drop > 0 ? Math.Min(drop, soil) : (soil - can) * pass.deposit;
                    soil -= lay;
                    Lay(h, hold, k, (1 - fx) * (1 - fy), lay);
                    Lay(h, hold, k + 1, fx * (1 - fy), lay);
                    Lay(h, hold, k + m, (1 - fx) * fy, lay);
                    Lay(h, hold, k + m + 1, fx * fy, lay);
                }
                else
                {
                    double take = Math.Min((can - soil) * pass.erode, -drop);
                    foreach (var (di, dj, w) in brush)
                    {
                        int o = k + dj * m + di;
                        double bit = Math.Min(h[o] - least[o], take * w / total * hold[o]);
                        if (bit <= 0) continue;
                        h[o] -= bit;
                        soil += bit;
                    }
                }
                speed = Math.Min(4, Math.Sqrt(Math.Max(0.01, speed * speed - drop * Gravity)));
                water *= 1 - pass.evaporate;
            }
        }
        double high = 0;
        for (int k = 0; k < h.Length; k++)
        {
            h[k] /= up;
            high = Math.Max(high, h[k]);
        }
        double back = top / Math.Max(high, 1);
        cut = laid = 0;
        for (int k = 0; k < h.Length; k++)
        {
            double part = Edge(0, top, h[k]) * hold[k];
            h[k] = Floored(start[k], h[k] * (1 + (back - 1) * part));
            if (h[k] < start[k]) cut += (start[k] - h[k]) * c * c;
            else laid += (h[k] - start[k]) * c * c;
        }
    }

    static void Lay(double[] h, double[] hold, int k, double share, double amount) => h[k] += share * amount * hold[k];

    static double Smooth(double[] a, int w, double x, double y)
    {
        int i = Math.Min((int)x, w - 2), j = Math.Min((int)y, w - 2);
        double fx = x - i, fy = y - j;
        double At(int p, int q) => a[Math.Min(w - 1, Math.Max(0, q)) * w + Math.Min(w - 1, Math.Max(0, p))];
        double u0 = (1 - fx) * (1 - fx) * (1 - fx) / 6, u1 = (3 * fx * fx * fx - 6 * fx * fx + 4) / 6, u3 = fx * fx * fx / 6, u2 = 1 - u0 - u1 - u3;
        double v0 = (1 - fy) * (1 - fy) * (1 - fy) / 6, v1 = (3 * fy * fy * fy - 6 * fy * fy + 4) / 6, v3 = fy * fy * fy / 6, v2 = 1 - v0 - v1 - v3;
        double Row(int q) => At(i - 1, q) * u0 + At(i, q) * u1 + At(i + 1, q) * u2 + At(i + 2, q) * u3;
        return Row(j - 1) * v0 + Row(j) * v1 + Row(j + 1) * v2 + Row(j + 2) * v3;
    }

    public float Natural(Vector2 p)
    {
        float h = ground(p);
        if (h <= BeachTop) return h;
        double x = (p.x + reach) / cell, y = (p.y + reach) / cell;
        if (x < 0 || y < 0 || x > n - 1 || y > n - 1) return h;
        float inland = shape.Inland(p, out _);
        if (inland <= RingFrom) return h;
        double hold = Edge(BeachTop, FullAbove, h) * Edge(RingFrom, RingTo, inland);
        return (float)Floored(h, h + Smooth(change, n, x, y) * hold);
    }
}
