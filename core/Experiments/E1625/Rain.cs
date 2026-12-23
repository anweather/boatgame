// The rain that wears a hand-shaped island (#1625): drops that run down the ground, take earth where they run fast and leave it where they slow, always the same drops, so the hills have the gullies and spurs a real one has; and the slip that lets no loose ground stand steeper than it can.
using System;
using UnityEngine;

public static class Rain
{
    const int Drops = 260000, Longest = 90, Round = 3;
    const float Keeps = 0.08f, Carries = 5f, Least = 0.01f, Leaves = 0.3f, Takes = 0.3f, Dries = 0.015f, Pull = 4f;

    public static void Wear(float[] h, int n, float cell, Func<int, float, float> wears)
    {
        var soft = new float[h.Length];
        System.Threading.Tasks.Parallel.For(0, h.Length, k => soft[k] = wears(k, h[k]));
        var brush = new (int di, int dj, float share)[(2 * Round + 1) * (2 * Round + 1)];
        float whole = 0f;
        int b = 0;
        for (int dj = -Round; dj <= Round; dj++)
            for (int di = -Round; di <= Round; di++)
            {
                float share = Mathf.Max(0f, Round + 0.5f - Mathf.Sqrt(di * di + dj * dj));
                whole += share;
                brush[b++] = (di, dj, share);
            }
        for (int k = 0; k < Drops; k++)
        {
            float x = Shaping.Unit(k, 1, 901) * (n - 12) + 6f, y = Shaping.Unit(k, 2, 902) * (n - 12) + 6f, dx = 0f, dy = 0f, speed = 1f, water = 1f, load = 0f;
            if (h[(int)y * n + (int)x] <= 0f) continue;
            for (int step = 0; step < Longest; step++)
            {
                int i = (int)x, j = (int)y, at = j * n + i;
                float u = x - i, v = y - j;
                float a = h[at], c = h[at + 1], d = h[at + n], e = h[at + n + 1];
                float gx = ((c - a) * (1f - v) + (e - d) * v) / cell, gy = ((d - a) * (1f - u) + (e - c) * u) / cell;
                float here = a * (1f - u) * (1f - v) + c * u * (1f - v) + d * (1f - u) * v + e * u * v;
                dx = dx * Keeps - gx * (1f - Keeps);
                dy = dy * Keeps - gy * (1f - Keeps);
                float pace = Mathf.Sqrt(dx * dx + dy * dy);
                if (pace < 1e-5f) break;
                dx /= pace;
                dy /= pace;
                x += dx;
                y += dy;
                if (x < 5f || y < 5f || x > n - 6f || y > n - 6f) break;
                int i2 = (int)x, j2 = (int)y, to = j2 * n + i2;
                float u2 = x - i2, v2 = y - j2;
                float there = h[to] * (1f - u2) * (1f - v2) + h[to + 1] * u2 * (1f - v2) + h[to + n] * (1f - u2) * v2 + h[to + n + 1] * u2 * v2;
                float fall = (there - here) / cell;
                float most = Mathf.Max(-fall, Least) * speed * water * Carries;
                if (load > most || fall > 0f)
                {
                    float left = fall > 0f ? Mathf.Min(fall * cell, load) : (load - most) * Leaves;
                    left *= soft[at];
                    load -= left;
                    h[at] += left * (1f - u) * (1f - v);
                    h[at + 1] += left * u * (1f - v);
                    h[at + n] += left * (1f - u) * v;
                    h[at + n + 1] += left * u * v;
                }
                else
                {
                    float took = Mathf.Min((most - load) * Takes, -fall * cell) * soft[at];
                    foreach (var (di, dj, share) in brush) h[at + dj * n + di] -= took * share / whole;
                    load += took;
                }
                speed = Mathf.Sqrt(Mathf.Clamp(speed * speed - fall * Pull, 0f, 9f));
                water *= 1f - Dries;
                if (there < -1f) break;
            }
        }
    }
}
