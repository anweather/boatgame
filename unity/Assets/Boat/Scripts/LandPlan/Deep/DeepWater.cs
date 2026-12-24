// What the game's clear water leaves of each colour (briefs 316 and 329): straight down and along a look by the newest water's own numbers (Shaders/UnderClear.hlsl: ClearFalls, ClearLost), and along a look clearer over a reef's edge.
using UnityEngine;

public static class DeepWater
{
    public static readonly Vector3 FallsDown = new(0.24f, 0.048f, 0.026f), TakesAlong = new(0.3f, 0.075f, 0.045f);
    public const float Clearer = 0.4f;

    public static Vector3 Left(float depth)
    {
        float d = Mathf.Max(0f, depth);
        return new Vector3(Mathf.Exp(-d * FallsDown.x), Mathf.Exp(-d * FallsDown.y), Mathf.Exp(-d * FallsDown.z));
    }

    public static Vector3 Through(float metres)
    {
        float m = Mathf.Max(0f, metres) * Clearer;
        return new Vector3(Mathf.Exp(-TakesAlong.x * m), Mathf.Exp(-TakesAlong.y * m), Mathf.Exp(-TakesAlong.z * m));
    }
}
