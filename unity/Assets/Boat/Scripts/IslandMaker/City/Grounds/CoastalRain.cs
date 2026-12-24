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
        var (h, stop, most) = Unrained(w, l);
        var start = (float[])h.Clone();
        var brush = GroundRain.Brush(Brush);

        for (int r = 0; r < CoastalGround.Rains; r++)
        {
            float px = (TestGround.Hash(r, 1, 691) * 0.5f + 0.5f) * (w - 1), pz = (TestGround.Hash(r, 2, 691) * 0.5f + 0.5f) * (l - 1);
            if (stop[(int)pz * w + (int)px]) continue;
            Drop(w, l, h, stop, most, start, brush, px, pz);
        }
        return Smoothed(w, l, h, stop, start);
    }

    static (float[] h, bool[] stop, float[] most) Unrained(int w, int l)
    {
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
        return (h, stop, most);
    }

    static void Drop(int w, int l, float[] h, bool[] stop, float[] most, float[] start, List<(int di, int dj, float weight)> brush, float px, float pz)
    {
        float dx = 0f, dz = 0f, speed = 1f, water = 1f, sediment = 0f;
        for (int s = 0; s < Steps; s++)
        {
            int ci = (int)px, cj = (int)pz;
            float ox = px - ci, oz = pz - cj;
            var (old, gx, gz) = GroundRain.Sample(h, w, ci, cj, ox, oz);
            dx = dx * Inertia - gx * (1f - Inertia);
            dz = dz * Inertia - gz * (1f - Inertia);
            float len = Mathf.Sqrt(dx * dx + dz * dz);
            if (len < 1e-6f) break;
            px += dx / len;
            pz += dz / len;
            if (px < 0f || pz < 0f || px >= w - 1 || pz >= l - 1) break;
            if (stop[(int)pz * w + (int)px])
            {
                GroundRain.Lay(h, w, ci, cj, ox, oz, sediment);
                break;
            }
            float now = GroundRain.Sample(h, w, (int)px, (int)pz, px - (int)px, pz - (int)pz).height;
            float drop = now - old;
            float can = Mathf.Max(-drop * speed * water * Capacity, LeastCapacity);
            if (sediment > can || drop > 0f)
            {
                float laid = drop > 0f ? Mathf.Min(drop, sediment) : (sediment - can) * Deposit;
                sediment -= laid;
                GroundRain.Lay(h, w, ci, cj, ox, oz, laid);
            }
            else
            {
                float taken = Mathf.Min((can - sediment) * Erode * CoastalGround.Ease(Mathf.Clamp01((s - HeadFrom) / HeadRun)), -drop);
                sediment = GroundRain.Bite(h, start, most, w, l, ci, cj, brush, taken, sediment);
            }
            speed = Mathf.Sqrt(Mathf.Max(0f, speed * speed - drop * Gravity));
            speed = Mathf.Min(speed, 6f);
            water *= 1f - Evaporate;
        }
    }

    static float[] Smoothed(int w, int l, float[] h, bool[] stop, float[] start)
    {
        var cut = new float[w * l];
        for (int k = 0; k < cut.Length; k++) cut[k] = stop[k] ? 0f : Mathf.Min(h[k] - start[k], MostLaid);
        GroundRain.Blur(cut, w, l, Smoothing);
        for (int k = 0; k < cut.Length; k++)
        {
            int i = k % w, j = k / w;
            cut[k] *= Mathf.Clamp01(Mathf.Min(Mathf.Min(i, w - 1 - i), Mathf.Min(j, l - 1 - j)) / 8f);
        }
        return cut;
    }
}
