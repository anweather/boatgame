using UnityEngine;
using UnityEngine.Rendering;

// Which of the looks that are still off the shaders have compiled in, for a look asked of a number at every pixel is paid for by everybody even when it is off. The one writer of these words: KIT_WET (the houses, where towns are drawn wet), KIT_CUT (the houses and every built thing, while the ship is burnt through somewhere: a shader that can throw a dot away makes a card draw what lies behind a wall too, #1647; it holds the rain as well, by its number, so the two are never on together), GREAT_SHADOW (the rock, the reef and the birds, while that shadow passes), SEA_MET (the sea, for the shadow, while a whale is near, and while a storm is about with -storm-on-the-sea, for the seconds the first squall tells of itself, and while a fresh fall of chalk near by makes the sea milky or a stream's brown water runs out into it, and while a stream's signs are near with -find-the-way, and while the island whose bed it holds has gravel or mud on its floor, #1819), GROUND_UNDERFOOT (the towns' own ground and the grass: what lies near the eye, for a whole game but at low detail; the land takes it a piece at a time from its material, UnderfootStep), SAND_RUNS (the land, while the wind blows dry sand along the beach round the eye) and DARK_PLACES (the rock, what people built and the tone curve, while the eye is in a dark place or near one). One word a shader and not one a look: each word doubles its forms, and the land's take over a minute each to compile. A word may cover a look that is off: then its number is 0 and it shows nothing. A look everybody has needs no word (the light through leaves, D65; the trodden ground, and on the land, the trees and the grass the giant bird's shadow and the glowing tracks, D66).
public static class LooksCompiled
{
    public const int ReadyFrames = 3;
    public const string Runs = "SAND_RUNS", Floor = "GROUND_UNDERFOOT", GrassByMap = "GRASS_MAPPED";

    static readonly GlobalKeyword HouseWet = GlobalKeyword.Create("KIT_WET"), HouseCut = GlobalKeyword.Create("KIT_CUT"), GreatShadow = GlobalKeyword.Create("GREAT_SHADOW"), SeaMet = GlobalKeyword.Create("SEA_MET"), SandRuns = GlobalKeyword.Create(Runs), GroundUnderfoot = GlobalKeyword.Create(Floor), GrassMapped = GlobalKeyword.Create(GrassByMap);

    public static void Sand(bool runs)
    {
        if (Shader.IsKeywordEnabled(SandRuns) != runs) Shader.SetKeyword(SandRuns, runs);
    }

    public static void Grass(bool mapped)
    {
        if (Shader.IsKeywordEnabled(GrassMapped) != mapped) Shader.SetKeyword(GrassMapped, mapped);
    }

    public static bool UnderfootNow => Shader.IsKeywordEnabled(GroundUnderfoot);

    [System.Flags]
    enum Word
    {
        Whale = 2,
        Legend = 4,
        Wet = 8,
        Storm = 16,
        Squall = 32,
        Underfoot = 64,
        Cut = 128,
        Milk = 256,
        RunOff = 512,
        Walls = 1024,
        Stream = 2048,
        Dirt = 4096,
    }

    static Word asked;

    public static void Wet(bool on) => Said(Word.Wet, on);

    public static void Cut(bool on) => Said(Word.Cut, on);

    public static void Whale(bool on) => Said(Word.Whale, on);

    public static void Legend(bool on) => Said(Word.Legend, on);

    public static void Underfoot(bool on) => Said(Word.Underfoot, on);

    public static void Storm(bool on) => Said(Word.Storm, on);

    public static void Squall(bool on) => Said(Word.Squall, on);


    public static void Milk(bool on) => Said(Word.Milk, on);

    public static void RunOff(bool on) => Said(Word.RunOff, on);

    public static void Walls(bool on) => Said(Word.Walls, on);

    public static void Stream(bool on) => Said(Word.Stream, on);
    public static void SeaOverDirt(bool on) => Said(Word.Dirt, on);

    static void Said(Word word, bool on)
    {
        var now = on ? asked | word : asked & ~word;
        if (now == asked) return;
        asked = now;
        Shader.SetKeyword(HouseWet, Any(Word.Wet) && !Any(Word.Cut));
        Shader.SetKeyword(HouseCut, Any(Word.Cut));
        Shader.SetKeyword(GroundUnderfoot, Any(Word.Underfoot));
        Shader.SetKeyword(GreatShadow, Any(Word.Legend));
        Shader.SetKeyword(SeaMet, Any(Word.Whale | Word.Legend | Word.Storm | Word.Squall | Word.Milk | Word.RunOff | Word.Walls | Word.Stream | Word.Dirt));
    }

    static bool Any(Word words) => (asked & words) != 0;
}
