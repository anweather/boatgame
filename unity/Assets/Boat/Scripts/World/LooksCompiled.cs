using UnityEngine;
using UnityEngine.Rendering;

// Which of the looks that are still off the shaders have compiled in, for a look asked of a number at every pixel is paid for by everybody even when it is off. The one writer of these words: KIT_WET (the houses, where towns are drawn wet) and GROUND_NEW (the land, the trees and the grass, for whatever of theirs is still behind a switch: the trodden ground for a whole game, a giant bird's shadow and glowing tracks while they are there), GREAT_SHADOW (the rock, the reef and the birds, while that shadow passes) and SEA_MET (the sea, for the shadow, and while a whale is near) and DARK_PLACES (the rock, what people built and the tone curve, while the eye is in a dark place or near one). One word a shader and not one a look: each word doubles its forms, and the land's take over a minute each to compile. A word may cover a look that is off: then its number is 0 and it shows nothing. A look everybody has needs no word (the light through leaves, D65).
public static class LooksCompiled
{
    public const int ReadyFrames = 3;

    static readonly GlobalKeyword HouseWet = GlobalKeyword.Create("KIT_WET"), GroundNew = GlobalKeyword.Create("GROUND_NEW"), GreatShadow = GlobalKeyword.Create("GREAT_SHADOW"), SeaMet = GlobalKeyword.Create("SEA_MET"), DarkPlace = GlobalKeyword.Create("DARK_PLACES");

    static bool trodden, whale, legend, wet;

    public static void Trodden(bool on) => Said(ref trodden, on);

    public static void Wet(bool on) => Said(ref wet, on);

    public static void Whale(bool on) => Said(ref whale, on);

    public static void Legend(bool on) => Said(ref legend, on);

    public static void Dark(bool on) => Shader.SetKeyword(DarkPlace, on);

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
