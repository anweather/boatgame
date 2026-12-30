using UnityEngine;

// The waterline of an island where the water's dirt stays (#1819, -dirt-stays), drawn by the metre (MadeGround.ByTheMetre) and not by the four metres between two points of its ground: where gravel, mud or a stream lies at the sea's own height the ground is rounded through those points with small rises of its own, so the sea's edge bends as a shore does. Along a street nothing changes, and a stream's water is only rounded; an island that keeps no dirt has none of it.
public sealed partial class MadeGround
{
    public const float ShoreFrom = -0.45f, ShoreTo = 0.4f, ShoreRises = 0.07f, ShoreRisesOver = 3.1f, ShoreOpen = 0.05f;

    bool Shored(int i, int j)
    {
        if (shape.Left is not { } left || i < 1 || j < 1 || i >= cellsWide - 4 || j >= cellsWide - 4) return false;
        float least = float.MaxValue, most = float.MinValue;
        for (int k = 0; k < 4; k++)
        {
            float h = Point(i + k % 2, j + k / 2);
            (least, most) = (Mathf.Min(least, h), Mathf.Max(most, h));
        }
        if (least > ShoreTo || most < ShoreFrom) return false;
        var middle = new Vector2(i + 0.5f, j + 0.5f) * cell - Vector2.one * reach;
        var open = left.Open(middle, most < 0f ? MadeLook.Sea : MadeLook.Low);
        return open.x + open.y > ShoreOpen || left.Wet(middle) > 0f;
    }

    float Point(int i, int j)
    {
        var tile = TileAt(i, j, out int k);
        return tile.heights[k];
    }

    static float Through(float a, float b, float c, float d, float t) => b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));

    float Shorely(int i, int j, float u, float v, float wide)
    {
        var p = new Vector2(i + u, j + v) * cell - Vector2.one * reach;
        if (shape.Left is not { } left || Streeted(p) || !Shored(i, j)) return Finely(p);
        float near = Mathf.Clamp01(1.6f - Mathf.Abs(wide) / ShoreTo), a = Point(i, j), b = Point(i + 1, j), c = Point(i, j + 1), d = Point(i + 1, j + 1);
        if (near <= 0f) return wide;
        float Row(int y) => Through(Point(i - 1, y), Point(i, y), Point(i + 1, y), Point(i + 2, y), u);
        float rises = (PlantFields.At(shape.recipe.seed, 97, p, ShoreRisesOver) + PlantFields.At(shape.recipe.seed, 98, p, ShoreRisesOver * 0.4f) * 0.5f - 0.75f) * 2f * ShoreRises * (1f - left.Wet(p));
        float round = Mathf.Clamp(Through(Row(j - 1), Row(j), Row(j + 1), Row(j + 2), v), Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d)), Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d)));
        return wide + (round - wide + rises) * near;
    }
}
