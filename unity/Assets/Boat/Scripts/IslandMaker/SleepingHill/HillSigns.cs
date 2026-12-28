using System.Collections.Generic;
using UnityEngine;

// What tells one, outside, that a sleeping hill is hollow (brief 407): how its holes breathe (the rock keeps one warmth all year, so on a hot day the heavy cold air runs out of the lowest mouth and is drawn in at the top, and on a cold one it goes the other way, faster the higher the hill), when the bats come out of a swallowing hole and the swallows go home into it, and how full a spring runs after rain on top. Sums of the hour, the warmth and the rain alone, the same for everybody: signs one can learn to read.
public static class HillSigns
{
    public const float RockWarmth = 13f, Draws = 0.085f, Feels = 0.35f, MistFrom = 9f, BatsFrom = 18.1f, BatsTill = 19.4f, BatsHome = 5.2f, SwallowsOut = 5.9f, SwallowsHome = 18.3f, RainReaches = 5400f;

    public static float Breath(float outside, float upToTheHole)
    {
        float differs = outside - RockWarmth;
        return Draws * Mathf.Sqrt(Mathf.Max(0f, upToTheHole) * Mathf.Abs(differs)) * (differs < 0f ? -1f : 1f);
    }

    public static bool FeltAtTheFoot(float outside, float upToTheHole) => Breath(outside, upToTheHole) > Feels;

    public static float MistAtTheFoot(float outside, float wet) => Mathf.Clamp01((outside - RockWarmth - MistFrom) / 8f) * Mathf.Clamp01((wet - 0.45f) / 0.35f);

    public static float Bats(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        float leaving = SleepingHill.Eased(BatsFrom, BatsFrom + 0.3f, hour) * (1f - SleepingHill.Eased(BatsTill - 0.5f, BatsTill, hour)), home = SleepingHill.Eased(BatsHome - 0.5f, BatsHome - 0.2f, hour) * (1f - SleepingHill.Eased(BatsHome, BatsHome + 0.2f, hour));
        return Mathf.Max(leaving, 0.6f * home);
    }

    public static float Swallows(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        return SleepingHill.Eased(SwallowsOut, SwallowsOut + 0.4f, hour) * (1f - SleepingHill.Eased(SwallowsHome - 0.3f, SwallowsHome, hour));
    }

    public static float SpringRuns(IReadOnlyList<(float ago, float rain)> showers)
    {
        float runs = 0.25f;
        foreach (var (ago, rain) in showers)
            if (ago >= 0f) runs += rain * ago / RainReaches * Mathf.Exp(1f - ago / RainReaches);
        return Mathf.Min(runs, 2f);
    }
}
