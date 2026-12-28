// How wet a land in the air still is (an island on a stem, brief 420), by the rain that fell on it in the last hour of the world's day and nothing else: while it rains a curtain falls from its brim, for an hour after it drips, ever fewer places, and falls run that are dry in dry weather. The rain is asked of the weather's own rules for the moments gone by, so every copy of the game says the same.
using System;
using UnityEngine;

public static class BrimWet
{
    public const float Hour = 1f, Whole = 0.6f, FromRain = 0.08f, Opens = 5f, Thin = 1f;
    public const int Looks = 12;

    public static float Of(Func<float, float> rainHoursAgo)
    {
        float wet = 0f;
        for (int k = 0; k <= Looks; k++)
        {
            float ago = Hour * k / Looks, rain = rainHoursAgo(ago);
            if (rain < FromRain) continue;
            wet = Mathf.Max(wet, Mathf.Clamp01(rain / Whole) * (1f - ago / Hour));
        }
        return wet;
    }

    public static float Runs(float wet, float asks) => asks <= 0f ? 1f : Mathf.Clamp01((wet - asks) * Opens);
}
