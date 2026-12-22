using UnityEngine;

// The heaped clouds golden in a low sun (experiment #1526, off by default; -cloud-gold <s> turns it on, s its strength, 1 when no number follows). The sun's colour reaching a cloud at a low angle is already deep orange through the air; what washed it to cream was the sky's blue-white light added over it at about the sun's own strength, which also lifted the shaded sides to a light grey. On, as the sun nears the line (Share: whole below WholeBelow, gone by GoneAbove, about 20 degrees up) the sky's light on the clouds and the warm light seeping through a heap are cut (SkyLightKept), the sunlit sides are lit harder (SunHarder) and their colour drawn toward a deep gold of the same brightness (Richer), so the lit sides go orange-gold against deep cool shade; storms keep their grey (SkyCommon.hlsl Clouds reads _CloudGold).
public static class CloudGold
{
    public const string Flag = "-cloud-gold";

    public const float WholeBelow = 0.12f, GoneAbove = 0.34f, NightBelow = -0.12f, DarkBelow = -0.04f;

    public const float SkyLightKept = 0.22f, SunHarder = 2.8f, Richer = 1f;

    public static float Strength(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Max(0f, s);
        return 1f;
    }

    public static float Share(float sunY)
    {
        float high = Mathf.Clamp01((sunY - WholeBelow) / (GoneAbove - WholeBelow));
        float set = Mathf.Clamp01((sunY - NightBelow) / (DarkBelow - NightBelow));
        return (1f - high * high * (3f - 2f * high)) * set * set * (3f - 2f * set);
    }

    public static Vector4 Shown(float strength, float sunY) => new Vector4(strength * Share(sunY), SkyLightKept, SunHarder, Richer);
}
