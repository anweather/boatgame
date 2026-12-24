using UnityEngine;

// A covered night is never black (GLOSSARY: covered night; docs/design/studies/nights-one-can-play/): the cloud itself glows, evenly and grey, twice as much with the moon behind it as without one, so the sea under it is grey too and land stands dark against it (_CloudGlow, SkyOver.hlsl CloudGlows; the reflection and the light on things are taken from that same sky). Without a moon the eye gets used to it over GetsUsed seconds (Eye) and sees the cloud and what it lights brighter by UsedToIt (Sees), so that the line between land, sea and sky is found; a fire or a torch near takes that away at once. Only as far as the sky is closed (Closed): a clear night and one with single clouds are left as they were, and by day it is nought.
public static class NightClouds
{
    public const float Moonless = 0.0045f, Moonlit = 0.010f, UsedToIt = 1.7f, GetsUsed = 30f, Dazzled = 1.5f;
    public const float ClosedFrom = 0.45f, ClosedWhole = 0.65f, FireLeaves = 0.6f, FireSpares = 0.95f;
    static readonly Vector3 Grey = new(0.86f, 1f, 1.35f), MoonGrey = new(0.72f, 0.96f, 1.7f);

    static float S(float from, float to, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, x));

    public static float Closed(WeatherCells.Local seen) =>
        S(ClosedFrom, ClosedWhole, Mathf.Max(Mathf.Max(seen.humidity * 0.9f, seen.overcast * 1.4f), Mathf.Max(seen.stratus, Mathf.Max(seen.Dark, seen.rainSheet) * 1.3f)));

    public static float Eye(float was, float closed, float night, float moon, float fireDim, float seconds)
    {
        float to = closed * night * (1f - moon) * S(FireLeaves, FireSpares, fireDim);
        return Mathf.MoveTowards(was, to, seconds / (to > was ? GetsUsed : Dazzled));
    }

    public static Vector3 Glow(float closed, float night, float moon, float eye, float fireDim) =>
        Vector3.Lerp(Grey * (Moonless * Sees(eye)), MoonGrey * Moonlit, moon) * (closed * night * fireDim);

    public static float Sees(float eye) => Mathf.Lerp(1f, UsedToIt, eye);
}
