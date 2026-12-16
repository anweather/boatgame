using UnityEngine;

// A loop's pitch (B467): what its owner eases it to and what is heard, the hurry's lift put on the owner's own pitch once and never fed back into the easing, so a lifted loop settles at its target times the lift at any frame rate.
public static class LoopPitch
{
    public const float Least = 0.3f, Most = 2.5f, Settles = 0.15f;

    public static float Own(float heard, float written, float own) => written >= 0f && Mathf.Approximately(heard, written) ? own : heard;

    public static float Eased(float own, float target, float dt) => Mathf.Lerp(own, Mathf.Clamp(target, Least, Most), 1f - Mathf.Exp(-dt / Settles));

    public static void Ease(ref float heard, ref float written, ref float own, float target, float dt, float lift)
    {
        own = Eased(Own(heard, written, own), target, dt);
        heard = written = own * lift;
    }

    public static void Lift(ref float heard, ref float written, ref float own, float lift)
    {
        own = Own(heard, written, own);
        float pitch = own * lift;
        if (!Mathf.Approximately(heard, pitch)) heard = pitch;
        written = heard;
    }
}
