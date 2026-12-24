using UnityEngine;
using UnityEngine.Rendering;

// Which of the looks that are still off the shaders have compiled in, for a look asked of a number at every pixel is paid for by everybody even when it is off. The one writer of these words: KIT_WET (the houses, where towns are drawn wet) and GROUND_NEW (the land: the trodden ground) for a whole game; GROUND_LEGEND (the land in GROUND_NEW's place, the trees and the grass), with GREAT_SHADOW (the rock, the reef and the birds) and SEA_MET (the sea), only while a giant bird's shadow passes or tracks glow, SEA_MET also while a whale is near. A word may cover a look that is off: then its number is 0 and it shows nothing. A look everybody has needs no word (the light through leaves, D65): when one goes on by default its word goes, or it would drag what else hangs on that word into everybody's game.
public static class LooksCompiled
{
    public const int ReadyFrames = 3;

    static readonly GlobalKeyword HouseWet = GlobalKeyword.Create("KIT_WET"), GroundNew = GlobalKeyword.Create("GROUND_NEW"), GroundLegend = GlobalKeyword.Create("GROUND_LEGEND"), GreatShadow = GlobalKeyword.Create("GREAT_SHADOW"), SeaMet = GlobalKeyword.Create("SEA_MET");

    static bool trodden, whale, legend, wet;

    public static void Trodden(bool on) => Said(ref trodden, on);

    public static void Wet(bool on) => Said(ref wet, on);

    public static void Whale(bool on) => Said(ref whale, on);

    public static void Legend(bool on) => Said(ref legend, on);

    static void Said(ref bool was, bool on)
    {
        if (was == on) return;
        was = on;
        Shader.SetKeyword(HouseWet, wet);
        Shader.SetKeyword(GroundNew, trodden && !legend);
        Shader.SetKeyword(GroundLegend, legend);
        Shader.SetKeyword(GreatShadow, legend);
        Shader.SetKeyword(SeaMet, whale || legend);
    }
}
