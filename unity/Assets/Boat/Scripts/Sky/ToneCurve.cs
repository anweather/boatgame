// The game's tone curve (#1113, ours since the experiment's answer): the brightest channel held under white with a soft shoulder that keeps the hue (ToneCurveFeature, ToneCurve.shader) and what is far past white eased toward a cream white, after Ghost of Tsushima's talk; it is drawn before the glow, so the glow starts at GlowFrom, the height the curve gives GlowLook.Threshold (Held(1.2) is 0.96).
public static class ToneCurve
{
    public const float Knee = 0.75f, WhiteSpread = 0.6f, GlowFrom = 0.96f;

    public static float Held(float m) => m <= Knee ? m : Knee + (1f - Knee) * (1f - (float)System.Math.Exp(-(m - Knee) / (1f - Knee)));

    public static float TowardWhite(float m) => m <= 1f ? 0f : 1f - (float)System.Math.Exp(-(m - 1f) / WhiteSpread);
}
