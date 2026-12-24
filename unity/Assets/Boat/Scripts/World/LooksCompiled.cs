using UnityEngine;
using UnityEngine.Rendering;

// Which of the new looks the shaders have compiled in, for a look asked of a number at every pixel is paid for by everybody even when it is off. The one writer of these words: LEAF_LIT (the palms), KIT_LEAF (the houses, or KIT_WET in its place where towns are drawn wet) and GROUND_NEW (the land, the trees and the grass: the light through leaves and the trodden ground) for a whole game; GROUND_LEGEND in its place, with GREAT_SHADOW (the rock, the reef and the birds) and SEA_MET (the sea), only while a giant bird's shadow passes or tracks glow, SEA_MET also while a whale is near. GROUND_UNDERFOOT (the land and the grass: what lies near the eye) stands by itself beside either of the ground's two. A word may cover a look that is off: then its number is 0 and it shows nothing.
public static class LooksCompiled
{
    public const int ReadyFrames = 3;

    static readonly GlobalKeyword LeafLit = GlobalKeyword.Create("LEAF_LIT"), HouseLeaf = GlobalKeyword.Create("KIT_LEAF"), HouseWet = GlobalKeyword.Create("KIT_WET"), GroundNew = GlobalKeyword.Create("GROUND_NEW"), GroundLegend = GlobalKeyword.Create("GROUND_LEGEND"), GreatShadow = GlobalKeyword.Create("GREAT_SHADOW"), SeaMet = GlobalKeyword.Create("SEA_MET"), GroundUnderfoot = GlobalKeyword.Create("GROUND_UNDERFOOT");

    static bool leaves, trodden, whale, legend, wet, underfoot;

    public static void Leaves(bool on) => Said(ref leaves, on);

    public static void Trodden(bool on) => Said(ref trodden, on);

    public static void Underfoot(bool on) => Said(ref underfoot, on);

    public static void Wet(bool on) => Said(ref wet, on);

    public static void Whale(bool on) => Said(ref whale, on);

    public static void Legend(bool on) => Said(ref legend, on);

    static void Said(ref bool was, bool on)
    {
        if (was == on) return;
        was = on;
        Shader.SetKeyword(LeafLit, leaves);
        Shader.SetKeyword(HouseLeaf, leaves && !wet);
        Shader.SetKeyword(HouseWet, wet);
        Shader.SetKeyword(GroundNew, (leaves || trodden) && !legend);
        Shader.SetKeyword(GroundLegend, legend);
        Shader.SetKeyword(GreatShadow, legend);
        Shader.SetKeyword(SeaMet, whale || legend);
        Shader.SetKeyword(GroundUnderfoot, underfoot);
    }
}
