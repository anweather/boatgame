// A slow, smooth sum of a place kept on a grid a metre and a half wide round one square of the ring (#1660), each corner asked once when first needed and read between; the grid stands on the world's own metres, so two squares read the same numbers.
using System;
using UnityEngine;

public sealed class HeldSum
{
    const float Cell = 1.5f;
    const int Side = 108, Tall = 246;

    readonly Func<Vector3, float> sum;
    readonly Vector3 corner;
    readonly float[] held = new float[Side * Side * Tall];

    public HeldSum(Func<Vector3, float> sum, Vector3 corner)
    {
        this.sum = sum;
        this.corner = corner;
        Array.Fill(held, float.NaN);
    }

    float Corner(int at, int i, int j, int k)
    {
        float had = held[at];
        return float.IsNaN(had) ? held[at] = sum(corner + new Vector3(i, j, k) * Cell) : had;
    }

    public float At(Vector3 p)
    {
        float x = (p.x - corner.x) / Cell, y = (p.y - corner.y) / Cell, z = (p.z - corner.z) / Cell;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y), k = Mathf.FloorToInt(z), at = (k * Tall + j) * Side + i;
        if (i < 0 || j < 0 || k < 0 || i > Side - 2 || j > Tall - 2 || k > Side - 2) return sum(p);
        x -= i;
        y -= j;
        z -= k;
        float Line(int b, int c) => Mathf.Lerp(Corner(at + (c * Tall + b) * Side, i, j + b, k + c), Corner(at + (c * Tall + b) * Side + 1, i + 1, j + b, k + c), x);
        return Mathf.Lerp(Mathf.Lerp(Line(0, 0), Line(1, 0), y), Mathf.Lerp(Line(0, 1), Line(1, 1), y), z);
    }
}
