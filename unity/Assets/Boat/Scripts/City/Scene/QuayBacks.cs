using System.Collections.Generic;
using UnityEngine;

// The floor behind a stone quay (#1794): for each piece of it how far inland low ground lies before the wall behind, and the piece laid over it, meeting its neighbours where the quay turns
public static class QuayBacks
{
    const float BackMost = 13.5f, BackStep = 0.5f, BackLevel = 0.3f, BackIn = 1f;

    static float Back(CityEdge e, int k, System.Func<Vector2, float> ground)
    {
        var from = (e.line[k] + e.line[k - 1]) * 0.5f + Inland(e, k) * (e.half + CityShore.FillPad);
        for (float d = 0f; d <= BackMost; d += BackStep)
            if (ground(from + Inland(e, k) * d) >= e.top - BackLevel) return d;
        return -1f;
    }

    static Vector2 Inland(CityEdge e, int k)
    {
        var along = e.line[k] - e.line[k - 1];
        var inland = new Vector2(along.y, -along.x).normalized;
        return Vector2.Dot(inland, e.line[k] - e.edge[k]) < 0f ? -inland : inland;
    }

    static float Reached(float[] deep, int k, int step)
    {
        do k += step;
        while (k > 0 && k < deep.Length && deep[k] < 0f);
        return k > 0 && k < deep.Length ? deep[k] : 0f;
    }

    public static List<(Vector2 a, Vector2 b, float half, int k)> Of(CityEdge e, System.Func<Vector2, float> ground)
    {
        var laid = new List<(Vector2, Vector2, float, int)>();
        if (e.edge.Count != e.line.Count) return laid;
        int n = e.line.Count;
        var deep = new float[n];
        for (int k = 1; k < n; k++) deep[k] = Back(e, k, ground);
        for (int k = 1; k < n; k++)
        {
            float d = deep[k] >= 0f ? deep[k] : Mathf.Max(Reached(deep, k, -1), Reached(deep, k, 1));
            if (d <= 0f) continue;
            var on = (e.line[k] - e.line[k - 1]).normalized;
            float Past(int other) => 0.1f + (d + e.half + CityShore.FillPad) * Mathf.Tan(Mathf.Min(60f, Vector2.Angle(on, e.line[other] - e.line[other - 1])) * 0.5f * Mathf.Deg2Rad);
            var shift = Inland(e, k) * (e.half + CityShore.FillPad - BackIn * 0.5f + d * 0.5f);
            laid.Add((e.line[k - 1] - on * (k > 1 ? Past(k - 1) : 0f) + shift, e.line[k] + on * (k + 1 < n ? Past(k + 1) : 0f) + shift, (d + BackIn) * 0.5f, k));
        }
        return laid;
    }
}
