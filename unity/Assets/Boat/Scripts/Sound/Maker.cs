using UnityEngine;

// The plain sums of a sound made from numbers (B05, T179), compiled by Unity and the core alike: a maker's memory between one sample and the next, a recipe (its name, length, seed and sum), and the samples of a one-shot or of a loop whose end is faded into its start, the same every time from the seed (D2).
public struct Maker
{
    public float t, a, b, c, d, e;
    public uint state;

    public float White()
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return (state >> 8) / 8388608f - 1f;
    }

    public float Unit() => (White() + 1f) * 0.5f;
}

public delegate float Sample(ref Maker m);

public readonly struct SoundRecipe
{
    public readonly string name;
    public readonly float seconds;
    public readonly uint seed;
    public readonly Sample make;

    public SoundRecipe(string name, float seconds, uint seed, Sample make)
    {
        this.name = name;
        this.seconds = seconds;
        this.seed = seed;
        this.make = make;
    }

    public float[] Once() => Noise.Make((int)(seconds * Noise.Rate), seed, make);

    public float[] Looped() => Noise.Looped(seconds, seed, make);

    public static SoundRecipe[] Three(string name, uint seed, Sample make, float seconds = 0.3f)
    {
        var made = new SoundRecipe[3];
        for (int i = 0; i < 3; i++)
        {
            float e = i - 1f;
            made[i] = new SoundRecipe(name, seconds, seed + (uint)i, (ref Maker m) =>
            {
                m.e = e;
                return make(ref m);
            });
        }
        return made;
    }
}

public static partial class Noise
{
    public const int Rate = 22050;
    public const float Top = 0.9f;

    public static float[] Looped(float seconds, uint seed, Sample make)
    {
        int n = (int)(seconds * Rate), lap = Rate / 2;
        var made = Make(n + lap, seed, make);
        var data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float f = i < lap ? i / (float)lap : 1f;
            data[i] = made[i] * f + (i < lap ? made[n + i] * (1f - f) : 0f);
        }
        return data;
    }

    public static float[] Make(int n, uint seed, Sample make)
    {
        var data = new float[n];
        var m = new Maker { state = seed * 2654435761u + 1u };
        for (int i = -2000; i < n; i++)
        {
            m.t = Mathf.Max(i, 0) / (float)Rate;
            float v = make(ref m);
            if (i >= 0) data[i] = v;
        }
        float peak = 1e-6f;
        foreach (float v in data) peak = Mathf.Max(peak, Mathf.Abs(v));
        for (int i = 0; i < n; i++) data[i] *= Top / peak;
        return data;
    }

    public static float Rms(float[] data)
    {
        double sum = 0.0;
        foreach (float v in data) sum += v * (double)v;
        return data.Length > 0 ? (float)System.Math.Sqrt(sum / data.Length) : 0f;
    }

    public static float Db(float amplitude) => 20f * Mathf.Log10(Mathf.Max(amplitude, 1e-6f));

    public static float Amplitude(float db) => Mathf.Pow(10f, db / 20f);

    public static float Decay(float t, float seconds) => t < 0f ? 0f : Mathf.Exp(-t / seconds);

    public static float Knock(float t, float hz, float seconds) => Mathf.Sin(t * Mathf.PI * 2f * hz) * Decay(t, seconds);
}
