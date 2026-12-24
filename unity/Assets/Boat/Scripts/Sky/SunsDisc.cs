using UnityEngine;

// What is left of the sun's disc over the sea's line (#1518): the light on the water, the land and the boat was the light of the disc's middle alone, so the golden path went out in one frame with half the disc still up. Now it is the light of the part still seen: Left is that part's share of the disc, Middle how high the middle of that part stands, and Way the way to it, so the path narrows and dims as the disc goes and ends with its last sliver. Radius is the disc's as it is drawn (SkyCommon.hlsl LowSunRadius, a little more for its soft rim). A sun or a moon whole over the line is as it was. All of it, with the shaders' other mends of a dusk (_DuskSteady), only where Steady says: with the slow sun or any look of the evening asked for; with every switch off the light is the disc's middle's, as it always was. Shades says whether a light is bright enough to throw a shade one could see: in a night with no moon it is not, and the four squares of the sun's shadow are not drawn (#1647).
public static class SunsDisc
{
    public static bool Steady(bool slowSun, string looks, float sunsetBlue) => slowSun || looks != SkyLooks.None || sunsetBlue > 0f;

    public const float Radius = 0.0285f;

    static float Over(float y) => Mathf.Clamp(y / Radius, -1f, 1f);

    public static float Left(float y)
    {
        float s = Over(y);
        return s >= 1f ? 1f : s <= -1f ? 0f : 0.5f + (s * Mathf.Sqrt(1f - s * s) + Mathf.Asin(s)) / Mathf.PI;
    }

    public static float Middle(float y)
    {
        float s = Over(y);
        if (s >= 1f) return y;
        if (s <= -1f) return y + Radius;
        float left = Left(y);
        return left < 1e-4f ? 0f : Mathf.Max(0f, y + Radius * 2f / 3f * Mathf.Pow(1f - s * s, 1.5f) / (Mathf.PI * left));
    }

    public static Vector3 Way(Vector3 to, bool steady)
    {
        if (!steady || to.y >= Radius) return to;
        float y = Middle(to.y), flat = Mathf.Sqrt(to.x * to.x + to.z * to.z), wide = Mathf.Sqrt(1f - y * y) / Mathf.Max(flat, 1e-6f);
        return new Vector3(to.x * wide, y, to.z * wide);
    }

    public static Vector3 Through(Vector3 to, bool steady) => !steady ? Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, to.y) : Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, Mathf.Max(Middle(to.y), 0f)) * Left(to.y);

    public const float ShadeLeast = 1e-5f;

    public static bool Shades(Vector3 light) => Mathf.Max(light.x, Mathf.Max(light.y, light.z)) > ShadeLeast;
}
