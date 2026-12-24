using UnityEngine;
using UnityEngine.Rendering;

// Which of the looks that are still off the shaders have compiled in, for a look asked of a number at every pixel is paid for by everybody even when it is off. The one writer of these words: KIT_WET (the houses, where towns are drawn wet), KIT_CUT (the houses and every built thing, while the ship is burnt through somewhere: a shader that can throw a dot away makes a card draw what lies behind a wall too, #1647; it holds the rain as well, by its number, so the two are never on together) and GROUND_NEW (the land, the trees and the grass, for whatever of theirs is still behind a switch: the trodden ground for a whole game, a giant bird's shadow and glowing tracks while they are there), GREAT_SHADOW (the rock, the reef and the birds, while that shadow passes) and SEA_MET (the sea, for the shadow, and while a whale is near). One word a shader and not one a look: each word doubles its forms, and the land's take over a minute each to compile. A word may cover a look that is off: then its number is 0 and it shows nothing. A look everybody has needs no word (the light through leaves, D65).
public static class LooksCompiled
{
    public const int ReadyFrames = 3;

    static readonly GlobalKeyword HouseWet = GlobalKeyword.Create("KIT_WET"), HouseCut = GlobalKeyword.Create("KIT_CUT"), GroundNew = GlobalKeyword.Create("GROUND_NEW"), GreatShadow = GlobalKeyword.Create("GREAT_SHADOW"), SeaMet = GlobalKeyword.Create("SEA_MET");

    const int ByTread = 1, ByWhale = 2, ByLegend = 4, ByRain = 8, ByCut = 16;

    static int met;

    public static void Trodden(bool on) => Said(ByTread, on);

    public static void Wet(bool on) => Said(ByRain, on);

    public static void Cut(bool on) => Said(ByCut, on);

    public static void Whale(bool on) => Said(ByWhale, on);

    public static void Legend(bool on) => Said(ByLegend, on);

    static bool Met(int any) => (met & any) != 0;

    static void Said(int what, bool on)
    {
        if (Met(what) == on) return;
        met ^= what;
        Shader.SetKeyword(HouseWet, Met(ByRain) && !Met(ByCut));
        Shader.SetKeyword(HouseCut, Met(ByCut));
        Shader.SetKeyword(GroundNew, Met(ByTread | ByLegend));
        Shader.SetKeyword(GreatShadow, Met(ByLegend));
        Shader.SetKeyword(SeaMet, Met(ByWhale | ByLegend));
    }
}
