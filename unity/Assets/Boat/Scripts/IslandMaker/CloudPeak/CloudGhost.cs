using UnityEngine;

// One's own shadow on the cloud, as one sees it from the basket a few metres under the cloud's top: a grey figure in its basket with the rope going up from it, and round its head a ring of light, blue within and red without. A picture made from numbers (At), square, its middle the shadow of the eye; how much light it adds is its colour, how much it darkens its alpha.
public static class CloudGhost
{
    public const float Across = 9f, Off = 11f, LowestLook = -20f, RingAt = 0.5f, RingWide = 0.13f, RingLight = 0.13f, HaloLight = 0.04f, Darkest = 0.4f;

    static float Soft(float off, float edge) => 1f - Mathf.SmoothStep(0f, 1f, off / edge + 0.5f);

    static float Figure(float x, float y)
    {
        float head = Soft(Mathf.Sqrt(x * x + y * y * 0.72f) - 0.062f, 0.035f), wide = Mathf.Lerp(0.05f, 0.15f, Mathf.SmoothStep(0f, 1f, (-0.06f - y) / 0.09f)), body = Soft(Mathf.Max(Mathf.Abs(x) - wide, Mathf.Max(y + 0.06f, -0.5f - y)), 0.045f);
        float basket = Soft(Mathf.Max(Mathf.Abs(x) - 0.29f, Mathf.Max(y + 0.26f, -0.62f - y)), 0.06f), knot = 0.62f, ropes = 0f;
        if (y > -0.3f && y < knot) ropes = Soft(Mathf.Abs(Mathf.Abs(x) - 0.29f * (knot - y) / (knot + 0.26f)) - 0.004f, 0.03f) * 0.6f;
        if (y >= knot) ropes = Soft(Mathf.Abs(x) - 0.012f, 0.03f) * 0.7f;
        return Mathf.Max(Mathf.Max(head, body), Mathf.Max(basket, ropes));
    }

    public static Color At(float x, float y)
    {
        float round = Mathf.Sqrt(x * x + y * y), edge = 1f - Mathf.SmoothStep(0f, 1f, (Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)) - 0.72f) / 0.28f);
        float Lit(int c)
        {
            float at = RingAt + (1f - c) * RingWide * 0.42f, off = (round - at) / (RingWide * 0.5f), second = (round - at * 1.62f) / (RingWide * 0.6f);
            return (RingLight * (Mathf.Exp(-off * off) + 0.22f * Mathf.Exp(-second * second)) + HaloLight * Mathf.Exp(-round * round * 7f)) * edge;
        }
        return new Color(Lit(0), Lit(1), Lit(2), Darkest * Figure(x, y) * edge);
    }

    public static Vector3 Toward(Vector3 sunward)
    {
        float turn = Mathf.Atan2(-sunward.x, -sunward.z), down = Mathf.Max(Mathf.Asin(Mathf.Clamp(-sunward.normalized.y, -1f, 1f)), LowestLook * Mathf.Deg2Rad);
        return new Vector3(Mathf.Sin(turn) * Mathf.Cos(down), Mathf.Sin(down), Mathf.Cos(turn) * Mathf.Cos(down));
    }
}
