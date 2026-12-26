using System;
using UnityEngine;

// The simplest house a building passes for from far off (#1766): two rings and a ridge or, flat, leaning walls and a flat top, their widths and lengths fitted (Fitted) to how wide the whole building is seen at every height from its front and from its side, so an arch, a tent, a hut and a hall with a gable each get their own outline for the same few faces.
public sealed class AfarHouse
{
    const int Dots = 64, Rounds = 7;
    const float FirstStep = 0.2f;

    enum Part { Shoulder, Top, WideLow, WideHigh, WideTop, LongLow, LongHigh, LongTop, Count }

    readonly float[] wide, deep;
    readonly float foot, high, x, z;
    readonly bool flat;
    readonly float[] fit = new float[(int)Part.Count];

    float this[Part p] => fit[(int)p];

    AfarHouse(AfarWhole whole, bool flat)
    {
        this.flat = flat;
        foot = whole.lo.y;
        high = whole.hi.y - whole.lo.y;
        (wide, x) = Rows(whole, Vector3.forward);
        (deep, z) = Rows(whole, Vector3.left);
        float w = Most(wide), d = Most(deep);
        float[] first = flat ? new[] { 0f, high, w, w, w * 0.6f, d, d, d * 0.9f } : new[] { 0.5f * high, high, w, w, 0f, d, d, d * 0.7f };
        first.CopyTo(fit, 0);
    }

    static float Most(float[] rows)
    {
        float most = 0f;
        foreach (float r in rows) most = Mathf.Max(most, r);
        return most;
    }

    static (float[] rows, float middle) Rows(AfarWhole whole, Vector3 toward)
    {
        var view = new AfarView(toward, whole.lo, whole.hi, Dots).Draw(whole.solid);
        return view.Rows();
    }

    static float At(float share, float low, float mid, float top, float shoulder) =>
        share < shoulder ? Mathf.Lerp(low, mid, share / Mathf.Max(1e-3f, shoulder)) : Mathf.Lerp(mid, top, (share - shoulder) / Mathf.Max(1e-3f, 1f - shoulder));

    float Off()
    {
        float off = 0f, top = this[Part.Top], shoulder = this[Part.Shoulder] / top;
        for (int i = 0; i < wide.Length; i++)
        {
            float share = (i + 0.5f) / wide.Length * high / top;
            off += Mathf.Abs(wide[i] - (share > 1f ? 0f : At(share, this[Part.WideLow], this[Part.WideHigh], this[Part.WideTop], shoulder)));
        }
        for (int i = 0; i < deep.Length; i++)
        {
            float share = (i + 0.5f) / deep.Length * high / top;
            off += Mathf.Abs(deep[i] - (share > 1f ? 0f : At(share, this[Part.LongLow], this[Part.LongHigh], this[Part.LongTop], shoulder)));
        }
        return off;
    }

    void Fit()
    {
        float least = Off(), step = FirstStep;
        for (int round = 0; round < Rounds; round++, step *= 0.6f)
            for (int p = flat ? 1 : 0; p < fit.Length; p++)
                foreach (float way in new[] { step, -step })
                {
                    float was = fit[p], reach = p <= (int)Part.Top ? high : p < (int)Part.LongLow ? Most(wide) : Most(deep);
                    fit[p] = Mathf.Clamp(was + way * reach, 0f, reach * 1.05f);
                    float off = this[Part.Shoulder] < this[Part.Top] * 0.95f && this[Part.Top] > 0.3f * high ? Off() : float.MaxValue;
                    if (off < least) least = off;
                    else fit[p] = was;
                }
    }

    public static AfarShape Fitted(AfarWhole whole, bool flat)
    {
        var h = new AfarHouse(whole, flat);
        h.Fit();
        return h.Shape();
    }

    Vector3 Corner(int i, float w, float d, float y) => new(x + (i is 1 or 2 ? 0.5f : -0.5f) * w, foot + y, z + (i < 2 ? 0.5f : -0.5f) * d);

    AfarShape Slab(AfarShape s)
    {
        Vector3 Low(int i) => Corner(i, this[Part.WideHigh], this[Part.LongHigh], 0f);
        Vector3 Top(int i) => Corner(i, this[Part.WideTop], this[Part.LongTop], this[Part.Top]);
        for (int i = 0; i < 4; i++) s.Add(AfarShape.Hard, Low(i), Low((i + 1) % 4), Top((i + 1) % 4), Top(i));
        s.Add(AfarShape.Hard, Top(0), Top(1), Top(2), Top(3));
        return s;
    }

    AfarShape Shape()
    {
        var s = new AfarShape();
        if (flat) return Slab(s);
        bool across = this[Part.WideTop] / Mathf.Max(1e-3f, Most(wide)) > this[Part.LongTop] / Mathf.Max(1e-3f, Most(deep));
        float ridgeWide = across ? this[Part.WideTop] : 0f, ridgeLong = across ? 0f : this[Part.LongTop];
        Vector3 Low(int i) => Corner(i, this[Part.WideLow], this[Part.LongLow], 0f);
        Vector3 Mid(int i) => Corner(i, this[Part.WideHigh], this[Part.LongHigh], this[Part.Shoulder]);
        Vector3 Top(int i) => Corner(i, ridgeWide, ridgeLong, this[Part.Top]);
        for (int i = 0; i < 4; i++)
        {
            int j = (i + 1) % 4;
            s.Add(AfarShape.Hard, Low(i), Low(j), Mid(j), Mid(i));
            s.Add(AfarShape.Hard, Mid(i), Mid(j), Top(j), Top(i));
        }
        return s;
    }
}
