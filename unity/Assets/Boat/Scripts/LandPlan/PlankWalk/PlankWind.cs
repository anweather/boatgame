// What wind and rain do to whoever is on a plank walk (brief 700): gusts come up the cliff, each heard in the rope before it is felt; a breeze is nothing, a strong wind leans one toward the edge unless a hand is on the chain, and in a storm nobody goes a step without it, and slowly. Rain makes the boards slick. The wind never throws anybody off: it presses as far as the edge and no farther. The red cloths on the first pins say all this before one sets a foot on it: they hang, they flutter, they stand straight out.
using UnityEngine;

public static class PlankWind
{
    public const float Breeze = 7f, Strong = 12f, Storm = 18f, Heard = 1.6f, SlickPace = 0.75f, HeldPace = 0.62f, StormPace = 0.36f, Presses = 0.55f;

    public static float Gust(double clock, float wind)
    {
        float t = (float)(clock % 7200.0);
        float slow = Mathf.Sin(t * 0.37f) * Mathf.Sin(t * 0.149f + 1.3f), quick = Mathf.Sin(t * 1.21f + 0.7f) * Mathf.Sin(t * 0.53f);
        return wind * Mathf.Clamp(0.72f + 0.42f * slow + 0.16f * quick, 0.3f, 1.35f);
    }

    public static float RopeHums(double clock, float wind) => Mathf.Clamp01((Gust(clock + Heard, wind) - Breeze * 0.7f) / (Storm - Breeze * 0.7f));

    public static float Pace(float gust, float wet, bool holds)
    {
        float slick = Mathf.Lerp(1f, SlickPace, Mathf.Clamp01(wet));
        if (gust >= Storm) return holds ? StormPace * slick : 0f;
        if (gust >= Strong) return (holds ? HeldPace : Mathf.Lerp(HeldPace, 0.3f, (gust - Strong) / (Storm - Strong))) * slick;
        return slick;
    }

    public static float PressesOut(float gust, bool holds) => holds ? 0f : Presses * Mathf.Clamp01((gust - Breeze) / (Storm - Breeze));

    public static float ClothLifts(float gust) => Mathf.Clamp01((gust - 1.5f) / (Strong - 1.5f));

    public static bool IsADayForIt(float wind) => wind < Strong;
}
