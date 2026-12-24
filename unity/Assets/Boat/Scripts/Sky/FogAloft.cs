using UnityEngine;

// How high a fog lies, for the sky over the line (-fog-drifts, off by default): the same air that hides an island hides the low sky behind it, as if it lay Deep metres thick over the sea, so the sky pales most at the line and by less the higher one looks, in a thin fog until some 20 degrees up, in a thick one overhead; and the colour of the sky a little over the line beside the line's own, which is what a hidden island takes (Air.hlsl's HazeBehind). Handed to every shader as _AirAloft.
public static class FogAloft
{
    public const float Deep = 167f, Most = 0.8f, Up = 0.15f, Least = 0.02f;

    public static float Thick(float added) => Mathf.Min(added * Deep, Most);

    public static float SkyLeft(float thick, float up)
    {
        float t = thick / Mathf.Max(up, 0.004f);
        return Mathf.Max(Mathf.Exp(-t * t), Least);
    }

    public static Vector3 Over(Vector3 sun, Vector3 line, Vector2 deep)
    {
        var sum = Vector3.zero;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            sum += SkyDeep.Deepened(Atmosphere.Sky(new Vector3(Mathf.Cos(a), Up, Mathf.Sin(a)).normalized, sun), line, deep);
        }
        return sum / 8f;
    }

    public static Vector4 Of(float drifts, float added, Vector3 line, Vector3 over, float lid)
    {
        float thick = Thick(added);
        if (drifts <= 0f || thick <= 0f) return Vector4.zero;
        float open = (1f - Mathf.Clamp01(lid)) * Mathf.Clamp01(drifts);
        float Beside(float o, float l) => Mathf.Lerp(1f, Mathf.Clamp(o / Mathf.Max(l, 1e-6f), 0f, 2f), open);
        return new Vector4(thick * Mathf.Clamp01(drifts), Beside(over.x, line.x), Beside(over.y, line.y), Beside(over.z, line.z));
    }
}
