using UnityEngine;

// The signs melting ice gives, read off the ice itself (W24, D57; never a number on the screen, D2): how round its edges have worn, whether it is still, drips, trickles or runs by the water leaving it, and the puddle that water stands in on a deck before it has run off.
public static class IceSigns
{
    public enum Water { Still, Drips, Trickles, Runs }

    public const float TricklesFrom = 0.01f, RunsFrom = 0.1f, PuddleDeep = 0.002f, PuddleStands = 60f, LitreVolume = 0.001f;

    public static float Rounding(IceLump ice)
    {
        if (ice == null || ice.Gone) return 0f;
        var size = ice.Body.Size;
        float half = 0.5f * Mathf.Min(size.x, Mathf.Min(size.y, size.z));
        return ice.Rounded / (ice.Rounded + half);
    }

    public static float LitresPerSecond(IceLump ice, in IceWeather weather) => ice == null || ice.Gone ? 0f : ice.Body.MeltwaterPerSecond(weather.FaceWear(ice.Laid));

    public static Water Of(float litresPerSecond) =>
        litresPerSecond <= 0f ? Water.Still : litresPerSecond < TricklesFrom ? Water.Drips : litresPerSecond < RunsFrom ? Water.Trickles : Water.Runs;

    public static float PuddleRadius(float litresPerSecond) =>
        Mathf.Sqrt(Mathf.Max(0f, litresPerSecond) * PuddleStands * LitreVolume / (PuddleDeep * Mathf.PI));
}
