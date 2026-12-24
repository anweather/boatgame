using UnityEngine;

// Where a great city's market hall stands (C71): the plan's middle where the ground under it is level enough, else the levelest ground within the market's radius, clear of the plan's buildings and the sea.
public static class CityMarketPlace
{
    public const float MarketStep = 3f, MarketSample = 3f, MarketLevelEnough = 1.5f, MarketFallPerMetre = 0.05f, MarketOverSea = 0.5f;

    public static Vector2 MarketPlace(CityPlan plan, float wide, float deep, System.Func<Vector2, float> ground, out float fall, out float fallAtPlan)
    {
        fallAtPlan = Fall(plan, plan.market, wide, deep, ground, out bool fits);
        fall = fallAtPlan;
        if (fallAtPlan <= MarketLevelEnough) return plan.market;
        var best = plan.market;
        float score = fits ? fallAtPlan : float.MaxValue;
        for (float ox = -plan.marketRadius; ox <= plan.marketRadius; ox += MarketStep)
            for (float oz = -plan.marketRadius; oz <= plan.marketRadius; oz += MarketStep)
            {
                var off = new Vector2(ox, oz);
                if (off.magnitude > plan.marketRadius) continue;
                var mid = plan.market + off;
                float f = Fall(plan, mid, wide, deep, ground, out bool ok);
                if (!ok) continue;
                float sc = f + off.magnitude * MarketFallPerMetre;
                if (sc >= score) continue;
                score = sc;
                best = mid;
                fall = f;
            }
        return best;
    }

    static float Fall(CityPlan plan, Vector2 mid, float wide, float deep, System.Func<Vector2, float> ground, out bool fits)
    {
        var front = plan.quay - mid;
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        float lo = float.MaxValue, hi = float.MinValue;
        fits = true;
        for (float x = -wide * 0.5f; x <= wide * 0.5f + 1e-3f; x += MarketSample)
            for (float z = -deep * 0.5f; z <= deep * 0.5f + 1e-3f; z += MarketSample)
            {
                float g = ground(mid + side * x + front * z);
                if (g < CityPlans.Freeboard + MarketOverSea) fits = false;
                lo = Mathf.Min(lo, g);
                hi = Mathf.Max(hi, g);
            }
        float reach = Mathf.Sqrt(wide * wide + deep * deep) * 0.5f + CityBlocks.MarketClear;
        foreach (var q in plan.plots)
            if (CityBlocks.Drawn(q) && (q.at - mid).magnitude < reach + Mathf.Max(q.width, q.depth) * 0.5f) fits = false;
        return hi - lo;
    }
}
