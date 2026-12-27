using UnityEngine;

// Where a great city's market hall stands (C71): the plan's middle where the ground under it is level enough, else the levelest ground within the market's radius, clear of the plan's buildings and the sea; where a street runs through it on a bank and the city asks for it (#1785), the nearest free ground beside that street.
public static class CityMarketPlace
{
    public const float MarketStep = 3f, MarketSample = 3f, MarketLevelEnough = 1.5f, MarketFallPerMetre = 0.05f, MarketOverSea = 0.5f, BankLeast = 0.45f, OffStep = 4f, OffReach = 60f, OffFall = 2.5f;
    public const int OffWays = 24;

    public static Vector2 MarketPlace(CityPlan plan, float wide, float deep, System.Func<Vector2, float> ground, out float fall, out float fallAtPlan, bool offStreets = false)
    {
        fallAtPlan = Fall(plan, plan.market, wide, deep, ground, out bool fits);
        fall = fallAtPlan;
        if (offStreets && Banked(plan, plan.market, wide, deep, ground)) return OffStreets(plan, wide, deep, ground, ref fall);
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

    static bool Banked(CityPlan plan, Vector2 mid, float wide, float deep, System.Func<Vector2, float> ground)
    {
        var front = plan.quay - mid;
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        float high = ground(mid);
        bool Under(Vector3 p, float half)
        {
            var off = new Vector2(p.x, p.z) - mid;
            return Mathf.Abs(p.y - high) > BankLeast && Mathf.Abs(Vector2.Dot(off, side)) < wide * 0.5f + half && Mathf.Abs(Vector2.Dot(off, front)) < deep * 0.5f + half;
        }
        return plan.streets.Exists(s => Crosses(s.way, p => Under(p, s.way.halfWidth)));
    }

    static bool Crosses(Way way, System.Func<Vector3, bool> under)
    {
        for (int i = 1; i < way.points.Count; i++)
        {
            Vector3 a = way.points[i - 1], b = way.points[i];
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude));
            for (int k = 0; k <= n; k++)
                if (under(Vector3.Lerp(a, b, k / (float)n))) return true;
        }
        return false;
    }

    static Vector2 OffStreets(CityPlan plan, float wide, float deep, System.Func<Vector2, float> ground, ref float fall)
    {
        for (float reach = OffStep; reach <= Mathf.Max(plan.marketRadius, OffReach); reach += OffStep)
        {
            var best = (score: float.MaxValue, at: plan.market);
            for (int k = 0; k < OffWays; k++)
            {
                float a = Mathf.PI * 2f * k / OffWays;
                var mid = plan.market + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * reach;
                float f = Fall(plan, mid, wide, deep, ground, out bool ok);
                if (ok && f < best.score && !Banked(plan, mid, wide, deep, ground)) best = (f, mid);
            }
            if (best.score > OffFall) continue;
            fall = best.score;
            return best.at;
        }
        return plan.market;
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
