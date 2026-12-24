using System.Collections.Generic;
using UnityEngine;

// The plain mixer of what hands and feet touch (223, -ears): a sound is a short list of real pieces laid in time (TouchLaid: which set, which piece, when, how loud, how fast, how dulled, a footfall's heel or its toe alone, how much of it), added into one stretch of samples; and which piece comes next, never the one just heard, by a count and a seed.
public enum FootPart { Whole, Heel, Toe }

public struct TouchLaid
{
    public TouchSet set;
    public int piece;
    public FootPart part;
    public float at, loud, pitch, cut, lasts;

    public TouchLaid(TouchSet set, int piece, float at, float loud, float pitch = 1f, float cut = 0f, FootPart part = FootPart.Whole, float lasts = 0f)
    {
        this.set = set;
        this.piece = piece;
        this.at = at;
        this.loud = loud;
        this.pitch = pitch;
        this.cut = cut;
        this.part = part;
        this.lasts = lasts;
    }
}

public static class TouchMixer
{
    public const int Seed = 223;
    public const float Longest = 2.4f, Joint = 0.012f, Top = 0.9f;

    public static int Pieces(TouchSet set) => TouchPieces.All[(int)set].Length / 3;

    public static float Jig(int count, int salt) => 2f * Seeded.Unit(Seed, count, salt) - 1f;

    public static float Share(int count, int salt) => Seeded.Unit(Seed, count, salt);

    public static int Take(TouchSet set, int count)
    {
        int n = Pieces(set);
        if (n < 2) return 0;
        int block = count / n, k = count % n;
        int now = Drawn(set, n, block, k);
        if (block == 0 || k > 1) return now;
        bool again = Drawn(set, n, block, 0) == Drawn(set, n, block - 1, n - 1);
        return again && n > 2 ? Drawn(set, n, block, 1 - k) : now;
    }

    static int Drawn(TouchSet set, int n, int block, int k)
    {
        float mine = float.NegativeInfinity;
        int at = 0;
        float under = float.PositiveInfinity;
        for (int turn = 0; turn <= k; turn++)
        {
            mine = float.NegativeInfinity;
            for (int i = 0; i < n; i++)
            {
                float v = Seeded.Unit(Seed + 7 * (int)set, block, i) + i * 1e-6f;
                if (v < under && v > mine)
                {
                    mine = v;
                    at = i;
                }
            }
            under = mine;
        }
        return at;
    }

    public static float Ends(List<TouchLaid> all)
    {
        float ends = 0f;
        foreach (var l in all) ends = Mathf.Max(ends, l.at + Lasts(l));
        return Mathf.Min(ends, Longest);
    }

    static void Bounds(in TouchLaid l, out int from, out int length)
    {
        var row = TouchPieces.All[(int)l.set];
        int k = l.piece * 3, whole = row[k + 1], heel = Mathf.Clamp(row[k + 2], 1, whole), joint = (int)(Joint * Noise.Rate);
        from = row[k];
        length = whole;
        if (l.part == FootPart.Heel) length = Mathf.Min(whole, heel + joint);
        if (l.part != FootPart.Toe) return;
        int skipped = Mathf.Max(0, Mathf.Min(heel, whole - 2 * joint) - joint);
        from += skipped;
        length = whole - skipped;
    }

    public static float Lasts(in TouchLaid l)
    {
        Bounds(l, out _, out int length);
        float seconds = length / (Mathf.Max(l.pitch, 0.1f) * Noise.Rate);
        return l.lasts > 0f ? Mathf.Min(seconds, l.lasts) : seconds;
    }

    public static int Mix(HeldSamples bank, List<TouchLaid> all, float[] into)
    {
        System.Array.Clear(into, 0, into.Length);
        int end = 0;
        foreach (var l in all) end = Mathf.Max(end, Lay(bank, l, into));
        for (int i = 0; i < end; i++)
            if (into[i] > Top || into[i] < -Top) into[i] = Mathf.Sign(into[i]) * (Top + (1f - Top) * (float)System.Math.Tanh((Mathf.Abs(into[i]) - Top) / (1f - Top)));
        return end;
    }

    static int Lay(HeldSamples bank, in TouchLaid l, float[] into)
    {
        if (l.loud <= 1e-4f) return 0;
        Bounds(l, out int from, out int length);
        int first = Mathf.Max(0, (int)(l.at * Noise.Rate)), n = Mathf.Min((int)(Lasts(l) * Noise.Rate), into.Length - first);
        if (n <= 1) return 0;
        bool shut = l.part == FootPart.Heel || l.lasts > 0f, opens = l.part == FootPart.Toe;
        int joint = Mathf.Max(1, Mathf.Min((int)(Joint * Noise.Rate), n / 2)), closing = l.lasts > 0f ? Mathf.Max(joint, n / 3) : joint;
        float k = l.cut > 0f ? Noise.Pass(Mathf.Min(l.cut, Noise.Rate * 0.45f)) : 1f, a = 0f, b = 0f, read = 0f;
        for (int i = 0; i < n; i++)
        {
            int j = (int)read;
            float f = read - j;
            int p = from + Mathf.Min(j, length - 1), q = from + Mathf.Min(j + 1, length - 1);
            float v = bank[p] + (bank[q] - bank[p]) * f;
            read += l.pitch;
            if (opens && i < joint) v *= i / (float)joint;
            if (shut && n - i < closing) v *= (n - i) / (float)closing;
            a += (v - a) * k;
            b += (a - b) * k;
            into[first + i] += b * l.loud;
        }
        return first + n;
    }
}
