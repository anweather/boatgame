using System;
using System.Collections.Generic;
using UnityEngine;

// Where a village that lives by the sea may land (#1595, from the trial #1120): every low dry shore of a ground read on a four-metre grid, with water a boat floats in near, on the open sea and no pond, and gentle ground behind; the best is the one with the most gentle dry ground round it and open water before it, turned from the weather, and nearer the river's mouth than not, where narrow water runs into wide.
public readonly struct VillageLanding
{
    public readonly Vector2 at, seaward;
    public readonly float score;

    public VillageLanding(Vector2 at, Vector2 seaward, float score)
    {
        this.at = at;
        this.seaward = seaward;
        this.score = score;
    }
}

public static class VillageLandings
{
    public const float Step = 4f, Around = 100f, Low = 0.3f, High = 2.5f, Floats = 1.5f, FloatsWithin = 30f, Apart = 60f, MouthReach = 45f, MouthWorth = 2.5f, WeatherCosts = 0.35f, WideWithin = 48f, WideFrom = 0.42f, NarrowTo = 0.3f, MouthAcross = 40f;
    public const int Most = 8;

    public static List<VillageLanding> On(ISettlementGround g)
    {
        var min = g.Bounds.min;
        int nx = Mathf.FloorToInt(g.Bounds.Size.x / Step), nz = Mathf.FloorToInt(g.Bounds.Size.y / Step);
        var h = new float[nx * nz];
        for (int k = 0; k < h.Length; k++) h[k] = g.Height(min.x + k % nx * Step, min.y + k / nx * Step);
        var sea = OpenSea(h, nx, nz, g.Water);
        var gentle = Sums(nx, nz, (i, j) =>
        {
            int k = j * nx + i;
            if (i == 0 || j == 0 || i == nx - 1 || j == nz - 1 || h[k] <= g.Water + VillageMaker.ShoreSpray) return false;
            float dx = h[k + 1] - h[k - 1], dz = h[k + nx] - h[k - nx];
            return Mathf.Sqrt(dx * dx + dz * dz) / (2f * Step) < FjordVillage.AlleySteepest;
        });
        var deep = Sums(nx, nz, (i, j) => h[j * nx + i] < g.Water - 3f);
        var mouths = Mouths(g, sea, nx, nz, min);
        var found = new List<VillageLanding>();
        int r = Mathf.RoundToInt(Around / Step);
        for (int j = 2; j < nz - 2; j++)
            for (int i = 2; i < nx - 2; i++)
            {
                int k = j * nx + i;
                if (h[k] < g.Water + Low || h[k] > g.Water + High) continue;
                var at = min + new Vector2(i, j) * Step;
                if (g.Wet(at.x, at.y)) continue;
                var seaward = Vector2.zero;
                for (int dj = -2; dj <= 2; dj++)
                    for (int di = -2; di <= 2; di++)
                        if (sea[(j + dj) * nx + i + di]) seaward += new Vector2(di, dj);
                if (seaward.sqrMagnitude < 1e-3f) continue;
                seaward.Normalize();
                if (!Floating(g, at, seaward)) continue;
                var back = at - seaward * 10f;
                if (Mathf.Abs(g.Height(back.x, back.y) - h[k]) / 10f > FjordVillage.AlleySteepest) continue;
                float room = Count(gentle, nx, nz, i, j, r) * Step * Step, open = Count(deep, nx, nz, i, j, r) / (float)((2 * r + 1) * (2 * r + 1));
                float mouth = float.MaxValue;
                foreach (var m in mouths) mouth = Mathf.Min(mouth, (m - at).magnitude);
                float near = mouth < float.MaxValue ? Mathf.Exp(-(mouth / MouthReach) * (mouth / MouthReach)) : 0f;
                float score = room * (0.4f + open) * (1f - WeatherCosts * Mathf.Max(0f, Vector2.Dot(seaward, g.Weather))) * (1f + MouthWorth * near) * (1f + 0.05f * VillageMaker.Unit(g, i, j, 11));
                found.Add(new VillageLanding(at, seaward, score));
            }
        found.Sort((a, b) => b.score.CompareTo(a.score) != 0 ? b.score.CompareTo(a.score) : a.at.x != b.at.x ? a.at.x.CompareTo(b.at.x) : a.at.y.CompareTo(b.at.y));
        var kept = new List<VillageLanding>();
        foreach (var f in found)
        {
            if (kept.Exists(o => Vector2.Distance(o.at, f.at) < Apart)) continue;
            kept.Add(f);
            if (kept.Count >= Most) break;
        }
        return kept;
    }

