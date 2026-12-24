using System.Globalization;
using UnityEngine;

// The sailor's knocks, flight, sand and drawn view as plain sums (out of SailorKnocked, SailorFlying, SailorSand, SailorView and SailorClimbing, R47): a blow's stagger forgotten after a while and its KNOCK and BLOW lines, the hands free to help a mate up, how long the move key is held in flight, how fast the body turns and the move eases in, where the flight lays the body, the hands free to dig and where they rest on the sand, the own body's shadow while hidden, and when the boats near the third-person view are looked for again; the Sailor's parts read the world and call these.
public static class SailorDeeds
{
    public const float Eases = 0.25f, FlyLooksEvery = 0.25f, FlyHeldOver = 0.2f, BoatsFoundEvery = 2f, BoatsWithin = 30f, SandLevelWithin = 0.4f, SandAtLeast = 0.5f;

    public static string Blow(float blow, float pushed, bool knocks, bool hurts, int by, int struck) =>
        string.Format(CultureInfo.InvariantCulture, "BLOW taken from a player: {0:0} J, pushed {1:0.00} m/s, {2} (struck by player {3}, this is player {4})", blow, pushed,
            knocks ? "knocked down" : !hurts ? "not knocked down: players cannot hurt players here" : "not hard enough to knock down", by, struck);

    public static string Knock(float seconds) => string.Format(CultureInfo.InvariantCulture, "KNOCK down for {0:0.0} s", seconds);

    public static bool StaggerForgotten(double now, double staggeredAt) => now - staggeredAt > PlayerBlows.StaggerFor * 5f;

    public static bool HelpSentAgain(double now, double sent, float every) => !(now - sent < every);

    public static float Held(float held, Vector2 move, float dt) => move.magnitude > FlyHeldOver ? held + dt : 0f;

    public static bool FlyLooksAgain(float now, float lookedAt) => now - lookedAt > FlyLooksEvery || lookedAt < 0f;

    public static float Turning(float yawWas, float yaw, float dt) => dt > 0f ? Mathf.DeltaAngle(yawWas, yaw) / dt : 0f;

    public static float Moving(float moving, float toward, float dt) => Mathf.Lerp(moving, toward, 1f - Mathf.Exp(-dt / Eases));

