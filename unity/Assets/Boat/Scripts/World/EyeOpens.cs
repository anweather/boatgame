// How far the eye has opened to the dark: it opens slowly where little light reaches it and closes fast in the light again, so a hall is black at first and one is dazzled for a moment as one steps out. Out of doors it is always 1, by day and by night, for the sky's own exposure has the hours (Sky). A place may hold it from opening as far as it could (a thousand lamps in sight do), and have its darks sink toward black (Sunk, DarkPlace.blackness).
using UnityEngine;

public sealed class EyeOpens
{
    public const float Most = 8f, OpensIn = 9f, ClosesIn = 0.9f, Settled = 1.01f;

    public float Gain { get; private set; } = 1f;

    public bool Open => Gain > Settled;

    public static float Wanted(float outside, float sky, float lamps, float most) => Mathf.Min(Wanted(outside, sky, lamps), most);

    public static float Sunk(float bright, float blackness) => bright <= 0f ? 0f : bright * bright / (bright + blackness);

    public float Blackness(float whole, float most) => most > 1f ? whole * Mathf.Clamp01((Gain - 1f) / (most - 1f)) : 0f;

    public static float Wanted(float outside, float sky, float lamps)
    {
        float here = Mathf.Clamp01(sky) * outside + lamps;
        return Mathf.Clamp(Mathf.Sqrt(outside / Mathf.Max(here, outside * 1e-3f + 1e-6f)), 1f, Most);
    }

    public void Step(float wanted, float seconds)
    {
        float now = Mathf.Log(Gain), to = Mathf.Log(Mathf.Clamp(wanted, 1f, Most));
        Gain = Mathf.Exp(now + (to - now) * (1f - Mathf.Exp(-seconds / (to > now ? OpensIn : ClosesIn))));
        if (wanted <= 1f && Gain < Settled) Gain = 1f;
    }

    public void Settle(float wanted) => Gain = Mathf.Clamp(wanted, 1f, Most);
}
