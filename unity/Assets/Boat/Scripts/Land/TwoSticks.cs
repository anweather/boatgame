using UnityEngine;

// A fire made with two sticks (#1743, behind -fire-in-a-pot): the wood's warmth goes after the strokes a second and forgets in Forgets seconds; past what it asks for, a coal lies in the dust. The heap that smokes on by itself once the hands stop is the sign there is one. The coal lives a minute and a half alone, each breath brings it on, and at Breaths it is a flame. Wet wood smokes and never catches; rain and spray put a coal out. A mate who stands on the lower stick halves the work, and anybody may blow. No bar and no word: Smoke, Browned and Glow are all there is to read it by.
public struct SticksNow
{
    public float warm, coal;
    public int breaths;
    public bool rubs;

    public readonly bool HasCoal => coal > 0f;

    public readonly bool Burns => breaths >= TwoSticks.Breaths && coal > 0f;
}

public static class TwoSticks
{
    public const float Forgets = 8f, Asks = 2f, MateHalves = 0.5f, RubsAt = 0.3f, CoalLives = 90f, RainPutsOut = 12f;
    public const int Breaths = 7;

    public static float Needs(bool mateOnIt) => Asks * (mateOnIt ? MateHalves : 1f);

    public static SticksNow Step(SticksNow s, float strokes, bool wetWood, bool mateOnIt, float rain, float seconds)
    {
        if (s.Burns) return s;
        s.rubs = strokes >= RubsAt;
        s.warm = strokes + (s.warm - strokes) * Mathf.Exp(-seconds / Forgets);
        bool rains = rain >= Torches.Drizzle;
        if (s.HasCoal) s.coal = Mathf.Max(0f, s.coal - (s.rubs ? 0f : seconds / CoalLives) - (rains ? seconds / RainPutsOut : 0f));
        else s.breaths = 0;
        if (!wetWood && !rains && s.rubs && s.warm >= Needs(mateOnIt)) s.coal = 1f;
        return s;
    }

    public static SticksNow Blown(SticksNow s)
    {
        if (!s.HasCoal || s.rubs) return s;
        s.breaths++;
        s.coal = 1f;
        return s;
    }

    public static float Smoke(in SticksNow s, bool mateOnIt)
    {
        float rubbed = s.rubs ? 0.35f * Mathf.Clamp01(s.warm / Needs(mateOnIt)) : 0f;
        return s.HasCoal ? Mathf.Max(rubbed, 0.2f + 0.8f * Mathf.Clamp01(s.breaths / (float)Breaths)) : rubbed;
    }

    public static float Browned(in SticksNow s, bool mateOnIt) => Mathf.Clamp01(Mathf.Max(s.warm / Needs(mateOnIt), s.HasCoal ? 1f : 0f));

    public static float Glow(in SticksNow s) => s.HasCoal ? 0.15f + 0.85f * Mathf.Clamp01(s.breaths / (float)Breaths) : 0f;
}
