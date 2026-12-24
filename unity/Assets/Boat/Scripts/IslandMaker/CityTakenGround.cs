using System.Collections.Generic;
using UnityEngine;

// The ground a city's plots and places take, by cells (C84), so that whether a place is within so far of any of them is quickly told.
internal sealed class CityTakenGround
{
    const float BucketSize = 16f;

    readonly Dictionary<(int, int), List<(Vector2 at, Vector2 front, float w, float d)>> cells = new();

    public CityTakenGround(CityPlan plan)
    {
        foreach (var p in plan.plots) Add(p.at, p.front, p.width, p.depth);
        foreach (var p in plan.open) Add(p.at, p.front, p.width, p.depth);
        foreach (var a in plan.areas)
            if (a.width > 0f && a.depth > 0f) Add(a.at, a.front, a.width, a.depth);
    }

    void Add(Vector2 at, Vector2 front, float w, float d)
    {
        float r = 0.5f * Mathf.Sqrt(w * w + d * d);
        for (int i = Mathf.FloorToInt((at.x - r) / BucketSize); i <= Mathf.FloorToInt((at.x + r) / BucketSize); i++)
            for (int j = Mathf.FloorToInt((at.y - r) / BucketSize); j <= Mathf.FloorToInt((at.y + r) / BucketSize); j++)
            {
                if (!cells.TryGetValue((i, j), out var l)) cells[(i, j)] = l = new();
                l.Add((at, front, w, d));
            }
    }

    public bool Hits(Vector2 p, float pad)
    {
        int i0 = Mathf.FloorToInt((p.x - pad) / BucketSize), i1 = Mathf.FloorToInt((p.x + pad) / BucketSize);
        int j0 = Mathf.FloorToInt((p.y - pad) / BucketSize), j1 = Mathf.FloorToInt((p.y + pad) / BucketSize);
        for (int i = i0; i <= i1; i++)
            for (int j = j0; j <= j1; j++)
            {
                if (!cells.TryGetValue((i, j), out var l)) continue;
                foreach (var (at, front, w, d) in l)
                {
                    var o = p - at;
                    var side = new Vector2(front.y, -front.x);
                    if (Mathf.Abs(Vector2.Dot(o, side)) <= w * 0.5f + pad && Mathf.Abs(Vector2.Dot(o, front)) <= d * 0.5f + pad) return true;
                }
            }
        return false;
    }
}
