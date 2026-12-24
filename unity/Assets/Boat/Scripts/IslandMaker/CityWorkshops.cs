using System.Collections.Generic;
using UnityEngine;

// The small workshops among the homes (C95): as many as the town's houses want, each as far as can be from the trades there are, two side by side where they fit.
public static class CityWorkshops
{
    public const float WorkshopApart = 45f, WorkshopAmong = 40f;
    public static readonly float[] RowSlack = { 0f, 0.5f, 1f, 1.5f, 2f, 3f, 4f };
    static readonly float[] RowSearch = { 0f, 2f, -2f, 4f, -4f, 6f, -6f, 8f, -8f, 12f, -12f };
    public const int HousesAWorkshop = 8, WorkshopRow = 2;

    public static int WorkshopsWanted(CityPlan plan) => plan.theme.Of(BuildingRole.Works) != null && System.Array.Exists(plan.theme.buildings, b => b.workshop) ? plan.housesWanted / HousesAWorkshop : 0;

    internal static void Workshops(CityWork w)
    {
        var plan = w.plan;
        var type = System.Array.Find(w.theme.buildings, b => b.workshop);
        if (type == null) return;
        int want = WorkshopsWanted(plan);
        var places = new List<Vector2> { plan.market, plan.quay };
        places.AddRange(plan.quayLandings);
        foreach (var p in plan.plots)
            if (p.type.role == BuildingRole.Works || p.type.role == BuildingRole.Shop || p.type.role == BuildingRole.Store || p.type.role == BuildingRole.Shipyard || p.type.role == BuildingRole.Great)
                places.Add(p.at);
        var homes = plan.plots.FindAll(p => p.type.zone == CityZone.Dwelling);
        var spots = new List<(CityStreet s, int side, float t, Vector2 at)>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || w.serves != null && !w.serves(s)) continue;
            for (float t = CitySpots.AlongEvery * 0.5f; t < s.Length; t += CitySpots.AlongEvery)
            {
                var p = CityLines.Along(s.way, t, out _);
                if ((p - plan.market).magnitude > CityLayouts.MarketWalk || !homes.Exists(h => (h.at - p).magnitude <= WorkshopAmong)) continue;
                foreach (int side in new[] { -1, 1 }) spots.Add((s, side, t, p));
            }
        }
        var near = new float[spots.Count];
        for (int k = 0; k < spots.Count; k++)
        {
            near[k] = float.PositiveInfinity;
            foreach (var q in places) near[k] = Mathf.Min(near[k], (spots[k].at - q).sqrMagnitude);
        }
        float frontage = type.width + 2f, depth = type.depth + 4f;
        int made = 0;
        var singles = new List<(CityStreet s, int side, float t)>();
        foreach (int least in new[] { WorkshopRow, 1 })
        {
            var dead = new bool[spots.Count];
            while (made < want)
            {
                int pick = -1;
                for (int k = 0; k < spots.Count; k++)
                    if (!dead[k] && (pick < 0 || near[k] > near[pick])) pick = k;
                if (pick < 0 || near[pick] < WorkshopApart * WorkshopApart) break;
                dead[pick] = true;
                var (s, side, t, _) = spots[pick];
                var row = Row(w, type, s, side, t, frontage, depth, Mathf.Min(WorkshopRow, want - made), Mathf.Min(least, want - made), out float rowAt);
                if (row.Count == 0) continue;
                if (row.Count == 1) singles.Add((s, side, rowAt));
                foreach (var put in row)
                {
                    put.zone = type.zone;
                    put.standing = Standing.Middle;
                    for (int k = 0; k < spots.Count; k++) near[k] = Mathf.Min(near[k], (spots[k].at - put.at).sqrMagnitude);
                }
                made += row.Count;
            }
        }
        if (made < want && !InARow(plan)) RowOnAHouse(w, type, singles, frontage, depth);
    }

    public static bool InARow(CityPlan plan)
    {
        var shops = plan.plots.FindAll(p => p.type.workshop);
        return shops.Exists(p => shops.Exists(q => q != p && (q.at - p.at).magnitude <= p.width + CityPlans.PlotGap + RowSlack[RowSlack.Length - 1] + 0.5f));
    }

    public static bool RowMate(CityPlan plan, CityPlot p) => plan.plots.Exists(q => q != p && q.type.workshop && (q.at - p.at).magnitude <= p.width + CityPlans.PlotGap + RowSlack[RowSlack.Length - 1] + 0.5f);

    static void RowOnAHouse(CityWork w, BuildingType type, List<(CityStreet s, int side, float t)> singles, float frontage, float depth)
    {
        foreach (var (s, side, t) in singles)
            foreach (float e in RowSlack)
                foreach (float dir in new[] { 1f, -1f })
                {
                    var put = PlotAt(w, type, s, side, t + dir * (frontage + e), frontage, depth, InAHousesPlace);
                    if (put == null) continue;
                    put.zone = type.zone;
                    put.standing = Standing.Middle;
                    w.plan.gave.Add("a house's plot given to a workshop beside another, so they stand in a row");
                    return;
                }
    }

    static CityPlot PlotAt(CityWork w, BuildingType type, CityStreet s, int side, float at, float frontage, float depth, System.Func<CityWork, BuildingType, Vector2, Vector2, float, float, CityPlot> put)
    {
        if (at < frontage * 0.5f || at > s.Length - frontage * 0.5f) return null;
        var p = CityLines.Along(s.way, at, out var dir);
        var normal = CityLines.Perp(dir) * side;
        float half = s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap;
        foreach (float d in new[] { depth, Mathf.Min(depth, Mathf.Max(type.depth + CityPlans.PlotGap, depth * 0.6f)) })
            if (put(w, type, p + normal * (half + d * 0.5f), -normal, frontage, d) is { } laid) return laid;
        return null;
    }

    static CityPlot Free(CityWork w, BuildingType type, Vector2 at, Vector2 front, float frontage, float depth) => w.Put(type, at, front, frontage - CityPlans.PlotGap, depth);

    static CityPlot AmongHomes(CityWork w, BuildingType type, Vector2 at, Vector2 front, float frontage, float depth)
    {
        var put = Free(w, type, at, front, frontage, depth);
        if (put == null || w.plan.plots.Exists(h => h.type.zone == CityZone.Dwelling && (h.at - put.at).magnitude <= WorkshopAmong)) return put;
        w.Unplace(put);
        return null;
    }

    static CityPlot InAHousesPlace(CityWork w, BuildingType type, Vector2 at, Vector2 front, float frontage, float depth)
    {
        var taken = w.plan.plots.FindAll(h => h.type.role == BuildingRole.House && (h.at - at).magnitude <= frontage);
        if (taken.Count != 1) return null;
        w.Unplace(taken[0]);
        var put = Free(w, type, at, front, frontage, depth);
        if (put == null) w.PutBack(taken[0]);
        return put;
    }

    static List<CityPlot> Row(CityWork w, BuildingType type, CityStreet s, int side, float t, float frontage, float depth, int most, int least, out float rowAt)
    {
        var row = new List<CityPlot>();
        rowAt = t;
        foreach (float off in RowSearch)
        {
            var first = PlotAt(w, type, s, side, t + off, frontage, depth, AmongHomes);
            if (first == null) continue;
            rowAt = t + off;
            row.Add(first);
            break;
        }
        if (row.Count == 0) return row;
        float right = rowAt, left = rowAt;
        while (row.Count < most && Next(w, type, s, side, frontage, depth, ref left, ref right) is { } put) row.Add(put);
        if (row.Count >= least) return row;
        foreach (var p in row) w.Unplace(p);
        row.Clear();
        return row;
    }

    static CityPlot Next(CityWork w, BuildingType type, CityStreet s, int side, float frontage, float depth, ref float left, ref float right)
    {
        foreach (float e in RowSlack)
        {
            if (PlotAt(w, type, s, side, right + frontage + e, frontage, depth, Free) is { } after)
            {
                right += frontage + e;
                return after;
            }
            if (PlotAt(w, type, s, side, left - frontage - e, frontage, depth, Free) is { } before)
            {
                left -= frontage + e;
                return before;
            }
        }
        return null;
    }
}
