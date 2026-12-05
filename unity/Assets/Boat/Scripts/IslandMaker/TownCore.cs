using System.Collections.Generic;
using UnityEngine;

// A town core laid in blocks before its houses (C118, the user, 2026-12-04, "Lay blocks first"; chalk's, by its plan rules): within rowCore of the market's edge, lanes along the cross street every blockEvery (a row, its yard, the next row's yard and its row), cross lanes square to them at the blocks' ends every blockLong, none inside a block and no later street or lane inside the core but one within WorkReach of a building that is not a home (its way to the street, ByAWork); and a home lost later is built again on an open plot only while its homes and shops (Dwellings, the shopkeepers living over their shops) are short of the households wanted, so the open ground the rows leave stays open; then, once the works have their ground, rows of the city's house, side wall to side wall, along both sides of each of those lanes and each major road in the core, their fronts at the building line and as deep as half the block (Rows). A kind whose plan rules name no blocks lays none.
public static class TownCore
{
    public const float Overlap = 0.3f, SetBack = 0.5f, Closed = 4f, Slide = 1f, WorkReach = 12f;

    public static bool InPlay(CityPlan plan) => plan.theme != null && plan.Rules.Blocks;

    public static bool InCore(CityPlan plan, Vector2 p) => (p - plan.market).magnitude <= plan.marketRadius + plan.Rules.rowCore;

    public static int Lay(CityWork w)
    {
        var plan = w.plan;
        if (!InPlay(plan) || w.afloat) return 0;
        var along = w.blockAlong.sqrMagnitude > 1e-6f ? w.blockAlong.normalized : Vector2.right;
        var across = new Vector2(-along.y, along.x);
        float reach = plan.marketRadius + plan.Rules.rowCore, every = plan.Rules.blockEvery, apart = plan.Rules.blockLong;
        bool Keep(Vector2 p) => w.Inside(p) && InCore(plan, p) && (p - plan.market).magnitude > plan.marketRadius + w.Rules.majorHalf;
        var lanes = new List<CityStreet>();
        for (int k = 1; k * every < reach; k++)
            foreach (int side in new[] { 1, -1 })
            {
                float off = side * k * every, run = Mathf.Sqrt(reach * reach - off * off);
                var mid = plan.market + across * off;
                lanes.AddRange(w.Street(CityWork.Line(mid - along * run, mid + along * run), CityStreetKind.Lane, RoadRank.Lane, null, Keep));
            }
        var cross = new List<CityStreet>();
        for (int j = 1; j * apart - apart * 0.5f < reach; j++)
            foreach (int side in new[] { 1, -1 })
            {
                float at = side * (j * apart - apart * 0.5f), run = Mathf.Sqrt(Mathf.Max(0f, reach * reach - at * at));
                var mid = plan.market + along * at;
                cross.AddRange(w.Street(CityWork.Line(mid - across * run, mid + across * run), CityStreetKind.Lane, RoadRank.Lane, null, Keep));
            }
        w.blocked = p => (p - plan.market).magnitude <= reach - Closed && !ByAWork(plan, p);
        w.coreLanes.AddRange(lanes);
        w.coreLanes.AddRange(cross);
        plan.gave.Add($"the town core laid in blocks first: {lanes.Count} lanes {every:0} m apart and {cross.Count} cross lanes at their ends");
        return lanes.Count;
    }

    public static int Rows(CityWork w)
    {
        var plan = w.plan;
        if (!InPlay(plan) || w.afloat) return 0;
        var majors = plan.streets.FindAll(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.points.Count >= 2);
        var house = plan.theme.Of(BuildingRole.House);
        int laid = 0;
        foreach (var s in w.coreLanes.FindAll(plan.streets.Contains)) laid += Rows(w, s, house);
        foreach (var s in majors) laid += Rows(w, s, house);
        plan.gave.Add($"{laid} houses in rows along the core's lanes and major roads");
        return laid;
    }

    public static int Dwellings(CityPlan plan) => plan.Houses + (InPlay(plan) ? plan.Count(BuildingRole.Shop) : 0);

    public static bool ByAWork(CityPlan plan, Vector2 p)
    {
        foreach (var q in plan.plots)
            if (!q.row && !CityPlans.Home(q) && (q.at - p).magnitude <= q.width + q.depth + WorkReach) return true;
        return false;
    }

    public static List<CityPlot> RowsLast(List<CityPlot> plots)
    {
        var order = plots.FindAll(p => !p.row);
        order.AddRange(plots.FindAll(p => p.row));
        return order;
    }

    public static float DepthFor(CityPlan plan, CityStreet s) => (plan.Rules.blockEvery - plan.Rules.laneHalf - s.way.halfWidth) * 0.5f - CityPlans.StreetClear - CityPlans.PlotGap - CityPlans.PlotGap * 0.5f;

    public static int Rows(CityWork w, CityStreet s, BuildingType house)
    {
        var plan = w.plan;
        if (house == null) return 0;
        float pitch = house.width, deep = Mathf.Max(house.depth, DepthFor(plan, s));
        float front = s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap;
        int laid = 0;
        foreach (int side in new[] { 1, -1 })
            for (float t = pitch * 0.5f, step = pitch; t <= s.Length - pitch * 0.5f; t += step)
            {
                step = Slide;
                var p = At(s, t, out var dir);
                var normal = new Vector2(-dir.y, dir.x) * side;
                foreach (float back in new[] { 0f, SetBack })
                {
                    var at = p + normal * (front + back + deep * 0.5f);
                    if (!InCore(plan, at)) break;
                    var put = Put(w, house, at, -normal, pitch, deep - back);
                    if (put == null) continue;
                    put.street = s;
                    put.side = side;
                    laid++;
                    step = pitch;
                    break;
                }
            }
        return laid;
    }

    static CityPlot Put(CityWork w, BuildingType house, Vector2 at, Vector2 front, float width, float depth)
    {
        var p = new CityPlot { type = house, at = at, front = front.normalized, width = width, depth = depth, row = true };
        foreach (var q in w.plan.plots)
            if ((q.at - at).magnitude < width + depth + q.width + q.depth && Overlaps(p, q)) return null;
        return w.PutBack(p);
    }

    public static bool Overlaps(CityPlot a, CityPlot b)
    {
        foreach (var q in Inner(a))
            if (Inside(b, q)) return true;
        foreach (var q in Inner(b))
            if (Inside(a, q)) return true;
        return false;
    }

    static IEnumerable<Vector2> Inner(CityPlot p)
    {
        float hw = p.width * 0.5f - Overlap, hd = p.depth * 0.5f - Overlap;
        foreach (float i in new[] { -1f, -0.5f, 0f, 0.5f, 1f })
            foreach (float j in new[] { -1f, -0.5f, 0f, 0.5f, 1f })
                yield return p.at + p.Side * (hw * i) + p.front * (hd * j);
    }

    static bool Inside(CityPlot p, Vector2 q)
    {
        var d = q - p.at;
        return Mathf.Abs(Vector2.Dot(d, p.Side)) < p.width * 0.5f && Mathf.Abs(Vector2.Dot(d, p.front)) < p.depth * 0.5f;
    }

    static Vector2 At(CityStreet s, float at, out Vector2 dir)
    {
        var pts = s.way.points;
        float walked = 0f;
        dir = Vector2.right;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            float len = (b - a).magnitude;
            if (len < 1e-4f) continue;
            dir = (b - a) / len;
            if (walked + len >= at) return a + dir * (at - walked);
            walked += len;
        }
        return new Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z);
    }
}
