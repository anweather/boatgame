using UnityEngine;

// The evening's light on the land (#1644, off by default; -evening-light <s> turns it on, s its strength, 1 when no number follows): late in the day a village under its hill stood black, where it should have the warmest light of the day. As the sun sinks from SunNone degrees to LineFrom the sun on things is raised, as an eye opens to the evening, and more just over the line, and from None to Whole so is the shade, by most of what -shade-kept took from it, and cooled to a blue-grey; the sun is let past a hill and through a wood that stand off from the eye, before the hill's shadow has reached the village, while huts, posts, palms and people keep their long shadows (LowSunLight), a far cloud in the sun's way takes less of it, and just over the line the light keeps some gold in its red. The dark comes with dusk: the sun's part fades as it goes under. The sky and the sun's path on the sea are not touched.
public static class EveningLight
{
    public const string Flag = "-evening-light";

    public const float Whole = 10f, None = 40f, SunNone = 26f, SunMore = 3.3f, SunMoreAtTheLine = 4.2f, ShadeMore = 0.75f, LineFrom = 7f, LineWhole = 2f, SunGone = -5f, SunGoing = -1f;
    public const float Through = 1f, ThroughFrom = 8f, ThroughWhole = 24f, HillWhole = 20f, HillNone = 35f, Blades = 0.75f, CloudsTake = 0.2f, CloudsLet = 0.75f;
    public static readonly Vector3 LineGold = new(1f, 0.4f, 0.1f), ShadeCool = new(0.84f, 0.96f, 1.22f);

    public static float Strength = Asked(CommandLine.Given);

    public static float Asked(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Clamp01(s);
        return 1f;
    }

    static float Between(float from, float to, float sunY)
    {
        float a = Mathf.Sin(from * Mathf.Deg2Rad), b = Mathf.Sin(to * Mathf.Deg2Rad);
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, sunY));
    }

    static float SunLeft(float sunY) => Between(SunGone, SunGoing, sunY);

    public static float Share(float sunY) => Strength * (1f - Between(Whole, None, sunY));

    public static float Sun(float sunY) => Mathf.Lerp(1f, Mathf.Lerp(SunMoreAtTheLine, SunMore, Between(LineWhole, LineFrom, sunY)), Strength * (1f - Between(LineFrom, SunNone, sunY)) * SunLeft(sunY));

    public static float Shade(float lost, float sunY) => Mathf.Pow(lost, ShadeMore * Share(sunY));

    public static Vector3 ShadeTint(float sunY) => Vector3.Lerp(Vector3.one, ShadeCool, Share(sunY) * SunLeft(sunY));

    public static Vector3 Colour(Vector3 sun, float sunY)
    {
        float share = Strength * SunLeft(sunY) * (1f - Between(LineFrom, Whole, sunY));
        if (share <= 0f) return sun;
        return Vector3.Lerp(sun, Vector3.Max(sun, LineGold * sun.x), share);
    }

    public static float CloudsLeast(float sunY) => Mathf.Lerp(CloudsTake, CloudsLet, Strength * (1f - Between(LineFrom, SunNone, sunY)));

    public static float SunThrough(float sunY) => Through * Strength * SunLeft(sunY) * (1f - Between(HillWhole, HillNone, sunY));

    public static float BladesCatch(float sunY) => Blades * Strength * SunLeft(sunY) * (1f - Between(Whole, None, sunY));
}
