using System.Collections.Generic;
using UnityEngine;

// The mountain test ground as rock, rain and the stream have worked it, once, on a metre grid: rained on, shed of the rock that lies too steep, the steep rock steadied over its neighbours, the stream cut.
public sealed class MountainWeathered
{
    public float[] height, talus, cut, traffic, bed, bend;
    public bool[] tarn;

    public static MountainWeathered Make()
    {
        MountainWeathered g = new MountainWeathered();
        int n = MountainGround.Wide * MountainGround.Wide;
        var h = new float[n];
        LowWork.For(0, MountainGround.Wide, j =>
        {
            for (int i = 0; i < MountainGround.Wide; i++) h[j * MountainGround.Wide + i] = MountainGround.Base(i, j);
        });
        var start = (float[])h.Clone();
        Rain(h);
        g.cut = new float[n];
        for (int k = 0; k < n; k++) g.cut[k] = h[k] - start[k];
        var before = (float[])h.Clone();
        g.traffic = new float[n];
        Fall(h, g.traffic);
        g.talus = new float[n];
        for (int k = 0; k < n; k++) g.talus[k] = h[k] - before[k];
        Smooth(g.talus, h, 3);
        Steadied(h);
        g.height = h;
        g.CutStream();
        g.tarn = Fill(h);
        return g;
    }

    void CutStream()
    {
        var line = MountainGround.stream;
        int steps = Mathf.CeilToInt(line.Length);
        bed = new float[steps + 1];
        bend = new float[steps + 1];
        float last = MountainGround.TarnLevel - MountainGround.StreamDepth - 0.05f;
        for (int t = 0; t <= steps; t++)
        {
            var p = line.At(t);
            float ground = p.x >= 0f && p.y >= 0f && p.x <= MountainGround.Size && p.y <= MountainGround.Size ? MountainGround.Sample(height, p.x, p.y) : MountainGround.Base(p.x, p.y);
            float cutBy = t < 140 ? MountainGround.RiegelCut : Mathf.Lerp(MountainGround.RiegelCut, MountainGround.BenchCut, MountainGround.Ease(Mathf.Clamp01((t - 140f) / 50f)));
            float want = ground - cutBy - MountainGround.StreamDepth;
            if (MountainGround.InTarnReach(p.x, p.y) && t < 70) want = MountainGround.TarnLevel - MountainGround.StreamDepth - 0.05f;
            last = Mathf.Min(last - 0.0015f, want);
            bed[t] = last;
        }
        var turn = new float[steps + 1];
        for (int t = 4; t <= steps - 4; t++)
        {
            var a = line.Direction(t - 4);
            var b = line.Direction(t + 4);
            turn[t] = (a.x * b.y - a.y * b.x) / 8f;
        }
        float most = 1e-5f;
        for (int t = 0; t <= steps; t++)
        {
            float sum = 0f;
            int count = 0;
            for (int k = Mathf.Max(0, t - 12); k <= Mathf.Min(steps, t + 12); k++) { sum += turn[k]; count++; }
            bend[t] = sum / count;
            most = Mathf.Max(most, Mathf.Abs(bend[t]));
        }
        for (int t = 0; t <= steps; t++) bend[t] /= most;
        var bedNow = bed;
        var bendNow = bend;
        var h = height;
        var carved = new float[h.Length];
        LowWork.For(0, MountainGround.Wide, j =>
        {
            for (int i = 0; i < MountainGround.Wide; i++)
            {
                int k = j * MountainGround.Wide + i;
                carved[k] = h[k];
                if (!line.Nearest(new Vector2(i, j), out float d, out float at, out float side)) continue;
                int a = Mathf.Clamp(Mathf.RoundToInt(at), 0, bedNow.Length - 1);
                float half = MountainGround.StreamHalf(at, i, j);
                float inside = Mathf.Max(0f, side * bendNow[a]);
                float plain = MountainGround.StreamPlain(at) * (0.25f + 0.75f * Mathf.Clamp01(inside * 1.6f)) + (inside > 0f ? 0f : 0.6f);
                float water = bedNow[a] + MountainGround.StreamDepth;
                float target;
                if (d < half) target = bedNow[a] + (MountainGround.StreamDepth + 0.12f) * (d / half) * (d / half);
                else
                {
                    float floodplain = water + 0.22f + 0.12f * TestGround.Noise(i / 3f, j / 3f, 292) + 0.15f * Mathf.Clamp01((d - half) / 6f);
                    if (d < half + plain) target = floodplain;
                    else
                    {
                        float steep = at < 140f ? 1.4f : 0.75f + 0.25f * TestGround.Noise(i / 8f, j / 8f, 293);
                        target = floodplain + (d - half - plain) * steep;
                    }
                }
                if (target < h[k]) carved[k] = target;
            }
        });
        height = carved;
    }

