using System.Collections.Generic;
using UnityEngine;

// Rowing as it is heard (223, -ears): the blade's catch in the water, the pull's wash along it, the loom's knock in the pin as the load comes on and again as it goes off, and the drops running off the blade as it swings back, thinning as they go; no stroke the one before it; and rowers who begin out of time with each other and come together over their first strokes, not all at once.
public static class RowingHeard
{
    public const float Pulls = 0.45f, ApartAtFirst = 0.34f, ApartAtLast = 0.02f, Learns = 7f;

    public static float Apart(float strokes, int rower)
    {
        if (rower == 0) return 0f;
        float still = Mathf.Exp(-Mathf.Max(strokes, 0f) / Learns * 2.2f);
        return Mathf.Abs(Mathf.Lerp(ApartAtLast, ApartAtFirst, still) * (0.75f + 0.25f * TouchMixer.Jig((int)strokes + 17 * rower, 201)));
    }

    public static void Stroke(List<TouchLaid> into, int count, float period, float effort, bool paddle, float from = 0f)
    {
        period = Mathf.Clamp(period, 1f, 4f);
        effort = Mathf.Clamp01(effort);
        float hard = 0.55f + 0.45f * effort, off = from + period * Pulls * (1f + 0.07f * TouchMixer.Jig(count, 203));
        into.Add(new TouchLaid(TouchSet.OarCatch, TouchMixer.Take(TouchSet.OarCatch, count), from, 0.75f * hard * (1f + 0.25f * TouchMixer.Jig(count, 205)), 0.9f + 0.07f * TouchMixer.Jig(count, 207), 4500f));
        float at = from + 0.06f;
        for (int k = 0; k < 4 && at < off; k++)
        {
            float along = (at - from) / (off - from), swell = Mathf.Sin(Mathf.PI * Mathf.Clamp(along + 0.25f, 0.2f, 0.95f));
            var l = new TouchLaid(TouchSet.OarPull, TouchMixer.Take(TouchSet.OarPull, count * 3 + k), at, 0.6f * hard * swell, 0.92f + 0.06f * TouchMixer.Jig(count * 3 + k, 209), 1800f + 2200f * effort, FootPart.Whole, off - at + 0.12f);
            into.Add(l);
            at += Mathf.Max(0.12f, 0.6f * TouchMixer.Lasts(l));
        }
        if (!paddle)
        {
            Pin(into, count, from + 0.05f + 0.02f * TouchMixer.Jig(count, 211), 0.34f * hard);
            Pin(into, count + 5, off + 0.03f, 0.2f * hard);
            if (count % 4 == 2) into.Add(new TouchLaid(TouchSet.Creak, TouchMixer.Take(TouchSet.Creak, count), from + 0.18f, 0.16f * hard, 0.8f, 2600f));
        }
        into.Add(new TouchLaid(TouchSet.OarCatch, TouchMixer.Take(TouchSet.OarCatch, count + 3), off, 0.3f * hard, 1.15f, 5000f));
        Drips(into, count, off + 0.05f, Mathf.Min(period - (off - from) - 0.1f, TouchMixer.Longest - off - 0.1f), 6 + (int)(6f * effort));
    }

    static void Pin(List<TouchLaid> into, int count, float at, float loud) =>
        into.Add(new TouchLaid(TouchSet.Oak, TouchMixer.Take(TouchSet.Oak, count), at, loud * (1f + 0.3f * TouchMixer.Jig(count, 213)), 0.82f + 0.06f * TouchMixer.Jig(count, 215), 2200f, FootPart.Whole, 0.12f));

    static void Drips(List<TouchLaid> into, int count, float from, float within, int many)
    {
        if (within <= 0f) return;
        for (int i = 0; i < many; i++)
        {
            int k = count * 19 + i;
            float when = TouchMixer.Share(k, 217);
            into.Add(new TouchLaid(TouchSet.Drip, TouchMixer.Take(TouchSet.Drip, k), from + within * Mathf.Pow(when, 1.7f), 0.26f * (0.35f + 0.65f * TouchMixer.Share(k, 219)) * (1f - 0.5f * when), 0.8f + 0.4f * TouchMixer.Share(k, 221), 5500f));
        }
    }
}
