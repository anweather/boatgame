using UnityEngine;

// A thing of the crew's wall in the hand of somebody of home, second by second (-our-shelf, ShelfHeld): the hand goes to where it rests, takes hold (Takes), lifts it off and brings it before them, holds it, and at the end carries it to where it is to rest and lets go. Where the hand is wanted and how much (Hand), whether the body hops for it (Hop, a child under a peg), and where the thing is between the place it rests and the palm (Thing). Plain sums of the clock, the same on every machine.
public static class ShelfReach
{
    public const float Takes = 0.9f, Grips = 0.28f, HopsUp = 0.3f, HopFor = 0.42f, OverBrow = 0.02f;

    static float Soft(float x)
    {
        x = Mathf.Clamp01(x);
        return x * x * (3f - 2f * x);
    }

    public static (Vector3 at, float much) Hand(in ShelfHeld h, double world)
    {
        float since = (float)(world - h.from), left = (float)(h.to - world);
        if (since < 0f || left < 0f) return (h.at, 0f);
        return since < left ? (h.at, since < Takes ? Soft(since / Takes) : 1f - Soft((since - Takes) / Takes)) : (h.goesAt, left < Takes ? Soft(left / Takes) : 1f - Soft((left - Takes) / Takes));
    }

    public static bool Free(in ShelfHeld h, double world) => world - h.from < Takes || h.to - world < Takes;

    public static float Hop(in ShelfHeld h, double world)
    {
        float since = (float)(world - h.from), left = (float)(h.to - world), off = Mathf.Min(Mathf.Abs(since - Takes), Mathf.Abs(left - Takes)) / HopFor;
        return off >= 0.5f ? 0f : HopsUp * (1f - 4f * off * off);
    }

    public static (Vector3 at, Quaternion turn) Thing(in ShelfHeld h, double world, Vector3 palm, Vector3 head, float turned)
    {
        float since = (float)(world - h.from), left = (float)(h.to - world);
        if (since < Takes) return (h.at, h.turn);
        if (left < Takes) return (h.goesAt, h.goesTurn);
        bool first = since < left;
        float off = first ? since - Takes : left - Takes, grip = Soft(off / Grips), held = Soft(off / Takes);
        var own = Quaternion.Euler(0f, turned, 0f);
        var to = h.worn ? Vector3.Lerp(palm, head + Vector3.up * OverBrow, held) : palm + Vector3.up * (0.05f * held);
        var by = own * (h.worn ? Quaternion.Euler(9f, 0f, 5f) : Quaternion.Euler(-20f, 40f + 35f * Mathf.Sin((since - Takes) * 1.1f), 0f));
        return (Vector3.Lerp(first ? h.at : h.goesAt, to, grip), Quaternion.Slerp(first ? h.turn : h.goesTurn, by, held));
    }
}
