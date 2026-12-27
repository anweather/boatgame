using UnityEngine;

// Smooth hands on a gamepad's sticks and triggers, as sums (PlayedPad holds the pad): the look turned to where it is wanted, begun and ended gently; a way of points flown by looking a little ahead along it (the flight goes where you look), its speed kept by the boost and the brake; a boat steered to a heading. It only ever says how far a stick or a trigger is held, so nothing it does is more than a player can do.
public sealed class PadPilot
{
    public const float TurnsMost = 70f, TurnsUp = 75f, Answers = 2.2f, DeadZone = 0.125f, FullZone = 0.925f, StickEases = 0.25f, TriggerEases = 0.35f, Leads = 1.1f, LeadsLeast = 14f, WayStep = 0.02f;

    public float yawRate, pitchRate, trigger;

    public static float Off(float from, float to) => Mathf.Repeat(to - from + 180f, 360f) - 180f;

    static float Rate(float now, float off, float most, float dt)
    {
        float wanted = Mathf.Sign(off) * Mathf.Min(most, Mathf.Min(Mathf.Abs(off) * Answers, Mathf.Sqrt(TurnsUp * Mathf.Abs(off))));
        return Mathf.MoveTowards(now, wanted, TurnsUp * dt);
    }

    public Vector2 Look(float yaw, float pitch, float toYaw, float toPitch, float fullStick, float most, float dt)
    {
        yawRate = Rate(yawRate, Off(yaw, toYaw), most, dt);
        pitchRate = Rate(pitchRate, toPitch - pitch, most * 0.8f, dt);
        return Raw(new Vector2(yawRate, -pitchRate) / fullStick);
    }

    public static Vector2 Raw(Vector2 felt)
    {
        float m = Mathf.Min(felt.magnitude, 1f);
        return m < 1e-4f ? Vector2.zero : felt.normalized * Mathf.Lerp(DeadZone, FullZone, m);
    }

    public static Vector2 Eased(Vector2 now, Vector2 wanted, float dt) => new(Mathf.MoveTowards(now.x, wanted.x, dt / StickEases), Mathf.MoveTowards(now.y, wanted.y, dt / StickEases));

    public float Trigger(float speed, float wanted, float dt)
    {
        float off = Mathf.Clamp((wanted - speed) / Mathf.Max(wanted, 20f), -1f, 1f);
        trigger = Mathf.Clamp(trigger + off * dt / TriggerEases, -0.95f, 1f);
        return trigger;
    }

    public static float Steer(float heading, float to, float turning) => Mathf.Clamp(Off(heading, to) / 30f - turning / 30f, -1f, 1f);
}
