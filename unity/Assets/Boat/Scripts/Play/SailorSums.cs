using System.Collections.Generic;
using UnityEngine;

// The sailor's own sums (out of Sailor and its parts, R47): a touch's reach, the eyes turned to a place, a jump's flight and a dive's push, when the water is deep enough to swim, how fast a player goes afoot, a swimmer's float, breath and depth, the swimming and walking limbs, keeping room among the crew, the oars and lines worked by the move keys, sliding on a tipped deck, a gust's throw, a bed under a lying player and a drop off a ladder; Sailor moves its transform and its body by these.
public static class SailorSums
{
    public const float TouchIn = 0.25f, TouchOut = 0.3f;
    public static readonly Vector3 HandDown = new(0.12f, -0.55f, 0.18f);
    public const float Room = 0.45f, SteppingAside = 1f;
    public const float GustThrowsFrom = 4f, GustThrowsWithin = 0.5f, GustThrowsOut = 2.5f;
    public const float Gravity = 9.81f, FallsAtMost = -14f;

    public static Vector3 Reach(int i, Vector3 shoulder, float arm, Vector3 target, Quaternion body, float t, float lasts)
    {
        float w = Mathf.SmoothStep(0f, 1f, Mathf.Min(t / TouchIn, (lasts - t) / TouchOut));
        var to = target - shoulder;
        if (to.magnitude > arm) to = to.normalized * arm;
        var rest = body * new Vector3(i == 0 ? -HandDown.x : HandDown.x, HandDown.y, HandDown.z);
        return shoulder + Vector3.Lerp(rest, to, w);
    }

    public static int TouchHand(bool closedLeft, bool closedRight, bool heldLeft) => closedLeft || !closedRight && heldLeft ? 0 : 1;

    public static float TouchLasts(float seconds) => Mathf.Max(seconds, TouchIn + TouchOut);

    public static void LookedAt(Vector3 d, float heading, out float yaw, out float pitch)
    {
        yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - heading;
        pitch = -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg;
    }

    public static Vector3 Shoulder(Vector3 eyes, Quaternion body, int i) => eyes + body * new Vector3(i == 0 ? -0.2f : 0.2f, -0.24f, -0.04f);

    public static Vector3 JumpFor(Vector3 from, Vector3 to, Vector3 carriedBy, float jumpSpeed, float g = Gravity)
    {
        float lift = to.y - from.y;
        float under = jumpSpeed * jumpSpeed - 2f * g * lift;
        float time = under > 0f ? (jumpSpeed + Mathf.Sqrt(under)) / g : jumpSpeed / g;
        var flat = to - from;
        flat.y = 0f;
        return new Vector3(carriedBy.x, 0f, carriedBy.z) + flat / Mathf.Max(time, 0.2f);
    }

    public static Vector3 JumpHeld(Vector3 fly, Vector3 push, float most)
    {
        var own = fly - new Vector3(push.x, 0f, push.z);
        if (own.magnitude > most) fly += own.normalized * (most - own.magnitude);
        return fly;
    }

    public static Vector3 DiveSpeed(Vector3 push, Vector3 outward, float diveOut, float diveUp) => new Vector3(push.x, 0f, push.z) + outward.normalized * diveOut + Vector3.up * diveUp;

    public static float Fallen(float rise, float dt) => FallenBy(rise, dt, Gravity, -FallsAtMost);

    public static float FallenBy(float rise, float dt, float by, float most) => Mathf.Max(rise - by * dt, -most);

    public static float SettledWater(bool fresh, float settled, float water, float dt, float settles) => fresh ? water : Mathf.Lerp(settled, water, 1f - Mathf.Exp(-dt / settles));

    public static bool Deep(float depth, float settledDepth, bool swimming, float standHeight, float swimDepth, float swimMargin)
    {
        if (depth > standHeight + swimMargin) return true;
        return settledDepth > swimDepth + (swimming ? -swimMargin : swimMargin);
    }

    public static bool Aloft(float y, float ground, float water, float headAbove, float standHeight) => y > Mathf.Max(ground + 0.03f, water + headAbove - standHeight);

    public static float AfootSpeed(bool swimming, float hauls, float swimSpeed, bool runningEmpty, float swimsHard, float slowest, float weary, float landSpeed, float runsBy, float going, float pace, float wadeSpeed, float depth) =>
        hauls * (swimming ? swimSpeed * (runningEmpty ? swimsHard : 1f) * (1f - slowest * weary)
            : Mathf.Lerp(landSpeed * runsBy * going * pace, wadeSpeed, Mathf.InverseLerp(0.15f, 1.1f, depth)));

    public static float Moving(float moving, Vector2 move, float dt) => Mathf.Lerp(moving, Mathf.Clamp01(move.magnitude), 1f - Mathf.Exp(-dt / 0.25f));

    public static float Afloat(bool dived, float stroke) => 0.035f * Mathf.Sin(stroke * 2.2f) * (dived ? 0.3f : 1f);

