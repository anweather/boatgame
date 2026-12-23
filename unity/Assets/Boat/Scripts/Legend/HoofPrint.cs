using UnityEngine;

// One print of the unicorn's (K45): where it lies round the island's middle, the way it points, and the moment on the world's clock it is made, from which it glows and fades, brightest while it is fresh, so the bright end is the way it went. A step leaves two, the fore hoof's and just behind it the hind's. Its shape is a cloven hoof's, two halves drawn in to a point at the toe with a cleft between, so a print shows which way it went even at one glow.
public struct HoofPrint
{
    public Vector2 at, forward;
    public float height;
    public bool left, fore;
    public double made;

    public const float Long = 0.13f, Wide = 0.12f, Cleft = 0.018f, Lights = 0.4f, Kept = 0.3f, FreshFor = 30f;

    public float Glow(double world, float fadesOver)
    {
        double age = world - made;
        if (age <= 0.0 || age >= fadesOver) return 0f;
        float left = 1f - (float)(age / fadesOver);
        return left * left * (Kept + (1f - Kept) * Mathf.Exp(-(float)age / FreshFor)) * Mathf.Clamp01((float)age / Lights);
    }

    public static bool Holds(Vector2 off)
    {
        float across = Mathf.Abs(off.x);
        if (across < Cleft * 0.5f * Mathf.Lerp(0.4f, 1.6f, Mathf.InverseLerp(-Long * 0.5f, Long * 0.5f, off.y))) return false;
        float y = off.y / (Long * 0.5f), half = Wide * 0.5f * Mathf.Min(1f, Mathf.Sqrt(Mathf.Max(0f, (1f - y) * 0.8f))) * (y < -0.7f ? 0.85f : 1f);
        return y >= -1f && y <= 1f && across <= half;
    }
}
