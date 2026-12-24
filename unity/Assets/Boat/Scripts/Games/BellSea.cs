// The sea a diving bell is let down into: how the ship lifts and rolls in a swell that gets up at an hour the horizon tells beforehand, and the reef's wall with its ledges and its overhang, by depth. Fixed by the hour and the place, never rolled.
using UnityEngine;

public static class BellSea
{
    public const float Calm = 0.1f, Heavy = 0.62f, TellsAt = 270f, GetsUpAt = 330f, UpBy = 480f, Floor = 35f;
    public const float FirstLedge = 12.6f, Overhang = 16.4f, OverhangEnds = 18.2f, SecondLedge = 21.4f, ThirdLedge = 33f;

    public static float Swell(float now) => Mathf.Lerp(Calm, Heavy, Mathf.SmoothStep(0f, 1f, (now - GetsUpAt) / (UpBy - GetsUpAt)));

    public static float Told(float now) => Mathf.Clamp01((now - TellsAt) / 60f);

    public static float Lift(float now) => Swell(now) * (0.7f * Mathf.Sin(now * 0.82f) + 0.3f * Mathf.Sin(now * 1.31f + 1.1f));

    public static float Roll(float now) => 0.16f * Swell(now) * Mathf.Sin(now * 0.67f + 0.4f);

    public static float LiftGoing(float now) => (Lift(now + 0.05f) - Lift(now - 0.05f)) * 10f;

    static float Out(float depth, float from, float to, float soft)
    {
        return Mathf.SmoothStep(0f, 1f, (depth - from) / soft) * Mathf.SmoothStep(0f, 1f, (to - depth) / soft);
    }

    public static float Wall(float depth)
    {
        if (depth < 0f) return -8f;
        float z = -0.4f + 0.25f * Mathf.Sin(depth * 0.9f) - 0.02f * depth;
        z += 2.2f * Out(depth, FirstLedge, FirstLedge + 2.4f, 0.3f);
        z += 2.9f * Out(depth, Overhang, OverhangEnds, 0.4f);
        z -= 1.6f * Out(depth, OverhangEnds, SecondLedge, 0.5f);
        z += 2.1f * Out(depth, SecondLedge, SecondLedge + 2f, 0.3f);
        z += 2.4f * Mathf.SmoothStep(0f, 1f, (depth - ThirdLedge) / 0.3f);
        return depth >= Floor ? 30f : z;
    }
}
