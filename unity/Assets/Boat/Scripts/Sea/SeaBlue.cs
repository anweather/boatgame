using UnityEngine;

// The open sea blue and seen into (experiment, on since D65; -sea-blue <s> sets its strength, -not sea-blue leaves it out): the water's own colour strong and saturated, the sky mirrored only on the slopes that face it, turquoise light through the thin top of a steep wave, a low sun's glitter held to gold; Sea.cs hands SeaBlue.hlsl its strength as _SeaBlue.
public static class SeaBlue
{
    public const string Flag = "-sea-blue";

    public static readonly float Shown = Strength(CommandLine.Given);

    public static float Strength(string[] args) => AllLooks.Strength(args, Flag);
}
