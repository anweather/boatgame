using System;
using UnityEngine;

// An island file's beaches let out gently (455): the 5e game's file begins its land a metre over the sea, a bank it marks as a line of cliff one cell wide with the sand behind it. Eased gives the same ground with its sand running up from the water's edge at about one in fifteen until it meets the file's own ground, and as gently on under the water; that line becomes sand; rock with no sand behind it, rivers, lakes and every other shore stay as the file has them. Heights are kept in a finer unit, for a gentle slope in the file's own eighths of a metre is a stair. Gentler (#1756, with the river made to be followed) is the same at about one in thirty, twice as broad.
public sealed partial class IsleFileGround
{
    public const float BeachUp = 0.06f, BeachUpBends = 0.0015f, BeachDown = 0.055f, BeachDownBends = 0.0012f;
    public const float EasedInTo = 22f, EasedInEnds = 45f, EasedOutTo = 35f, EasedOutEnds = 100f, MostFilled = 4f;
    public const float GentlerSlope = 0.5f, GentlerBroad = 2.1f, HillFrom = 3f, HillWhole = 11f;
    const int Finer = 8, EdgeSoftened = 2, SandSoftened = 8, SandBehind = 2;

    public static float BeachAt(float ashore) => ashore >= 0f ? ashore * (BeachUp + BeachUpBends * ashore) : ashore * (BeachDown - BeachDownBends * ashore);

    public IsleFileGround Eased(bool gentler = false)
    {
        float slope = gentler ? GentlerSlope : 1f, broad = gentler ? GentlerBroad : 1f;
        var fromTheSea = Inland();
        var ashore = Softened(fromTheSea, EdgeSoftened);
        var edges = Edges();
        var covered = Covered(edges);
        var sandy = Softened(SandyShores(edges, covered), SandSoftened);
        var eased = new short[heights.Length];
        int most = int.MinValue, least = int.MaxValue;
        for (int k = 0; k < eased.Length; k++)
        {
            float was = heights[k] * unit, now = Stays(covered[k]) ? was : EasedTo(was, ashore[k], sandy[k], slope, broad, gentler);
            eased[k] = (short)Mathf.Clamp(Mathf.RoundToInt(now / unit * Finer), short.MinValue, short.MaxValue);
            most = Math.Max(most, eased[k]);
            least = Math.Min(least, eased[k]);
        }
        return new IsleFileGround(w, h, cell, unit / Finer, most, least, eased, covered, palette) { inland = fromTheSea };
    }

    static bool Stays(byte look) => look is (byte)MadeLook.Cliff or (byte)MadeLook.River or (byte)MadeLook.Lake;

    bool Edge(int k)
    {
        const byte Sea = (byte)MadeLook.Sea;
        int x = k % w, y = k / w;
        if (looks[k] == Sea) return false;
        for (int j = Math.Max(y - 1, 0); j <= Math.Min(y + 1, h - 1); j++)
            for (int i = Math.Max(x - 1, 0); i <= Math.Min(x + 1, w - 1); i++)
                if (looks[j * w + i] == Sea) return true;
        return false;
    }

    bool[] Edges()
    {
        var edges = new bool[looks.Length];
        for (int k = 0; k < edges.Length; k++) edges[k] = Edge(k);
        return edges;
    }

    bool SandNear(int k)
    {
        int x = k % w, y = k / w;
        for (int j = Math.Max(y - SandBehind, 0); j <= Math.Min(y + SandBehind, h - 1); j++)
            for (int i = Math.Max(x - SandBehind, 0); i <= Math.Min(x + SandBehind, w - 1); i++)
                if (looks[j * w + i] == (byte)MadeLook.Beach) return true;
        return false;
    }

    byte[] Covered(bool[] edges)
    {
        var covered = (byte[])looks.Clone();
        for (int k = 0; k < covered.Length; k++)
            if (looks[k] == (byte)MadeLook.Cliff && edges[k] && SandNear(k)) covered[k] = (byte)MadeLook.Beach;
        return covered;
    }

    static float EasedTo(float was, float ashore, float sandy, float slope, float broad, bool sparesHills)
    {
        float share = sandy * (ashore >= 0f ? 1f - Mathf.SmoothStep(0f, 1f, (ashore / broad - EasedInTo) / (EasedInEnds - EasedInTo)) : 1f - Mathf.SmoothStep(0f, 1f, (-ashore / broad - EasedOutTo) / (EasedOutEnds - EasedOutTo)));
        if (share <= 0f) return was;
        float beach = BeachAt(ashore) * slope;
        if (sparesHills && ashore >= 0f) share *= 1f - Mathf.SmoothStep(0f, 1f, (was - beach - HillFrom) / (HillWhole - HillFrom));
        return ashore >= 0f ? was + share * Mathf.Min(beach - was, 0f) : was + share * Mathf.Clamp(beach - was, 0f, MostFilled);
    }

    float[] SandyShores(bool[] edges, byte[] covered)
    {
        var sandy = new float[w * h];
        var d = new float[w * h];
        for (int k = 0; k < d.Length; k++)
        {
            d[k] = edges[k] ? 0f : 1e6f;
            sandy[k] = edges[k] && covered[k] == (byte)MadeLook.Beach ? 1f : 0f;
        }
        void Take(int k, int from, float step)
        {
            if (d[from] + step >= d[k]) return;
            d[k] = d[from] + step;
            sandy[k] = sandy[from];
        }
        const float Across = 1.41421356f;
        for (int y = 1; y < h; y++)
            for (int x = 1; x < w - 1; x++)
            {
                int k = y * w + x;
                Take(k, k - 1, 1f);
                Take(k, k - w, 1f);
                Take(k, k - w - 1, Across);
                Take(k, k - w + 1, Across);
            }
        for (int y = h - 2; y >= 0; y--)
            for (int x = w - 2; x > 0; x--)
            {
                int k = y * w + x;
                Take(k, k + 1, 1f);
                Take(k, k + w, 1f);
                Take(k, k + w + 1, Across);
                Take(k, k + w - 1, Across);
            }
        return sandy;
    }

    float[] Softened(float[] from, int reach)
    {
        var across = new float[from.Length];
        var to = new float[from.Length];
        for (int y = 0; y < h; y++) SoftenedRow(from, across, y * w, 1, w, reach);
        for (int x = 0; x < w; x++) SoftenedRow(across, to, x, w, h, reach);
        return to;
    }

    static void SoftenedRow(float[] from, float[] to, int first, int apart, int n, int reach)
    {
        double sum = 0.0;
        for (int i = -reach; i <= reach; i++) sum += from[first + Mathf.Clamp(i, 0, n - 1) * apart];
        for (int i = 0; i < n; i++)
        {
            to[first + i * apart] = (float)(sum / (2 * reach + 1));
            sum += from[first + Mathf.Min(i + reach + 1, n - 1) * apart] - from[first + Mathf.Max(i - reach, 0) * apart];
        }
    }
}
