using UnityEngine;

// How bright the open shade stands beside the sun (#1644): the sky's light on things is brought back to the strength it had before the haze under the horizon was dimmed (SkyAmbient.Kept, some three times by day), and that share is raised to the power Strength: 1, the default, all of it, the shade nearly as bright as the sunlight; 0 none, the shade as dark as measured clear skies make it (-shade-kept <0 to 1>). With the sun low the whole land dims with its shade, so late in the day the light on things, the sun's and the shade's alike, can be raised by a power of what the shade lost (-shade-late <0 to 1>, 0, the default, not at all; the shade's by LateShade times that power, as a village behind its hill then has nothing else), whole below LateWhole degrees up and none above LateNone; a room keeps the light it had (IndoorLight.Lifted, KitIndoors.hlsl).
public static class ShadeKept
{
    public const string Flag = "-shade-kept", LateFlag = "-shade-late";

    public const float LateWhole = 10f, LateNone = 40f, LateShade = 1.5f;

    public static float Strength = Asked(CommandLine.Given, Flag, 1f), Late = Asked(CommandLine.Given, LateFlag, 0f);

    public static float Asked(string[] args, string flag, float otherwise)
    {
        int at = System.Array.IndexOf(args, flag);
        if (at < 0 || at + 1 >= args.Length) return otherwise;
        return float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s) ? Mathf.Clamp01(s) : otherwise;
    }

    public static float Of(float kept) => Strength >= 1f ? kept : Mathf.Pow(Mathf.Max(kept, 1f), Strength);

    public static float Lost(float kept) => Mathf.Max(kept, 1f) / Mathf.Max(Of(kept), 1e-4f);

    public static float Raised(float lost, float sunY) => Mathf.Pow(lost, LateShare(sunY));

    public static float ShadeRaised(float lost, float sunY) => Mathf.Pow(lost, Mathf.Min(LateShare(sunY) * LateShade, 1f));

    static float LateShare(float sunY)
    {
        if (Late <= 0f || Strength >= 1f) return 0f;
        float low = Mathf.Sin(LateWhole * Mathf.Deg2Rad), high = Mathf.Sin(LateNone * Mathf.Deg2Rad);
        return Late * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(low, high, sunY)));
    }
}
