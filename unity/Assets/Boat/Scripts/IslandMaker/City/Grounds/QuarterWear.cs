using UnityEngine;

// How worn the valley's fishing quarter is by its lanes, its hill's ways and the trodden banks of its road (FishingQuarterDrawn), stamped once on a fine grid over the quarter.
public sealed class QuarterWear
{
    const float Cell = 0.25f, WornReach = 3f;
    public const float LaneWear = 0.9f, LaneTrod = 0.5f;
    readonly float[] near, wears;
    readonly Vector2 lo;
    readonly int wide, deep;

    public QuarterWear(QuarterPlan plan)
    {
        lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in plan.road) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
        foreach (var line in plan.lanes) foreach (var p in line) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
        foreach (var way in plan.hill) foreach (var p in way.line) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
        lo -= Vector2.one * (WornReach + FishingQuarter.RoadWide);
        hi += Vector2.one * (WornReach + FishingQuarter.RoadWide);
        wide = Mathf.CeilToInt((hi.x - lo.x) / Cell);
        deep = Mathf.CeilToInt((hi.y - lo.y) / Cell);
        near = new float[wide * deep * 2];
        for (int k = 0; k < near.Length; k++) near[k] = WornReach;
        wears = new float[wide * deep];
        void Stamp(Vector2 a, Vector2 b, int layer, float less, float wear)
        {
            int i0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, b.x) - WornReach - less - lo.x) / Cell));
            int i1 = Mathf.Min(wide - 1, Mathf.CeilToInt((Mathf.Max(a.x, b.x) + WornReach + less - lo.x) / Cell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.y, b.y) - WornReach - less - lo.y) / Cell));
            int j1 = Mathf.Min(deep - 1, Mathf.CeilToInt((Mathf.Max(a.y, b.y) + WornReach + less - lo.y) / Cell));
            var ab = b - a;
            float ll = Mathf.Max(ab.sqrMagnitude, 1e-4f);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    var p = lo + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell);
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ll);
                    float d = Vector2.Distance(p, a + ab * t) - less;
                    int k = layer * wide * deep + j * wide + i;
                    if (d >= near[k]) continue;
                    near[k] = Mathf.Max(d, 0f);
                    if (layer == 0) wears[k] = wear;
                }
        }
        foreach (var line in plan.lanes)
            for (int k = 1; k < line.Length; k++) Stamp(line[k - 1], line[k], 0, 0f, LaneWear);
        foreach (var way in plan.hill)
            for (int k = 1; k < way.line.Length; k++) Stamp(way.line[k - 1], way.line[k], 0, way.Half - LaneTrod, way.Wear);
        for (int k = 1; k < plan.road.Count; k++) Stamp(plan.road[k - 1], plan.road[k], 1, FishingQuarter.RoadWide * 0.5f, 1f);
    }

    public float At(float x, float z)
    {
        int i = Mathf.FloorToInt((x - lo.x) / Cell), j = Mathf.FloorToInt((z - lo.y) / Cell);
        if (i < 0 || j < 0 || i >= wide || j >= deep) return 0f;
        float lane = near[j * wide + i];
        float road = near[wide * deep + j * wide + i];
        float trodden = 1f - Mathf.Clamp01((lane - LaneTrod - 0.35f * TestGround.Noise(x / 2f, z / 2f, 491)) / 0.7f);
        float bank = road > WornReach - 0.01f ? 0f : (1f - Mathf.Clamp01((road + 0.3f - 0.7f * TestGround.Noise(x / 2.5f, z / 2.5f, 493)) / 1.4f)) * 0.95f;
        return Mathf.Max(trodden * wears[j * wide + i], bank);
    }
}
