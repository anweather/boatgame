using UnityEngine;

// The sea's own light at night (off by default; -sea-glow <s> turns it on, s its strength from 0 to 1, 1 when no number follows): plankton in the water flash blue where it is torn at this moment and are dark again within about a second (Shaders/SeaGlow.hlsl draws it, from the foam's freshness, the surf's breaker and the wake's bursts). What the shader is given: the strength at this place and moment, the switch times how thick the plankton is there (Thickness, 0 to 1), its share left by the moon's light and none by day; how deeply the same water is stained red-brown by day (Stain, only where the plankton are thick); and how much of what a stir lights is left after a step.
public static class SeaGlow
{
    public const string Flag = "-sea-glow";

    public const float WakeFor = 0.55f, UnderAFullMoon = 0.22f, StainFrom = 0.5f, StainWhole = 0.9f;

    public static float Switched = Strength(CommandLine.Given);

    public static float Thickness = 1f;

    public static float Strength(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Clamp01(s);
        return 1f;
    }

    public static float WakeLeft(float dt) => Mathf.Pow(1f / 3f, dt / WakeFor);

    public static Vector4 Shown(float strength, float thickness) => new Vector4(strength * Mathf.Clamp01(thickness), 1f - UnderAFullMoon, strength > 0f ? Stain(thickness) : 0f, 0f);

    public static float Stain(float thickness) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(StainFrom, StainWhole, thickness));
}
