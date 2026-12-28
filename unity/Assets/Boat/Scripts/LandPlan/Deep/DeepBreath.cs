// One's breath in the city under the sea (briefs 344 and 361): how long it lasts, what uses it, and its three signs, each to be learnt and none a number: sight that draws in, a heart that grows loud, and one's own bubbles, fewer and smaller each time. Nobody drowns: when it is gone somebody comes (DeepRescue).
using UnityEngine;

public sealed class DeepBreath
{
    public const float Lasts = 105f, Fills = 4.5f, First = 1.25f, Puffs = 5.2f, AfterTheHand = 0.08f, Hurries = 1.4f, Rests = 0.72f, SignsFrom = 0.5f, SignsWhole = 0.06f;

    public float left = 1f, since, beat;
    public bool firstTime = true, helped;

    static float Soft(float a, float b, float v)
    {
        float t = Mathf.Clamp01((v - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public bool Step(float dt, bool air, float stroke, bool hurry)
    {
        bool puffs = false;
        if (air)
        {
            if (left < 0.5f) firstTime = false;
            left = Mathf.Min(1f, left + dt / Fills);
            since = 0f;
        }
        else
        {
            left = Mathf.Max(0f, left - (stroke > 0.1f ? hurry ? Hurries : 1f : Rests) * dt / (Lasts * (firstTime ? First : 1f)));
            since += dt;
            puffs = since > Puffs;
            if (puffs) since = 0f;
        }
        beat += dt * (0.9f + 0.95f * Last);
        return puffs;
    }

    public float Last => Soft(SignsFrom, SignsWhole, left);

    public bool Gone => left <= 0f;

    public int Many => Mathf.RoundToInt(2f + 15f * left);

    public float BubbleWide => 0.006f + 0.024f * left;

    public float Thud
    {
        get
        {
            float b = Mathf.Repeat(beat, 1f), first = b - 0.1f, second = b - 0.36f;
            return Mathf.Exp(-first * first / 0.004f) + 0.6f * Mathf.Exp(-second * second / 0.005f);
        }
    }

    public float Sight => 1f - (helped ? 0.3f : 0.5f) * Last - 0.045f * Thud * Last;
}
