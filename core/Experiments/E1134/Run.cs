// E1134's run and its measures: both sails stepped together at 60 a second over 28 s (4 s settling, 12 s steady wind, 12 s gusting), every frame kept, and from those the belly, the flogging's size and pace, how fast its folds travel aft, how far the sail swings with the roll, and how much the cloth's seams stretch.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class Run
{
    public const float Dt = 1f / 60f;
    public const int Mid = SailShape.Up / 2;

    public readonly Rig rig, drawn;
    public readonly int passes;
    public readonly float density;
    public readonly List<float> times = new();
    public readonly List<Vector3[]> sums = new(), cloth = new();
    public readonly List<float> stretchMean = new(), stretchMost = new(), fastest = new();
    public bool broken;

    Run(Rig rig, int passes, float density)
    {
        this.rig = rig;
        drawn = rig.Drawn;
        this.passes = passes;
        this.density = density;
    }

    public static Run Go(Rig rig, int passes = 8, float density = 0.3f, float hitchAt = -1f, float hitch = 0f, float until = Rig.End, float bend = 0.1f, float cut = 0f, bool split = false)
    {
        var run = new Run(rig, passes, density);
        var a = new SumsSail(run.drawn);
        var b = new ClothSail(rig, passes, density, bend, cut);
        float t = 0f;
        bool hitched = false;
        while (t < until)
        {
            float dt = Dt;
            if (!hitched && hitchAt >= 0f && t >= hitchAt)
            {
                dt = hitch;
                hitched = true;
            }
            t += dt;
            a.Step(t, dt);
            int parts = split ? Mathf.CeilToInt(dt / Dt - 1e-3f) : 1;
            for (int p = 1; p <= parts; p++) b.Step(t - dt + dt * p / parts, dt / parts);
            run.times.Add(t);
            run.sums.Add((Vector3[])a.world.Clone());
            run.cloth.Add((Vector3[])b.now.Clone());
            var (mean, most) = b.Stretch();
            run.stretchMean.Add(mean);
            run.stretchMost.Add(most);
            run.fastest.Add(b.FastestPoint());
            if (b.Broken()) run.broken = true;
        }
        return run;
    }

    public List<Vector3[]> Of(bool isCloth) => isCloth ? cloth : sums;

    public Rig RigOf(bool isCloth) => isCloth ? rig : drawn;

    public int Frame(float t)
    {
        int k = times.BinarySearch(t);
        return k < 0 ? Math.Min(~k, times.Count - 1) : k;
    }

    public float[] Side(bool isCloth, int i, int j, float from, float to)
    {
        var frames = Of(isCloth);
        int f0 = Frame(from), f1 = Frame(to);
        var s = new float[f1 - f0];
        for (int f = f0; f < f1; f++) s[f - f0] = RigOf(isCloth).Unrolled(frames[f][ClothSail.At(i, j)], times[f]);
        return s;
    }

    public float[] MeanSide(bool isCloth, float from, float to)
    {
        var frames = Of(isCloth);
        int f0 = Frame(from), f1 = Frame(to);
        var s = new float[f1 - f0];
        for (int f = f0; f < f1; f++)
        {
            float sum = 0f;
            int n = 0;
            for (int j = 0; j < SailShape.Up; j++)
                for (int i = 1; i <= SailShape.Across; i++)
                {
                    sum += RigOf(isCloth).Unrolled(frames[f][ClothSail.At(i, j)], times[f]);
                    n++;
                }
            s[f - f0] = sum / n;
        }
        return s;
    }

    public static float Mean(float[] s)
    {
        double sum = 0;
        foreach (var v in s) sum += v;
        return (float)(sum / Math.Max(1, s.Length));
    }

    public static float[] Quick(float[] s, int over = 60)
    {
        var o = new float[s.Length];
        for (int k = 0; k < s.Length; k++)
        {
            int a = Math.Max(0, k - over / 2), b = Math.Min(s.Length, k + over / 2);
            double sum = 0;
            for (int m = a; m < b; m++) sum += s[m];
            o[k] = s[k] - (float)(sum / (b - a));
        }
        return o;
    }

    public static float Rms(float[] s)
    {
        double sum = 0;
        foreach (var v in s) sum += v * v;
        return (float)Math.Sqrt(sum / Math.Max(1, s.Length));
    }

    public static float Peak(float[] s, float low = 0.6f, float high = 15f)
    {
        float best = 0f, at = 0f;
        int n = s.Length;
        for (float f = low; f <= high; f += 0.05f)
        {
            double re = 0, im = 0;
            for (int k = 0; k < n; k++)
            {
                double hann = 0.5 - 0.5 * Math.Cos(2 * Math.PI * k / (n - 1));
                double ph = 2 * Math.PI * f * k * Dt;
                re += s[k] * hann * Math.Cos(ph);
                im += s[k] * hann * Math.Sin(ph);
            }
            float p = (float)(re * re + im * im);
            if (p > best)
            {
                best = p;
                at = f;
            }
        }
        return at;
    }

    public static (float amplitude, float lagDegrees) AtRoll(float[] s, float from)
    {
        double re = 0, im = 0;
        int n = s.Length;
        for (int k = 0; k < n; k++)
        {
            double ph = 2 * Math.PI * (from + k * Dt) / Rig.RollPeriod;
            re += s[k] * Math.Sin(ph);
            im += s[k] * Math.Cos(ph);
        }
        float amp = (float)(2 * Math.Sqrt(re * re + im * im) / n);
        float lag = (float)(-Math.Atan2(im, re) * 180 / Math.PI);
        return (amp, lag);
    }

    public (float speed, float match) Travel(bool isCloth, float from, float to, int i1 = 6, int i2 = 18)
    {
        int most = 30;
        var score = new double[2 * most + 1];
        double norm = 0;
        for (int j = 3; j <= SailShape.Up - 3; j++)
        {
            var a = Quick(Side(isCloth, i1, j, from, to), 30);
            var b = Quick(Side(isCloth, i2, j, from, to), 30);
            double aa = 0, bb = 0;
            for (int k = 0; k < a.Length; k++)
            {
                aa += a[k] * a[k];
                bb += b[k] * b[k];
            }
            norm += Math.Sqrt(aa * bb);
            for (int lag = -most; lag <= most; lag++)
            {
                double sum = 0;
                for (int k = Math.Max(0, -lag); k < a.Length && k + lag < b.Length; k++) sum += a[k] * b[k + lag];
                score[lag + most] += sum;
            }
        }
        int best = 0;
        for (int lag = -most; lag <= most; lag++)
            if (score[lag + most] > score[best + most]) best = lag;
        float match = norm > 0 ? (float)(score[best + most] / norm) : 0f;
        float apart = Rig.Wide * (i2 - i1) / SailShape.Across;
        float speed = best == 0 ? float.PositiveInfinity : apart / (best * Dt);
        return (speed, match);
    }

    public float SailFlog(bool isCloth, float from, float to)
    {
        double sum = 0;
        int n = 0;
        for (int j = 0; j < SailShape.Up; j += 2)
            for (int i = 2; i <= SailShape.Across; i += 2)
            {
                sum += Rms(Quick(Side(isCloth, i, j, from, to)));
                n++;
            }
        return (float)(sum / n);
    }

    public float WorstStretch(float from, float to)
    {
        float most = 0f;
        for (int f = Frame(from); f < Frame(to); f++) most = Mathf.Max(most, stretchMost[f]);
        return most;
    }

    public float AverageStretch(float from, float to)
    {
        double sum = 0;
        int f0 = Frame(from), f1 = Frame(to);
        for (int f = f0; f < f1; f++) sum += stretchMean[f];
        return (float)(sum / Math.Max(1, f1 - f0));
    }

    public float LowestPoint(bool isCloth, float from, float to)
    {
        float low = float.PositiveInfinity;
        var frames = Of(isCloth);
        for (int f = Frame(from); f < Frame(to); f++)
            foreach (var p in frames[f]) low = Mathf.Min(low, p.y);
        return low;
    }

    public long Fingerprint()
    {
        long h = 17;
        foreach (var frame in cloth)
            foreach (var p in frame) h = h * 31 + BitConverter.SingleToInt32Bits(p.x) * 7 + BitConverter.SingleToInt32Bits(p.y) * 13 + BitConverter.SingleToInt32Bits(p.z);
        return h;
    }
}
