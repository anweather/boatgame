// Clefts and pockets of broken rock choked with fallen stone (brief 601): how high loose stone lies in each, told on a grid of a metre and handed to BrokenCliffs as a heap. Where one would drop in and not get out again by stepping and jumping (HollowsChoked finds them, under overhangs too) it lies against the lowest lip, high enough to step out over, and falls away from it no steeper than feet go.
using System.Collections.Generic;
using UnityEngine;

public sealed class ChokedPockets
{
    public const float Every = 1f, None = -1e6f;

    public readonly int[] at;
    public readonly float[] high;
    readonly Dictionary<long, float> all = new();

    public ChokedPockets(int[] at, float[] high)
    {
        (this.at, this.high) = (at, high);
        for (int k = 0; k < high.Length; k++) all[Key(at[2 * k], at[2 * k + 1])] = high[k];
    }

    static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

    public float At(float x, float z)
    {
        int i = Mathf.FloorToInt(x / Every), j = Mathf.FloorToInt(z / Every);
        if (!all.TryGetValue(Key(i, j), out float p) || !all.TryGetValue(Key(i + 1, j), out float q) || !all.TryGetValue(Key(i, j + 1), out float r) || !all.TryGetValue(Key(i + 1, j + 1), out float s)) return None;
        float a = x / Every - i, b = z / Every - j;
        return Mathf.Lerp(Mathf.Lerp(p, q, a), Mathf.Lerp(r, s, a), b);
    }
}
