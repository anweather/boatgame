using UnityEngine;

// How the valley isle's cells are drawn out of their squares: the C# copy of ValleyCells.hlsl's warp (GroundWarp) and its inverse (DrawnAt), so that a flame stands where its cell is seen.
public static class CellWarp
{
    static float Fract(float x) => x - Mathf.Floor(x);

    static float WarpHash(float x, float y)
    {
        x = Fract(x * 0.1031f);
        y = Fract(y * 0.1030f);
        float d = x * (y + 33.33f) + y * (x + 33.33f);
        x += d;
        y += d;
        return Fract((x + y) * y);
    }

    static float WarpNoise(float x, float y)
    {
        float ix = Mathf.Floor(x), iy = Mathf.Floor(y), fx = x - ix, fy = y - iy;
        float ux = fx * fx * (3f - 2f * fx), uy = fy * fy * (3f - 2f * fy);
        return Mathf.Lerp(Mathf.Lerp(WarpHash(ix, iy), WarpHash(ix + 1f, iy), ux), Mathf.Lerp(WarpHash(ix, iy + 1f), WarpHash(ix + 1f, iy + 1f), ux), uy);
    }

    public static Vector2 GroundWarp(Vector2 p) =>
        new Vector2(WarpNoise(p.x * 0.085f + 5.3f, p.y * 0.085f + 5.3f) - 0.5f, WarpNoise(p.x * 0.085f + 31.7f, p.y * 0.085f + 31.7f) - 0.5f) * 7f
        + new Vector2(WarpNoise(p.x * 0.31f, p.y * 0.31f) - 0.5f, WarpNoise(p.x * 0.31f + 17.3f, p.y * 0.31f + 17.3f) - 0.5f) * 2.2f
        + new Vector2(WarpNoise(p.x * 1.7f + 4.1f, p.y * 1.7f + 4.1f) - 0.5f, WarpNoise(p.x * 1.7f - 9.2f, p.y * 1.7f - 9.2f) - 0.5f) * 0.7f;

    public static Vector2 DrawnAt(Vector2 cell)
    {
        var at = cell;
        for (int k = 0; k < 5; k++) at += (cell - GroundWarp(at) - at) * 0.7f;
        return at;
    }
}
