using System.Collections.Generic;
using UnityEngine;

// The valley's fishing quarter (FishingQuarter's plan) as the test grounds draw it (C145, C162): its plan laid on the valley's ground once, its pads cut, its houses and plinths built, its road, its front gardens' paths and its hill ways worn into the ground, a way as wide and as bare as the doors it carries make it; key valley-quarter.
public static class FishingQuarterDrawn
{
    public static WorkedGround Make()
    {
        var ground = new RiverValleyGround();
        return new(FishingQuarter.Key, ground, g => TestGroundVillages.Quarter.pads, Worn, (g, h) => QuarterPieces.Built(TestGroundVillages.Quarter, h), g => QuarterPieces.Trees(TestGroundVillages.Quarter, g.Height), g => FishingQuarter.Footings(TestGroundVillages.Quarter), h => Plinths(TestGroundVillages.Quarter, h), g => FishingQuarter.Floors(TestGroundVillages.Quarter), () => VillageGround.Ways(FishingQuarter.Key), () => FishingQuarter.Climbs(TestGroundVillages.Quarter));
    }

    static TestGroundScatter Plinths(QuarterPlan plan, System.Func<float, float, float> height)
    {
        var s = new TestGroundScatter();
        CottageDress.Plinths(s, plan.houses, height);
        return s;
    }

    const float WornCell = 0.25f, WornReach = 3f;
    public const float LaneWear = 0.9f, LaneTrod = 0.5f;
    static float[] wornNear, wornWear;
    static Vector2 wornFrom;
    static int wornWide, wornDeep;

    public static float Worn(float x, float z)
    {
        var plan = TestGroundVillages.QuarterIfLaid;
        if (plan == null) return 0f;
        if (wornNear == null) WearIn(plan);
        int i = Mathf.FloorToInt((x - wornFrom.x) / WornCell), j = Mathf.FloorToInt((z - wornFrom.y) / WornCell);
        if (i < 0 || j < 0 || i >= wornWide || j >= wornDeep) return 0f;
        float lane = wornNear[j * wornWide + i];
        float road = wornNear[wornWide * wornDeep + j * wornWide + i];
        float trodden = 1f - Mathf.Clamp01((lane - LaneTrod - 0.35f * TestGround.Noise(x / 2f, z / 2f, 491)) / 0.7f);
        float bank = road > WornReach - 0.01f ? 0f : (1f - Mathf.Clamp01((road + 0.3f - 0.7f * TestGround.Noise(x / 2.5f, z / 2.5f, 493)) / 1.4f)) * 0.95f;
        return Mathf.Max(trodden * wornWear[j * wornWide + i], bank);
    }

    static void WearIn(QuarterPlan plan)
    {
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in plan.road) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
        foreach (var line in plan.lanes) foreach (var p in line) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
        foreach (var way in plan.hill) foreach (var p in way.line) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
        lo -= Vector2.one * (WornReach + FishingQuarter.RoadWide);
        hi += Vector2.one * (WornReach + FishingQuarter.RoadWide);
        wornFrom = lo;
        wornWide = Mathf.CeilToInt((hi.x - lo.x) / WornCell);
        wornDeep = Mathf.CeilToInt((hi.y - lo.y) / WornCell);
        var near = new float[wornWide * wornDeep * 2];
        for (int k = 0; k < near.Length; k++) near[k] = WornReach;
        var wears = new float[wornWide * wornDeep];
        void Stamp(Vector2 a, Vector2 b, int layer, float less, float wear)
        {
            int i0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, b.x) - WornReach - less - lo.x) / WornCell));
            int i1 = Mathf.Min(wornWide - 1, Mathf.CeilToInt((Mathf.Max(a.x, b.x) + WornReach + less - lo.x) / WornCell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.y, b.y) - WornReach - less - lo.y) / WornCell));
            int j1 = Mathf.Min(wornDeep - 1, Mathf.CeilToInt((Mathf.Max(a.y, b.y) + WornReach + less - lo.y) / WornCell));
            var ab = b - a;
            float ll = Mathf.Max(ab.sqrMagnitude, 1e-4f);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    var p = lo + new Vector2((i + 0.5f) * WornCell, (j + 0.5f) * WornCell);
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ll);
                    float d = Vector2.Distance(p, a + ab * t) - less;
                    int k = layer * wornWide * wornDeep + j * wornWide + i;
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
        wornNear = near;
        wornWear = wears;
    }
}
