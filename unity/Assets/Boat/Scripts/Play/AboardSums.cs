using UnityEngine;

// The sailor aboard as plain sums (out of SailorAboard, R47): which hand holds the harpoon gun and whether the other pulls its trigger, a crew mate pulled aboard beside the feet, the way a jump goes, the boat's heading, the eyes jolted by a slam or a blow and springing back, how high the eyes ride, the view widening with the boat's speed, where a carried thing, an empty hand, the hips and the feet are, and an arm lent to a mate; SailorAboard reads the boat and the hands and places the body with these.
public static class AboardSums
{
    public const float PullsBeside = 0.7f, JumpProbe = 0.7f, SlamOver = 0.8f, SlamsEvery = 0.3f, SlamAtMost = 6f, StruckAtMost = 8f, DipSpring = 180f, DipDamp = 16f, DipLowest = -0.35f, DipHighest = 0.1f, WidensOver = 3f, WidensAtMost = 9f, WidensIn = 0.6f, CarriedAside = 0.06f, LentOver = 0.15f;

    public static int GunHand(bool leftGun, bool rightGun) => leftGun ? 0 : rightGun ? 1 : -1;

    public static bool Trigger(int gun, bool[] hand, bool otherEmpty) => gun >= 0 && hand[1 - gun] && otherEmpty;

    public static Vector3 PulledTo(Vector3 feet, Vector3 toward)
    {
        toward.y = 0f;
        return feet + toward.normalized * PullsBeside;
    }

    public static Vector3 JumpWay(float yaw, Vector2 move) => Quaternion.Euler(0f, yaw, 0f) * (move.sqrMagnitude > 0.01f ? new Vector3(move.x, 0f, move.y) : Vector3.forward);

    public static Vector3 JumpProbeAt(Vector3 feet, Vector3 way) => feet + way.normalized * JumpProbe;

    public static float Heading(Vector3 forward)
    {
        var fwd = Vector3.ProjectOnPlane(forward, Vector3.up);
        return fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f;
    }

    public static bool Slammed(float slam, float now, float joltedAt) => slam > SlamOver && now - joltedAt > SlamsEvery;

    public static float SlamJolt(float slam, float joltBy) => Mathf.Min(slam, SlamAtMost) * joltBy;

    public static float StruckJolt(float by, float joltBy) => Mathf.Min(by, StruckAtMost) * joltBy;

    public static void Spring(ref float dip, ref float dipSpeed, float dt)
    {
        dipSpeed += (-dip * DipSpring - dipSpeed * DipDamp) * dt;
        dip += dipSpeed * dt;
    }

    public static float EyesUp(float eyesAboard, float lowered, float dip, float hop) => eyesAboard - lowered + Mathf.Clamp(dip, DipLowest, DipHighest) + hop;

    public static float Widened(float fov, float restFov, Vector3 going, float widenBy, float dt)
    {
        going.y = 0f;
        return Mathf.Lerp(fov, restFov + Mathf.Clamp(going.magnitude - WidensOver, 0f, WidensAtMost) * widenBy, 1f - Mathf.Exp(-dt / WidensIn));
    }

    public static Vector3 Carried(Vector3 shoulder, Quaternion body, int i, float dip) => shoulder + body * new Vector3(i == 0 ? CarriedAside : -CarriedAside, -Grips.CarryBelow - dip - Grips.CarryOver, Grips.CarryAhead);

    public static Vector3 EmptyHand(Vector3 eyes, Quaternion turn, int i) => eyes + turn * new Vector3(i == 0 ? -0.24f : 0.24f, -0.24f, 0.5f);

    public static Vector3 Hips(Vector3 deck, Quaternion body, float dip) => deck + body * new Vector3(0f, 0.3f, -0.2f) + Vector3.up * Mathf.Clamp(dip, -0.2f, 0.05f);

    public static Vector3 Foot(Vector3 deck, Quaternion body, int i) => deck + body * new Vector3(i == 0 ? -0.13f : 0.13f, 0.06f, -0.42f);

    public static Vector3 Facing(Quaternion body) => body * new Vector3(0f, -0.25f, 1f);

    public static float SlipsAt(bool awash, float slipRaft, float slipHull) => awash ? slipRaft : slipHull;

    public static float Across(float x, float half) => Mathf.Clamp(x, -half, half);

    public static float RoomFromBeams(bool seated, float roomSeated, float room) => seated ? roomSeated : room;

    public static float GripsAt(float gripsAt, int grips) => grips > 0 ? gripsAt / grips : float.NaN;

    public static float ShoulderOver(float shoulderY, float lowered, float restLowered) => shoulderY + (lowered - restLowered);

    public static Vector3 GripStep(Vector3 local, float walkSpeed, float dt)
    {
        local.y = 0f;
        return Vector3.ClampMagnitude(local, walkSpeed * dt);
    }

    public static float EyesOver(float eyesAboard, float lowered) => eyesAboard - lowered;

    public static float DeckAhead(Vector3 local, Vector3 faces, float halfWidth, (float aft, float fore) ends)
    {
        float along = Mathf.Abs(faces.z) < 1e-4f ? float.PositiveInfinity : ((faces.z > 0f ? ends.fore : ends.aft) - local.z) / faces.z;
        float across = Mathf.Abs(faces.x) < 1e-4f ? float.PositiveInfinity : (halfWidth * Mathf.Sign(faces.x) - local.x) / faces.x;
        return Mathf.Max(0f, Mathf.Min(along, across));
    }

    public static bool OnBoard(float length, float halfWidth, Vector3 local) => Mathf.Abs(local.z) <= length * 0.5f && Mathf.Abs(local.x) <= halfWidth;

    public static Vector3 ToTheEdge(Vector3 way, float s, float edgeIn) => way * Mathf.Max(0f, s - edgeIn);

    public static bool LiesWithin(float x, float halfWidth, bool awash) => Mathf.Abs(x) <= halfWidth * (awash ? 0.95f : 0.8f);

    public static Vector3 Lent(Vector3 mateEyes) => mateEyes + Vector3.up * LentOver;
}
