using System.Collections.Generic;
using UnityEngine;

// The changes tried for experiment #1549, each a chain with one thing changed from today's: the sun's warm tint taken off the sky as the sun gets low (by the low sun's own share, Sky.SunLow; or fully by the sun 3 degrees up, from 12; and that kept toward the sun), the same everywhere, the sky's deepening kept on as the sun sets, its richening raised at a low sun, the ozone doubled and the haze taken out of the air.
public static class Trials
{
    public const float UntintFrom = 0.2079f, UntintBy = 0.0523f;

    public static float Luminance(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    public static Vector3 White(Vector3 light) => Vector3.one * Luminance(light);

    public static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public static float UntintShare(float sunY) => 1f - Smooth(UntintBy, UntintFrom, sunY);

    public static float AwayShare(float nu) => 1f - Mathf.Clamp01(nu) * Mathf.Clamp01(nu);

    public static List<Chain> All() => new()
    {
        new Chain { name = "UNTINTED LOW", skyTint = (light, y, _) => Vector3.Lerp(light, White(light), Sky.SunLow(y)) },
        new Chain { name = "UNTINTED <12", skyTint = (light, y, _) => Vector3.Lerp(light, White(light), UntintShare(y)) },
        new Chain { name = "<12 NOT TOWARD", skyTint = (light, y, nu) => Vector3.Lerp(light, White(light), UntintShare(y) * AwayShare(nu)) },
        new Chain { name = "UNTINTED", skyTint = (light, _, _) => White(light) },
        new Chain { name = "DEEP HELD", deepFade = (d, _) => d },
        new Chain { name = "<12 + DEEP HELD", skyTint = (light, y, nu) => Vector3.Lerp(light, White(light), UntintShare(y) * AwayShare(nu)), deepFade = (d, _) => d },
        new Chain { name = "RICHER LOW", deepFade = (d, y) => d * SkyDeep.SunShare(y) * (1f + Sky.SunLow(y)) },
        new Chain { name = "OZONE X2", ozone = 2f },
        new Chain { name = "NO HAZE", haze = 0f },
    };
}
