using System.Collections.Generic;
using UnityEngine;

// What a drop of rain does to a test ground's grid of heights as it runs down it (CoastalRain, MountainWeathered): the height and slope under it (Sample), what it takes up round it (Brush, Bite) and what it lays down (Lay); and the grid blurred (Blur).
public static class GroundRain
{
    public static List<(int di, int dj, float weight)> Brush(int reach)
    {
        var brush = new List<(int di, int dj, float weight)>();
        float total = 0f;
        for (int dj = -reach; dj <= reach; dj++)
            for (int di = -reach; di <= reach; di++)
            {
                float d = Mathf.Sqrt(di * di + dj * dj);
                if (d > reach) continue;
                brush.Add((di, dj, reach - d));
                total += reach - d;
            }
        for (int b = 0; b < brush.Count; b++) brush[b] = (brush[b].di, brush[b].dj, brush[b].weight / total);
        return brush;
    }

    public static (float height, float gx, float gz) Sample(float[] h, int w, int i, int j, float ox, float oz)
    {
        int k = j * w + i;
        float a = h[k], b = h[k + 1], c = h[k + w], d = h[k + w + 1];
        return (a * (1 - ox) * (1 - oz) + b * ox * (1 - oz) + c * (1 - ox) * oz + d * ox * oz, (b - a) * (1 - oz) + (d - c) * oz, (c - a) * (1 - ox) + (d - b) * ox);
    }

    public static float Bite(float[] h, float[] start, float[] most, int w, int l, int ci, int cj, List<(int di, int dj, float weight)> brush, float taken, float sediment)
    {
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
        return sediment;
    }

    public static void Lay(float[] h, int w, int i, int j, float ox, float oz, float amount)
    {
        int k = j * w + i;
        h[k] += amount * (1 - ox) * (1 - oz);
        h[k + 1] += amount * ox * (1 - oz);
        h[k + w] += amount * (1 - ox) * oz;
        h[k + w + 1] += amount * ox * oz;
    }

    public static void Blur(float[] f, int w, int l, int passes)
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
}
