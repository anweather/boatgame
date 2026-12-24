// What the sea does to the colour of the rock beside it (#1660): a dark wet band whose upper edge wanders, and weed on what the lowest water leaves bare, thickest on tops and thinning upward. Nought to one, for a painter or a shader to follow; the notch the sea cuts is in BrokenCliffs.
using UnityEngine;

public static class CliffTide
{
    public const float WetTo = 2.4f, WeedTo = 1.15f;

    public static float Wet(Vector3 at)
    {
        float edge = 1.55f + 0.55f * BrokenCliffs.Noise((at.x + at.z) / 6f, (at.x - at.z) / 6f, 21) + 0.3f * BrokenCliffs.Noise((at.x + at.z) / 0.9f, (at.x - at.z) / 0.9f, 22);
        return Mathf.Clamp01((edge - at.y) / 0.35f);
    }

    public static float Weed(Vector3 at, Vector3 n)
    {
        float patch = 0.5f + 0.5f * BrokenCliffs.Noise((at.x + 0.4f * at.y) / 1.1f, (at.z - 0.3f * at.y) / 1.1f, 23);
        return Mathf.Clamp01((WeedTo * (0.35f + 0.65f * Mathf.Clamp01(n.y)) - at.y) / 0.5f + patch - 0.45f) * (at.y < WeedTo + 0.3f ? 1f : 0f);
    }
}
