using UnityEngine;

// Ice keeps fish (W24, D57): a fish lying on ice, with at least half its own weight of it, ages at a quarter of the pace, so a fresh one keeps six hours of play and not an hour and a half; ice enough for only some of a catch keeps that share. The ice melts as it would without the fish.
public static class IceKeeps
{
    public const float Times = 4f, IcePerKg = 0.5f;

    public static float Share(float iceKg, float fishKg) => fishKg <= 0f ? 0f : Mathf.Clamp01(iceKg / (fishKg * IcePerKg));

    public static double Spared(double seconds) => System.Math.Max(0.0, seconds) * (1.0 - 1.0 / Times);
}
