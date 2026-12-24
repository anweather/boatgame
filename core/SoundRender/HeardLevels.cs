using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How far off each new sound can be told from what is always there (what one hears): the loudest fifth of a second of it in each third of an octave, at its own level and falling off as the game lets it, against the same bands of the sea, the wind, the surf and the leaves at that place and hour; heard as far as any band of it stands out by StandsOut and is over the least an ear hears there, with the game played so loud that its loudest is FullScale dB. A sum, not an ear.
public static class HeardLevels
{
    public const int Window = 4096;
    public const float StandsOut = 0f, Lowest = 40f;

    public static readonly float[] Bands = Enumerable.Range(0, 24).Select(k => Lowest * Mathf.Pow(2f, k / 3f)).ToArray();

    public static float[] Loudest(float[] x) => Of(x, true);

    public static float[] Usual(float[] x) => Of(x, false);

    static float[] Of(float[] x, bool most)
    {
        var all = new List<float[]>();
        for (int from = 0; from == 0 || from + Window <= x.Length; from += most ? Window / 4 : Window) all.Add(Window_(x, from));
        var bands = new float[Bands.Length];
        for (int b = 0; b < bands.Length; b++) bands[b] = most ? all.Max(a => a[b]) : all.Average(a => a[b]);
        return bands;
    }

    static float[] Window_(float[] x, int from)
    {
        var re = new double[Window];
        var im = new double[Window];
        for (int i = 0; i < Window && from + i < x.Length; i++) re[i] = x[from + i] * (0.5 - 0.5 * Math.Cos(2.0 * Math.PI * i / Window));
        Turned(re, im);
        var bands = new float[Bands.Length];
        for (int k = 1; k < Window / 2; k++)
        {
            float hz = k * Noise.Rate / (float)Window;
            int b = (int)Math.Round(3.0 * Math.Log2(hz / Lowest));
            if (b >= 0 && b < bands.Length) bands[b] += (float)((re[k] * re[k] + im[k] * im[k]) * 16.0 / 3.0 / Window / Window);
        }
        return bands;
    }

    static void Turned(double[] re, double[] im)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i < j) (re[i], re[j], im[i], im[j]) = (re[j], re[i], im[j], im[i]);
        }
        for (int len = 2; len <= n; len <<= 1)
            for (int i = 0; i < n; i += len)
                for (int k = 0; k < len / 2; k++)
                {
                    double a = -2.0 * Math.PI * k / len, c = Math.Cos(a), s = Math.Sin(a);
                    int p = i + k, q = p + len / 2;
                    double r = re[q] * c - im[q] * s, m = re[q] * s + im[q] * c;
                    (re[q], im[q], re[p], im[p]) = (re[p] - r, im[p] - m, re[p] + r, im[p] + m);
                }
    }

    static readonly float[] heardFrom = { 51f, 44f, 37f, 31.5f, 26.5f, 22f, 18f, 14.4f, 11.4f, 8.6f, 6.2f, 4.4f, 3f, 2.2f, 2.4f, 3.5f, 1.7f, -1.3f, -4.2f, -6f, -5.4f, -1.5f, 6f, 12.6f };
    public const float FullScale = 85f;

    public static float Threshold(int band) => heardFrom[band] - FullScale;

    public static float Db(float power) => 10f * Mathf.Log10(power + 1e-14f);

    public static (float over, float hz) Over(float[] sound, float gain, float[] bed)
    {
        float best = -200f, at = 0f;
        for (int b = 0; b < sound.Length; b++)
        {
            float over = Db(sound[b] * gain * gain) - Db(bed[b]);
            if (Db(sound[b] * gain * gain) > Threshold(b) && over > best) (best, at) = (over, Bands[b]);
        }
        return (best, at);
    }

    public static float HeardTo(float[] sound, Func<float, float> gain, float[] bed)
    {
        float last = 0f;
        for (float d = 1f; d < 2000f; d *= 1.03f)
            if (Over(sound, gain(d), bed).over > StandsOut) last = d;
        return last;
    }
}
