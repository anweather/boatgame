using System;
using UnityEngine;

// How a windmill's sails and cap stand at a moment (#1557), a plain sum of the clock and the wind there, so every machine and every save has them alike with nothing sent: the sails go round faster as the wind blows, still under Starts, braked from Brakes (the storm's sign read from afar), never over Fastest turns a minute; their turn is the wind's added up over a span of Span seconds, the whole of a span rounded to quarter turns (four sails alike), so a span begins with the sails upright and no earlier span need be known; the cap faces the wind, eased from one span's wind to the next's.
public sealed class MillSails
{
    public const float Span = 120f, Step = 4f, Starts = 2f, Brakes = 17f, Eases = 3f, Fastest = 11f, TurnsPerWind = 1.1f;
    const int Steps = (int)(Span / Step);

    public delegate Vector2 Wind(double seconds);

    readonly Wind wind;
    readonly float[] turned = new float[Steps + 1];
    long span = long.MinValue;
    float faces, next;

    public MillSails(Wind wind) => this.wind = wind;

    public static float TurnsAMinute(float blows)
    {
        if (blows <= Starts) return 0f;
        float free = Mathf.Min(Fastest, (blows - Starts) * TurnsPerWind);
        return free * Mathf.Clamp01((Brakes + Eases - blows) / Eases);
    }

    void Keep(long wanted)
    {
        if (wanted == span) return;
        span = wanted;
        float sum = 0f;
        turned[0] = 0f;
        for (int k = 0; k < Steps; k++)
        {
            sum += TurnsAMinute(wind(wanted * (double)Span + (k + 0.5) * Step).magnitude) * 6f * Step;
            turned[k + 1] = sum;
        }
        float whole = Mathf.Round(sum / 90f) * 90f, by = sum > 1e-3f ? whole / sum : 0f;
        for (int k = 0; k <= Steps; k++) turned[k] *= by;
        faces = Facing(wind(wanted * (double)Span), 0f);
        next = Facing(wind((wanted + 1) * (double)Span), faces);
    }

    static float Facing(Vector2 blowsTo, float otherwise) => blowsTo.sqrMagnitude > 1e-4f ? Mathf.Atan2(blowsTo.x, blowsTo.y) * Mathf.Rad2Deg : otherwise;

    public float Sails(double seconds)
    {
        Keep((long)Math.Floor(seconds / Span));
        float at = (float)(seconds - span * (double)Span) / Step;
        int k = Mathf.Clamp(Mathf.FloorToInt(at), 0, Steps - 1);
        return Mathf.Lerp(turned[k], turned[k + 1], at - k);
    }

    public float Cap(double seconds, float placeYaw)
    {
        Keep((long)Math.Floor(seconds / Span));
        float u = Mathf.Clamp01((float)(seconds - span * (double)Span) / Span);
        return Mathf.LerpAngle(faces, next, u * u * (3f - 2f * u)) - placeYaw;
    }
}
