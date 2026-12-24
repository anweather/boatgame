using UnityEngine;

// How bright a flash within a cloud looks by the light there is (Lightning.cs, _FlashColor): as the sun and the sky are, by how wide the eye is open (Sky.Adapt: 1 at noon, EyeWidest after sunset and by night). By night a flash lights the tower from within; by day it is an eighth of that, a faint lighter patch.
public static class FlashSeen
{
    public const float EyeWidest = 8f, Bright = 2.2f;

    public static float Share(float eyeOpen) => Mathf.Clamp01(eyeOpen / EyeWidest);

    public static Vector4 Colour(Color tint, float flicker, float share) => new(tint.r * flicker * Bright * share, tint.g * flicker * Bright * share, tint.b * flicker * Bright * share, share);
}
