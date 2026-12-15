using UnityEngine;

// A fire's colour from its heat (X36, the study docs/design/studies/fire-rendering.md): a heat of 0 to 1 is a temperature from the dull red edge (1000 K) to the hot core (3200 K), most of the body orange (the heat to the power Climbs), coloured as a hot body glows (the blackbody's colour) and as bright as it is hot, steeply, so the core is three or four times past white and the edge a dim red; Flame.shader reads it as a ramp (FireLooks.Ramp).
public static class FireHeat
{
    public const float Coolest = 1000f, Hottest = 3200f, WhiteAt = 2300f, Steep = 3f, Climbs = 1.6f;

    public const int RampTexels = 256;

    public static float Kelvin(float heat) => Mathf.Lerp(Coolest, Hottest, Mathf.Pow(Mathf.Clamp01(heat), Climbs));

    public static Color Glows(float kelvin)
    {
        float t = kelvin / 100f;
        float r = t <= 66f ? 1f : Mathf.Clamp01(329.698727446f * Mathf.Pow(t - 60f, -0.1332047592f) / 255f);
        float g = t <= 66f ? Mathf.Clamp01((99.4708025861f * Mathf.Log(t) - 161.1195681661f) / 255f) : Mathf.Clamp01(288.1221695283f * Mathf.Pow(t - 60f, -0.0755148492f) / 255f);
        float b = t >= 66f ? 1f : t <= 19f ? 0f : Mathf.Clamp01((138.5177312231f * Mathf.Log(t - 10f) - 305.0447927307f) / 255f);
        return new Color(r, g, b, 1f);
    }

    public static float Bright(float kelvin) => Mathf.Pow(kelvin / WhiteAt, Steep);

    public static Color Seen(float heat)
    {
        float k = Kelvin(heat);
        var c = Glows(k);
        float b = Bright(k);
        return new Color(c.r * b, c.g * b, c.b * b, 1f);
    }

    public static Color[] Ramp()
    {
        var ramp = new Color[RampTexels];
        for (int i = 0; i < RampTexels; i++) ramp[i] = Seen(i / (RampTexels - 1f));
        return ramp;
    }
}
