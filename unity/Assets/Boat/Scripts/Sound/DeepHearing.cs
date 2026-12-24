using UnityEngine;

// What an ear has under water and in a bell of air, by plain sums (brief 336): how much of the surface, the swell, the rain and the reef's crackle is left at a depth, an hour and a distance; how narrow left and right become, for the skull hears both sides nearly at once; how bubbles sound higher with every ten metres; how the heart comes up as the rest goes, and slows; how far a hum carries; what little gets through the water's skin into a bell, and how the water runs out of one ear and then the other. The numbers and where they are from: docs/design/cities/deep/sound.md.
public static class DeepHearing
{
    public const float Sides = 0.3f, SkinDb = -29f, SkinHz = 520f, WaterSpeed = 1480f, AirSpeed = 343f;
    public const float FirstEar = 0.22f, SecondEar = 1.95f, EarShutHz = 620f, EarOpenHz = 15000f, EarSwallows = 0.045f;
    public const float Dawn = 5.7f, Dusk = 18.5f, TownAt = 18.6f;
    public const float TopOfReef = 8f, HeartFrom = 5f, HeartWhole = 34f;

    public static float Pressure(float depth) => 1f + Mathf.Max(0f, depth) / 10f;

    public static float BubblePitch(float depth) => Mathf.Sqrt(Pressure(depth) / Pressure(2f));

    public static float Laps(float depth) => Mathf.Exp(-Mathf.Max(0f, depth) / 5f);

    public static float Swell(float depth) => Mathf.Exp(-Mathf.Max(0f, depth) / 15f);

    public static float Rain(float depth) => Mathf.Exp(-Mathf.Max(0f, depth) / 40f);

    public static float RainHz(float depth) => 8000f * Mathf.Exp(-Mathf.Max(0f, depth) / 22f) + 700f;

    static float Hours(float hour, float at, float wide)
    {
        float off = Mathf.Abs(hour - at);
        off = Mathf.Min(off, 24f - off) / wide;
        return Mathf.Exp(-off * off);
    }

    public static float CrackleHour(float hour) => 0.5f + 0.5f * Mathf.Max(Hours(hour, Dawn, 0.9f), Hours(hour, Dusk, 0.9f));

    public static float Crackle(float depth, float hour, float metres) => CrackleHour(hour) * Mathf.Pow(10f, -0.5f * Mathf.Max(0f, depth - TopOfReef) / 20f) / (1f + Mathf.Max(0f, metres) / 14f);

    public static float CrackleHz(float depth, float metres) => 1100f + 8000f * Mathf.Exp(-Mathf.Max(0f, depth - TopOfReef) / 16f - Mathf.Max(0f, metres) / 45f);

    public static float Body(float depth) => 0.3f + 0.7f * Mathf.Exp(-Mathf.Max(0f, depth) / 13f);

    public static float BodyHz(float depth) => 110f + 260f * Mathf.Exp(-Mathf.Max(0f, depth) / 14f);

    public static float Heart(float depth) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((depth - HeartFrom) / (HeartWhole - HeartFrom)));

    public static float HeartApart(float depth) => 60f / Mathf.Lerp(74f, 48f, Mathf.Clamp01(depth / 34f));

    public static float Hum(float metres, float reach) => 1f / (1f + Mathf.Pow(Mathf.Max(0f, metres) / Mathf.Max(0.5f, reach), 1.7f));

    public static float HumHz(float metres) => 220f + 1000f * Mathf.Exp(-Mathf.Max(0f, metres) / 22f);

    public static float Near(float metres, float reach) => 1f / (1f + Mathf.Pow(Mathf.Max(0f, metres) / reach, 1.6f));

    public static float EarHz(float sinceOut, bool second)
    {
        float from = second ? SecondEar : FirstEar;
        return sinceOut < from ? EarShutHz : EarShutHz + (EarOpenHz - EarShutHz) * (1f - Mathf.Exp(-(sinceOut - from) / EarSwallows));
    }

    public static float Grotto(float metres, float wide) => 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((metres - wide * 0.75f) / (wide * 0.45f)));
}
