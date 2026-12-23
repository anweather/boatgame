// A sun that lingers near the line, tried and not built (the brief of 2026-12-23, a better mix of weather): the day keeps its length and noon and midnight their moments, but while the sun stands between `under` degrees below the line and `over` degrees above it the sky's hour goes at a third of its pace, and through noon and midnight quicker by one share to make it up. `Hour` gives the sky's hour for the clock's.
using UnityEngine;

public static class SlowSun
{
    public const float Slowed = 1f / 3f;

    public static float Hour(float clock, float latitude, float under, float over)
    {
        float above = HoursOff(over, latitude), below = HoursOff(under, latitude), slow = above + below;
        float quicker = (12f - slow) / (12f - slow / Slowed);
        float fromNoon = Mathf.Repeat(clock, 24f) - 12f, t = Mathf.Abs(fromNoon);
        float begins = (6f - above) / quicker, ends = begins + slow / Slowed;
        float gone = t < begins ? t * quicker : t < ends ? 6f - above + (t - begins) * Slowed : 6f + below + (t - ends) * quicker;
        return Mathf.Repeat(12f + (fromNoon < 0f ? -gone : gone), 24f);
    }

    static float HoursOff(float degrees, float latitude) => Mathf.Asin(Mathf.Clamp01(Mathf.Sin(degrees * Mathf.Deg2Rad) / Mathf.Cos(latitude * Mathf.Deg2Rad))) * Mathf.Rad2Deg / 15f;
}