    static bool Floating(ISettlementGround g, Vector2 at, Vector2 seaward)
    {
        for (float d = Step; d <= FloatsWithin; d += 2f)
        {
            var q = at + seaward * d;
            if (g.Height(q.x, q.y) < g.Water - Floats) return true;
        }
        return false;
    }

    static int[] Sums(int nx, int nz, Func<int, int, bool> on)
    {
        var sum = new int[(nx + 1) * (nz + 1)];
        for (int j = 0; j < nz; j++)
            for (int i = 0; i < nx; i++) sum[(j + 1) * (nx + 1) + i + 1] = (on(i, j) ? 1 : 0) + sum[j * (nx + 1) + i + 1] + sum[(j + 1) * (nx + 1) + i] - sum[j * (nx + 1) + i];
        return sum;
    }

    static int Count(int[] sum, int nx, int nz, int i, int j, int r)
    {
        int i0 = Mathf.Max(0, i - r), i1 = Mathf.Min(nx, i + r + 1), j0 = Mathf.Max(0, j - r), j1 = Mathf.Min(nz, j + r + 1);
        return sum[j1 * (nx + 1) + i1] - sum[j0 * (nx + 1) + i1] - sum[j1 * (nx + 1) + i0] + sum[j0 * (nx + 1) + i0];
    }

    static List<Vector2> Mouths(ISettlementGround g, bool[] sea, int nx, int nz, Vector2 min)
    {
        var sums = Sums(nx, nz, (i, j) => sea[j * nx + i]);
        int r = Mathf.RoundToInt(WideWithin / Step), reach = Mathf.RoundToInt(MouthAcross / Step);
        float Share(int i, int j)
        {
            int across = (Mathf.Min(nx, i + r + 1) - Mathf.Max(0, i - r)) * (Mathf.Min(nz, j + r + 1) - Mathf.Max(0, j - r));
            return Count(sums, nx, nz, i, j, r) / (float)across;
        }
        var wide = Sums(nx, nz, (i, j) => sea[j * nx + i] && Share(i, j) >= WideFrom);
        var found = new List<Vector2>();
        for (int j = 0; j < nz; j++)
            for (int i = 0; i < nx; i++)
            {
                var p = min + new Vector2(i, j) * Step;
                bool river = sea[j * nx + i] ? Share(i, j) <= NarrowTo : g.Height(p.x, p.y) >= g.Water && g.Height(p.x, p.y) < g.Water + 1.5f && g.Wet(p.x, p.y);
                if (river && Count(wide, nx, nz, i, j, reach) > 0) found.Add(p);
            }
        return found;
    }

    static bool[] OpenSea(float[] h, int nx, int nz, float water)
    {
        var label = new int[h.Length];
        var sizes = new List<int> { 0 };
        var stack = new Stack<int>();
        for (int k = 0; k < h.Length; k++)
        {
            if (h[k] >= water - Low || label[k] != 0) continue;
            int id = sizes.Count, size = 0;
            sizes.Add(0);
            label[k] = id;
            stack.Push(k);
            while (stack.Count > 0)
            {
                int a = stack.Pop();
                size++;
                for (int way = 0; way < 4; way++)
                {
                    int bi = a % nx + (way == 0 ? 1 : way == 1 ? -1 : 0), bj = a / nx + (way == 2 ? 1 : way == 3 ? -1 : 0);
                    if (bi < 0 || bj < 0 || bi >= nx || bj >= nz) continue;
                    int b = bj * nx + bi;
                    if (h[b] >= water - Low || label[b] != 0) continue;
                    label[b] = id;
                    stack.Push(b);
                }
            }
            sizes[id] = size;
        }
        int largest = 0;
        for (int id = 1; id < sizes.Count; id++)
            if (sizes[id] > sizes[largest]) largest = id;
        var open = new bool[h.Length];
        for (int k = 0; k < h.Length; k++) open[k] = largest > 0 && label[k] == largest;
        return open;
    }
}
