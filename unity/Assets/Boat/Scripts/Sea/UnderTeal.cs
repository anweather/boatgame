using UnityEngine;

// The water under the surface teal and lit (experiment, off by default; -under-teal [s], s its strength, 1 when no number follows): the water's own colour drawn toward a brighter blue-green that keeps its green deeper, the glow toward the sun wider and brighter, and the specks adrift more and seen as short streaks, a few bubbles always rising; Underwater.cs takes it and hands Underwater.hlsl its strength as _UnderTeal.
public static class UnderTeal
{
    public const string Flag = "-under-teal";

    public static float Strength = Asked(CommandLine.Given);

    public static readonly Color Water = new(0.01f, 0.183f, 0.313f);
    public const float GreenFallsSlower = 1.53f;
    public const int Specks = 480, RisingBubbles = 18;
    public const float BubbleLeast = 0.03f, BubbleSpread = 0.05f;
    public const float SpeckAlpha = 0.45f, StreakLength = 9f;

    public static float Asked(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Max(0f, s);
        return 1f;
    }

    public static float Share => Mathf.Clamp01(Strength);

    public static Color Tinted(Color water) => Color.Lerp(water, Water, Share);

    public static float Falls(float byColour, int channel) => channel == 1 ? byColour * Mathf.Lerp(1f, GreenFallsSlower, Share) : byColour;
}
