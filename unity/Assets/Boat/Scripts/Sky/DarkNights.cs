using UnityEngine;

// A night with no moon as dark as its sky (D60, #1632, -dark-nights, off until its pictures are judged): the stars in the sky's small picture, which the sea mirrors and the light on things is taken from, give no more light than those one sees (Sky.shader StarHeld), and of the light on things that is left (SkyAmbient) this is the share kept, by how deep the night is and how much moon is up: all of it by day and under a high full moon, Moonless of it at a moonless midnight. What the too large stars lent a moonlit night the moon gives instead, evenly over that picture (Sky.shader MoonGives, _Night.w), so that night stays as it was.
public static class DarkNights
{
    public const string Flag = "-dark-nights";
    public static readonly bool Switched = CommandLine.Has(Flag);

    public const float Moonless = 0.37f, MoonWhole = 0.8f, MoonHigh = 0.5f;

    public static float Moon(float lit, float up) => Mathf.SmoothStep(0f, 1f, lit / MoonWhole) * Mathf.SmoothStep(0f, 1f, up / MoonHigh);

    public static float Kept(float night, float lit, float up) => Mathf.Lerp(1f, Mathf.Lerp(Moonless, 1f, Moon(lit, up)), night);

    public static float Shown(float night, float lit, float up) => Switched ? Kept(night, lit, up) : 1f;
}
