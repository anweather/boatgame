using System.Collections.Generic;
using UnityEngine;

// Which of a city's trades stands where (C30): what needs the water on the water, what smokes downwind of the homes or by the theme's own twist, the miller on the summit and a second across the middle from it, the stores between the quay and the market, sacred ground apart; and what each theme cannot do without, found a place or said to be absent.
public static class CityTrades
{
    public const float SacredApart = 25f;
    public const int YardTries = 5;
    public const float PontoonOff = 2f;

    static Vector2 Downwind(CityWork w, bool shore)
    {
        var plan = w.plan;
        Vector2 best = plan.market;
        float most = float.MaxValue;
        for (float y = -plan.radius; y <= plan.radius; y += 15f)
            for (float x = -plan.radius; x <= plan.radius; x += 15f)
            {
                var p = plan.centre + new Vector2(x, y);
                if (!w.Inside(p) || !w.Land(p, CityPlans.PlotLowest + 0.5f)) continue;
                float score = w.theme.zoneBy == ZoneBy.Height ? w.H(p) + (p - plan.quay).magnitude * 0.01f : Vector2.Dot(p - plan.centre, plan.wind);
                if (shore && w.shape.Height(p + (p - plan.centre).normalized * 30f) > 0f) score += 1000f;
                if (score < most)
                {
                    most = score;
                    best = p;
                }
            }
        return best;
    }

    public const float MillFromGreat = 150f;

    static Vector2 Summit(CityWork w, float within, Vector2? across = null, Vector2? great = null)
    {
        var plan = w.plan;
        Vector2 best = plan.centre;
        float most = float.MinValue;
        for (float y = -within; y <= within; y += 20f)
            for (float x = -within; x <= within; x += 20f)
            {
                var p = plan.centre + new Vector2(x, y);
                if (w.State(p) != CityWork.Free) continue;
                if (across is { } a && (Vector2.Dot(p - plan.centre, a - plan.centre) >= 0f || (p - plan.centre).magnitude > plan.radius)) continue;
                if (great is { } g && (p - g).magnitude < MillFromGreat) continue;
                float h = w.shape.Natural(p);
                if (h > most)
                {
                    most = h;
                    best = p;
                }
            }
        return best;
    }

    static CityPlot Place(CityWork w, BuildingType type, Vector2 target, System.Func<CityPlot, bool> ok = null, Vector2? facing = null, float within = 160f)
    {
        return w.PlaceNear(type, target, facing, within, ok);
    }

    internal static void Waterfront(CityWork w)
    {
        var plan = w.plan;
        var theme = w.theme;
        var along = CityLines.Perp(plan.seaward);
        var shoreA = plan.quay + along * 45f;
        var shoreB = plan.quay - along * 45f;
        var smokyAt = Downwind(w, false);
        var downShore = w.afloat ? smokyAt : Downwind(w, true);
        if (w.afloat)
        {
            shoreA = plan.market + plan.seaward * plan.radius * 0.8f;
            shoreB = smokyAt;
        }
        if (theme.shipyard && theme.Of(BuildingRole.Shipyard).floating) plan.shipyard = Pontoon(w, theme.Of(BuildingRole.Shipyard));
        else if (theme.shipyard)
        {
            var yard = theme.Of(BuildingRole.Shipyard);
            plan.shipyard = Place(w, yard, shoreA, p => CitySpots.YardFits(w, p), -plan.seaward, 200f) ?? Place(w, yard, shoreB, p => CitySpots.YardFits(w, p), -plan.seaward, 200f);
            for (int k = 2; k <= YardTries && plan.shipyard == null; k++)
                foreach (int s in new[] { 1, -1 })
                    plan.shipyard ??= Place(w, yard, ShoreNear(w, plan.quay + along * (s * k * 60f)), p => CitySpots.YardFits(w, p), along, 60f);
            if (plan.shipyard == null && !w.afloat)
            {
                var reach = w.reach;
                w.reach = null;
                plan.shipyard = CitySpots.YardOnShore(w, yard);
                w.reach = reach;
            }
            if (plan.shipyard != null) CityYard.KeepRun(w, plan.shipyard);
        }
        foreach (var b in theme.All(BuildingRole.Works))
            if (b.water) Place(w, b, b.smoky ? downShore : shoreB, p => CitySpots.TouchesWater(w, p), -plan.seaward, 220f);
        foreach (var b in theme.buildings)
            if (b.water && theme.Needed(b) && !plan.plots.Exists(p => p.type == b))
            {
                var put = CitySpots.Spot(w, b, smokyAt);
                if (put != null && b.role == BuildingRole.Shipyard)
                {
                    plan.shipyard ??= put;
                    CityYard.KeepRun(w, put);
                }
            }
    }

    static CityPlot Pontoon(CityWork w, BuildingType type)
    {
        var plan = w.plan;
        var along = plan.floatingQuay ? (plan.quayEnd - plan.quay).normalized : plan.seaward;
        var put = new CityPlot { type = type, zone = type.zone, front = -along, width = type.width, depth = type.depth, at = plan.quay + along * (type.depth * 0.5f + PontoonOff), floor = 0f };
        plan.plots.Add(put);
        return put;
    }

