using UnityEngine;

// The eye that has got used to the dark, under a clear sky as under cloud (-dark-nights; NightClouds counts the half minute it takes and what a fire takes away again; docs/design/studies/a-night-at-sea/ says what is true of it): the things about one, the deck's edges, a hand, the sail, broken water, are seen Things times as well as when one has just come from the light, and what is as dark as that has no colour (NoColour: ToneCurve.shader greys by its brightness, so a lamp's pool, the lit sea and the stars keep theirs, and little of it by a flame, where the eye is not used to the dark). The sky itself is not brightened, so the stars and the dark behind the sail stay. Not by day, nor under a moon that lights, and at a fire only as far as it leaves the dark.
public static class NightEye
{
    public const float Clear = 3.2f, Grey = 0.9f, GreyWhole = 0.008f, GreyGone = 0.045f, ByAFlame = 0.25f;

    public static float Darkness(float closed, bool on) => on ? 1f : closed;

    public static float Things(float used, float closed, bool on) => on ? Mathf.Lerp(1f, Mathf.Lerp(Clear, Mathf.Max(Clear * 0.8f, NightClouds.UsedToIt), closed), used) : NightClouds.Sees(used);

    public static float NoColour(float used, float night, float moon, bool on) => on ? Grey * Mathf.Lerp(ByAFlame, 1f, used * used) * night * (1f - moon) : 0f;

    public static Vector4 Shown(float noColour) => new(noColour, GreyWhole, GreyGone, 0f);
}
