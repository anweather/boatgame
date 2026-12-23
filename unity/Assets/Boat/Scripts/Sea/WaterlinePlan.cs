using UnityEngine;

// The waterline's sums (#1506, Waterline.cs draws it): the view is cut by the water while the eye is within Within of the surface, the water's slope across it read from its height a Step either way, a splash when the eye crosses the surface either way, and drops running down the view for DropsFor seconds after coming up. An eye dry aboard a boat is never in the water, however high the sea stands outside her planks (Depth, #1578).
public static class WaterlinePlan
{
    public const float Within = 0.45f, Step = 0.5f, DropsFor = 1.6f;

    public static bool Shown(float depth, float sinceUp) => Mathf.Abs(depth) < Within || sinceUp < DropsFor;

    public static float Depth(float seaOverEye, bool dryAboard) => dryAboard ? Mathf.Min(seaOverEye, -Within) : seaOverEye;

    public static bool Crossed(float was, float now) => (was > 0f) != (now > 0f);

    public static Vector2 Slope(float here, float east, float north) => new((east - here) / Step, (north - here) / Step);

    public static float Drops(float sinceUp) => Mathf.Clamp01(1f - sinceUp / DropsFor);
}
