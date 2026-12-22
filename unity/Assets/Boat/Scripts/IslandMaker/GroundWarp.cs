using UnityEngine;

// A made island's high ground pushed sideways (experiment #1544, off by default; -warped-ground the smooth kind, -warped-ground-cells the cornered kind): IslandShape reads its landform at the point plus this seeded two-channel offset, a few tens of metres at a few hundred metres' wavelength, faded to nothing from the inner edge of the beach band down to the shore, so the shore and the beaches stay where they are and the ridges bend and the flanks crease.
public static class GroundWarp
{
    public enum Kind { None, Smooth, Cells }

    public const string Flag = "-warped-ground", CellsFlag = "-warped-ground-cells";
    public static Kind Mode = CommandLine.Has(CellsFlag) ? Kind.Cells : CommandLine.Has(Flag) ? Kind.Smooth : Kind.None;

    public const float Reach = 40f, Wavelength = 300f, FadeFrom = IslandShape.BeachDeep, FadeTo = IslandShape.BeachDeep * 2f;
    const int SaltX = 0x5A17, SaltY = 0x3C91;

    public static string FingerprintTag => Mode == Kind.None ? "" : "+warp" + (int)Mode;

    public static float Weight(float inland) => IslandShape.Edge(FadeFrom, FadeTo, inland);

    public static Vector2 Offset(Kind kind, int seed, Vector2 p)
    {
        var at = p / Wavelength;
        return kind switch
        {
            Kind.Smooth => new Vector2(Fbm(seed ^ SaltX, at), Fbm(seed ^ SaltY, at)) * Reach,
            Kind.Cells => Cells(seed ^ SaltX, at) * Reach,
            _ => Vector2.zero,
        };
    }

    public static float Value(int seed, Vector2 p)
    {
        int ix = Mathf.FloorToInt(p.x), iy = Mathf.FloorToInt(p.y);
        float tx = p.x - ix, ty = p.y - iy;
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);
        float V(int a, int b) => Seeded.Grain(seed, a, b) * 2f - 1f;
        return Mathf.LerpUnclamped(Mathf.LerpUnclamped(V(ix, iy), V(ix + 1, iy), tx), Mathf.LerpUnclamped(V(ix, iy + 1), V(ix + 1, iy + 1), tx), ty);
    }

    public static float Fbm(int seed, Vector2 p) => Mathf.Clamp((Value(seed, p) * 0.7f + Value(seed + 1, p * 2.03f) * 0.3f) * 1.6f, -1f, 1f);

    public static Vector2 Cells(int seed, Vector2 p)
    {
        int ix = Mathf.FloorToInt(p.x), iy = Mathf.FloorToInt(p.y);
        float nearestX = float.MaxValue, nearestY = float.MaxValue;
        for (int j = iy - 1; j <= iy + 1; j++)
            for (int i = ix - 1; i <= ix + 1; i++)
            {
                float a = Seeded.Grain(seed, i, j), b = Seeded.Grain(seed + 7, i, j);
                nearestX = Mathf.Min(nearestX, Mathf.Abs(p.x - i - a) + Mathf.Abs(p.y - j - b));
                nearestY = Mathf.Min(nearestY, Mathf.Abs(p.x - i - b) + Mathf.Abs(p.y - j - a));
            }
        return new Vector2(Mathf.Clamp(nearestX * 2.5f - 1f, -1f, 1f), Mathf.Clamp(nearestY * 2.5f - 1f, -1f, 1f));
    }
}
