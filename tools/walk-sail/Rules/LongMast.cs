using UnityEngine;

// The long mast between two at home (GLOSSARY: a thing between two): a pole that lies at the edge of the grove and belongs on its two crutches by the dock. One alone takes an end and drags the other over the sand, slowly; two take an end each and walk, as far apart as it is long. On the ground, x and z.
public static class LongMast
{
    public const float Long = 4.4f, Takes = 1.9f, Near = 2.3f, AlonePace = 0.55f, TwoPace = 1.05f, Gives = 0.95f, InHand = 0.7f, Beside = 0.26f;

    static Vector2 Along(Vector2 from, Vector2 to, float far)
    {
        var by = to - from;
        float l = by.magnitude;
        return l < 1e-3f ? from + new Vector2(far, 0f) : from + by * (far / l);
    }

    public static Vector2 Drags(Vector2 hand, Vector2 other) => Along(hand, other, Long);

    public static Vector2 HeldBy(Vector2 hand, Vector2 mate) => Along((hand + mate) * 0.5f, hand, Long * 0.5f);

    public static float Pace(bool alone) => alone ? AlonePace : TwoPace;

    public static Vector2 Keeps(Vector2 at, Vector2 mate)
    {
        float far = (at - mate).magnitude, whole = Long + InHand * 2f;
        return Along(mate, at, Mathf.Clamp(far, whole - Gives, whole + Gives));
    }

    public static bool Reaches(Vector2 at, Vector2 end) => (at - end).magnitude < Takes;

    public static bool OnItsCrutches(Vector2 one, Vector2 other, Vector2 middle) => ((one + other) * 0.5f - middle).magnitude < Near || (one - middle).magnitude < Near * 0.8f || (other - middle).magnitude < Near * 0.8f;
}
