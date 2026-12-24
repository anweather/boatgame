using System.Collections.Generic;
using UnityEngine;

// The mountain test ground's ribs, moraines and ice-smoothed knobs, added to its valley's plain shape (MountainGround.Base).
public static class MountainMoraines
{
    static readonly (float s, float o, float high, float wide, float stoss, float lee)[] knobs = Knobs();

    public static float Ribs(MountainPlace m, float u)
    {
        float wall = MountainGround.Ease(Mathf.Clamp01(u / 0.3f)) * (u < 1f ? 1f : 1f - 0.5f * MountainGround.Ease(Mathf.Clamp01((u - 1f) / 0.6f)));
        if (wall <= 0f) return 0f;
        float q = m.q + 24f * TestGround.Noise(m.q / 70f, m.d / 60f, 201) + 6f * TestGround.Noise(m.q / 20f, m.d / 25f, 206);
        float n = TestGround.Noise(q / 36f, m.d / 95f, 202) + 0.55f * TestGround.Noise(q / 14f, m.d / 40f, 203) + 0.25f * TestGround.Noise(q / 5f, m.d / 14f, 204);
        float band = 0.6f + 0.4f * TestGround.Noise(q / 140f, 0.5f, 205);
        return 22f * wall * band * n;
    }

    public static float Moraine(MountainPlace m)
    {
        float o = m.Across, s = m.s;
        float best = 0f;
        if (s > 18f && s < 380f)
        {
            float on = MountainGround.Ease(Mathf.Clamp01((s - 18f) / 45f));
            float side = Mathf.Sign(o == 0f ? 1f : o);
            float crestO = side * (MountainGround.FloorHalf(s) - 17f + 7f * TestGround.Noise(s / 60f, side * 3f, 221) + 3f * TestGround.Noise(s / 19f, side * 4f, 230));
            float breached = MountainGround.Ease(Mathf.Clamp01(1.7f + 3f * TestGround.Noise(s / 26f, side * 9f, 232)));
            float high = on * breached * (11f + 4f * TestGround.Noise(s / 55f, side * 5f, 222) + 1.5f * TestGround.Noise(s / 17f, side * 7f, 223));
            float off = (o - crestO) * side;
            float wide = off < 0f ? high / 0.5f : high / 0.6f;
            if (high > 0f) best = Mathf.Max(best, Ridge(off, wide, high));
        }
        float half = MountainGround.FloorHalf(s) + 14f;
        if (Mathf.Abs(o) < half + 20f)
        {
            float across = Mathf.Clamp01(Mathf.Abs(o) / half);
            float crestS = 358f + 14f * (1f - across * across) + 3f * TestGround.Noise(o / 20f, 1.5f, 224);
            float high = 9.5f + 3f * TestGround.Noise(o / 30f, 2.5f, 225) + 1.2f * TestGround.Noise(o / 9f, 3.5f, 226);
            float off = s - crestS;
            float wide = off < 0f ? high / 0.6f : high / 0.38f;
            best = Mathf.Max(best, Ridge(off, wide, high) * (1f - MountainGround.Ease(Mathf.Clamp01((Mathf.Abs(o) - half) / 20f))));
            float recS = 252f + 8f * (1f - across * across) + 2f * TestGround.Noise(o / 15f, 4.5f, 227);
            float broken = MountainGround.Ease(Mathf.Clamp01(0.5f + 2.2f * TestGround.Noise(o / 22f, 5.5f, 228)));
            float recHigh = (2.2f + 0.8f * TestGround.Noise(o / 8f, 6.5f, 229)) * broken;
            best = Mathf.Max(best, Ridge(s - recS, recHigh / 0.4f, recHigh));
        }
        return best;
    }

    public static float Knobbed(MountainPlace m)
    {
        if (m.s < 40f || m.s > 175f || m.d > MountainGround.FloorHalf(m.s) + 30f) return 0f;
        float best = 0f, o = m.Across;
        foreach (var k in knobs)
        {
            float ds = m.s - k.s, dO = o - k.o;
            if (Mathf.Abs(dO) > k.wide || ds < -k.stoss || ds > k.lee) continue;
            float a = ds < 0f ? ds / k.stoss : ds / k.lee, c = dO / k.wide;
            float r = Mathf.Sqrt(a * a + c * c);
            if (r >= 1f) continue;
            float shape = ds < 0f ? 1f - r * r : Mathf.Sqrt(1f - r * r);
            best = Mathf.Max(best, k.high * shape);
        }
        float rough = Mathf.Clamp01((m.s - 60f) / 15f) * Mathf.Clamp01((170f - m.s) / 15f);
        return best + rough * 1.4f * TestGround.Noise(m.s / 9f, o / 9f, 231);
    }

    public static float MoraineCrest(MountainPlace m)
    {
        float here = Moraine(m);
        if (here < 2f) return 0f;
        return MountainGround.Ease(Mathf.Clamp01((here - 2f) / 4f)) * 0.6f;
    }

    static float Ridge(float off, float wide, float high)
    {
        if (wide <= 0f) return 0f;
        float t = 1f - Mathf.Abs(off) / wide;
        return t <= 0f ? 0f : high * Mathf.Pow(t, 1.35f) * (1f - 0.25f * (1f - t) * (1f - t));
    }

    internal static float Floored(float x, float z, MountainPlace m, float u)
    {
        float on = 1f - MountainGround.Ease(Mathf.Clamp01((u - 0.05f) / 0.25f));
        if (on <= 0f) return 0f;
        float cirque = 1f - MountainGround.Ease(Mathf.Clamp01((m.s - 40f) / 30f));
        float hummocks = 1.1f * TestGround.Noise(x / 15f, z / 15f, 271) + 0.4f * TestGround.Noise(x / 6f, z / 6f, 272);
        float lake = 0.16f * TestGround.Noise(x / 40f, z / 40f, 273) + 0.025f * TestGround.Noise(x / 9f, z / 9f, 274);
        float benchOn = MountainGround.Ease(Mathf.Clamp01((m.s - 165f) / 20f)) * (1f - MountainGround.Ease(Mathf.Clamp01((m.s - 350f) / 20f)));
        return on * (cirque * hummocks + benchOn * lake);
    }

    static (float, float, float, float, float, float)[] Knobs()
    {
        var all = new List<(float, float, float, float, float, float)>();
        for (int k = 0; all.Count < 16 && k < 200; k++)
        {
            float s = 64f + 98f * (TestGround.Hash(k, 1, 281) * 0.5f + 0.5f);
            float o = 58f * TestGround.Hash(k, 2, 281);
            bool near = false;
            foreach (var other in all)
                if (Mathf.Abs(other.Item1 - s) < 12f && Mathf.Abs(other.Item2 - o) < 14f) near = true;
            if (near) continue;
            float u = TestGround.Hash(k, 3, 281) * 0.5f + 0.5f;
            all.Add((s, o, 1.8f + 4.5f * u * u, 8f + 9f * (TestGround.Hash(k, 4, 281) * 0.5f + 0.5f), 13f + 12f * u, 3.5f + 3f * (TestGround.Hash(k, 5, 281) * 0.5f + 0.5f)));
        }
        return all.ToArray();
    }
}
