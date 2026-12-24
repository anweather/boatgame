// What the game's clear water leaves of each colour (brief 316): straight down by Underwater.cs's own numbers (a third of red after 4.5 m, of green after 12, of blue after 30), and along a look by the sea's own (Sea.shader's absorbed), a little clearer over a reef's edge.
using UnityEngine;

public static class DeepWater
{
    public static readonly Vector3 FallsDown = new(4.5f, 12f, 30f), TakesAlong = new(0.3f, 0.07f, 0.045f);
    public const float Clearer = 0.5f;

    public static Vector3 Left(float depth)
    {
        float d = Mathf.Max(0f, depth);
        return new Vector3(Mathf.Exp(-d / FallsDown.x), Mathf.Exp(-d / FallsDown.y), Mathf.Exp(-d / FallsDown.z));
    }

    public static Vector3 Through(float metres)
    {
        float m = Mathf.Max(0f, metres) * Clearer;
        return new Vector3(Mathf.Exp(-TakesAlong.x * m), Mathf.Exp(-TakesAlong.y * m), Mathf.Exp(-TakesAlong.z * m));
    }
}
