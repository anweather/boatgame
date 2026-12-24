using System.Collections.Generic;
using UnityEngine;

// Where a great city's three fixed places stand (C30): the market when its site lies too far from the quay, the great building on the best ground in sight of the sea, and the flagship at the hulks' middle.
public static class CityGreatGround
{
    public const float GreatElsewhere = 60f;
    public const float MarketFromQuay = 100f, MarketFromQuayMost = 250f;
    public const int GreatTries = 60;
    public const float GreatHigh = 10f, SeaLook = 600f;
    public const int SeaBearings = 16, LeastSeaBearings = 2;

    internal static Vector2 Nearer(IslandShape shape, Vector2 quay, Vector2 market)
    {
        var dir = (market - quay).normalized;
        foreach (float turn in new[] { 0f, 20f, -20f, 40f, -40f, 60f, -60f })
        {
            var r = Quaternion.Euler(0f, 0f, turn) * (Vector3)dir;
            var d = new Vector2(r.x, r.y);
            for (float t = MarketFromQuayMost; t >= MarketFromQuay; t -= 4f)
            {
                var p = quay + d * t;
                float h = shape.Height(p, out _, out bool lake);
                if (h >= CityPlans.PlotLowest + 0.5f && !lake && !shape.OnACliff(p)) return p;
            }
        }
        return quay + dir * MarketFromQuayMost;
    }

    internal static Vector2 GreatGround(CityWork w, List<Vector2> lost)
    {
        var plan = w.plan;
        var shape = w.shape;
        bool Elsewhere(Vector2 p) => !lost.Exists(l => (l - p).magnitude < GreatElsewhere);
        var spots = new List<(float h, Vector2 p)>();
        for (float y = -plan.radius; y <= plan.radius; y += 25f)
            for (float x = -plan.radius; x <= plan.radius; x += 25f)
            {
                var p = plan.centre + new Vector2(x, y);
                if (!w.Inside(p, 0.85f) || (p - plan.market).magnitude < plan.marketRadius + 30f || !Elsewhere(p)) continue;
                float h = shape.Natural(p);
                if (h < CityPlans.PlotLowest + 1f) continue;
                spots.Add((h, p));
            }
        spots.Sort((a, b) => b.h.CompareTo(a.h));
        var scored = new List<(float score, Vector2 p)>();
        for (int k = 0; k < Mathf.Min(GreatTries, spots.Count); k++)
        {
            var (h, p) = spots[k];
            int sees = SeaView(shape, p, h + GreatHigh);
            if (sees < LeastSeaBearings) continue;
            scored.Add((h / Mathf.Max(shape.recipe.peak, 1f) + sees / (float)SeaBearings * 2f - (p - plan.market).magnitude / plan.radius * 0.5f, p));
        }
        scored.Sort((a, b) => b.score.CompareTo(a.score));
        var type = w.theme.Of(BuildingRole.Great);
        foreach (var (_, p) in scored)
        {
            var toward = (plan.market - p).normalized;
            foreach (var f in new[] { toward, CityLines.Perp(toward), -CityLines.Perp(toward) })
            {
                var put = w.Put(type, p, f, type.width + CityPlans.NearPad, type.depth + CityPlans.NearPad);
                if (put == null) continue;
                plan.great = put;
                return put.at + put.front * (put.depth * 0.5f + w.Rules.majorHalf + 1f);
            }
        }
        plan.great = w.PlaceNear(type, plan.market + (plan.market - plan.quay).normalized * (plan.marketRadius + 30f), null, 240f, p => Elsewhere(p.at) && SeaView(shape, p.at, p.floor + GreatHigh) >= LeastSeaBearings) ?? w.PlaceNear(type, plan.market, null, 240f, p => Elsewhere(p.at));
        return plan.great != null ? plan.great.at + plan.great.front * (plan.great.depth * 0.5f + w.Rules.majorHalf + 1f) : plan.market + (plan.market - plan.quay).normalized * plan.marketRadius * 2.5f;
    }

    public static int SeaView(IslandShape shape, Vector2 p, float eye)
    {
        int clear = 0;
        for (int b = 0; b < SeaBearings; b++)
        {
            var way = IslandShape.Compass(b * 360f / SeaBearings);
            for (float t = 20f; t <= SeaLook; t += 20f)
            {
                float h = shape.Natural(p + way * t);
                if (h > eye) break;
                if (h < 0f)
                {
                    clear++;
                    break;
                }
            }
        }
        return clear;
    }

    internal static Vector2 Flagship(CityWork w)
    {
        var plan = w.plan;
        var type = w.theme.Of(BuildingRole.Great);
        var toward = (plan.quay - plan.market).normalized;
        foreach (var f in new[] { CityLines.Perp(toward), toward })
        {
            plan.great = w.Put(type, plan.market, f, type.width + CityPlans.NearPad, type.depth + CityPlans.NearPad);
            if (plan.great != null) break;
        }
        plan.great ??= w.PlaceNear(type, plan.market, null, 120f);
        return plan.market;
    }
}
