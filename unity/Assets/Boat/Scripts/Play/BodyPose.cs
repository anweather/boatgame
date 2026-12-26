using UnityEngine;

// A player's rigged body posed as plain sums (out of RobotBody, R47): how its standing, walking and running blend with its pace, how far behind its eyes it stands (one's own further than another's, but at the oars both the same, and the robot's at every grip it steps to: where one stands to a grip is measured off one's own shoulders, and no arm has reach to spare; a person kneeling to a low grip is laid from the eyes alike on every machine), how far a rower slides after the oars where the sea has moved the grip out of reach, where it lies laid out head first, the breaststroke's and the treading's reach of each arm and kick of each leg, how far its hips let down and its back leans over a reach or a crouch, a palm's facing, and the cloth's tube (a belt, a band, the hat) as numbers; RobotBody turns its bones and makes its meshes from these.
public static class BodyPose
{
    public const float StrokeSeconds = 1.3f, TreadSeconds = 2.2f, ReachOut = 0.55f, Sweep = 0.45f, Kick = 0.4f, Lean = 58f, Lift = 0.3f;

    public static float Paced(float pace, float speed, float dt) => Mathf.Lerp(pace, speed, 1f - Mathf.Exp(-dt / 0.15f));

    public static void Blend(float pace, bool swimming, out float w, out float r)
    {
        w = swimming ? 0f : Mathf.Clamp01(pace / 2f) * (1f - Mathf.Clamp01((pace - 2f) / 3f));
        r = swimming ? 0f : Mathf.Clamp01((pace - 2f) / 3f);
    }

    public static float WalkSpeed(float pace, float shows) => Mathf.Clamp(pace / 1.6f, 0.6f, 1.6f) * shows;

    public const float OwnBehind = 0.26f, SeenBehind = 0.1f, SitsBackIn = 0.45f;

    public const float ShoulderGives = 0.12f, ReachUsed = 0.98f;

    public static float GripReach(float arm, float palm) => arm * ReachUsed + palm;

    public static Vector3 ShoulderGiven(Vector3 given, Vector3 short_) => Vector3.ClampMagnitude(given + short_, ShoulderGives);

    public static bool StandsBackTo(Grip g, bool carried, bool person) => g == Grip.Oar || !person && !carried;

    public static float ToTheOars(float rows, bool rowing, float dt) => Mathf.MoveTowards(rows, rowing ? 1f : 0f, dt / SitsBackIn);

    public static float Behind(bool own, float rows) => own ? OwnBehind : Mathf.Lerp(SeenBehind, OwnBehind, rows);

    public const float MostSlide = 0.12f;

    public static Vector3 SlidToReach(Vector3 left, Vector3? leftTo, float leftArm, Vector3 right, Vector3? rightTo, float rightArm)
    {
        var slid = Vector3.zero;
        for (int k = 0; k < 8; k++) slid += (Short(left + slid, leftTo, leftArm) + Short(right + slid, rightTo, rightArm)) * 0.7f;
        return Vector3.ClampMagnitude(slid, MostSlide);
    }

    static Vector3 Short(Vector3 shoulder, Vector3? to, float arm) => to.HasValue ? Grips.Step(shoulder, to.Value, arm) : Vector3.zero;

    public static Vector3 Stood(Vector3 eyes, float eyeHeight, bool swimming, float crouch, Quaternion facing, float back) => eyes - Vector3.up * (eyeHeight - (swimming ? 0f : crouch)) - facing * new Vector3(0f, 0f, back);

    public static Quaternion LaidOut(Vector3 headFirst, Quaternion facing, out Vector3 along, out Vector3 chestTo)
    {
        along = headFirst.normalized;
        chestTo = Vector3.ProjectOnPlane(Vector3.down, along);
        if (chestTo.sqrMagnitude < 1e-3f) chestTo = facing * Vector3.back;
        return Quaternion.LookRotation(chestTo.normalized, along);
    }

    public static Vector3 LaidOutAt(Vector3 eyes, Quaternion laidOut, float eyeHeight) => eyes - laidOut * new Vector3(0f, eyeHeight, 0f);

    public static void HeadFirstHands(Vector3 eyes, Vector3 along, Vector3 chestTo, bool flying, out Vector3 left, out Vector3 right)
    {
        var across = Vector3.Cross(along, chestTo.normalized);
        left = flying ? eyes - along * 0.7f - across * 0.5f - chestTo * 0.06f : eyes + along * 0.72f - across * 0.07f;
        right = flying ? eyes - along * 0.7f + across * 0.5f - chestTo * 0.06f : eyes + along * 0.72f + across * 0.07f;
    }

    public static float Moving(float moving, bool swims, float pace, float dt) => Mathf.MoveTowards(moving, swims ? Mathf.Clamp01(pace / 1.2f) : 0f, dt * 2f);

    public static float Tilt(bool swimming, float pitch) => swimming ? Mathf.Clamp(pitch, 0f, 70f) * 0.55f : 0f;

    public static Vector3 LyingAt(Vector3 eyes, Vector3 along, float eyeHeight, float lieHead, float lieEyes, float lies) => eyes + along * (eyeHeight - lieHead) - Vector3.up * (lieEyes - lies);

    public static float SwimPhase(float phase, float dt, float moving) => (phase + dt / Mathf.Lerp(TreadSeconds, StrokeSeconds, moving)) % 1f;

    public static float HipsLift(float moving) => Lift * moving;

    public static float HipsLean(float moving, float tilt) => Mathf.Min(Lean * moving + tilt, 100f);