    public static Vector3 FlightLaid(Vector3 velocity, float yaw) => velocity.sqrMagnitude > 1f ? velocity : Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, -0.15f, 1f);

    public static bool HandsFreeForSand(Rest.Pose pose, bool swimming, bool diving, bool inAir, bool hanging, int carrying, bool holding, bool laden, bool thingInHand) =>
        (pose == Rest.Pose.Crouched || pose == Rest.Pose.Sitting) && !swimming && !diving && !inAir && !hanging && carrying == 0 && !holding && !laden && !thingInHand;

    public static Vector3 SandAheadAt(Vector3 feet, Quaternion body, Vector2[] home) => feet + body * new Vector3(0f, 0f, (home[0].y + home[1].y) * 0.5f);

    public static bool SandLevel(float y, float feetY) => Mathf.Abs(y - feetY) < SandLevelWithin;

    public static bool SandEnough(float sand) => sand >= SandAtLeast;

    public static Vector3 SandHandAt(Vector3 feet, Quaternion body, Vector2 offset) => feet + body * new Vector3(offset.x, 0f, offset.y);

    public static bool CastsShadowOnly(bool on, bool castsNone, out bool renderingOff)
    {
        renderingOff = !on && castsNone;
        return !(on || castsNone);
    }

    public static bool BoatsLookedAgain(float now, float found) => now - found > BoatsFoundEvery || now < found;

    public static bool BoatNear(Vector3 boat, Vector3 from, float most) => (boat - from).sqrMagnitude < (most + BoatsWithin) * (most + BoatsWithin);

    public static float ClimbNeeds(bool awash, float climbRaft, float climbHull, float wind) => (awash ? climbRaft : climbHull) * (1f + 0.25f * wind);

    public static bool Hauling(bool[] held, Vector2 move) => held[0] && held[1] && move.y > 0.3f;

    public static float Climbed(float climb, bool hauling, float dt, float need) => hauling ? climb + dt / need : Mathf.Max(0f, climb - dt * 0.6f);

    public static Vector3 Outward(Vector3 grip, Vector3 boat)
    {
        var outward = grip - boat;
        outward.y = 0f;
        return outward.sqrMagnitude > 1e-4f ? outward.normalized : Vector3.forward;
    }

    public static Vector3 HangingAt(Vector3 grip, Vector3 outward, float water, float headAbove, float standHeight, float climb)
    {
        float eye = Mathf.Max(water + headAbove, grip.y - 0.25f) + climb * 0.75f;
        return new Vector3(grip.x, eye - standHeight, grip.z) + outward * Mathf.Lerp(0.4f, 0.1f, climb);
    }

    public static Vector3 HangGrip(Vector3 local, float half, float length) => new(Mathf.Sign(local.x) * half, 0.05f, Mathf.Clamp(local.z, -length * 0.3f, length * 0.3f));

    public static Vector3 BoardedFeet(float floor, float length) => new(0f, floor, -length * 0.5f + Mathf.Min(1.2f, length * 0.2f));

    public static float WithinLength(float z, float length) => Mathf.Clamp(z, -length * 0.42f, length * 0.42f);

    public static float WithinWidth(float x, float halfWidth, bool awash)
    {
        float half = halfWidth * (awash ? 0.9f : 0.6f);
        return Mathf.Clamp(x, -half, half);
    }

    public static float Pitched(float pitch, float lookY, bool lying) => Mathf.Clamp(pitch - lookY, -80f, lying ? Rest.LieLowest : 85f);

    public static float PullShare(float pulled, float pullFor) => Mathf.Clamp01(pulled / Mathf.Max(pullFor, 0.01f));

    public static float Settles(float dt) => 1f - Mathf.Exp(-dt / 0.3f);

    public static Vector3 HeadBack(float bodyYaw, float backBy) => Quaternion.Euler(0f, bodyYaw, 0f) * Vector3.back * backBy;

    public static Vector3 LandedAt(Vector3 p, float ground, Vector3 way) => new Vector3(p.x, ground, p.z) + way * 0.5f;

    public static Vector3 BoatLandedAt(Vector3 top, Vector3 way, float halfWidth) => top + way * Mathf.Min(0.7f, halfWidth);

    public static float UnderFromFall(float rise) => Mathf.Clamp(-rise * 0.12f, 0f, 1f);

    public static Vector3 Heading(float yaw, Vector2 move) => Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y);

    public static bool Stepped(bool swimming, bool inAir, float ground, float nextGround, Vector3 step, float y, float scramble) =>
        swimming || nextGround - ground < Mathf.Max(step.magnitude * 1.5f, 0.02f) || y >= nextGround - scramble && inAir;

    public static float Stroked(float stroke, Vector3 step, bool swimming) => stroke + step.magnitude * (swimming ? 0.9f : 0.75f);

    public static Vector3 Shoved(Vector3 way, float push, Vector3 heading) => way * (push * Mathf.Clamp01(heading.magnitude));

    public static bool IntoWall(Vector3 away, Vector3 step, float into)
    {
        away.y = 0f;
        var flat = new Vector3(step.x, 0f, step.z);
        return away.sqrMagnitude > 1e-8f && flat.sqrMagnitude > 1e-8f && Vector3.Dot(away.normalized, flat.normalized) < -into;
    }

    public static float Widened(float fov, float restFov, float widen, float dt) => Mathf.Lerp(fov, restFov + widen, 1f - Mathf.Exp(-dt / 0.6f));

    public static float AfootPace(float moving, bool swimming, float swimSpeed, float landSpeed, float runsBy, float pace) => moving * (swimming ? swimSpeed : landSpeed * runsBy * pace);

    public static Vector3 HangHand(Vector3 grip, Quaternion turned, int i) => grip + turned * new Vector3(i == 0 ? -0.2f : 0.2f, 0.03f, 0f);

    public static Vector3 Drifted(Vector3 flow, Vector3 steady, float carried, float dt, float under) => Flat(steady) * dt + Flat(flow - steady) * (carried * dt * Mathf.Exp(-under / 3f));

    public static Vector3 PushedOff(Vector3 off, float gap, float clear) => off / gap * (clear - gap);

    public static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

    public static float RoofPush(float distance) => 0.4f - distance;

    public static Vector3 DivedBack(Vector3 step, float pitch, float moveY) => step * (1f - Mathf.Cos(pitch * Mathf.Deg2Rad)) * Mathf.Clamp01(moveY);

    public static float SwimmingY(float floatAt, float headAbove, float under, float standHeight) => floatAt + headAbove - under - standHeight;

    public static float Faced(Vector3 facing) => Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg;

    public static float LadderPitch(float pitch) => Mathf.Clamp(pitch, -20f, 20f);

    public static float LadderClimbed(float at, float moveY, float speed, float dt, float top) => Mathf.Clamp(at + moveY * speed * dt, 0f, top);

    public static bool Moved(float was, float now) => Mathf.Abs(now - was) > 1e-5f;

    public static string Climbed(string mast, float at) => string.Format(CultureInfo.InvariantCulture, "CLIMB took the {0}'s ladder at {1:0.0} m", mast, at);

    public static Vector3 LadderFoot(Vector3 feet, Quaternion body, int i) => feet + body * new Vector3(i == 0 ? -0.13f : 0.13f, 0.05f, 0f);

    public static float LadderLowered(float eyeHeight, float eyesY, float feetY) => Mathf.Max(0f, eyeHeight - (eyesY - feetY));

    public static Vector3 LeanedFlat(Vector3 by)
    {
        by.y = 0f;
        return by;
    }
}
