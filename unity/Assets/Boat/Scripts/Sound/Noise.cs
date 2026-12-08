using UnityEngine;

// Sounds made from numbers, with no recordings (B05): a maker's memory between one sample and the next, loops whose end is faded into their start, and one-shots, all at one rate and the same every time from their seed (D2).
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

public static class Noise
{
    public const int Rate = 22050;
    public const float Top = 0.9f;

    public static AudioClip Loop(string name, float seconds, uint seed, Sample make)
    {
        int n = (int)(seconds * Rate), lap = Rate / 2;
        var made = Make(n + lap, seed, make);
        var data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float f = i < lap ? i / (float)lap : 1f;
            data[i] = made[i] * f + (i < lap ? made[n + i] * (1f - f) : 0f);
        }
        return Clip(name, data);
    }

    public static AudioClip Once(string name, float seconds, uint seed, Sample make)
    {
        if (readying)
        {
            readied = Make((int)(seconds * Rate), seed, make);
            return null;
        }
        if (ahead.TryGetValue(name, out var early))
        {
            ahead.Remove(name);
            if (early.IsCompleted && !early.IsFaulted && early.Result != null) return Clip(name, early.Result);
        }
        return Clip(name, Make((int)(seconds * Rate), seed, make));
    }

    public static AudioClip Once(string name, System.Func<float[]> samples)
    {
        if (readying)
        {
            readied = samples();
            return null;
        }
        if (ahead.TryGetValue(name, out var early))
        {
            ahead.Remove(name);
            if (early.IsCompleted && !early.IsFaulted && early.Result != null) return Clip(name, early.Result);
        }
        return Clip(name, samples());
    }

    static readonly System.Collections.Generic.Dictionary<string, System.Threading.Tasks.Task<float[]>> ahead = new();

    [System.ThreadStatic] static bool readying;
    [System.ThreadStatic] static float[] readied;

    public static bool MadeAhead(string name) => ahead.ContainsKey(name);

    public static void Ahead(string name, System.Func<AudioClip> once)
    {
        if (ahead.ContainsKey(name)) return;
        ahead[name] = System.Threading.Tasks.Task.Run(() =>
        {
            readying = true;
            readied = null;
            try
            {
                once();
                return readied;
            }
            finally
            {
                readying = false;
            }
        });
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

    public static AudioClip Clip(string name, float[] data)
    {
        var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.hideFlags = HideFlags.DontSave;
        clip.SetData(data, 0);
        return clip;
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
