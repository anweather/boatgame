using UnityEngine;

// Whether a small light far off is seen over the seas between (docs/design/studies/a-night-at-sea/): the line from the eye to it sinks by the world's curve, and where it runs lower than the crests they hide it, so as one rides up a swell it is there and in the trough it is gone. The far sea is drawn too flat to do this by itself. Seen is the share of it that is left: all from Soft over the crests, none as far under them.
public static class OverTheSeas
{
    public const float CrestShare = 0.65f, Soft = 0.22f, CrestsFrom = 150f;

    public static float Lowest(float eyeHigh, float lightHigh, float metres, float worldRadius)
    {
        if (metres <= 0f) return Mathf.Min(eyeHigh, lightHigh);
        float bend = metres * metres / (2f * worldRadius), from = Mathf.Min(CrestsFrom / metres, 1f);
        float t = bend <= 1e-6f ? lightHigh < eyeHigh ? 1f : from : Mathf.Clamp(0.5f - (lightHigh - eyeHigh) / (2f * bend), from, 1f);
        return eyeHigh + (lightHigh - eyeHigh) * t - bend * t * (1f - t);
    }

    public static float Seen(float eyeHigh, float lightHigh, float metres, float worldRadius, float seas) =>
        metres <= CrestsFrom ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-Soft, Soft, Lowest(eyeHigh, lightHigh, metres, worldRadius) - seas * CrestShare));
}
