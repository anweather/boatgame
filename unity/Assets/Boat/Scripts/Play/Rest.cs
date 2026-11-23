using UnityEngine;

// Resting (B120): the rest key's poses and what each gives. Moving, the key crouches (lower, slower); still, it sits, cross-legged on the ground or on an edge with the legs over it, facing out; pressed again sitting you lie back, and again you sit up. Walking off, running, a jump, the water or the air stands you up. How high the eyes are in each, how far back the head goes lying, how fast a crouch goes, and how high a crew member's middle is over the deck (its weight there: a crew sitting low steadies a raft a little). Seated aboard, the head is steadied a little (B195): the eyes follow the deck's rise and fall a moment behind in real time, never more than a few centimetres from it, and the view takes less of the hull's tilt the faster the hurried world runs. Pure arithmetic, built and tested in the core.
public static class Rest
{
    public enum Pose { Up, Crouched, Sitting, Lying }

    public const float CrouchEyes = 1.1f, CrouchEyesAboard = 0.9f, SitEyes = 0.78f, LieEyes = 0.4f, LieBack = 0.36f, HeadAt = 0.7f, Lies = 0.16f, CrouchPace = 0.5f;
    public const float KneelHigh = CrewSums.KneelHigh, SitHigh = 0.36f, LieHigh = 0.14f;
    public const float EdgeDrop = 0.4f, EdgeReach = 0.8f, EdgeStep = 0.05f, EdgeIn = 0.12f, Level = 0.15f, Wet = 0.3f, LieLevel = 0.35f;
    public const float Turns = 120f, LieLooks = -40f, LieLowest = 40f;
    public const float SteadyTakes = 0.15f, SteadyGive = 0.06f;

    public static Pose Next(Pose now, bool pressed, bool walking, bool running, bool free, bool canSit, bool canLie)
    {
        if (!free) return Pose.Up;
        if (now >= Pose.Sitting && walking) return Pose.Up;
        if (now == Pose.Crouched && running) return Pose.Up;
        if (now == Pose.Lying && !canLie) return Pose.Sitting;
        if (!pressed) return now;
        switch (now)
        {
            case Pose.Up: return walking || running || !canSit ? (running ? Pose.Up : Pose.Crouched) : Pose.Sitting;
            case Pose.Crouched: return walking || !canSit ? Pose.Up : Pose.Sitting;
            case Pose.Sitting: return canLie ? Pose.Lying : Pose.Sitting;
            default: return Pose.Sitting;
        }
    }

    public static bool Seated(Pose p) => p >= Pose.Sitting;

    public const float HoldOnRaft = 0.5f, HoldInHull = 0.766f;

    public static float Hold(BoatDesign d) => d.awash ? HoldOnRaft : HoldInHull;

    public static bool HoldsOn(BoatDesign d, Vector3 downInBoat) => new Vector2(downInBoat.x, downInBoat.z).magnitude <= Hold(d);

    public static float Eyes(Pose p, bool aboard, float up) => p switch
    {
        Pose.Crouched => aboard ? CrouchEyesAboard : CrouchEyes,
        Pose.Sitting => SitEyes,
        Pose.Lying => LieEyes,
        _ => up,
    };

    public static float Back(Pose p) => p == Pose.Lying ? LieBack : 0f;

    public static float Pace(Pose p) => p == Pose.Crouched ? CrouchPace : 1f;

    public static float High(Pose p) => p switch
    {
        Pose.Sitting => SitHigh,
        Pose.Lying => LieHigh,
        _ => KneelHigh,
    };

    public static Vector3 EyesOver(Pose p, bool aboard, float up, float bodyYaw) =>
        Vector3.up * Eyes(p, aboard, up) + Quaternion.Euler(0f, bodyYaw, 0f) * Vector3.back * Back(p);

    public static float Steady(float was, float deck, float realSeconds)
    {
        float y = Mathf.Lerp(was, deck, 1f - Mathf.Exp(-Mathf.Max(0f, realSeconds) / SteadyTakes));
        return Mathf.Clamp(y, deck - SteadyGive, deck + SteadyGive);
    }

    public static float TiltShare(float share, float times) => share / Mathf.Max(1f, times);

    public static bool EdgeAt(float here, System.Func<float, float> heightAt, out float seat)
    {
        seat = 0f;
        for (float d = EdgeStep; d <= EdgeReach + 1e-4f; d += EdgeStep)
        {
            float h = heightAt(d);
            if (here - h > EdgeDrop)
            {
                seat = d - EdgeIn;
                return true;
            }
            if (Mathf.Abs(h - here) > Level) return false;
        }
        return false;
    }

    public static bool CanLie(float seat, float head) => Mathf.Abs(head - seat) < LieLevel;

    public static int Code(Pose p, bool edge) => (int)p + (edge ? 4 : 0);

    public static Pose PoseOf(int code) => (Pose)(code & 3);

    public static bool EdgeOf(int code) => (code & 4) != 0;

    public static float Facing(float yaw, float bodyYaw) => bodyYaw + Mathf.Clamp(Mathf.DeltaAngle(bodyYaw, yaw), -Turns, Turns);
}
