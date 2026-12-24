using UnityEngine;

// The sums the landings' grounds share: a step eased at both ends (Smooth), and the height between the points of a metre grid (Between).
public static class GroundSums
{
    public static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    public static float Between(float[] heights, float span, float x, float z)
    {
        int n = (int)span + 1;
        x = Mathf.Clamp(x, 0f, span - 0.001f);
        z = Mathf.Clamp(z, 0f, span - 0.001f);
        int i = (int)x, j = (int)z;
        float u = x - i, v = z - j;
        return Mathf.Lerp(Mathf.Lerp(heights[j * n + i], heights[j * n + i + 1], u), Mathf.Lerp(heights[(j + 1) * n + i], heights[(j + 1) * n + i + 1], u), v);
    }
}
