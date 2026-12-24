using UnityEngine;

// What the shaders of the deep are told each frame (DeepLit.hlsl, DeepVeil.shader), worked out with no Unity scene (brief 361): how much an eye used to its place takes of the light, by the water, the sky and the lamps round it; how the street's lamps burn at the hour; the bell of air the eye is in.
public struct DeepLights
{
    public const float NoonSky = 0.62f, NoonSun = 0.97f, GainMost = 14f, GainLeast = 0.6f, FirstDepth = 8f;
    static readonly Vector3 PageSky = new(0.525f, 0.819f, 1.05f), PageSun = new(3.6f, 3.42f, 3.1f);

    public Vector4 gain, fed, pocket;

    static float Bright(Color c) => 0.25f * c.r + 0.55f * c.g + 0.2f * c.b;

    static readonly float AtTheTop = DeepEye.Opens(DeepEye.Here(FirstDepth, 0f, PageSky, PageSun, 1f, Vector3.zero, false), false);

    public static float Opens(DeepKept kept, Vector3 eye, Vector3 looks, Color sky, Color sun, bool bell, out Vector3 whites)
    {
        var air = kept.AirAt(eye);
        var here = DeepEye.Here(-eye.y, -looks.y, PageSky * Mathf.Clamp01(Bright(sky) / NoonSky), PageSun * Mathf.Clamp01(Bright(sun) / NoonSun), air.w, new Vector3(air.x, air.y, air.z), bell);
        whites = DeepEye.Whites(here);
        return Mathf.Clamp(DeepEye.Opens(here, bell) / AtTheTop, GainLeast, GainMost);
    }

    public static DeepLights Of(float opened, Vector3 whites, float hour, bool dry, float airFace)
    {
        var fed = DeepHours.Burns(DeepHours.OfTheClock(hour));
        return new DeepLights { gain = new Vector4(opened * whites.x, opened * whites.y, opened * whites.z, opened), fed = new Vector4(fed.to, fed.low, fed.flares, 1f), pocket = new Vector4(0f, airFace, 0f, dry ? 1f : 0f) };
    }
}
