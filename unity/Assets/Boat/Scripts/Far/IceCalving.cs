using System.Collections.Generic;
using UnityEngine;

// The ice wall calving (W05, unity/docs/sky-and-light.md "The wall calves"): along each 250 m stretch of the face a slab breaks off once in every hour or two, at a time fixed by the seed and the world's clock (D2: no roll, the same on every machine), and always warned of: cracks heard for CracksFor seconds before it goes, coming faster, a dark crack opening round the slab, then ice trickling and spraying from it for TricklesFor seconds; then it tips out and falls, and where it meets the water it throws a ring wave as high as its bulk makes it, which a boat near the foot must ride.
public static class IceCalving
{
    public enum Stage { Quiet, Cracking, Trickling, Falling, Fallen }

    public const float MostThick = 14f, Stretch = 250f, LeastEvery = 3600f, MostEvery = 7200f, CracksFor = 90f, TricklesFor = 25f, Tips = 1.6f, Lasts = 90f;
    public const float LeastWave = 0.6f, MostWave = 3.2f, WavePerVolume = 1f / 9000f, Gravity = 9.81f;
    const int Salt = 7500;

    public const float Leans = 26f, Float = 1.1f, Dives = 0.32f, Settles = 2.5f, Drifts = 0.4f;

    public struct Block
    {
        public float x0, x1, y0, y1;
        public Vector3 middle;
    }

    public struct Pose
    {
        public Vector3 at;
        public Quaternion turn;
        public bool wet;
        public float wetSince;
    }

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
            thick = MostThick - 10f + 10f * e,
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

    public static float EntryOf(int seed, in Calving c, int i, in Block b, float low)
    {
        float t = Tips;
        while (t < 30f && !PoseOf(seed, c, i, b, low, t).wet) t += 0.05f;
        return t;
    }

    public static float Tipped(float since, float falls) => Mathf.Clamp01(since / falls) * Mathf.Clamp01(since / falls);

    public static void Blocks(int seed, in Calving c, float x0, float x1, float low, float top, float thick, List<Block> into)
    {
        into.Clear();
        int kk = (int)(c.k % 1000003);
        float wide = x1 - x0, high = top - low;
        int across = wide < 22f ? 2 : 3, up = high < 35f ? 2 : 3;
        var xs = new float[across + 1];
        var ys = new float[up + 1];
        xs[0] = x0; xs[across] = x1;
        ys[0] = low; ys[up] = top;
        for (int i = 1; i < across; i++) xs[i] = x0 + wide * (i + 0.5f * (Seeded.Unit(seed, c.stretch, kk * 7 + i, Salt + 20) - 0.5f)) / across;
        for (int j = 1; j < up; j++) ys[j] = low + high * (j + 0.5f * (Seeded.Unit(seed, c.stretch, kk * 7 + j, Salt + 21) - 0.5f)) / up;
        for (int i = 0; i < across; i++)
            for (int j = 0; j < up; j++)
                into.Add(new Block
                {
                    x0 = xs[i],
                    x1 = xs[i + 1],
                    y0 = ys[j],
                    y1 = ys[j + 1],
                    middle = new Vector3(0.5f * (xs[i] + xs[i + 1]) - c.x, 0.5f * (ys[j] + ys[j + 1]) - low, 0.5f * thick),
                });
    }

    static Vector3 Leaned(Vector3 r, float degrees) => Quaternion.Euler(-degrees, 0f, 0f) * r;

    public static Pose PoseOf(int seed, in Calving c, int i, in Block b, float low, float since)
    {
        int kk = (int)(c.k % 1000003);
        float tb = Tips;
        if (since <= tb)
        {
            float lean = Leans * Mathf.Clamp01(since / tb) * Mathf.Clamp01(since / tb);
            return new Pose { at = Leaned(b.middle, lean), turn = Quaternion.Euler(-lean, 0f, 0f) };
        }
        float spin = 2f * Leans / tb;
        float jx = Seeded.Unit(seed, c.stretch, kk * 13 + i, Salt + 22) - 0.5f, jy = Seeded.Unit(seed, c.stretch, kk * 13 + i, Salt + 23) - 0.5f, jz = Seeded.Unit(seed, c.stretch, kk * 13 + i, Salt + 24) - 0.5f;
        var start = Leaned(b.middle, Leans);
        var velocity = (Leaned(b.middle, Leans + spin * 0.01f) - start) / 0.01f + new Vector3(jx * 3f, 0f, -1.5f - 2f * (jy + 0.5f));
        var spins = new Vector3(spin * (1f + 0.6f * jx), 40f * jy, 50f * jz);
        float tau = since - tb;
        float a = 0.5f * Gravity, vb = velocity.y, over = Mathf.Max(low + start.y, 0f);
        float entry = (vb + Mathf.Sqrt(vb * vb + 4f * a * over)) / (2f * a);
        var pose = new Pose();
        if (tau <= entry)
        {
            pose.at = start + velocity * tau + Vector3.down * (a * tau * tau);
            var angle = new Vector3(Leans, 0f, 0f) + spins * tau;
            pose.turn = Quaternion.Euler(-angle.x, angle.y, angle.z);
            return pose;
        }
        float wet = tau - entry;
        var atEntry = start + velocity * entry + Vector3.down * (a * entry * entry);
        float hitSpeed = velocity.y - 2f * a * entry;
        var flat = new Vector3(velocity.x, 0f, velocity.z);
        float floatAt = 0.12f * Mathf.Min(b.x1 - b.x0, b.y1 - b.y0);
        float y = -low + floatAt * (1f - Mathf.Exp(-wet)) + Dives * hitSpeed / Float * Mathf.Sin(Float * wet) * Mathf.Exp(-wet / Settles);
        pose.at = new Vector3(atEntry.x, y, atEntry.z) + flat * (1.2f * (1f - Mathf.Exp(-wet / 1.2f))) + new Vector3(0f, 0f, -Drifts * wet);
        var turned = new Vector3(Leans, 0f, 0f) + spins * (entry + 1f - Mathf.Exp(-wet));
        pose.turn = Quaternion.Euler(-turned.x, turned.y, turned.z);
        pose.wet = true;
        pose.wetSince = wet;
        return pose;
    }
}
