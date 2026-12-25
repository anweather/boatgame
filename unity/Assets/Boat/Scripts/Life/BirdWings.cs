using UnityEngine;

// How deep and how fast a bird of a colony beats its wings, by its kind and what it is doing: the terns and boobies row through the air all the time, folded for a plunge; the soaring ones (the frigatebird, the hawk) hang on stiff wings and every few seconds take some deep, slow strokes, each bird in its own time, so that none is ever seen to hover on wings that do not move.
public static class BirdWings
{
    public const float Every = 7f, For = 2.4f, Eases = 0.35f, Stiff = 0.1f, HawkStiff = 0.16f, Strokes = 0.8f, Plunging = 0.2f;

    static float Rows(int bird, double clock)
    {
        float into = (float)((clock + bird * 2.63) % Every);
        return Mathf.SmoothStep(0f, 1f, into / Eases) * (1f - Mathf.SmoothStep(0f, 1f, (into - For) / Eases));
    }

    public static float Depth(BirdKind kind, BirdDoing doing, bool diving, bool chases, int bird, double clock)
    {
        if (kind.hunter && doing == BirdDoing.Stooping) return Stiff;
        if (kind.pirate || kind.hunter) return Mathf.Lerp(kind.hunter ? HawkStiff : Stiff, Strokes, chases ? 1f : Rows(bird, clock));
        return diving ? Plunging : 1f;
    }

    public static float Rate(BirdKind kind) => kind.pirate ? 9f : kind.hunter ? 11f : kind == BirdKind.Booby ? 17f : 26f;
}
