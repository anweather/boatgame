using UnityEngine;

// The plain sums of a sound made from numbers (B05, T179), compiled by Unity and the core alike: a maker's memory between one sample and the next, a recipe (its name, length, seed and sum), and the samples of a one-shot or of a loop whose end is faded into its start, the same every time from the seed (D2).
public struct Maker
{
    public float t, a, b, c, d, e;
    public uint state;
    public float[] bank;

    public float[] Bank(int n) => bank ??= new float[n];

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
    public readonly float rms;

    public SoundRecipe(string name, float seconds, uint seed, Sample make, float rms = 0f)
    {
        this.name = name;
        this.seconds = seconds;
        this.seed = seed;
        this.make = make;
        this.rms = rms;
    }

    public float[] Once() => Noise.Make((int)(seconds * Noise.Rate), seed, make, rms);

    public float[] Looped() => Noise.Looped(seconds, seed, make, rms);

    public static SoundRecipe[] Three(string name, uint seed, Sample make, float seconds = 0.3f) => Takes(name, seed, 3, make, seconds);

    public static SoundRecipe[] Takes(string name, uint seed, int count, Sample make, float seconds = 0.3f)
    {
        var made = new SoundRecipe[count];
        for (int i = 0; i < count; i++)
        {
            float e = count > 1 ? i * 2f / (count - 1) - 1f : 0f;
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

    public static float[] Looped(float seconds, uint seed, Sample make, float rms = 0f)
    {
        int n = (int)(seconds * Rate), lap = Rate / 2;
        var made = Make(n + lap, seed, make, rms);
        var data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float f = i < lap ? i / (float)lap : 1f;
            data[i] = made[i] * f + (i < lap ? made[n + i] * (1f - f) : 0f);
        }
        return data;
    }

    public static float[] Make(int n, uint seed, Sample make, float rms = 0f)
    {
        var data = new float[n];
        var m = new Maker { state = seed * 2654435761u + 1u };
        for (int i = -2000; i < n; i++)
        {
            m.t = Mathf.Max(i, 0) / (float)Rate;
            float v = make(ref m);
            if (i >= 0) data[i] = v;
        }
        if (rms > 0f)
        {
            float gain = rms / Mathf.Max(Rms(data), 1e-9f);
            for (int i = 0; i < n; i++) data[i] = Top * (float)System.Math.Tanh(data[i] * gain / Top);
            return data;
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

    public static float Pass(float hz) => 1f - Mathf.Exp(-2f * Mathf.PI * hz / Rate);

    public static float Low(ref float held, float x, float k) => held += (x - held) * k;

    public static Vector2 Slow(float seconds)
    {
        float k = 1f / (seconds * Rate);
        return new Vector2(k, Mathf.Sqrt((2f - k) / k) * 1.732f);
    }

    public static float Wander(ref float held, float white, Vector2 slow)
    {
        held += (white - held) * slow.x;
        return held * slow.y;
    }

    public const int Mode = 5;

    public static float Hit(float t, float width) => t < 0f || t > width ? 0f : Mathf.Sin(t / width * Mathf.PI);

    public static void Tune(float[] s, int mode, float hz, float seconds, float gain)
    {
        int k = mode * Mode;
        float w = 2f * Mathf.PI * Mathf.Min(hz, Rate * 0.45f) / Rate, r = Mathf.Exp(-1f / (seconds * Rate));
        s[k] = 0f;
        s[k + 1] = 0f;
        s[k + 2] = 2f * r * Mathf.Cos(w);
        s[k + 3] = r * r;
        s[k + 4] = gain * Mathf.Sin(w);
    }

    public static void Retune(float[] s, int mode, float hz, float seconds, float gain)
    {
        int k = mode * Mode;
        float w = 2f * Mathf.PI * Mathf.Min(hz, Rate * 0.45f) / Rate, r = Mathf.Exp(-1f / (seconds * Rate));
        s[k + 2] = 2f * r * Mathf.Cos(w);
        s[k + 3] = r * r;
        s[k + 4] = gain * Mathf.Sin(w);
    }

    public static float Voiced(ref Maker m, float[] s, int at, float hz, float jitter, float shimmer)
    {
        s[at] += s[at + 1] / Rate;
        if (s[at + 1] <= 0f) s[at + 1] = hz;
        if (s[at] < 1f) return 0f;
        s[at] -= 1f;
        s[at + 1] = hz * (1f + jitter * m.White());
        return 1f + shimmer * m.White();
    }

    public static void Tune(ref Maker m, int from, float[] hz, float[] seconds, float[] gain, float spread)
    {
        for (int i = 0; i < hz.Length; i++) Tune(m.bank, from + i, hz[i] * (1f + spread * m.White()), seconds[i] * (0.85f + 0.3f * m.Unit()), gain[i] * Mathf.Sqrt(seconds[0] / seconds[i]));
    }

    public static float Ring(float[] s, int from, int modes, float x)
    {
        float sum = 0f;
        for (int k = from * Mode, end = (from + modes) * Mode; k < end; k += Mode)
        {
            float y = s[k + 2] * s[k] - s[k + 3] * s[k + 1] + x;
            s[k + 1] = s[k];
            s[k] = y;
            sum += s[k + 4] * y;
        }
        return sum;
    }

    public const int BubbleSlots = 16, BubbleBank = 7 * BubbleSlots + 2, BubbleTurn = 32;

    public static float Bubbles(ref Maker m, float[] s, int at, float perSecond, float lowHz, float highHz, float rise) => Bubbles(ref m, s, at, perSecond, lowHz, highHz, rise, 10f, 30f);

    public static float Bubbles(ref Maker m, float[] s, int at, float perSecond, float lowHz, float highHz, float rise, float leastRing, float mostRing)
    {
        int end = at + 7 * BubbleSlots;
        if (m.Unit() < perSecond / Rate)
        {
            int k = at + 7 * (int)s[end];
            s[end] = (s[end] + 1f) % BubbleSlots;
            float hz = lowHz * Mathf.Pow(highHz / lowHz, m.Unit());
            float w = 2f * Mathf.PI * hz / Rate;
            float r = Mathf.Exp(-Mathf.PI * hz / ((leastRing + (mostRing - leastRing) * m.Unit()) * Rate));
            s[k] = Mathf.Sqrt(lowHz / hz) * (0.3f + 0.7f * m.Unit()) * Mathf.Sin(w);
            s[k + 1] = 0f;
            s[k + 2] = 2f * r * Mathf.Cos(w);
            s[k + 3] = r * r;
            s[k + 4] = w;
            s[k + 5] = r;
            s[k + 6] = w * (1f + rise);
        }
        bool turn = ++s[end + 1] >= BubbleTurn;
        if (turn) s[end + 1] = 0f;
        float sum = 0f;
        for (int k = at; k < end; k += 7)
        {
            float y1 = s[k], y2 = s[k + 1];
            if (Mathf.Abs(y1) + Mathf.Abs(y2) < 1e-4f) continue;
            float y = s[k + 2] * y1 - s[k + 3] * y2;
            s[k + 1] = y1;
            s[k] = y;
            sum += y;
            if (turn)
            {
                s[k + 4] = Mathf.Min(s[k + 4] * (1f + rise * BubbleTurn * (1f - s[k + 5])), s[k + 6]);
                s[k + 2] = 2f * s[k + 5] * Mathf.Cos(s[k + 4]);
            }
        }
        return sum;
    }
}
