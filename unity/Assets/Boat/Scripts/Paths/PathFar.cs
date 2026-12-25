using UnityEngine;

// The path kit's far look (C172): past From the ground's shader leaves the verge's small raggedness, which only
// flickers at a pixel a hand across, and draws the path as a soft line of its mean width (by Till wholly), so from 40 m
// to the sea it reads as one worn line in the island's own paint, as wide as the near earth is on the mean.
public static class PathFar
{
    public const float From = 45f, Till = 90f, Soft = 0.12f;

    public static float Beyond(float halfWide)
    {
        const int along = 400;
        float sum = 0f;
        for (int k = 0; k < along; k++)
        {
            var at = new Vector2(k * 0.731f, k * 0.377f);
            float lo = 0f, hi = halfWide * 3f + 2f;
            for (int s = 0; s < 24; s++)
            {
                float mid = (lo + hi) * 0.5f;
                if (PathVerge.At(at, mid, halfWide).Earth > 0.5f) lo = mid;
                else hi = mid;
            }
            sum += lo;
        }
        return sum / along - halfWide;
    }

    public static readonly float Over = Beyond(1f);
}
