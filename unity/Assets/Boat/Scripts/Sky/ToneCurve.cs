// The tone curve's experiment (#1113): how the frame ends, picked by -tonemap none|neutral|aces|ours (or Choose, in the Editor): none cuts each channel at white as the game did before, neutral and aces are URP's own curves on the glow's volume, ours holds the brightest channel under white with a soft shoulder that keeps the hue (ToneCurveFeature, ToneCurve.shader) and eases what is far past white toward a cream white, after Ghost of Tsushima's talk, the game's own since the experiment's answer (Default); it is drawn before the glow, so the glow starts at GlowFrom, the height the curve gives GlowLook.Threshold (Held(1.2) is 0.96).
public static class ToneCurve
{
    public enum Kind { None, Neutral, Aces, Ours }

    public const string Flag = "-tonemap";

    public const float Knee = 0.75f, WhiteSpread = 0.6f, GlowFrom = 0.96f;

    public const Kind Default = Kind.Ours;

    public static readonly string[] Names = { "none", "neutral", "aces", "ours" };

    public static Kind Now { get; private set; } = Read(System.Environment.GetCommandLineArgs());

    public static Kind Read(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0 || at + 1 >= args.Length) return Default;
        int k = System.Array.IndexOf(Names, args[at + 1].ToLowerInvariant());
        return k < 0 ? Default : (Kind)k;
    }

    public static void Choose(string name)
    {
        Now = Read(new[] { Flag, name });
        GlowShown.Curve();
    }

    public static float Held(float m) => m <= Knee ? m : Knee + (1f - Knee) * (1f - (float)System.Math.Exp(-(m - Knee) / (1f - Knee)));

    public static float TowardWhite(float m) => m <= 1f ? 0f : 1f - (float)System.Math.Exp(-(m - 1f) / WhiteSpread);
}
