using UnityEngine;

// The air between the eye and what it sees (B166, B167, unity/docs/sky-and-light.md "The air"): one value made once a frame by the sky from the weather where the camera is (the clear haze, the weather's thickening in dark and rain, a fog bank's look, the storm's murk, the colour it all greys toward, the far air's reach in dry and damp air) and, under the water, the water's own; one model of how much of a shape is left at a distance (Seen, the same as Air.hlsl's AirSeen), which every shader draws by; AirInPlay alone writes it into the drawing, and URP's own fog, which the lit things take only where no air is written (F08, AiredLit.hlsl), is matched to it at LitMatchedAt.
public struct Air
{
    public const float Clear = 0.0011f, Thickest = 4f, SeeFurther = 2f, RainThickens = 0.7f, ClearReach = 60000f, DampReach = 18000f, LitMatchedAt = 1500f, DrawnAt = 7000f, RaysInClearAir = 0.2f, RaysFullFrom = 0.6f;

    public float clear, weather, fog, look, depth, reach, murk, nearClear;
    public Color colour;
    public FarHaze far;
    public bool under;
    public Vector4 aloft;
    public Color underColour;
    public float underDensity, underFades;

    public static float Thickening(float dark, float rainSheet) => Mathf.Lerp(1f, Thickest, Mathf.Max(dark, rainSheet * RainThickens));

    public static float Thickened(float clear, float dark, float rainSheet)
    {
        float t = Thickening(dark, rainSheet);
        return clear * Mathf.Sqrt(1f + (t * t - 1f) / (SeeFurther * SeeFurther));
    }

    public static float ThickeningOf(float weather, float clear)
    {
        float w = weather / Mathf.Max(clear, 1e-6f);
        return Mathf.Sqrt(Mathf.Max(1f, 1f + (w * w - 1f) * SeeFurther * SeeFurther));
    }

    public static float ReachIn(float humidity) => Mathf.Lerp(ClearReach, DampReach, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.9f, humidity)));

    public static float Beyond(float thick, float clear) => Mathf.Sqrt(Mathf.Max(0f, thick * thick - clear * clear));

    public static Color Grey(Color c)
    {
        float l = 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        return new Color(l * 0.98f, l, l * 1.02f);
    }

    public static Air Of(float clear, float dark, float rainSheet, float humidity, float fog, float look, float depth, float murk, Color colour) => new()
    {
        clear = clear,
        weather = Thickened(clear, dark, rainSheet),
        fog = fog,
        look = look,
        depth = depth,
        reach = ReachIn(humidity),
        murk = murk,
        colour = Color.Lerp(colour, Grey(colour), look),
    };

    public float Felt => Mathf.Max(weather, fog);

    public float HoldsGlow
    {
        get
        {
            float thickened = Mathf.Clamp01((ThickeningOf(weather, clear) - 1f) / (Thickest - 1f));
            float damp = Mathf.InverseLerp(ClearReach, DampReach, reach);
            return Mathf.Max(Mathf.Max(thickened, damp * damp), look);
        }
    }

    public float RaysCaught
    {
        get
        {
            float thickened = Mathf.Clamp01((ThickeningOf(weather, clear) - 1f) / (Thickest - 1f));
            float damp = Mathf.InverseLerp(ClearReach, DampReach, reach);
            float hazed = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Max(Mathf.Max(thickened, damp), look) / RaysFullFrom));
            return Mathf.Lerp(RaysInClearAir, 1f, hazed);
        }
    }

    public float Added => Beyond(fog, clear);

    public float Extra => Beyond(Felt, clear);

    public float Linear => under ? underFades : 1f / reach;

    public float Gaussian => under ? underDensity : Extra;

    public float Seen(float dist)
    {
        float thick = Mathf.Max(dist - (under ? 0f : nearClear), 0f) * Gaussian;
        return Mathf.Exp(-dist * Linear) * Mathf.Exp(-thick * thick);
    }

    public float Density => under ? underDensity : Mathf.Sqrt(Linear / LitMatchedAt + Gaussian * Gaussian);

    public Color Haze => under ? underColour : colour;

    public Vector4 Shaders => new(Linear, Gaussian, DrawnAt, under ? 0f : nearClear);

    public Vector4 FogLook => new(look, Added, depth, 0f);

    public Air ClearNear(float metres)
    {
        var a = this;
        a.nearClear = metres;
        return a;
    }

    public static float LevelOf(Vector3 light) => 0.2126f * light.x + 0.7152f * light.y + 0.0722f * light.z;

    public Air Hazed(Color mean, FarHaze ring)
    {
        var a = this;
        a.colour = mean;
        a.far = ring;
        return a;
    }

    public Air Lying(Vector4 aloft)
    {
        var a = this;
        a.aloft = aloft;
        return a;
    }

    public Vector4 Aloft => under ? Vector4.zero : aloft;

    public Air Under(Color water, float density, float fades = 0f)
    {
        var a = this;
        a.under = true;
        a.underColour = water;
        a.underDensity = density;
        a.underFades = fades;
        return a;
    }
}