    static bool[] Fill(float[] h)
    {
        var wet = new bool[h.Length];
        var todo = new Stack<int>();
        int start = Mathf.RoundToInt(MountainGround.Tarn.y) * MountainGround.Wide + Mathf.RoundToInt(MountainGround.Tarn.x);
        if (h[start] >= MountainGround.TarnLevel) return wet;
        todo.Push(start);
        wet[start] = true;
        while (todo.Count > 0)
        {
            int k = todo.Pop();
            int i = k % MountainGround.Wide, j = k / MountainGround.Wide;
            for (int n = 0; n < 4; n++)
            {
                int ni = i + (n == 0 ? 1 : n == 1 ? -1 : 0), nj = j + (n == 2 ? 1 : n == 3 ? -1 : 0);
                if (ni < 0 || nj < 0 || ni >= MountainGround.Wide || nj >= MountainGround.Wide) continue;
                int nk = nj * MountainGround.Wide + ni;
                if (wet[nk] || h[nk] >= MountainGround.TarnLevel || !MountainGround.InTarnReach(ni, nj)) continue;
                wet[nk] = true;
                todo.Push(nk);
            }
        }
        return wet;
    }

    const int SteadyPasses = 3;
    const float SteadyFrom = 0.7f, SteadyOver = 0.5f, SteadyMost = 0.8f;

    static void Steadied(float[] h)
    {
        int w = MountainGround.Wide;
        for (int pass = 0; pass < SteadyPasses; pass++)
        {
            var was = (float[])h.Clone();
            LowWork.For(1, w - 1, j =>
            {
                for (int i = 1; i < w - 1; i++)
                {
                    int k = j * w + i;
                    float dx = (was[k + 1] - was[k - 1]) * 0.5f, dz = (was[k + w] - was[k - w]) * 0.5f;
                    float steep = Mathf.Clamp01((Mathf.Sqrt(dx * dx + dz * dz) - SteadyFrom) / SteadyOver);
                    if (steep <= 0f) continue;
                    float sum = 0f;
                    for (int b = -1; b <= 1; b++)
                        for (int a = -1; a <= 1; a++) sum += was[k + b * w + a];
                    h[k] = Mathf.Lerp(was[k], sum / 9f, steep * SteadyMost);
                }
            });
        }
    }

    const int Rains = 40000, RainSteps = 220, Brush = 5;
    const float Inertia = 0.25f, Capacity = 2.5f, LeastCapacity = 0.01f, Deposit = 0.25f, Erode = 0.12f, Evaporate = 0.006f, Gravity = 4f;
    const float MostCut = 7f, MostLaid = 1f;

