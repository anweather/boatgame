using UnityEngine;

// The wind sea that ages (experiment #1327, off by default; -sea-ages turns it on): the wind sea's main waves are as long as today while the wind is young at a place and lengthen toward a grown sea's (GrownSteepness: its height one fortieth of its length, at most GrownMost) as the same wind holds there over the sea's memory (SeaWaves.Lags), its height unchanged. A past moment's age is how long the wind before it had been at least Holds of a level under its own, over the memory's span; a storm's front is young and steep, its heart after Lags' span grown and long, and the sea it leaves behind as old as the storm was.
public static class SeaAges
{
    public const string Flag = "-sea-ages";

    public static bool On = CommandLine.Has(Flag);

    public const float GrownSteepness = 40f, GrownMost = 300f, Holds = 0.5f;

    public static float Age(System.ReadOnlySpan<SeaWeather> pasts, System.ReadOnlySpan<float> lags, int from)
    {
        int last = Mathf.Min(pasts.Length, lags.Length) - 1;
        if (from >= last) return 0f;
        float floor = pasts[from].SeaStrength - Holds;
        int held = from;
        while (held < last && pasts[held + 1].SeaStrength >= floor) held++;
        return Mathf.Clamp01((lags[held] - lags[from]) / lags[last]);
    }

    public static float Length(float height, float young, float age) =>
        Mathf.Lerp(young, Mathf.Max(young, Mathf.Min(height * GrownSteepness, GrownMost)), age);
}
