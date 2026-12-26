using UnityEngine;

// The trees' and plants' stand-ins as numbers (F49, D53, docs/design/lod-standins.md S4): the lines in metres where the forest's trees go from whole to plain (ForestWholeTo), a palm from whole to plain (PalmWholeTo, 180 m: the user's, 2026-12-12, for the frame rate the bigger home island costs; 280 m before, the old palms' 140 m stretched by the PC quality's LoD bias of 2), a bush from whole to plain (ShrubWholeTo), and where the forest's low growth (LowGrowthTo) and an island's small plants and its bushes, screwpines and fallen palms (PlantsLowTo, PlantsHighTo) fade out; each change a cross-fade over FadeSeconds, as a boat's (BoatLevels). A thing's share of each level is a dither band, from and to, of the pixels it keeps (a share shown times a share whole: the whole keeps the band's start, the plain the rest), so the two levels of a thing between lines never draw the same pixel nor leave one empty. The band rides in a place's bottom row (Banded), which no point drawn reads. Off (and -no-tree-standins) changes every level at once, as before.
public static class TreeLevels
{
    public const string OffFlag = "-no-tree-standins";
    public static bool Off = CommandLine.Has(OffFlag);

    public const float ForestWholeTo = 240f, PalmWholeTo = 180f, PalmPlainTo = 600f, ShrubWholeTo = 24f, LowGrowthTo = 110f, PlantsLowTo = 90f, PlantsHighTo = 220f;
    public const float FadeSeconds = 0.5f, Square = 64f;

    public const float OwnSpread = 0.22f, OwnWide = 0.16f, OwnMetresATall = 12.5f, OwnFrom = 105f;

    public static float PalmFar(float own) => PalmPlainTo * (1f - 2f * OwnSpread * own);

    public static float OwnFar(float tall) => Mathf.Max(tall * OwnMetresATall, OwnFrom);

    public static float OwnLeast(float line, float smallest) => line * smallest * (1f - OwnSpread);

    public static float OwnMost(float line, float tallest) => line * tallest * (1f + OwnSpread) * (1f + OwnWide);

    public static Vector4 OwnLine(float line, bool near, float spread = OwnSpread) => new Vector4(line, spread, near ? 1f : 2f, OwnWide);

    public static float Toward(float share, bool wanted, float seconds)
    {
        float goal = wanted ? 1f : 0f;
        if (Off || seconds < 0f) return goal;
        return Mathf.MoveTowards(share, goal, seconds / FadeSeconds);
    }

    public static Vector2 Whole(float shown, float whole) => new Vector2(0f, Mathf.Clamp01(shown) * Mathf.Clamp01(whole));

    public static Vector2 Plain(float shown, float whole) => new Vector2(Mathf.Clamp01(shown) * Mathf.Clamp01(whole), Mathf.Clamp01(shown));

    public static Vector2 Plain(float shown, float whole, float distant)
    {
        float from = Mathf.Clamp01(shown) * Mathf.Clamp01(whole);
        return new Vector2(from, Mathf.Max(from, Mathf.Clamp01(shown) * (1f - Mathf.Clamp01(distant))));
    }

    public static Vector2 Distant(float shown, float whole, float distant) => new Vector2(Plain(shown, whole, distant).y, Mathf.Clamp01(shown));

    public static bool Drawn(Vector2 band) => band.y > band.x;

    public static bool Full(Vector2 band) => band.x <= 0f && band.y >= 1f;

    public static Matrix4x4 Banded(Matrix4x4 place, Vector2 band)
    {
        place.m30 = band.x;
        place.m31 = 1f - band.y;
        return place;
    }

    public static bool AnyFades(System.Collections.Generic.List<Matrix4x4> places)
    {
        foreach (var m in places)
            if (m.m30 > 0f || m.m31 > 0f) return true;
        return false;
    }

    public static Vector2 BandOf(Matrix4x4 place) => new Vector2(place.m30, 1f - place.m31);
}
