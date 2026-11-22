// The autopilot peg by the tiller (B253), the plan without the engine: how hard it puts the tiller over to hold a heading (a plain helm with a little damping, as Autopilot's), and whether land lies within its reach (it lets go there rather than steer onto a shore). Boat works it; PegTests (core) prove it.
using System;
using UnityEngine;

public static class PegPlan
{
    public const float LandWithin = 100f, CheckEvery = 1f;
    public const int Rings = 4, Bearings = 16;
    public const string Land = "land within 100 m";

    public static float Heading(Vector3 forward) => Mathf.Repeat(Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg, 360f);

    public static float Off(float heading, float now) => Mathf.DeltaAngle(now, heading);

    public static float Steer(float heading, float now, float yawRate) => Mathf.Clamp(Off(heading, now) / 25f - yawRate / 40f, -1f, 1f);

    public static bool LandNear(Vector2 at, Func<Vector2, float> groundAt, float level)
    {
        if (groundAt(at) > level) return true;
        for (int r = 1; r <= Rings; r++)
            for (int k = 0; k < Bearings; k++)
            {
                float a = k * 2f * Mathf.PI / Bearings;
                if (groundAt(at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (LandWithin * r / Rings)) > level) return true;
            }
        return false;
    }
}