    static Vector2 ShoreNear(CityWork w, Vector2 at)
    {
        var toward = w.plan.seaward;
        for (float t = -150f; t <= 150f; t += 4f)
        {
            var p = at + toward * t;
            if (w.H(p) < 0f) return p - toward * 12f;
        }
        return at;
    }

    internal static void Works(CityWork w)
    {
        var plan = w.plan;
        var theme = w.theme;
        if (plan.great != null && !CityFronting.FrontsRank(plan, plan.great, RoadRank.Major))
        {
            var front = plan.great.at + plan.great.front * (plan.great.depth * 0.5f + 1.5f);
            CityRoads.Link(w, front, () => CityFronting.FrontsRank(plan, plan.great, RoadRank.Major));
        }
        var smokyAt = Downwind(w, false);
        var downShore = w.afloat ? smokyAt : Downwind(w, true);
        var store = theme.Of(BuildingRole.Store);
        for (int k = 1; k <= 2; k++) Place(w, store, Vector2.Lerp(plan.quay, plan.market, k / 3f), p => Between(plan, p.at), null, 80f);
        foreach (var b in theme.All(BuildingRole.Works))
        {
            if (b.water || b.workshop) continue;
            if (b.smoky) Place(w, b, smokyAt, null, null, 160f);
            else if (b.trade == "miller")
            {
                var first = Place(w, b, Summit(w, plan.radius * 1.5f), null, null, 60f);
                if (first != null) Place(w, b, Summit(w, plan.radius * 1.5f, first.at, plan.great?.at), null, null, 60f);
            }
            else if (b.trade == "smith") Place(w, b, downShore, p => NearWater(w, p, 80f), null, 160f);
            else if (b.trade == "weaver") Place(w, b, Vector2.Lerp(plan.market, plan.centre - plan.wind * plan.radius * 0.3f, 0.5f), null, Vector2.up, 160f);
            else Place(w, b, Vector2.Lerp(plan.market, smokyAt, 0.5f), null, null, 160f);
        }
        var sacred = theme.Of(BuildingRole.Sacred);
        var far = plan.centre + (plan.centre - plan.quay).normalized * plan.radius * 0.8f + plan.wind * plan.radius * 0.3f;
        Place(w, sacred, far, p => Apart(plan, p, SacredApart), null, 200f);
    }

    internal static void Ensure(CityWork w)
    {
        var plan = w.plan;
        var theme = w.theme;
        var smokyAt = Downwind(w, false);
        var needed = plan.plots.FindAll(x => theme.Needed(x.type) && !x.type.floating || x == plan.great);
        if (needed.Remove(plan.shipyard)) needed.Add(plan.shipyard);
        foreach (var p in needed)
            if (!CityFronting.Fronts(plan, p) && !CitySpots.Nearest(w, () => CitySpots.Served(w, p)) && p != plan.great)
            {
                if (p == plan.shipyard) plan.shipyard = null;
                w.Unplace(p);
            }
        foreach (var b in theme.buildings)
        {
            if (!theme.Needed(b) || b.floating || plan.plots.Exists(p => p.type == b)) continue;
            var put = CitySpots.Spot(w, b, smokyAt);
            if (put == null && b.role == BuildingRole.Shipyard && !w.afloat) put = CitySpots.YardOnShore(w, b) ?? CitySpots.Nearest(w, () => CitySpots.YardOnShore(w, b));
            if (put == null)
            {
                plan.absent.Add($"{b.name}: no ground in the city fits it");
                continue;
            }
            if (b.role == BuildingRole.Shipyard)
            {
                plan.shipyard ??= put;
                CityYard.KeepRun(w, put);
            }
        }
        if (!theme.shipyard && theme.yardInstead != null) plan.absent.Add("shipyard: " + theme.yardInstead);
        foreach (var (name, why) in theme.byDesign) plan.absent.Add($"{name}: {why}");
    }

    static bool Between(CityPlan plan, Vector2 p)
    {
        var qm = plan.market - plan.quay;
        float t = Vector2.Dot(p - plan.quay, qm) / Mathf.Max(qm.sqrMagnitude, 1f);
        return t > 0f && t < 1f;
    }

    static bool NearWater(CityWork w, CityPlot p, float within)
    {
        for (float a = 0f; a < 360f; a += 30f)
            for (float t = 10f; t <= within; t += 10f)
            {
                float h = w.H(p.at + IslandShape.Compass(a) * t, out bool lake);
                if (h < 0f || lake) return true;
            }
        return false;
    }

    internal static bool Apart(CityPlan plan, CityPlot p, float apart)
    {
        foreach (var o in plan.plots)
            if (o.type.zone == CityZone.Dwelling && (o.at - p.at).magnitude < apart + (o.width + p.width) * 0.5f) return false;
        return true;
    }
}