    public static float HipsDown(float hipsY, float feetY, float wanted, float lowest) => Mathf.Clamp(hipsY - (feetY + lowest), 0f, wanted);

    public static float LeanAngle(float drop, float reachOver, float tall, float most)
    {
        float angle = drop > 0.001f ? Mathf.Acos(Mathf.Clamp(1f - drop / tall, -1f, 1f)) * Mathf.Rad2Deg : 0f;
        if (reachOver > 0.001f) angle = Mathf.Max(angle, Mathf.Asin(Mathf.Clamp01(reachOver / tall)) * Mathf.Rad2Deg);
        return Mathf.Min(angle, most);
    }

    public static Vector3 PalmFacing(int i, Vector3 along, Vector3 across) => (i == 0 ? -1f : 1f) * Vector3.Cross(along, across).normalized;

    public static Vector3 SwimArmTo(Vector3 shoulder, Vector3 up, Vector3 right, Vector3 front, float phase, float moving)
    {
        float t = phase * Mathf.PI * 2f;
        var stroke = shoulder + up * (ReachOut * (0.45f + 0.55f * Mathf.Cos(t))) + right * (0.08f + Sweep * Mathf.Max(0f, Mathf.Sin(t))) + front * 0.22f;
        var tread = shoulder + front * (0.3f + 0.08f * Mathf.Sin(t)) + right * (0.3f + 0.1f * Mathf.Cos(t)) - up * 0.25f;
        return Vector3.Lerp(tread, stroke, moving);
    }

    public static Vector3 SwimLegTo(Vector3 hip, Vector3 down, Vector3 right, Vector3 front, float length, float phase, float moving)
    {
        float drawn = 0.5f + 0.5f * Mathf.Sin((phase + 0.5f) * Mathf.PI * 2f);
        return hip + down * (length * 0.97f - Kick * drawn * Mathf.Lerp(0.4f, 1f, moving)) + right * (0.1f + 0.22f * drawn * moving) - front * (0.12f * drawn);
    }

    public static void Tube(float top, float foot, float high, bool inside, out Vector3[] verts, out Vector3[] normals, out Vector2[] uvs, out int[] tris)
    {
        const int sides = 16;
        verts = new Vector3[(sides + 1) * 2];
        normals = new Vector3[verts.Length];
        uvs = new Vector2[verts.Length];
        int each = inside ? 12 : 6;
        tris = new int[sides * each];
        for (int i = 0; i <= sides; i++)
        {
            float a = i / (float)sides * Mathf.PI * 2f;
            var round = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            verts[i * 2] = round * top;
            verts[i * 2 + 1] = round * foot + Vector3.down * high;
            normals[i * 2] = normals[i * 2 + 1] = (round + Vector3.up * ((foot - top) / Mathf.Max(high, 0.01f))).normalized;
            uvs[i * 2] = new Vector2(i / (float)sides * 3f, 1f);
            uvs[i * 2 + 1] = new Vector2(i / (float)sides * 3f, 0f);
        }
        for (int i = 0; i < sides; i++)
        {
            int v = i * 2, t = i * each;
            tris[t] = v; tris[t + 1] = v + 2; tris[t + 2] = v + 1; tris[t + 3] = v + 1; tris[t + 4] = v + 2; tris[t + 5] = v + 3;
            if (!inside) continue;
            tris[t + 6] = v; tris[t + 7] = v + 1; tris[t + 8] = v + 2; tris[t + 9] = v + 1; tris[t + 10] = v + 3; tris[t + 11] = v + 2;
        }
    }

    public static Vector3 Onto(Vector3 at, float top) => top > at.y ? new Vector3(at.x, top, at.z) : at;

    public static float ReachedOver(float over, Vector3 to, Vector3 forward, float armLength, float used) => Vector3.Dot(to, forward) > 0f ? Mathf.Max(over, to.magnitude - armLength * used) : over;

    public static float Tall(float neckY, float spineY) => Mathf.Max(0.2f, neckY - spineY);

    public static Vector3 Turned(Vector3 spine, Quaternion turn, Vector3 part) => spine + turn * (part - spine);

    public static Vector3 SitAhead(bool lying, Vector3 up, Vector3 forward)
    {
        var ahead = lying ? -up : forward;
        ahead.y = 0f;
        ahead.Normalize();
        return ahead;
    }

    public static Vector3 EdgeFoot(Vector3 hip, Vector3 ahead, Vector3 right, float sign, float thighOut, float shinDown) => hip + ahead * thighOut + Vector3.down * shinDown + right * (sign * 0.03f);

    public static Vector3 EdgeKnee(Vector3 ahead) => ahead + Vector3.up * 0.5f;

    public static Vector3 SeatFoot(Vector3 hips, Vector3 ahead, Vector3 right, float sign, float seat, float overSole) => hips + ahead * 0.3f - right * (sign * 0.1f) + Vector3.down * Mathf.Max(0f, seat - overSole);

    public static Vector3 SeatKnee(Vector3 right, float sign, Vector3 ahead) => right * sign + Vector3.up * 0.8f + ahead * 0.2f;

    public static Vector3 SwimElbow(Vector3 right, Vector3 up, Vector3 front) => right * 0.5f - up * 0.2f - front * 0.1f;

    public static Vector3 SwimKnee(Vector3 down, Vector3 right, Vector3 front) => down * 0.4f + right * 0.3f + front * 0.3f;

    public static float LegLength(Vector3 hip, Vector3 knee, Vector3 foot) => Vector3.Distance(hip, knee) + Vector3.Distance(knee, foot);

    public static bool Finite(Vector3 v) => float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z);
}
