using UnityEngine;

// Experiment #1509's trial tide: the sea's level from the moon's pull twice a moon's day and the sun's twice a day, read from the world's clock and the local hour, its range set by the island it is near and fading to none in the open sea.
public static class TideTrial
{
    public const float MonthDays = 8f, SunShare = 0.46f, OpenRange = 0.6f, RangeSpread = 0.6f, FadesOver = 2000f;

    public static float Month(double world) => (float)(GameDay.Of(world) / MonthDays % 1.0);

    public static float HourHere(double world, float x) => Warmth.LocalHour((float)(GameDay.Of(world) % 1.0 * 24.0), x);

    public static float Shape(double world, float x)
    {
        float hour = HourHere(world, x), month = Month(world);
        float sun = (hour - 12f) / 24f * 2f * Mathf.PI, moon = (hour - 12f - month * 24f) / 24f * 2f * Mathf.PI;
        return (Mathf.Cos(2f * moon) + SunShare * Mathf.Cos(2f * sun)) / (1f + SunShare);
    }

    public static float Level(double world, float x, float range) => 0.5f * range * Shape(world, x);

    public static float RangeOf(IslandPlan island, bool home) => home ? OpenRange : OpenRange * (1f - 0.5f * RangeSpread + RangeSpread * Seeded.Plan(island.seed, 1509));

    public static float RangeAt(float islandRange, float pastReef) => islandRange * (1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(pastReef / FadesOver)));
}