    public static float Roll(bool flying, float flyBank, bool swimming, float stroke) => flying ? flyBank : swimming ? 1.2f * Mathf.Sin(stroke * 1.1f) : 0f;

    public const float RollEases = 0.12f, RollAtMost = 30f;

    public static float RollSeen(float seen, float wanted, float dt) => seen + Mathf.Clamp((wanted - seen) * (1f - Mathf.Exp(-dt / RollEases)), -RollAtMost * dt, RollAtMost * dt);

    public static Vector3 BodyFrom(Vector3 head, Quaternion turned, bool hanging, bool swimming, bool diving) => hanging ? head - turned * new Vector3(0f, 0.22f, 0.45f) : swimming && !diving ? head - turned * new Vector3(0f, 0.3f, 0.5f) : head;

    public static float Floated(float floatAt, float water, float dt, float swimCalm, float headAbove)
    {
        floatAt = Mathf.Lerp(floatAt, water, 1f - Mathf.Exp(-dt / Mathf.Lerp(0.1f, 1.1f, swimCalm)));
        return Mathf.Max(floatAt, water - headAbove + 0.05f);
    }

    public static float SwimDown(float pitch, float forward, float swimSpeed, float under, float breath, bool sinking, float floatsUp = 0.3f, float against = 0.3f)
    {
        float down = Mathf.Sin(pitch * Mathf.Deg2Rad) * forward * swimSpeed;
        if (under <= 0f && pitch < 25f) down = 0f;
        if (breath <= 0f) down = -1.6f;
        else if (under > 0f) down -= down > 0f ? against : floatsUp;
        if (sinking) down = 1.2f;
        return down;
    }

    public static float UnderAtMost(float deepest, float depth) => Mathf.Min(deepest, Mathf.Max(0f, depth - 0.7f));

    public static float Breathed(float breath, float under, float dt, float breathFor) => Mathf.Clamp01(breath + (under > 0.05f ? -dt / breathFor : dt / 3f));

    public static float Stroked(float under, float moving, float dt) => (under > 0f ? 0.5f : 0.35f) * (1f - moving) * dt;

    public static Quaternion SwimLie(bool dived, float pitch, float yaw, Quaternion turned) => dived ? Quaternion.Euler(Mathf.Clamp(pitch, -60f, 75f), yaw, 0f) : turned;

    public static Vector3 SwimPose(Vector3 head, Quaternion lie, bool dived, float stroke, float moving, Vector3[] hand, Vector3[] feet)
    {
        float beat = Mathf.Repeat(stroke * 0.35f, 1f), size = 0.45f + 0.55f * moving;
        Vector3 reach = new(0.07f, -0.24f, 0.62f), wide = new(0.4f, -0.44f, 0.24f), tucked = new(0.12f, -0.46f, 0.24f), across;
        if (beat < 0.35f) across = Vector3.Lerp(reach, wide, Mathf.SmoothStep(0f, 1f, beat / 0.35f));
        else if (beat < 0.6f) across = Vector3.Lerp(wide, tucked, Mathf.SmoothStep(0f, 1f, (beat - 0.35f) / 0.25f));
        else across = Vector3.Lerp(tucked, reach, Mathf.SmoothStep(0f, 1f, (beat - 0.6f) / 0.4f));
        across = Vector3.Lerp(new Vector3(0.22f, -0.32f, 0.4f), across, size);
        for (int i = 0; i < 2; i++) hand[i] = head + lie * new Vector3(i == 0 ? -across.x : across.x, across.y, across.z);
        float drawn = beat < 0.35f ? 0f : beat < 0.6f ? Mathf.SmoothStep(0f, 1f, (beat - 0.35f) / 0.25f) : 1f - Mathf.SmoothStep(0f, 1f, (beat - 0.6f) / 0.25f);
        drawn *= size;
        var hips = head + lie * (dived ? new Vector3(0f, -0.28f, -0.62f) : new Vector3(0f, -0.62f, -0.38f));
        var back = dived ? new Vector3(0f, -0.05f, -1f) : new Vector3(0f, -0.72f, -0.7f).normalized;
        for (int i = 0; i < 2; i++)
        {
            float sgn = i == 0 ? -1f : 1f;
            feet[i] = hips + lie * (back * Mathf.Lerp(0.86f, 0.45f, drawn) + new Vector3(sgn * Mathf.Lerp(0.1f, 0.34f, drawn), 0f, 0f));
        }
        return hips;
    }

    public static Vector3 SwimKnees(Quaternion lie, bool dived) => lie * new Vector3(0f, dived ? -1f : -0.3f, dived ? 0.2f : 1f);

    public static (Vector3 at, Vector3 outward) RimBy(Vector3 local, float halfWide, float halfLong)
    {
        float x = Mathf.Clamp(local.x, -halfWide, halfWide), z = Mathf.Clamp(local.z, -halfLong, halfLong);
        bool end = Mathf.Abs(local.z) - halfLong > Mathf.Abs(local.x) - halfWide;
        return end ? (new Vector3(x, 0f, Mathf.Sign(local.z) * halfLong), new Vector3(0f, 0f, Mathf.Sign(local.z))) : (new Vector3(Mathf.Sign(local.x) * halfWide, 0f, z), new Vector3(Mathf.Sign(local.x), 0f, 0f));
    }

