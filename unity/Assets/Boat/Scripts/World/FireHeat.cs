using UnityEngine;

// A fire's colour from its heat (X36, recoloured by X41 after the study T162 of fire in other games, on its branch chore/T162-video-research): a heat of 0 to 1 is a temperature from the dull red edge (Coolest) to the hot core (Hottest), climbing slowly so most of the visible body is orange, coloured as a hot body glows (the blackbody's colour); its brightness opens fast from a dim edge, so the deep red edge and the orange body are bright enough to see, and stops at a cream core a little past white in red and green, never a lemon yellow; Seen is the colour as the screen shows it (the bake's preview); Light is the same as the light a linear-space shader adds up, which the screen's own curve turns back into Seen (X38: the ramp handed in as Seen was shown lifted, its orange as yellow); Flame.shader reads Light as a ramp (FireLooks.Ramp).
public static class FireHeat
{
    public const float Coolest = 1000f, Hottest = 4000f, Climbs = 1.8f, EdgeBright = 0.15f, CoreBright = 1.25f, Opens = 0.5f;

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

    public static float Bright(float heat) => Mathf.Lerp(EdgeBright, CoreBright, Mathf.Pow(Mathf.Clamp01(heat), Opens));

    public static Color Seen(float heat)
    {
        var c = Glows(Kelvin(heat));
        float b = Bright(heat);
        return new Color(c.r * b, c.g * b, c.b * b, 1f);
    }

    public static Color[] Ramp()
    {
        var ramp = new Color[RampTexels];
        for (int i = 0; i < RampTexels; i++) ramp[i] = Seen(i / (RampTexels - 1f));
        return ramp;
    }

    public const float ScreenGamma = 2.2f;

    public static Color Light(float heat)
    {
        var c = Seen(heat);
        return new Color(Mathf.Pow(c.r, ScreenGamma), Mathf.Pow(c.g, ScreenGamma), Mathf.Pow(c.b, ScreenGamma), 1f);
    }

    public static Color[] LightRamp()
    {
        var ramp = new Color[RampTexels];
        for (int i = 0; i < RampTexels; i++) ramp[i] = Light(i / (RampTexels - 1f));
        return ramp;
    }
}
