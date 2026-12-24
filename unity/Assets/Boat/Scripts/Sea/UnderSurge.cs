using UnityEngine;

// The water's to and fro under the waves that sea grass and fans lean with (-under-clear, Reef.shader): of the waves drawn, the few that move the water most at the bottom where the eye is, each its way and number, its phase over the eye and how far it carries the water (m). A wave moves the water less the deeper, sooner for a short one, and where the bottom is near a long one's round is drawn out flat along it.
public static class UnderSurge
{
    public const int Kept = 3;
    public const float ShallowMost = 4f;

    public static float Carries(float amplitude, float number, float bottom)
    {
        float flat = Mathf.Max(number * bottom, 0.01f);
        return flat > 12f ? 0f : amplitude * Mathf.Min(1f / Sinh(flat), ShallowMost);
    }

    static float Sinh(float x) => 0.5f * (Mathf.Exp(x) - Mathf.Exp(-x));

    public static void Pick(Vector4[] ways, Vector4[] phases, int count, Vector2 eyeFromOrigin, float bottom, Vector4[] into)
    {
        for (int k = 0; k < Kept; k++) into[k] = Vector4.zero;
        for (int i = 0; i < count; i++)
        {
            float number = ways[i].z, carried = Carries(ways[i].w, number, bottom);
            int at = Kept;
            while (at > 0 && carried > into[at - 1].w) at--;
            if (at == Kept) continue;
            for (int k = Kept - 1; k > at; k--) into[k] = into[k - 1];
            float phase = number * (ways[i].x * eyeFromOrigin.x + ways[i].y * eyeFromOrigin.y) - phases[i].y;
            into[at] = new Vector4(ways[i].x * number, ways[i].y * number, Mathf.Repeat(phase, 2f * Mathf.PI), carried);
        }
    }
}
