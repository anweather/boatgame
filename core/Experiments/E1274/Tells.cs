// What a far outline has to know it by (#1274), by plain rules in the game's pixels: a peak that stands clear of the rest, a notch between two tops, a cliff at one end, a flat top, or a colour of its own among the islands; an outline under 4 pixels high has nothing.
using System.Collections.Generic;
using UnityEngine;

public static class Tells
{
    public const float Least = 4f, Clear = 3f, ClearShare = 0.25f, PeakNarrow = 0.3f, CliffShare = 0.5f, FlatShare = 0.35f, FlatWithin = 1f, OwnColour = 12f;
    public static readonly string[] Names = { "peak", "notch", "cliff", "flat top" };

    public static bool[] Of(Outline o)
    {
        var found = new bool[4];
        if (o.top < Least || o.Width < 5) return found;
        float clear = Mathf.Max(Clear, o.top * ClearShare);
        int at = 0, w = o.Width;
        for (int k = 0; k < w; k++)
            if (o.tops[k] > o.tops[at]) at = k;
        int a = at, b = at;
        while (a > 0 && o.tops[a] > o.top - clear) a--;
        while (b < w - 1 && o.tops[b] > o.top - clear) b++;
        found[0] = b - a <= Mathf.Max(w * PeakNarrow * 0.5f, 3f);
        float before = 0f, deepest = 0f;
        var after = new float[w];
        for (int k = w - 2; k >= 0; k--) after[k] = Mathf.Max(after[k + 1], o.tops[k + 1]);
        for (int k = 0; k < w; k++)
        {
            deepest = Mathf.Max(deepest, Mathf.Min(before, after[k]) - o.tops[k]);
            before = Mathf.Max(before, o.tops[k]);
        }
        found[1] = deepest >= clear;
        int run = Mathf.Max(2, Mathf.RoundToInt(w * 0.03f));
        float left = o.tops[Mathf.Min(run, w - 1)], right = o.tops[Mathf.Max(w - 1 - run, 0)];
        bool steepLeft = left >= Mathf.Max(Clear, o.top * CliffShare), steepRight = right >= Mathf.Max(Clear, o.top * CliffShare);
        found[2] = steepLeft != steepRight && Mathf.Abs(left - right) >= Clear;
        int flat = 0;
        foreach (float t in o.tops)
            if (t >= o.top - Mathf.Max(FlatWithin, o.top * 0.06f)) flat++;
        found[3] = flat >= w * FlatShare && o.top >= Least * 1.5f && (steepLeft || steepRight);
        return found;
    }

    public static bool Any(bool[] tells) => System.Array.IndexOf(tells, true) >= 0;
}
