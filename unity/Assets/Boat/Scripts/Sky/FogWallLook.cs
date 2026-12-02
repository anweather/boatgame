using UnityEngine;

// How ragged a fog bank's wall is drawn on each of its ways (F36, Sky's FogWall, FogWall.shader): its top is ragged only where the wall stands well off the eye and over it; where the eye stands in the bank (the wall close round it, B356) or over its top, the wall fades by height alone, so its ragged line and its rolling height do not stand as tall blurred columns over the sea.
public static class FogWallLook
{
    public const float RaggedFrom = 60f, RaggedFull = 240f, OverTopShare = 0.5f;

    public static float Ragged(float far, float eyeOver, float high)
    {
        float off = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(RaggedFrom, RaggedFull, far));
        float under = high > 0f ? Mathf.Clamp01((high - eyeOver) / (high * OverTopShare)) : 0f;
        return off * under;
    }
}
