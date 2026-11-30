using UnityEngine;

// The view from behind and above one's own body (B244): where the camera wants to be for the eyes and the look, how far a wall, a sail or the ground lets it go back, kept over the sea, and eased back out once the way is clear. The aim stays the eyes'. Flying, one's own body is laid along the way it goes, so it is drawn only for a camera clear of it (P03): never in first person, where flying sideways or backward it would lie across the eyes. Plain C#, built in the core.
public static class ThirdPerson
{
    public const float Back = 3f, Over = 0.45f, Room = 0.25f, AboveSea = 0.35f, EasesOut = 0.35f, HelmBack = 4.5f, HelmOver = 1.2f;

    public static float BackFor(bool atHelm, bool onADeck = false) => atHelm && !onADeck ? HelmBack : Back;

    public static float OverFor(bool atHelm) => atHelm ? HelmOver : Over;

    public static float Begun(float now, float allowed, bool wasThird, float dt) => wasThird ? Eased(now, allowed, dt) : allowed;

    public static Vector3 Pivot(Vector3 eyes) => eyes + Vector3.up * Over;

    public static Vector3 Behind(Quaternion look) => look * Vector3.back;

    public static Vector3 Wanted(Vector3 eyes, Quaternion look) => Pivot(eyes) + Behind(look) * Back;

    public static float Allowed(float wanted, float hit) => Mathf.Max(0f, Mathf.Min(wanted, hit - Room));

    public static float Eased(float now, float allowed, float dt) =>
        allowed <= now ? allowed : now + (allowed - now) * (1f - Mathf.Exp(-Mathf.Max(0f, dt) / EasesOut));

    public const float BodyRoom = 0.35f;

    public static bool BodyShown(bool flying, bool third, Vector3 from, Vector3 eyes, Vector3 feet) =>
        !flying || third && OffTheBody(from, eyes, feet) >= BodyRoom;

    public static float OffTheBody(Vector3 from, Vector3 eyes, Vector3 feet)
    {
        var along = eyes - feet;
        float t = along.sqrMagnitude < 1e-8f ? 0f : Mathf.Clamp01(Vector3.Dot(from - feet, along) / along.sqrMagnitude);
        return (from - (feet + along * t)).magnitude;
    }

    public static Vector3 OverTheSea(Vector3 at, float sea) => at.y < sea + AboveSea ? new Vector3(at.x, sea + AboveSea, at.z) : at;

    public static float InRoom(Vector3 from, Vector3 way, float most, Vector3 middle, float radius, float top)
    {
        float best = most;
        if (way.y > 1e-6f) best = Mathf.Min(best, Mathf.Max(0f, (top - from.y) / way.y));
        float px = from.x - middle.x, pz = from.z - middle.z, a = way.x * way.x + way.z * way.z;
        if (a < 1e-9f) return best;
        float b = 2f * (px * way.x + pz * way.z), c = px * px + pz * pz - radius * radius;
        float root = b * b - 4f * a * c;
        if (root < 0f) return best;
        float t = (-b + Mathf.Sqrt(root)) / (2f * a);
        return Mathf.Min(best, Mathf.Max(0f, t));
    }

    public static float Cut(Vector3 from, Vector3 to, Vector3 a, Vector3 b, Vector3 c) => CrewSums.Cut(from, to, a, b, c);

    public static float GridCut(Vector3 from, Vector3 to, Vector3[] points, int across, int up) => CrewSums.GridCut(from, to, points, across, up);
}