    public static Vector3 HandAhead(Vector3 head, Quaternion facing, int i) => head + facing * new Vector3(i == 0 ? -0.24f : 0.24f, -0.3f, 0.45f);

    public static Vector3 WalkPose(Vector3 head, Vector3 stood, Quaternion turned, float stroke, float moving, Vector3[] feet)
    {
        var hips = head + turned * new Vector3(0f, -0.72f, -0.16f);
        for (int i = 0; i < 2; i++)
        {
            float sgn = i == 0 ? -1f : 1f, swing = stroke * 2.6f + i * Mathf.PI;
            feet[i] = stood + turned * new Vector3(sgn * 0.11f, 0.04f + 0.09f * moving * Mathf.Max(0f, Mathf.Cos(swing)), -0.06f + 0.3f * moving * Mathf.Sin(swing));
        }
        return hips;
    }

    public static Vector3 RoomFrom(Vector3 feet, Vector3 other, float yaw, Vector3 away)
    {
        var d = feet - other;
        d.y = 0f;
        float m = d.magnitude;
        if (m >= Room) return away;
        var dir = m > 1e-3f ? d / m : Quaternion.Euler(0f, yaw + 90f, 0f) * Vector3.forward;
        return away + dir * (Room - m);
    }

    public static Vector3 SteppedAside(Vector3 feet, Vector3 away, float dt) => away.sqrMagnitude > 1e-8f ? feet + Vector3.ClampMagnitude(away, SteppingAside * dt) : feet;

    public static float Oar(float forward, float turn) => Mathf.Clamp(forward + turn, -1f, 1f);

    public static float Sheeted(float sheet, float forward, float dt, float minBoom, float maxBoom) => Mathf.Clamp(sheet + forward * 30f * dt, minBoom, maxBoom);

    public static float Hoisted(float set, float forward, float dt) => Mathf.Clamp01(set + forward * 0.35f * dt);

    public static Vector3 Walked(float yaw, Vector2 move, float speed) => Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y) * speed;

    public static float AboardWidth(float halfWidth, bool awash) => halfWidth * (awash ? 0.9f : 0.6f);

    public static float AlongAboard(float z, float length) => Mathf.Clamp(z, -length * 0.42f, length * 0.42f);

    public static Vector3 Slid(Vector3 feet, Vector3 slope, float steep, float slipAt, float by, float most, float dt) => feet + slope / steep * (Mathf.Min((steep - slipAt) * by, most) * dt);

    public static bool SlidOff(Vector3 feet, float half, float length, float steep, float slipAt, bool awash, float tippedOffFrom)
    {
        bool past = Mathf.Abs(feet.x) > half || Mathf.Abs(feet.z) > length * 0.42f;
        return past && steep > Mathf.Max(slipAt + (awash ? 0f : 0.14f), tippedOffFrom);
    }

    public static bool ThrownByGust(float gustStrength, double sinceStrike, bool holding) =>
        !holding && gustStrength >= GustThrowsFrom && sinceStrike >= 0.0 && sinceStrike < GustThrowsWithin;

    public static Vector3 Thrown(Vector3 carried, Vector3 downwind) => new Vector3(carried.x, 0f, carried.z) + downwind * GustThrowsOut;

    public static Vector3 Downwind(Vector2 breezeToward)
    {
        var down = breezeToward.sqrMagnitude > 0.01f ? breezeToward.normalized : Vector2.up;
        return new Vector3(down.x, 0f, down.y);
    }

    public static bool InBed(IReadOnlyList<RestingPlaces.Place> places, Vector3 feet, Rest.Pose pose)
    {
        if (pose != Rest.Pose.Lying) return false;
        foreach (var p in places)
            if (p.kind == RestingPlaces.Kind.Bed && new Vector2(p.at.x - feet.x, p.at.z - feet.z).magnitude < RestingPlaces.Room && Mathf.Abs(p.at.y - feet.y) < 0.5f) return true;
        return false;
    }

    public static float LadderFloor(Vector3 from, out Vector3 under)
    {
        under = new Vector3(from.x, from.y, from.z);
        under.x = Mathf.Clamp(under.x, -(ShipParts.Half(under.z) - 0.6f), ShipParts.Half(under.z) - 0.6f);
        float y = ShipPlan.MainDeck;
        foreach (var f in ShipParts.Floors)
            if (f.Holds(under.x, under.z) && f.y <= from.y + 0.05f && f.y > y) y = f.y;
        return y;
    }

    public static float Dropped(float fromY, float y, float joltBy) => Mathf.Min(Mathf.Sqrt(2f * Gravity * Mathf.Max(0f, fromY - y)), 6f) * joltBy;
}
