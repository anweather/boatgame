using UnityEngine;

// The sea's own light at night (on since D65; -sea-glow <s> sets its strength, -not sea-glow leaves it out): plankton in the water flash blue where it is torn at this moment and are dark again within about a second (Shaders/SeaGlow.hlsl draws it, from the foam's freshness, the surf's breaker and the wake's bursts). What the shader is given: the strength at this place and moment, the switch times how thick the plankton is there (Thickness, 0 to 1), its share left by the moon's light and none by day; how deeply the same water is stained red-brown by day (Stain, only where something says that the plankton are thick; nothing does yet, so no sea is, #1651); and how much of what a stir lights is left after a step.
public static class SeaGlow
{
    public const string Flag = "-sea-glow";

    public const float WakeFor = 0.55f, UnderAFullMoon = 0.22f, StainFrom = 0.5f, StainWhole = 0.9f;

    public static readonly float Switched = Strength(CommandLine.Given);

    public const float WhereNobodySays = 1f;

    public static float? Thickness;

    public static float Strength(string[] args) => AllLooks.Strength(args, Flag, most: 1f);

    public static float WakeLeft(float dt) => Mathf.Pow(1f / 3f, dt / WakeFor);

    public static Vector4 Shown(float strength, float? thickness) => new Vector4(strength * Mathf.Clamp01(thickness ?? WhereNobodySays), 1f - UnderAFullMoon, strength > 0f && thickness is { } thick ? Stain(thick) : 0f, 0f);

    public static float Stain(float thickness) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(StainFrom, StainWhole, thickness));
}
