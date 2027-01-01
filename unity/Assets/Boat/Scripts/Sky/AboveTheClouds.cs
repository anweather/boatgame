using UnityEngine;

// What of the weather an eye that stands over the clouds still has round it (the city above the clouds, 2,250 m up): how far it is over them (Share, 0 from the sea to the clouds' base and a good way into them, 1 over the highest of the overcast's floor), and the weather there (Left): what lies in or under the floor, the overcast itself, its low deck, its rain and the dark under a storm, is let go of; what lies higher, the veil and the wind, stays. The map the clouds are drawn from is not changed. An eye under the base gets its weather back as it was, to the bit.
public static class AboveTheClouds
{
    public const float From = 500f, Whole = 770f;

    public static float Share(float eye, float cloudBase) => eye <= cloudBase + From ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(From, Whole, eye - cloudBase));

    public static WeatherCells.Local Left(WeatherCells.Local l, float share)
    {
        if (share <= 0f) return l;
        float kept = 1f - share;
        l.overcast *= kept;
        l.stratus *= kept;
        l.storm *= kept;
        l.mid *= kept;
        l.rainSheet *= kept;
        l.shower *= kept;
        l.spreadDeck *= kept;
        l.spreadRain *= kept;
        return l;
    }

    public static Vector4 ShadowsLaid(Vector4 rect, float share) => share < 1f ? rect : new Vector4(rect.x, rect.y, rect.z, 0f);

    public static float SunLeft(float through, float share) => Mathf.Lerp(through, 1f, share);
}
