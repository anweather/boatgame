using UnityEngine;

// When a far smoke or a wheel of birds is worth drawing (FarSights): how much of the day there is at an hour, what a storm leaves of a sight, and when there is nothing of it to see: birds and a village's smoke by night. And which of the sights a game shows: none, the smoke alone, or all.
public enum FarSightsShown
{
    None,
    Smoke,
    All,
}

public static class FarSightRules
{
    public const float DawnFrom = 5.5f, DawnTo = 7f, DuskFrom = 18f, DuskTo = 19.5f, StormFrom = 0.7f;

    public static float DayAt(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        float risen = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DawnFrom, DawnTo, hour));
        float set = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DuskFrom, DuskTo, hour));
        return risen * (1f - set);
    }

    public static float LeftByStorm(float hides, float storm)
    {
        float hidden = Mathf.InverseLerp(hides * StormFrom, hides, storm);
        return 1f - Mathf.SmoothStep(0f, 1f, hidden);
    }

    public static bool Idle(bool smoke, bool burns, float day)
    {
        if (day > 0f) return false;
        return !smoke || !burns;
    }
}