    static void Rain(float[] h)
    {
        int w = MountainGround.Wide;
        var start = (float[])h.Clone();
        var most = new float[h.Length];
        LowWork.For(0, w, j =>
        {
            for (int i = 0; i < w; i++)
            {
                var m = MountainGround.Place(i, j);
                float u = MountainGround.Up(m);
                most[j * w + i] = MostCut * MountainGround.Ease(Mathf.Clamp01((u - 0.08f) / 0.3f)) * (1f - MountainGround.Ease(Mathf.Clamp01((u - 0.98f) / 0.1f)));
            }
        });
        var brush = new List<(int di, int dj, float weight)>();
        float total = 0f;
        for (int dj = -Brush; dj <= Brush; dj++)
            for (int di = -Brush; di <= Brush; di++)
            {
                float d = Mathf.Sqrt(di * di + dj * dj);
                if (d > Brush) continue;
                brush.Add((di, dj, Brush - d));
                total += Brush - d;
            }
        for (int b = 0; b < brush.Count; b++) brush[b] = (brush[b].di, brush[b].dj, brush[b].weight / total);

        for (int r = 0; r < Rains; r++)
        {
            float px = (TestGround.Hash(r, 1, 301) * 0.5f + 0.5f) * (w - 2), pz = (TestGround.Hash(r, 2, 301) * 0.5f + 0.5f) * (w - 2);
            if (most[(int)pz * w + (int)px] <= 0f) continue;
            float dx = 0f, dz = 0f, speed = 1f, water = 1f, sediment = 0f;
            for (int s = 0; s < RainSteps; s++)
            {
                int ci = (int)px, cj = (int)pz;
                float ox = px - ci, oz = pz - cj;
                var (old, gx, gz) = SampleGrad(h, w, ci, cj, ox, oz);
                dx = dx * Inertia - gx * (1f - Inertia);
                dz = dz * Inertia - gz * (1f - Inertia);
                float len = Mathf.Sqrt(dx * dx + dz * dz);
                if (len < 1e-6f) break;
                px += dx / len;
                pz += dz / len;
                if (px < 0f || pz < 0f || px >= w - 1 || pz >= w - 1) break;
                float now = SampleGrad(h, w, (int)px, (int)pz, px - (int)px, pz - (int)pz).height;
                float drop = now - old;
                float can = Mathf.Max(-drop * speed * water * Capacity, LeastCapacity);
                if (sediment > can || drop > 0f)
                {
                    float laid = drop > 0f ? Mathf.Min(drop, sediment) : (sediment - can) * Deposit;
                    sediment -= laid;
                    Lay(h, w, ci, cj, ox, oz, laid);
                }
                else
                {
                    float taken = Mathf.Min((can - sediment) * Erode, -drop);
                    foreach (var (di, dj, weight) in brush)
                    {
                        int bi = ci + di, bj = cj + dj;
                        if (bi < 0 || bj < 0 || bi >= w || bj >= w) continue;
                        int k = bj * w + bi;
                        float bit = Mathf.Min(h[k] - start[k] + most[k], taken * weight);
                        if (bit <= 0f) continue;
                        h[k] -= bit;
                        sediment += bit;
                    }
                }
                speed = Mathf.Sqrt(Mathf.Max(0f, speed * speed - drop * Gravity));
                water *= 1f - Evaporate;
            }
        }
        var fans = new float[h.Length];
        for (int k = 0; k < h.Length; k++)
        {
            fans[k] = Mathf.Clamp(h[k] - start[k], 0f, MostLaid);
            h[k] = Mathf.Min(h[k], start[k]);
        }
        Smooth(fans, new float[h.Length], 6);
        for (int k = 0; k < h.Length; k++) h[k] += fans[k];
    }

    const int Rocks = 1100000;
    const float Grain = 0.45f, CliffFrom = 0.95f;

