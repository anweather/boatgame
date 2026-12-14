using System.Collections.Generic;
using UnityEngine;

// The ice wall calving (W05, unity/docs/sky-and-light.md "The wall calves"): along each 250 m stretch of the face a slab breaks off once in every hour or two, at a time fixed by the seed and the world's clock (D2: no roll, the same on every machine), and always warned of: cracks heard for CracksFor seconds before it goes, coming faster, a dark crack opening round the slab, then ice trickling and spraying from it for TricklesFor seconds; then it tips out and falls, and where it meets the water it throws a ring wave as high as its bulk makes it, which a boat near the foot must ride.
public static class IceCalving
{
    public enum Stage { Quiet, Cracking, Trickling, Falling, Fallen }

    public const float Stretch = 250f, LeastEvery = 3600f, MostEvery = 7200f, CracksFor = 90f, TricklesFor = 25f, Tips = 1.6f, Lasts = 90f;
    public const float LeastWave = 0.6f, MostWave = 3.2f, WavePerVolume = 1f / 9000f, Gravity = 9.81f;
    const int Salt = 7500;

    public struct Calving
    {
        public int stretch;
        public long k;
        public double at;
        public float x, width, low, thick, wave;
    }

    static int Around => World.CellsAround(Stretch);

    public static float Every(int seed, int stretch) => Mathf.Lerp(LeastEvery, MostEvery, Seeded.Unit(seed, stretch, Salt));

    public static Calving Of(int seed, int stretch, long k)
    {
        float every = Every(seed, stretch);
        int kk = (int)(k % 1000003);
        float a = Seeded.Unit(seed, stretch, kk, Salt + 1), b = Seeded.Unit(seed, stretch, kk, Salt + 2), c = Seeded.Unit(seed, stretch, kk, Salt + 3);
        float d = Seeded.Unit(seed, stretch, kk, Salt + 4), e = Seeded.Unit(seed, stretch, kk, Salt + 5);
        float width = 12f + 38f * a * a;
        float edge = World.West + stretch * World.Fit(Stretch);
        return new Calving
        {
            stretch = stretch,
            k = k,
            at = (k + 0.1 + 0.8 * b) * every,
            x = edge + width * 0.5f + (World.Fit(Stretch) - width) * c,
            width = width,
            low = d < 0.3f ? 0f : 0.15f + 0.5f * d,
            thick = 4f + 10f * e,
        };
    }

    public static float WaveOf(float width, float high, float thick) => Mathf.Clamp(LeastWave + width * high * thick * WavePerVolume, LeastWave, MostWave);

    public static float WaveLength(float wave) => 25f + 8f * wave;

    public static float FallsFor(float drop) => Tips + Mathf.Sqrt(2f * Mathf.Max(drop, 1f) / Gravity);

    public static void Near(int seed, float x, float reach, double from, double to, List<Calving> into)
    {
        into.Clear();
        int around = Around;
        float fit = World.Fit(Stretch);
        long first = (long)Mathf.Floor((x - reach - World.West) / fit), last = (long)Mathf.Floor((x + reach - World.West) / fit);
        for (long i = first; i <= last; i++)
        {
            int s = (int)World.Column(i, around);
            float every = Every(seed, s);
            long kFrom = (long)System.Math.Floor((from - Lasts) / every) - 1, kTo = (long)System.Math.Floor((to + CracksFor) / every) + 1;
            for (long k = System.Math.Max(0, kFrom); k <= kTo; k++)
            {
                var c = Of(seed, s, k);
                if (c.at + Lasts < from || c.at - CracksFor > to) continue;
                c.x = World.Near(c.x, x);
                if (Mathf.Abs(c.x - x) > reach) continue;
                into.Add(c);
            }
        }
        into.Sort((p, q) => p.at.CompareTo(q.at));
    }

    public static Stage StageAt(in Calving c, double world, float falls)
    {
        double t = world - c.at;
        if (t < -CracksFor || t >= Lasts) return Stage.Quiet;
        if (t < -TricklesFor) return Stage.Cracking;
        if (t < 0) return Stage.Trickling;
        if (t < falls) return Stage.Falling;
        return Stage.Fallen;
    }

    public static void Cracks(int seed, in Calving c, List<double> into)
    {
        into.Clear();
        int kk = (int)(c.k % 1000003);
        int n = 9 + (int)(6f * Seeded.Unit(seed, c.stretch, kk, Salt + 6));
        for (int j = 0; j < n; j++)
        {
            float share = (j + 0.6f * Seeded.Unit(seed, c.stretch, kk * 31 + j, Salt + 7)) / n;
            into.Add(c.at - CracksFor * Mathf.Pow(1f - share, 1.6f));
        }
    }

    public static void Trickles(int seed, in Calving c, List<double> into)
    {
        into.Clear();
        int kk = (int)(c.k % 1000003);
        double t = c.at - TricklesFor;
        for (int j = 0; t < c.at && j < 64; j++)
        {
            float left = (float)(c.at - t) / TricklesFor;
            into.Add(t);
            t += (0.6 + 2.4 * left) * (0.5 + Seeded.Unit(seed, c.stretch, kk * 67 + j, Salt + 8));
        }
    }

    public static float CrackOpen(in Calving c, double world)
    {
        double t = world - c.at;
        if (t < -CracksFor || t >= 0) return 0f;
        return Mathf.Pow(Mathf.Clamp01((float)((t + CracksFor) / CracksFor)), 1.5f);
    }

    public static float Tipped(float since, float falls) => Mathf.Clamp01(since / falls) * Mathf.Clamp01(since / falls);
}
