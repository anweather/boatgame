using System;
using UnityEngine;

// How thick the plankton that shine at night are at a place and a moment, 0 to 1, from the seed and the clock alone (experiment #1652): none where the sea is colder than ColdSea; a faint share in all warm water; more where the open water has lain still for some days; most in a bay, by how narrow its mouth is for its size, and more still on a mangrove island; put out by a great storm and grown back over some days. The past is the weather's own, asked at whole steps of the clock (Step), so every machine has the same number; a step passing eases in. It is the strength of the torn sea's light (-sea-glow's SeaGlow.Thickness), and above SeaGlow.StainFrom the same water is stained red-brown by day.
public static class Thickness
{
    public const float ColdSea = 19f, WarmSea = 25f, Faint = 0.12f, OpenMost = 0.5f, BayMost = 0.75f, MangroveMost = 1f, ShutFrom = 1.2f, ShutWhole = 4f;
    public const float LooksBackDays = 4f, StillFades = 1.2f, PutOutFrom = 0.55f, PutOutWhole = 0.85f, StaysOutDays = 0.6f, BackInDays = 3f, StillUnder = 0.35f, RoughOver = 1.1f, OpenStillFrom = 0.45f, OpenStillWhole = 0.72f, BayStillFrom = 0.12f, BayStillWhole = 0.55f;
    public const int StepsADay = 8;
    public const int Steps = (int)(LooksBackDays * StepsADay);

    public struct Past
    {
        public float still, left;
    }

    public static float S(float a, float b, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, x));

    public static double Step(PaceSettings pace) => pace.DaySeconds / StepsADay;

    public static long StepOf(double world, PaceSettings pace) => (long)Math.Floor(world / Step(pace));

    public static Past Looked(int seed, Vector2 place, long step, Func<long, WeatherCells.Systems> weather)
    {
        float quiet = 0f, weights = 0f, left = 1f;
        for (int back = 0; back < Steps; back++)
        {
            var then = weather(step - back);
            float days = (float)back / StepsADay, w = Mathf.Exp(-days / StillFades);
            float wind = WeatherCells.Strength(WeatherCells.Wind(seed, place, then).magnitude), storm = WeatherCells.StormAt(place, then);
            quiet += w * (1f - S(StillUnder, RoughOver, wind));
            weights += w;
            left = Mathf.Min(left, 1f - S(PutOutFrom, PutOutWhole, storm) * (1f - S(StaysOutDays, BackInDays + StaysOutDays, days)));
        }
        return new Past { still = quiet / weights, left = left };
    }

    public static float Warm(float z) => S(ColdSea, WarmSea, Warmth.Sea(z));

    public static float Of(float z, Past past, float shut, bool mangrove)
    {
        float open = Mathf.Lerp(Faint, OpenMost, S(OpenStillFrom, OpenStillWhole, past.still));
        float bay = shut * (mangrove ? MangroveMost : BayMost) * Mathf.Lerp(0.3f, 1f, S(BayStillFrom, BayStillWhole, past.still));
        return Warm(z) * past.left * Mathf.Max(open, bay);
    }

    public static float Shut(float area, float mouth) => S(ShutFrom, ShutWhole, Mathf.Sqrt(area) / mouth);
}