    static void Fall(float[] h, float[] traffic)
    {
        int w = MountainGround.Wide;
        int[] di = { 1, -1, 0, 0, 1, 1, -1, -1 }, dj = { 0, 0, 1, -1, 1, -1, 1, -1 };
        float[] dl = { 1f, 1f, 1f, 1f, 1.4142f, 1.4142f, 1.4142f, 1.4142f };
        var pull = new float[8];
        for (int r = 0; r < Rocks; r++)
        {
            int i = 1 + (int)((TestGround.Hash(r, 1, 311) * 0.5f + 0.5f) * (w - 3));
            int j = 1 + (int)((TestGround.Hash(r, 2, 311) * 0.5f + 0.5f) * (w - 3));
            float steep = Steepest(h, w, i, j, di, dj, dl);
            float wants = (steep - CliffFrom) / 0.8f;
            if (wants <= 0f || TestGround.Hash(r, 3, 311) * 0.5f + 0.5f > wants) continue;
            float load = Grain;
            for (int step = 0; step < 900; step++)
            {
                int k = j * w + i;
                traffic[k] += 1f;
                float total = 0f, best = 0f;
                for (int n = 0; n < 8; n++)
                {
                    int ni = i + di[n], nj = j + dj[n];
                    float g = (h[k] - h[nj * w + ni]) / dl[n];
                    best = Mathf.Max(best, g);
                    pull[n] = g > 0f ? g * g * g : 0f;
                    total += pull[n];
                }
                if (best < MountainGround.Repose)
                {
                    float room = Grain;
                    for (int n = 0; n < 8; n++) room = Mathf.Min(room, MountainGround.Repose * dl[n] - (h[k] - h[(j + dj[n]) * w + i + di[n]]));
                    float put = best <= 0f ? load : Mathf.Clamp(room, 0f, load);
                    h[k] += put;
                    load -= put;
                    if (load < 0.02f) break;
                    int low = 0;
                    float lowest = float.MaxValue;
                    for (int n = 0; n < 8; n++)
                    {
                        float nh = h[(j + dj[n]) * w + i + di[n]];
                        if (nh < lowest) { lowest = nh; low = n; }
                    }
                    i += di[low];
                    j += dj[low];
                    if (i < 1 || j < 1 || i >= w - 1 || j >= w - 1) break;
                    continue;
                }
                float pick = (TestGround.Hash(r, step + 10, 313) * 0.5f + 0.5f) * total;
                int to = 0;
                for (int n = 0; n < 8; n++)
                {
                    pick -= pull[n];
                    if (pick <= 0f) { to = n; break; }
                }
                i += di[to];
                j += dj[to];
                if (i < 1 || j < 1 || i >= w - 1 || j >= w - 1) break;
            }
        }
    }

    static float Steepest(float[] h, int w, int i, int j, int[] di, int[] dj, float[] dl)
    {
        float best = 0f;
        for (int n = 0; n < 8; n++) best = Mathf.Max(best, (h[j * w + i] - h[(j + dj[n]) * w + i + di[n]]) / dl[n]);
        return best;
    }

    static void Smooth(float[] layer, float[] h, int passes)
    {
        int w = MountainGround.Wide;
        for (int p = 0; p < passes; p++)
        {
            var t = (float[])layer.Clone();
            for (int j = 1; j < w - 1; j++)
                for (int i = 1; i < w - 1; i++)
                {
                    int k = j * w + i;
                    float mean = (t[k] * 4f + t[k - 1] + t[k + 1] + t[k - w] + t[k + w]) / 8f;
                    h[k] += mean - t[k];
                    layer[k] = mean;
                }
        }
    }

    static (float height, float gx, float gz) SampleGrad(float[] h, int w, int i, int j, float ox, float oz)
    {
        int k = j * w + i;
        float a = h[k], b = h[k + 1], c = h[k + w], d = h[k + w + 1];
        return (a * (1 - ox) * (1 - oz) + b * ox * (1 - oz) + c * (1 - ox) * oz + d * ox * oz, (b - a) * (1 - oz) + (d - c) * oz, (c - a) * (1 - ox) + (d - b) * ox);
    }

    static void Lay(float[] h, int w, int i, int j, float ox, float oz, float amount)
    {
        int k = j * w + i;
        h[k] += amount * (1 - ox) * (1 - oz);
        h[k + 1] += amount * ox * (1 - oz);
        h[k + w] += amount * (1 - ox) * oz;
        h[k + w + 1] += amount * ox * oz;
    }
}
