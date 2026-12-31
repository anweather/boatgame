using System;
using System.Collections.Generic;
using UnityEngine;

// An island file's ground with other heights and looks on the same cells (#1770, WornValley): its sea, and so how far inland each place is, stays the file's.
public sealed partial class IsleFileGround
{
    internal byte[] Looks => looks;

    public bool Worn { get; private set; }

    public float[] Metres()
    {
        var metres = new float[heights.Length];
        for (int k = 0; k < metres.Length; k++) metres[k] = heights[k] * unit;
        return metres;
    }

    public const float FinelyFrom = 1.1f;
    public const int FinelyEvery = 4;

    public List<FineArea> Scarps(Vector2 centre, float step)
    {
        var areas = new List<FineArea>();
        int n = Mathf.FloorToInt(w * cell / step);
        float half = w * cell * 0.5f;
        for (int j = 1; j < n - 1; j++)
            for (int i = 1; i < n - 1; i++)
            {
                var at = new Vector2((i + 0.5f) * step - half, (j + 0.5f) * step - half);
                float x = HeightAt(at + new Vector2(step, 0f)) - HeightAt(at - new Vector2(step, 0f)), y = HeightAt(at + new Vector2(0f, step)) - HeightAt(at - new Vector2(0f, step));
                if (x * x + y * y > 4f * step * step * FinelyFrom * FinelyFrom && ValleyRiver.Away(at, true) > 40f && ValleyRiver.Away(at) > 14f) areas.Add(new FineArea(centre + at, step, step, 0f, true, FinelyEvery, true));
            }
        return areas;
    }

    public string rockFile;
    public ValleyRock rock;

    public static IsleFileGround WornUnder(IMadeGround made) => (made is RiverGround river ? river.before : made) is IsleFileGround { Worn: true } worn ? worn : null;

    public int Units(int k) => heights[k];

    public IsleFileGround Raised(Func<int, short> by, Func<int, int> cell, int many, byte[] looked)
    {
        var to = (short[])heights.Clone();
        for (int k = 0; k < many; k++) to[cell(k)] += by(k);
        int most = int.MinValue, least = int.MaxValue;
        foreach (short high in to) (most, least) = (Math.Max(most, high), Math.Min(least, high));
        return new IsleFileGround(w, h, this.cell, unit, most, least, to, looked, palette) { inland = Inland(), Worn = true };
    }

    public IsleFileGround Reshaped(float[] metres, bool[] moved, byte[] looked)
    {
        var to = (short[])heights.Clone();
        int most = int.MinValue, least = int.MaxValue;
        for (int k = 0; k < to.Length; k++)
        {
            if (moved[k]) to[k] = (short)Mathf.Clamp(Mathf.RoundToInt(metres[k] / unit), short.MinValue, short.MaxValue);
            most = Math.Max(most, to[k]);
            least = Math.Min(least, to[k]);
        }
        return new IsleFileGround(w, h, cell, unit, most, least, to, looked, palette) { inland = Inland(), Worn = true };
    }
}
