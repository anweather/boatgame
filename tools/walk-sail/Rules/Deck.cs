using UnityEngine;

// Where feet and hands may go on her and beside her: the deck to its edge and round the mast, the seat by the oar and the beam forward, over the side and into the sea, and out of it again by one's own arms or a friend's. In her own metres, x to starboard and z to the bow.
public static class Deck
{
    public const float HalfWide = 1.02f, HalfLong = 1.82f, MastZ = 1.4f, MastRound = 0.24f, SeatX = 0.6f, SeatZ = -1.42f, MateX = -0.62f, BeamX = 0.95f, BeamZ = 1.12f;
    public const float SeatNear = 1.9f, Edge = 0.8f, Reach = 0.85f, Swims = 1.5f, Carried = 1.3f, Rope = 7f, RopeWide = 1.15f, RopeHauls = 0.9f, Climbs = 1.6f, Pulls = 0.7f, PullReach = 2.1f, PullStands = 1.6f, Washed = 140f, Elbow = 0.5f;

    public static bool NearTheOar(Vector2 at) => (at - new Vector2(SeatX, SeatZ)).magnitude < SeatNear || (at - new Vector2(MateX, SeatZ)).magnitude < SeatNear;

    public static Vector2 SeatOf(bool oar) => new Vector2(oar ? SeatX : MateX, SeatZ);

    public static bool Forward(Vector2 at) => at.y > 0.7f;

    public static Vector2 BeamOf(Vector2 at) => new Vector2(at.x < 0f ? -BeamX : BeamX, BeamZ);

    public static Vector2 Kept(Vector2 at) => new Vector2(Mathf.Clamp(at.x, -HalfWide, HalfWide), Mathf.Clamp(at.y, -HalfLong, HalfLong));

    public static Vector2 Walked(Vector2 from, Vector2 by)
    {
        var to = from + by;
        var mast = new Vector2(to.x, to.y - MastZ);
        float far = mast.magnitude;
        if (far < MastRound) to = new Vector2(0f, MastZ) + mast * (MastRound / Mathf.Max(far, 1e-4f));
        return to;
    }

    public static Vector2 Aside(Vector2 at, Vector2 other)
    {
        var off = at - other;
        float far = off.magnitude;
        return far >= Elbow || far < 1e-4f ? at : other + off * (Elbow / far);
    }

    public static Vector2 Over(Vector2 at)
    {
        float x = Mathf.Abs(at.x) - HalfWide, z = Mathf.Abs(at.y) - HalfLong;
        return new Vector2(x > 0.004f ? Mathf.Sign(at.x) : 0f, z > 0.004f ? Mathf.Sign(at.y) : 0f);
    }

    public static float Leaning(float leant, Vector2 over, float dt) => over.x == 0f && over.y == 0f ? Mathf.Max(0f, leant - dt * 2f) : leant + dt;

    public static bool FallsIn(float leant) => leant > Edge;

    static float Gap(Vector2 at) => (at - Kept(at)).magnitude;

    public static bool Boards(Vector2 at, Vector2 by, float up)
    {
        float l = by.magnitude;
        if (l < 1e-5f || Gap(at) > Reach || up < -1.5f || up > 1.75f) return false;
        var on = Kept(at);
        return Gap(at) < 0.05f || Vector2.Dot(by, on * 0.9f - at) > 0f;
    }

    public static Vector2 BoardsAt(Vector2 at) => new Vector2(Kept(at).x * 0.92f, Kept(at).y * 0.94f);

    public static float Hauls(float held, bool toward, Vector2 at, float dt) => toward && Gap(at) < Reach ? held + dt : Mathf.Max(0f, held - dt);

    public static bool ClimbsOut(float held) => held > Climbs;

    public static bool HoldsTheRope(Vector2 at) => Mathf.Abs(at.x) < RopeWide && at.y < -HalfLong + 0.1f && at.y > -HalfLong - Rope;

    public static Vector2 Hauled(Vector2 at, float dt) => new Vector2(Mathf.MoveTowards(at.x, 0f, dt), Mathf.Min(-HalfLong - 0.25f, at.y + RopeHauls * dt));

    public static bool AtTheStern(Vector2 at) => at.y > -HalfLong - 0.35f;

    public static bool CanPull(Vector2 helper, Vector2 swimmer) => (helper - swimmer).magnitude < PullReach && Gap(swimmer) < PullStands;

    public static bool WashesUp(Vector2 at) => Gap(at) > Washed;

    public const float LeansMost = 1.4f, LooksPast = 0.13f, LooksBackAfter = 2.2f, LooksBack = 1.8f, LooksOpen = 0.1f;

    public static float LooksAhead(float yaw, float way, float lean, float idle, float dt)
    {
        if (idle < LooksBackAfter) return yaw;
        float to = way + LooksOpen * Mathf.Clamp(lean, -1f, 1f);
        return to + (yaw - to) * Mathf.Exp(-LooksBack * dt);
    }

    public static float LeanFor(Vector2 eye, Vector2 way, Vector2 mast, float turn, float half, float now)
    {
        float s = Mathf.Sin(turn * Mathf.Deg2Rad), c = Mathf.Cos(turn * Mathf.Deg2Rad);
        var port = new Vector2(mast.x - s * half, mast.y - c * half);
        var starboard = new Vector2(mast.x + s * half, mast.y + c * half);
        if (port.x > starboard.x)
        {
            var other = port;
            port = starboard;
            starboard = other;
        }
        float right = Past(eye, way, starboard, 1f), left = Past(eye, way, port, -1f);
        if (right <= 0f || left >= 0f) return 0f;
        bool goesRight = now > 0.05f ? right < -left + 1.2f : now < -0.05f ? right < -left - 1.2f : right <= -left;
        return Mathf.Clamp(goesRight ? right : left, -LeansMost, LeansMost);
    }

    static float Past(Vector2 eye, Vector2 way, Vector2 edge, float side)
    {
        float far = edge.y - eye.y;
        if (far < 0.05f || way.y < 0.05f) return 0f;
        float needs = edge.x + side * 0.05f - far * (way.x / way.y - side * LooksPast);
        return needs - eye.x;
    }
}
