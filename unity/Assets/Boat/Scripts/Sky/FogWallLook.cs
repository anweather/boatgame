using UnityEngine;

// How ragged a fog bank's wall is drawn on each of its ways (F36, Sky's FogWall, FogWall.shader): its top is ragged only where the wall stands well off the eye and over it; where the eye stands in the bank (the wall close round it, B356) or over its top, the wall fades by height alone, so its ragged line and its rolling height do not stand as tall blurred columns over the sea; and a bank seen from kilometres off stands taller (B111), so it reads as a bank on the horizon, not a line of haze.
public static class FogWallLook
{
    public const float RaggedFrom = 60f, RaggedFull = 240f, OverTopShare = 0.5f, TallFrom = 800f, TallFull = 3000f, TallMost = 2.5f, FootSoftFrom = 0.25f, FootSoftFull = 1f, AloftFrom = 0.6f, AloftGone = 1.15f;
    public const int Between = 4;

    public static float Tall(float far) => 1f + (TallMost - 1f) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(TallFrom, TallFull, far));

    public static float Ragged(float far, float eyeOver, float high)
    {
        float off = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(RaggedFrom, RaggedFull, far));
        float under = high > 0f ? Mathf.Clamp01((high - eyeOver) / (high * OverTopShare)) : 0f;
        return off * under;
    }

    public static float FootSoft(float eyeOver, float high) => high > 0f ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(high * FootSoftFrom, high * FootSoftFull, eyeOver)) : 0f;

    public static float FromAloft(float eyeOver, float high) => high > 0f ? 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(high * AloftFrom, high * AloftGone, eyeOver)) : 1f;

    public static float Round(float[] ways, int point)
    {
        int n = ways.Length, k = point / Between % n;
        float t = point % Between / (float)Between, a = ways[(k + n - 1) % n], b = ways[k], c = ways[(k + 1) % n], d = ways[(k + 2) % n];
        float curved = b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));
        return Mathf.Clamp(curved, Mathf.Min(b, c), Mathf.Max(b, c));
    }
}
