using System.Collections.Generic;
using UnityEngine;

// The coastal test ground's land as rain has cut it, once, on a metre grid.
public static class CoastalRain
{
    public static readonly float[] Cut = Rained();

    const float Inertia = 0.3f, Capacity = 1f, LeastCapacity = 0.01f, Deposit = 0.2f, Erode = 0.08f, Evaporate = 0.005f, Gravity = 4f, MostLaid = 0.4f;
    const int Steps = 150, Brush = 3, Smoothing = 2;
    const float HeadFrom = 10f, HeadRun = 30f;

    static float[] Rained()
    {
        int w = CoastalGround.ErodeWide, l = CoastalGround.ErodeLong;
        var h = new float[w * l];
        var stop = new bool[w * l];
        var most = new float[w * l];
        LowWork.For(0, l, j =>
        {
            for (int i = 0; i < w; i++)
            {
                float x = i * CoastalGround.ErodeCell, z = CoastalGround.ErodeFromZ + j * CoastalGround.ErodeCell;
                var p = CoastalGround.Shaped(x, z);
                h[j * w + i] = p.height;
                bool soft = p.part == CoastalPart.Land || p.part == CoastalPart.Top || p.part == CoastalPart.Face;
                stop[j * w + i] = !soft || p.height < CoastalGround.ErodeAbove || p.fromStream - p.streamHalf < 1.5f;
                float hard = Mathf.Clamp01(0.55f + 0.9f * TestGround.Noise(x / 38f, z / 38f, 695));
                most[j * w + i] = soft ? CoastalGround.MostCut * hard * CoastalGround.Ease(Mathf.Clamp01((p.height - CoastalGround.ErodeAbove) / 6f)) : 0f;
            }
        });
        var start = (float[])h.Clone();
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

        for (int r = 0; r < CoastalGround.Rains; r++)
        {
            float px = (TestGround.Hash(r, 1, 691) * 0.5f + 0.5f) * (w - 1), pz = (TestGround.Hash(r, 2, 691) * 0.5f + 0.5f) * (l - 1);
            if (stop[(int)pz * w + (int)px]) continue;
            float dx = 0f, dz = 0f, speed = 1f, water = 1f, sediment = 0f;
            for (int s = 0; s < Steps; s++)
            {
                int ci = (int)px, cj = (int)pz;
                float ox = px - ci, oz = pz - cj;
                var (old, gx, gz) = Sample(h, w, ci, cj, ox, oz);
                dx = dx * Inertia - gx * (1f - Inertia);
                dz = dz * Inertia - gz * (1f - Inertia);
                float len = Mathf.Sqrt(dx * dx + dz * dz);
                if (len < 1e-6f) break;
                px += dx / len;
                pz += dz / len;
                if (px < 0f || pz < 0f || px >= w - 1 || pz >= l - 1) break;
                if (stop[(int)pz * w + (int)px])
                {
                    Lay(h, w, ci, cj, ox, oz, sediment);
                    break;
                }
                float now = Sample(h, w, (int)px, (int)pz, px - (int)px, pz - (int)pz).height;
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
                    float taken = Mathf.Min((can - sediment) * Erode * CoastalGround.Ease(Mathf.Clamp01((s - HeadFrom) / HeadRun)), -drop);
                    foreach (var (di, dj, weight) in brush)
                    {
                        int bi = ci + di, bj = cj + dj;
                        if (bi < 0 || bj < 0 || bi >= w || bj >= l) continue;
                        int k = bj * w + bi;
                        float bit = Mathf.Min(h[k] - start[k] + most[k], taken * weight);
                        if (bit <= 0f) continue;
                        h[k] -= bit;
                        sediment += bit;
                    }
                }
                speed = Mathf.Sqrt(Mathf.Max(0f, speed * speed - drop * Gravity));
                speed = Mathf.Min(speed, 6f);
                water *= 1f - Evaporate;
            }
        }
        var cut = new float[w * l];
        for (int k = 0; k < cut.Length; k++) cut[k] = stop[k] ? 0f : Mathf.Min(h[k] - start[k], MostLaid);
        Blur(cut, w, l, Smoothing);
        for (int k = 0; k < cut.Length; k++)
        {
            int i = k % w, j = k / w;
            cut[k] *= Mathf.Clamp01(Mathf.Min(Mathf.Min(i, w - 1 - i), Mathf.Min(j, l - 1 - j)) / 8f);
        }
        return cut;
    }

    static void Blur(float[] f, int w, int l, int passes)
    {
        var t = new float[f.Length];
        for (int p = 0; p < passes; p++)
        {
            for (int j = 0; j < l; j++)
                for (int i = 0; i < w; i++)
                    t[j * w + i] = (f[j * w + Mathf.Max(0, i - 1)] + 2f * f[j * w + i] + f[j * w + Mathf.Min(w - 1, i + 1)]) * 0.25f;
            for (int j = 0; j < l; j++)
                for (int i = 0; i < w; i++)
                    f[j * w + i] = (t[Mathf.Max(0, j - 1) * w + i] + 2f * t[j * w + i] + t[Mathf.Min(l - 1, j + 1) * w + i]) * 0.25f;
        }
    }

    static (float height, float gx, float gz) Sample(float[] h, int w, int i, int j, float ox, float oz)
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
