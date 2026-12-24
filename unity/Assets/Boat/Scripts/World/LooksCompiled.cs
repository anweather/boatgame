using UnityEngine;
using UnityEngine.Rendering;

// Which of the looks that are still off the shaders have compiled in, for a look asked of a number at every pixel is paid for by everybody even when it is off. The one writer of these words: KIT_WET (the houses, where towns are drawn wet) and GROUND_NEW (the land, the trees and the grass, for whatever of theirs is still behind a switch: the trodden ground for a whole game, a giant bird's shadow and glowing tracks while they are there), GREAT_SHADOW (the rock, the reef and the birds, while that shadow passes) SEA_MET (the sea, for the shadow, and while a whale is near) and SAND_RUNS (the land, while the wind blows dry sand along the beach round the eye; a word of its own, since GROUND_NEW is on for a whole game). One word a shader and not one a look: each word doubles its forms, and the land's take over a minute each to compile. A word may cover a look that is off: then its number is 0 and it shows nothing. A look everybody has needs no word (the light through leaves, D65).
public static class LooksCompiled
{
    public const int ReadyFrames = 3;

    static readonly GlobalKeyword HouseWet = GlobalKeyword.Create("KIT_WET"), GroundNew = GlobalKeyword.Create("GROUND_NEW"), GreatShadow = GlobalKeyword.Create("GREAT_SHADOW"), SeaMet = GlobalKeyword.Create("SEA_MET"), SandRuns = GlobalKeyword.Create("SAND_RUNS");

    static bool trodden, whale, legend, wet;

    public static void Trodden(bool on) => Said(ref trodden, on);

    public static void Wet(bool on) => Said(ref wet, on);

    public static void Whale(bool on) => Said(ref whale, on);

    public static void Legend(bool on) => Said(ref legend, on);

    public static void Sand(bool runs)
    {
        if (Shader.IsKeywordEnabled(SandRuns) != runs) Shader.SetKeyword(SandRuns, runs);
    }

    static void Said(ref bool was, bool on)
    {
        if (was == on) return;
        was = on;
        Shader.SetKeyword(HouseWet, wet);
        Shader.SetKeyword(GroundNew, trodden || legend);
        Shader.SetKeyword(GreatShadow, legend);
        Shader.SetKeyword(SeaMet, whale || legend);
    }
}
