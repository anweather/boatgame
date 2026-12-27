using UnityEngine;

// A bank of turf (#1783, brief 495): what holds a city's worked ground everywhere no wall is truly needed. It climbs 1 in 1.5, which grass holds and a foot walks; past WholeFor metres of it the ground is no bank but the hill's own steepness and it climbs faster (Past), so that a cliff is met and not carried on for ever.
public static class TurfBank
{
    public const float Slope = 1f / 1.5f, WholeFor = 10f, Steepens = 1.4f;

    public static float Past(float off) => Mathf.Max(0f, off - WholeFor) * Steepens;
}
