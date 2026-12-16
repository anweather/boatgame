using UnityEngine;

// The throw (G10, shared with D24's harpoon; GLOSSARY: throw): while one hand holds a thing, the other, empty hand closed winds up, the aim ring filling over a second; opening the holding hand throws it along the look, as fast as the share wound up (at most 14 m/s for a 1.5 kg thing, a lighter thing faster up to a limit); too little wind-up is the plain drop. The same wind-up and look give the same flight: Fly steps it under gravity a fixed step at a time, and Lands finds where it comes down to a level.
public static class Throwing
{
    public const float WindUpFor = 1f, LeastShare = 0.1f, MostSpeed = 14f, ForMass = 1.5f, Fastest = 20f, Gravity = 9.81f;
    public const float Step = 0.02f, LongestFlight = 10f;

    public struct Thrown
    {
        public Vector3 at, going;
        public float flown;
    }

    public static float Share(double woundFor) => Mathf.Clamp01((float)(woundFor / WindUpFor));

    public static bool Throws(float share) => share >= LeastShare;

    public static float Speed(float share, float mass) => Mathf.Clamp01(share) * Mathf.Min(Fastest, MostSpeed * Mathf.Sqrt(ForMass / Mathf.Max(mass, 0.01f)));

    public static Vector3 Velocity(float share, float mass, Vector3 look) => look.normalized * Speed(share, mass);

    public static Thrown From(Vector3 hand, float share, float mass, Vector3 look) => new Thrown { at = hand, going = Velocity(share, mass, look) };

    public static Thrown Fly(Thrown t, float seconds)
    {
        int steps = Mathf.Clamp(Mathf.RoundToInt(seconds / Step), 0, Mathf.RoundToInt(LongestFlight / Step));
        for (int i = 0; i < steps; i++) t = Once(t);
        return t;
    }

    public static Thrown Once(Thrown t)
    {
        t.going.y -= Gravity * Step;
        t.at += t.going * Step;
        t.flown += Step;
        return t;
    }

    public static bool Lands(Thrown t, float level, out Thrown landed)
    {
        int most = Mathf.RoundToInt(LongestFlight / Step);
        for (int i = 0; i < most; i++)
        {
            var next = Once(t);
            if (next.at.y <= level && next.going.y < 0f)
            {
                float k = (t.at.y - level) / Mathf.Max(t.at.y - next.at.y, 1e-6f);
                landed = next;
                landed.at = Vector3.Lerp(t.at, next.at, Mathf.Clamp01(k));
                return true;
            }
            t = next;
        }
        landed = t;
        return false;
    }
}
