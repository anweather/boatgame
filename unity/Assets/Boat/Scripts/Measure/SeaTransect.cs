using System.Globalization;
using UnityEngine;

// The sea along a line down the wind through a place, in numbers: how high, how long, how steep, how much of it breaks (the scripted run's SEA lines).
public static class SeaTransect
{
    public const float Long = 600f, Step = 2f, BreakingSlope = 0.45f;

    public static string Said(ISea sea, Vector3 middle)
    {
        var h = Heights(sea, middle);
        float mean = 0f, lo = float.MaxValue, hi = float.MinValue, steepest = 0f;
        foreach (float one in h) mean += one;
        mean /= h.Length;
        int breaking = 0, crossings = 0;
        for (int i = 0; i < h.Length; i++)
        {
            lo = Mathf.Min(lo, h[i]);
            hi = Mathf.Max(hi, h[i]);
            if (i == 0) continue;
            float slope = Mathf.Abs(h[i] - h[i - 1]) / Step;
            steepest = Mathf.Max(steepest, slope);
            if (slope > BreakingSlope) breaking++;
            if ((h[i] - mean) * (h[i - 1] - mean) < 0f) crossings++;
        }
        float length = crossings > 0 ? 2f * Long / crossings : 2f * Long, height = Mathf.Max(hi - lo, 0.01f);
        return string.Format(CultureInfo.InvariantCulture, "height {0:0.00} m, length {1:0} m, steepness 1 in {2:0}, steepest slope {3:0.00}, breaking {4:0}% of the line", height, length, length / height, steepest, breaking * 100f / (h.Length - 1));
    }

    static float[] Heights(ISea sea, Vector3 middle)
    {
        var w = sea.WindAt(middle);
        var along = new Vector3(w.x, 0f, w.z);
        along = along.sqrMagnitude < 0.01f ? Vector3.forward : along.normalized;
        var h = new float[(int)(Long / Step) + 1];
        for (int i = 0; i < h.Length; i++) h[i] = sea.HeightAt(middle + along * (i * Step - Long * 0.5f));
        return h;
    }
}
