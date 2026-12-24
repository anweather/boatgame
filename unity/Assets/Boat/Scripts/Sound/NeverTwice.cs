using System;
using UnityEngine;

// A loop that does not come round (-ears): one clip read as an endless run of stretches, each begun at another place in it and laid over the last for a while, at equal power. The places and lengths come from the seed and the count, so every machine hears the same; a stretch never begins near where one of the last few did, so the wave that stood out a minute ago comes back at no steady time, if at all.
public readonly struct HeardStretch
{
    public readonly double at, from, lasts;

    public HeardStretch(double at, double from, double lasts)
    {
        this.at = at;
        this.from = from;
        this.lasts = lasts;
    }

    public double Ends => at + lasts;
}

public sealed class NeverTwice
{
    public const double Least = 7.0, Most = 19.0, Over = 1.6, Worth = 10.0;
    public const int Remembers = 4, Tries = 12;

    readonly int seed;
    readonly double long_;
    readonly double[] last = new double[Remembers];
    int k;

    public HeardStretch Now { get; private set; }

    public NeverTwice(int seed, double seconds)
    {
        this.seed = seed;
        long_ = seconds;
        for (int i = 0; i < last.Length; i++) last[i] = double.NaN;
        Now = Next(-Over);
    }

    public HeardStretch After()
    {
        Now = Next(Now.Ends - Over);
        return Now;
    }

    HeardStretch Next(double at)
    {
        double lasts = Math.Min(Least + (Most - Least) * Seeded.Unit(seed, k, 1), long_ * 0.6), from = 0.0, best = -1.0;
        for (int t = 0; t < Tries; t++)
        {
            double tried = Seeded.Unit(seed, k, 2 + t) * long_, near = long_;
            foreach (double was in last)
                if (!double.IsNaN(was)) near = Math.Min(near, Apart(tried, was));
            if (near <= best) continue;
            best = near;
            from = tried;
        }
        last[k % Remembers] = from;
        k++;
        return new HeardStretch(at, from, lasts);
    }

    double Apart(double a, double b)
    {
        double d = Math.Abs(a - b) % long_;
        return Math.Min(d, long_ - d);
    }

    static readonly (string group, float by)[] loose = { ("Song", 0f), ("Bell", 0f), ("Murmur", 0f), ("Switch", 0f), ("Hurry", 0f), ("Charm", 0f), ("Whale", 0f), ("Legend", 0f), ("Landing", 0.09f), ("Birds", 0.05f) };

    public const float Loose = 0.03f, LooseDb = 1.5f;

    public static float Jig(string group, int count, int salt)
    {
        float by = Loose;
        foreach (var (name, own) in loose) if (name == group) by = own;
        if (by <= 0f) return 1f;
        float turn = 2f * Seeded.Unit(4177 + group.Length * 31 + group[0], count, salt) - 1f;
        return salt == 0 ? 1f + by * turn : Noise.Amplitude(LooseDb * turn);
    }

    public static float Share(double since, double lasts)
    {
        if (since < 0.0 || since > lasts) return 0f;
        float x = Mathf.Clamp01((float)(Math.Min(since, lasts - since) / Over));
        return Mathf.Sin(x * Mathf.PI * 0.5f);
    }
}
