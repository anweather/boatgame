using UnityEngine;

// The small things' stand-ins as numbers (F51, D53, docs/design/lod-standins.md S6): an island's rocks (and its ground, in the same LODGroup) cross-fade near to far at RocksNearTo from the island's middle, in the metres the game draws it at (1.6 km, as it always was: the LoD bias is taken out by Share, not left to double an 800 m line; Andrew, 2026-12-01), its LODGroup sized GroundGroupSize so the line's share of the screen stays under one in a view narrowed to a few degrees; a loose thing and a city's street furniture fade to nothing at a line set by its size (LineOf: PerMetre metres of line a metre of its longest side, between LeastLine and MostLine; the furniture in a size class a tile, SizeClasses, its line from its class's top), a city's people cross-fade whole to their far shape at PeopleWholeTo and fade out at PeopleShownTo, a player's body cross-fades to a plain figure at BodyWholeTo and fades out at BodyPlainTo; each change over FadeSeconds, as the boats', the trees' and the village's. A share of the screen is turned from metres for the view and the LoD bias (Share), so a line stays where it is in metres in a narrowed view; a body's two bands are as the trees' (Whole, Plain: the whole keeps the band's start, the plain the rest). Off (and -no-small-standins) draws them as before: rocks and ground swapped in one frame, loose things, furniture and bodies at every distance, people swapped at PeopleWholeTo.
public static class SmallLevels
{
    public const string OffFlag = "-no-small-standins";
    public static bool Off = CommandLine.Has(OffFlag);

    public const float RocksNearTo = 1600f, PeopleWholeTo = 45f, PeopleShownTo = 150f, BodyWholeTo = 150f, BodyPlainTo = 600f, FadeSeconds = 0.5f;
    public const float PerMetre = 150f, LeastLine = 30f, MostLine = 600f, FigureSize = 2f, GroundGroupSize = 2f;
    public const float LeastShare = 1e-5f, MostShare = 0.99f, Below = 0.999f;
    public static readonly float[] SizeClasses = { 1f, 2f, 4f };

    public static float GroundNearTo(float half) => Mathf.Max(RocksNearTo, half);

    public static float GroundGroupSizeOf(float half) => GroundGroupSize * GroundNearTo(half) / RocksNearTo;

    public static float LineOf(float size) => Mathf.Clamp(size * PerMetre, LeastLine, MostLine);

    public static int ClassOf(float size)
    {
        for (int i = 0; i < SizeClasses.Length; i++)
            if (size <= SizeClasses[i]) return i;
        return SizeClasses.Length;
    }

    public static bool Fades(int sizeClass) => sizeClass >= 0 && sizeClass < SizeClasses.Length;

    public static float ClassLine(int sizeClass) => Fades(sizeClass) ? LineOf(SizeClasses[sizeClass]) : float.PositiveInfinity;

    public static float Share(float size, float metres, float fieldOfView, float bias) =>
        Mathf.Clamp(size * bias / (Mathf.Max(metres, 0.01f) * 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad)), LeastShare, MostShare);

    public static float Toward(float share, bool wanted, float seconds)
    {
        float goal = wanted ? 1f : 0f;
        if (Off || seconds < 0f) return goal;
        return Mathf.MoveTowards(share, goal, seconds / FadeSeconds);
    }

    public static Vector2 Whole(float shown, float whole) => new Vector2(0f, Mathf.Clamp01(shown) * Mathf.Clamp01(whole));

    public static Vector2 Plain(float shown, float whole) => new Vector2(Mathf.Clamp01(shown) * Mathf.Clamp01(whole), Mathf.Clamp01(shown));

    public static Vector2Int Steps(Vector2 band, int steps) => new Vector2Int(Mathf.Clamp(Mathf.RoundToInt(band.x * steps), 0, steps), Mathf.Clamp(Mathf.RoundToInt(band.y * steps), 0, steps));
}
