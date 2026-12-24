// How far the eye has opened to the dark: in a cave, a hold and by night it opens slowly, so a hall is black at first; in a room people live in, by day, it has opened within two seconds and no further than four times, so that faces and the way through are plain and the windows burn white; near the open door it has half closed already. It closes fast in the light again, by day in well under a second, so one is dazzled for a moment as one steps out and never blind. Out of doors it is always 1, by day and by night, for the sky's own exposure has the hours (Sky).
using UnityEngine;

public sealed class EyeOpens
{
    public const float Most = 8f, OpensIn = 9f, ClosesIn = 0.9f, Settled = 1.01f;
    public const float MostAtHome = 4f, OpensAtHomeIn = 0.4f, ClosesByDayIn = 0.16f, PlainAt = 1.1f, ByTheDoor = 0.6f;

    public float Gain { get; private set; } = 1f;

    public bool Open => Gain > Settled;

    public static float Wanted(float outside, float sky, float lamps, float atHome = 0f)
    {
        float here = Mathf.Clamp01(sky) * outside + lamps, least = outside * 1e-3f + 1e-6f;
        float dark = Mathf.Clamp(Mathf.Sqrt(outside / Mathf.Max(here, least)), 1f, Most);
        if (atHome <= 0f) return dark;
        float home = Mathf.Clamp(PlainAt * (1f - ByTheDoor * Mathf.Clamp01(sky)) * outside / Mathf.Max(here, least), 1f, MostAtHome);
        return Mathf.Exp(Mathf.Lerp(Mathf.Log(dark), Mathf.Log(home), atHome));
    }

    public void Step(float wanted, float seconds, float atHome = 0f, float day = 0f)
    {
        float now = Mathf.Log(Gain), to = Mathf.Log(Mathf.Clamp(wanted, 1f, Most));
        float takes = to > now ? Mathf.Lerp(OpensIn, OpensAtHomeIn, atHome) : Mathf.Lerp(ClosesIn, ClosesByDayIn, day);
        Gain = Mathf.Exp(now + (to - now) * (1f - Mathf.Exp(-seconds / takes)));
        if (wanted <= 1f && Gain < Settled) Gain = 1f;
    }

    public void Settle(float wanted) => Gain = Mathf.Clamp(wanted, 1f, Most);
}
