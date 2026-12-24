using UnityEngine;

// How far a small light is seen over a dark sea (brief 331), as lamps at sea are reckoned: the light that reaches the eye is the flame's candles over the distance squared, thinned by the game's own air (Air.Seen), and it is there while it is over what an eye on watch can tell from the dark, more by moon and by day and with an open lamp in one's own hand. The world's curve and the seas between hide it where the line from eye to flame runs lower than their crests. Drawn it is a point or nothing: its size on the screen never grows past a few pixels.
public static class LampSeen
{
    public const float Candles = 2f, DarkEye = 2e-7f, DayEye = 1e-3f, MoonTakes = 3f, OwnLampTakes = 4f, KeepsTo = 0.8f;
    public const float Faintest = 0.4f, BrightAt = 1000f, SmallPixels = 1.25f, LargePixels = 2.5f, SeenByAnimals = 1.6f, Farthest = 6000f;

    public static float Reaches(float candles, float metres, in Air air)
    {
        float d = Mathf.Max(metres, 1f);
        return candles * air.Seen(d) / (d * d);
    }

    public static float Needs(float daylight, float moon, bool ownLampOpen)
    {
        float dark = DarkEye * Mathf.Lerp(1f, MoonTakes, Mathf.Clamp01(moon)) * (ownLampOpen ? OwnLampTakes : 1f);
        return dark * Mathf.Pow(DayEye / DarkEye, Mathf.Clamp01(daylight));
    }

    public static bool Sees(bool was, float reaches, float needs) => reaches >= needs * (was ? KeepsTo : 1f);

    public static float HowFar(float candles, in Air air, float needs)
    {
        float near = 1f, far = Farthest;
        if (Reaches(candles, far, air) >= needs) return far;
        for (int i = 0; i < 40; i++)
        {
            float middle = (near + far) * 0.5f;
            if (Reaches(candles, middle, air) >= needs) near = middle;
            else far = middle;
        }
        return near;
    }

    public static float LowestLine(float eyeHigh, float lampHigh, float metres, float worldRadius)
    {
        if (metres <= 0f) return Mathf.Min(eyeHigh, lampHigh);
        float bend = metres * metres / (2f * worldRadius);
        if (bend <= 0f) return Mathf.Min(eyeHigh, lampHigh);
        float t = Mathf.Clamp01(0.5f - (lampHigh - eyeHigh) / (2f * bend));
        return eyeHigh + (lampHigh - eyeHigh) * t - bend * t * (1f - t);
    }

    public static bool Clear(float eyeHigh, float lampHigh, float metres, float worldRadius, float crest) => LowestLine(eyeHigh, lampHigh, metres, worldRadius) > crest;

    static float Over(float reaches, float needs) => Mathf.Clamp01(Mathf.Log10(Mathf.Max(reaches / Mathf.Max(needs, 1e-12f), 1f)) / Mathf.Log10(BrightAt));

    public static float Bright(float reaches, float needs) => Mathf.Lerp(Faintest, 1f, Over(reaches, needs));

    public static float Pixels(float reaches, float needs) => Mathf.Lerp(SmallPixels, LargePixels, Over(reaches, needs));

    public static float SeenFromAsFar(float loudness, bool openLamp, float daylight) => loudness * (openLamp ? Mathf.Lerp(SeenByAnimals, 1f, Mathf.Clamp01(daylight)) : 1f);
}
