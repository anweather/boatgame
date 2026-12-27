using System.Collections.Generic;
using UnityEngine;

// What a plot may not do where a city stands finished (C30): lie across a street, on a cliff, off the building line, over a thing or a sign, on a square, or give its street too many of one form.
public static class CityPlotRules
{
    internal static bool OnTheArea(CityArea a, CityPlot q)
    {
        foreach (var c in q.Points(CityPlans.Cell))
        {
            var d = c - a.at;
            if (a.radius > 0f ? d.magnitude <= a.radius : Mathf.Abs(Vector2.Dot(d, new Vector2(a.front.y, -a.front.x))) <= a.width * 0.5f && Mathf.Abs(Vector2.Dot(d, a.front)) <= a.depth * 0.5f) return true;
        }
        return false;
    }

    public static float FrontOff(CityPlan plan, CityPlot p)
    {
        var face = Face(p);
        float best = float.MaxValue;
        foreach (var s in plan.streets)
            if (s.kind != CityStreetKind.Bridge && s.way.Near(face)) best = Mathf.Min(best, s.way.Nearest(face, out _) - s.way.halfWidth);
        foreach (var (at, r) in CitySquares.Discs(plan)) best = Mathf.Min(best, (face - at).magnitude - r);
        return best;
    }

    public static Vector2 Face(CityPlot p) => p.Building + p.front * (p.BuildingDepth * 0.5f);

    internal static bool OnTheLine(CityPlan plan, CityPlot q) => !plan.Rules.FrontsAtTheLine || FrontOff(plan, q) <= plan.Rules.buildingLine;

    public static bool OffTheLine(CityPlan plan, CityPlot p) => CityPlans.Home(p) && FrontOff(plan, p) > plan.Rules.buildingLine;

    public static bool Across(CityPlan plan, CityPlot p)
    {
        foreach (var q in p.Points(CityPlans.Cell))
            foreach (var s in plan.streets)
                if (s.kind != CityStreetKind.Bridge && s.way.Near(q) && s.way.Nearest(q, out _) <= s.way.halfWidth - CityPlans.Cell) return true;
        return false;
    }

    internal static bool FormsKept(CityPlan plan, CityPlot q)
    {
        if (q.form < 0 || q.type.forms == null) return true;
        var street = plan.plots.FindAll(x => x.street == q.street && x.type == q.type && x.form >= 0);
        if (street.FindAll(x => x.form == q.form).Count + 1 > HouseForms.MostOfOne(street.Count + 1)) return false;
        return !plan.plots.Exists(x => x.type.forms == q.type.forms && x.form == q.form && x.mirrored == q.mirrored && HouseForms.SideBySide(q, x));
    }

    internal static bool Within(CityPlot p, Vector2 at)
    {
        var d = at - p.at;
        return Mathf.Abs(Vector2.Dot(d, p.Side)) <= p.width * 0.5f && Mathf.Abs(Vector2.Dot(d, p.front)) <= p.depth * 0.5f;
    }

    internal static bool AtItsDoor(CityPlot q, Vector2 at)
    {
        if (!CityClear.Drawn(q)) return false;
        var front = q.front.sqrMagnitude > 1e-6f ? q.front.normalized : Vector2.up;
        return CityClear.InADoorway(at, q.Building + front * (q.BuildingDepth * 0.5f), front);
    }

    const float LevelUnder = 0.3f;

    internal static bool OffItsGround(IslandShape shape, CityPlot p)
    {
        if (!OnACliff(shape, p)) return false;
        if (shape.beds.Count == 0) return true;
        float lowest = float.MaxValue, highest = float.MinValue;
        foreach (var q in p.Points(CityPlans.Cell, true))
        {
            float h = shape.Height(q);
            (lowest, highest) = (Mathf.Min(lowest, h), Mathf.Max(highest, h));
        }
        return highest - lowest > LevelUnder;
    }

    internal static bool OnACliff(IslandShape shape, CityPlot p)
    {
        foreach (var q in p.Points(CityPlans.Cell * 2f, true))
            if (shape.OnACliff(q)) return true;
        return false;
    }

    public static bool StandsClear(CityWork w, CityPlot q)
    {
        var plan = w.plan;
        if (OnACliff(w.shape, q) || Across(plan, q) || !CityFronting.Fronts(plan, q) || (q.at - plan.market).magnitude > CityLayouts.MarketWalk) return false;
        if (plan.wall != null && plan.wall.Stands && (CityWallOutside.Crowds(plan.wall, q) || !plan.wall.Inside(q.at))) return false;
        if (!plan.streets.Exists(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.Nearest(q.at, out _) <= CityLayouts.MajorWalk)) return false;
        if (CityYard.OverWater(w.shape, plan, q)) return false;
        return !plan.furniture.Exists(t => Within(q, t.at) || AtItsDoor(q, t.at)) && !plan.signs.Exists(t => Within(q, t.at)) && !plan.areas.Exists(a => !plan.caps.Contains(a.at) && OnTheArea(a, q));
    }
}
