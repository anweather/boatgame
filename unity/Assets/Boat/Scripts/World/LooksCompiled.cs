using UnityEngine;
using UnityEngine.Rendering;

// Which of the looks that are still off the shaders have compiled in, for a look asked of a number at every pixel is paid for by everybody even when it is off. The one writer of these words: KIT_WET (the houses, where towns are drawn wet) and GROUND_NEW (the land, the trees and the grass, for whatever of theirs is still behind a switch: the trodden ground for a whole game, a giant bird's shadow and glowing tracks while they are there), GREAT_SHADOW (the rock, the reef and the birds, while that shadow passes), SEA_MET (the sea, for the shadow, while a whale is near, and while a storm is about with -storm-on-the-sea, and for the seconds the first squall tells of itself), GROUND_UNDERFOOT (the towns' own ground and the grass: what lies near the eye, for a whole game but at low detail; the land takes it a piece at a time from its material, UnderfootStep) and SAND_RUNS (the land, while the wind blows dry sand along the beach round the eye; a word of its own, since GROUND_NEW is on for a whole game). One word a shader and not one a look: each word doubles its forms, and the land's take over a minute each to compile. A word may cover a look that is off: then its number is 0 and it shows nothing. A look everybody has needs no word (the light through leaves, D65).
public static class LooksCompiled
{
    public const int ReadyFrames = 3;
    public const string Ground = "GROUND_NEW", Runs = "SAND_RUNS", Floor = "GROUND_UNDERFOOT";

    static readonly GlobalKeyword HouseWet = GlobalKeyword.Create("KIT_WET"), GroundNew = GlobalKeyword.Create(Ground), GreatShadow = GlobalKeyword.Create("GREAT_SHADOW"), SeaMet = GlobalKeyword.Create("SEA_MET"), SandRuns = GlobalKeyword.Create(Runs), GroundUnderfoot = GlobalKeyword.Create(Floor);

    public static void Sand(bool runs)
    {
        if (Shader.IsKeywordEnabled(SandRuns) != runs) Shader.SetKeyword(SandRuns, runs);
    }

    [System.Flags]
    enum Word
    {
        Trodden = 1,
        Whale = 2,
        Legend = 4,
        Wet = 8,
        Storm = 16,
        Squall = 32,
        Underfoot = 64,
    }

    static Word asked;

    public static void Trodden(bool on) => Said(Word.Trodden, on);

    public static void Wet(bool on) => Said(Word.Wet, on);

    public static void Whale(bool on) => Said(Word.Whale, on);

    public static void Legend(bool on) => Said(Word.Legend, on);

    public static void Underfoot(bool on) => Said(Word.Underfoot, on);

    public static void Storm(bool on) => Said(Word.Storm, on);

    public static void Squall(bool on) => Said(Word.Squall, on);

    static void Said(Word word, bool on)
    {
        var now = on ? asked | word : asked & ~word;
        if (now == asked) return;
        asked = now;
        Shader.SetKeyword(HouseWet, Any(Word.Wet));
        Shader.SetKeyword(GroundNew, Any(Word.Trodden | Word.Legend));
        Shader.SetKeyword(GroundUnderfoot, Any(Word.Underfoot));
        Shader.SetKeyword(GreatShadow, Any(Word.Legend));
        Shader.SetKeyword(SeaMet, Any(Word.Whale | Word.Legend | Word.Storm | Word.Squall));
    }

    static bool Any(Word words) => (asked & words) != 0;
}
