using System.Collections.Generic;
using UnityEngine;

// The shipwrights' homes by the yard (C81): rows along the streets nearest it, a lane across its head where there is none, and the nearest houses kept for them.
public static class CityYardHomes
{
    public const int YardHomes = 12;
    public const float YardRowReach = 60f, YardRowAlong = 50f, YardLaneStep = 4f, YardNearest = 150f, YardLaneLowest = 2.5f;

    static float AlongTo(Way way, Vector2 p, out float off)
    {
        float walked = 0f, at = 0f;
        off = float.PositiveInfinity;
        for (int k = 1; k < way.points.Count; k++)
        {
            var a = new Vector2(way.points[k - 1].x, way.points[k - 1].z);
            var ab = new Vector2(way.points[k].x, way.points[k].z) - a;
            float len = ab.magnitude;
            if (len < 1e-3f) continue;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / (len * len));
            float d = (a + ab * t - p).magnitude;
            if (d < off)
            {
                off = d;
                at = walked + t * len;
            }
            walked += len;
        }
        return at;
    }

    internal static int YardRow(CityWork w, BuildingType house, float frontage, float depth, float reach = YardRowReach)
    {
        var plan = w.plan;
        var yard = plan.shipyard;
        int had0 = plan.plots.FindAll(p => p.byYard && p.type == house).Count;
        if (yard == null || had0 >= YardHomes) return 0;
        var near = new List<(CityStreet s, float t, float off)>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || !w.serves(s)) continue;
            float t = AlongTo(s.way, yard.at, out float off);
            if (off <= reach) near.Add((s, t, off));
        }
        near.Sort((a, b) => a.off.CompareTo(b.off));
        var had = new HashSet<CityPlot>(plan.plots);
        int laid = 0;
        foreach (var (s, t, _) in near)
            foreach (int side in new[] { 1, -1 })
                if (had0 + laid < YardHomes) laid += w.FrontAlong(s, side, _ => house, frontage, depth, YardHomes - had0 - laid, Mathf.Max(0f, t - YardRowAlong), t + YardRowAlong);
        if (laid == 0 && reach > YardRowReach && !w.afloat)
        {
            var lane = YardLane(w, yard);
            foreach (var s in lane)
            {
                float t = AlongTo(s.way, CityYard.Head(yard), out _);
                foreach (int side in new[] { 1, -1 })
                    if (had0 + laid < YardHomes) laid += w.FrontAlong(s, side, _ => house, frontage, depth, YardHomes - had0 - laid, Mathf.Max(0f, t - YardRowAlong), t + YardRowAlong);
            }
            if (laid == 0)
                foreach (var s in lane) w.Take(s);
            else if (lane.Count > 0)
            {
                float metres = 0f;
                foreach (var x in lane) metres += x.Length;
                plan.gave.Add($"a lane of {metres:0} m across the head of the {yard.type.name} for its homes");
            }
        }
        foreach (var p in plan.plots)
            if (!had.Contains(p) && p.type == house) p.byYard = true;
        if (laid > 0) plan.gave.Add($"{laid} houses by the {yard.type.name} for its shipwrights{(reach > YardRowReach ? $" within {reach:0} m" : "")}");
        return laid;
    }

    internal static void NearestToTheYard(CityWork w, BuildingType house)
    {
        var plan = w.plan;
        if (plan.shipyard == null) return;
        var head = CityYard.Head(plan.shipyard);
        var homes = plan.plots.FindAll(p => p.type == house && !p.byYard && (p.at - head).magnitude <= YardNearest);
        int have = plan.plots.FindAll(p => p.byYard && p.type == house).Count, took = 0;
        homes.Sort((a, b) => (a.at - head).sqrMagnitude.CompareTo((b.at - head).sqrMagnitude));
        for (int k = 0; k < homes.Count && have + took < YardHomes; k++, took++) homes[k].byYard = true;
        if (took > 0) plan.gave.Add($"{took} houses within {YardNearest:0} m of the {plan.shipyard.type.name}'s head kept for its shipwrights");
    }

    static List<CityStreet> YardLane(CityWork w, CityPlot yard)
    {
        var along = CityLines.Perp(yard.front);
        var mid = CityYard.Head(yard) + yard.front * (w.Rules.laneHalf + CityWork.StreetClearOf + CityPlans.PlotGap);
        var line = new List<Vector2>();
        for (float t = -YardRowAlong; t <= YardRowAlong + 0.01f; t += YardLaneStep) line.Add(mid + along * t);
        return w.Street(line, CityStreetKind.Lane, RoadRank.Lane, null, p => w.H(p) >= YardLaneLowest);
    }
}
