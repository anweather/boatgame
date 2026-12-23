using UnityEngine;

// The open sea blue and seen into (experiment, off by default; -sea-blue <s> turns it on, s its strength, 1 when no number follows): the water's own colour strong and saturated, the sky mirrored only on the slopes that face it, turquoise light through the thin top of a steep wave, a low sun's glitter held to gold; Sea.cs hands SeaBlue.hlsl its strength as _SeaBlue.
public static class SeaBlue
{
    public const string Flag = "-sea-blue";

    public static float Shown = Strength(CommandLine.Given);

    public static float Strength(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Max(0f, s);
        return 1f;
    }
}
