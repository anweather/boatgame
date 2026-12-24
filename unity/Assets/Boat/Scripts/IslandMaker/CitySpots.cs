using System.Collections.Generic;
using UnityEngine;

// The best free plot for one building a city needs (C30): every place along the streets and the shore scored by what the building wants, the first taken that keeps its rules and that a major road reaches or a spur can.
public static class CitySpots
{
    public const float WaterTouch = 8f;
    public const int SpurTries = 3;
    public const float AlongEvery = 8f, ShoreEvery = 3f;
    public const float StoreFromWay = 80f, NearSpot = 12f, SpotApart = 6f;
    static readonly float[] ShoreSteps = { -2f, 0f, 2f, 4f, 7f, 10f, 14f, 18f, 24f };
    static readonly float[] YardTurns = { 0f, 20f, -20f, 40f, -40f };
    public const int SpotTries = 900, NearTries = 80;
    public const float HulkOuter = 0.5f;

    public static bool TouchesWater(CityWork w, CityPlot p)
    {
        foreach (var q in p.Points(CityPlans.Cell * 2f))
            foreach (var d in new[] { p.front, -p.front, p.Side, -p.Side })
            {
                float h = w.H(q + d * WaterTouch, out bool lake);
                if (h < 0f && !lake) return true;
            }
        return false;
    }

    internal static CityPlot YardOnShore(CityWork w, BuildingType b)
    {
        var plan = w.plan;
        float width = b.width + CityPlans.PlotGap, depth = b.depth + CityPlans.PlotGap;
        var spots = new List<(float score, Vector2 at, Vector2 front)>();
        foreach (var from in new[] { plan.centre, plan.market, plan.quay - plan.seaward * 20f })
            for (float a = 0f; a < 360f; a += ShoreEvery)
            {
                var dir = IslandShape.Compass(a);
                bool land = false;
                for (float t = 0f; t <= plan.radius * 1.3f; t += 2f)
                {
                    var p = from + dir * t;
                    bool here = w.H(p) >= 0f;
                    if (land && !here)
                    {
                        foreach (float turn in YardTurns)
                        {
                            var r = Quaternion.Euler(0f, 0f, turn) * (Vector3)dir;
                            var d = new Vector2(r.x, r.y);
                            foreach (float inland in ShoreSteps)
                                spots.Add(((p - plan.quay).magnitude + inland + Mathf.Abs(turn), p - d * (depth * 0.5f + inland), -d));
                        }
                        break;
                    }
                    land |= here;
                }
            }
        spots.Sort((x, y) => x.score.CompareTo(y.score));
        var seen = new HashSet<(int, int, int)>();
        foreach (var (_, at, front) in spots)
        {
            if (!seen.Add((Mathf.RoundToInt(at.x / SpotApart), Mathf.RoundToInt(at.y / SpotApart), Mathf.RoundToInt(Mathf.Atan2(front.y, front.x) * 8f)))) continue;
            var put = w.Put(b, at, front, width, depth);
            if (put == null) continue;
            if (!Keeps(w, b, put) || !Served(w, put))
            {
                w.Unplace(put);
                continue;
            }
            return put;
        }
        return null;
    }

    internal static bool YardFits(CityWork w, CityPlot p) => w.afloat ? TouchesWater(w, p) : CityYard.Slips(w, p);

    static bool Keeps(CityWork w, BuildingType b, CityPlot p)
    {
        var plan = w.plan;
        if (b.role == BuildingRole.Shipyard && !b.floating && !YardFits(w, p)) return false;
        if (b.water && !TouchesWater(w, p)) return false;
        if (b.role == BuildingRole.Store && CityLines.Segment(p.at, plan.quay, plan.market) > StoreFromWay) return false;
        if (b.role == BuildingRole.Sacred && !CityTrades.Apart(plan, p, CityTrades.SacredApart)) return false;
        if (w.afloat && b.smoky && (p.at - plan.market).magnitude < HulkOuter * plan.radius) return false;
        return true;
    }

    internal static CityPlot Spot(CityWork w, BuildingType b, Vector2 smokyAt) => Spot(w, b, smokyAt, CityPlans.NearPad) ?? Spot(w, b, smokyAt, CityPlans.PlotGap) ?? Nearest(w, () => Spot(w, b, smokyAt, CityPlans.NearPad) ?? Spot(w, b, smokyAt, CityPlans.PlotGap));

    internal static T Nearest<T>(CityWork w, System.Func<T> lay)
    {
        w.nearestSpur = true;
        var laid = lay();
        w.nearestSpur = false;
        return laid;
    }

    static CityPlot Spot(CityWork w, BuildingType b, Vector2 smokyAt, float pad)
    {
        var plan = w.plan;
        float width = b.width + pad, depth = b.depth + pad;
        var spots = new List<(float score, Vector2 at, Vector2 front)>();
        float Score(Vector2 p) => b.smoky ? (p - smokyAt).magnitude : b.role == BuildingRole.Store ? (p - Vector2.Lerp(plan.quay, plan.market, 0.5f)).magnitude : b.water ? (p - plan.quay).magnitude : (p - plan.market).magnitude;
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            float half = s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap;
            for (float t = AlongEvery * 0.5f; t < s.Length; t += AlongEvery)
            {
                var p = CityLines.Along(s.way, t, out var dir);
                foreach (int side in new[] { -1, 1 })
                {
                    var n = CityLines.Perp(dir) * side;
                    var at = p + n * (half + depth * 0.5f);
                    if (b.water && !w.afloat && w.H(at + n * (depth * 0.5f + WaterTouch)) >= 0f) continue;
                    spots.Add((Score(at), at, -n));
                }
            }
        }
        if (b.water || w.afloat)
            foreach (var from in new[] { plan.centre, plan.market, plan.quay - plan.seaward * 20f })
                for (float a = 0f; a < 360f; a += ShoreEvery)
                {
                    var dir = IslandShape.Compass(a);
                    bool land = false;
                    for (float t = 0f; t <= plan.radius * 1.3f; t += 2f)
                    {
                        var p = from + dir * t;
                        bool here = w.H(p) >= 0f;
                        if (land && !here)
                        {
                            foreach (float inland in ShoreSteps)
                            {
                                var at = p - dir * (depth * 0.5f + inland);
                                spots.Add((Score(at) + inland, at, -dir));
                            }
                            break;
                        }
                        land |= here;
                    }
                }
        spots.Sort((x, y) => x.score.CompareTo(y.score));
        var seen = new HashSet<(int, int, int)>();
        spots = spots.FindAll(x => seen.Add((Mathf.RoundToInt(x.at.x / SpotApart), Mathf.RoundToInt(x.at.y / SpotApart), Mathf.RoundToInt(Mathf.Atan2(x.front.y, x.front.x) * 4f))));
        var reach = w.reach;
        w.reach = p => (p - plan.market).magnitude <= CityLayouts.MarketWalk;
        CityPlot found = null;
        for (int k = 0; k < Mathf.Min(SpotTries, spots.Count) && found == null; k++)
        {
            var (_, at, front) = spots[k];
            var put = w.Put(b, at, front, width, depth);
            if (put == null) continue;
            if (!Keeps(w, b, put) || !Served(w, put))
            {
                w.Unplace(put);
                continue;
            }
            found = put;
        }
        for (int k = 0; k < Mathf.Min(NearTries, spots.Count) && found == null; k++)
        {
            var put = w.PlaceNear(b, spots[k].at, spots[k].front, NearSpot, x => Keeps(w, b, x));
            if (put == null) continue;
            if (!Served(w, put))
            {
                w.Unplace(put);
                continue;
            }
            found = put;
        }
        w.reach = reach;
        return found;
    }

    internal static bool Served(CityWork w, CityPlot p)
    {
        var plan = w.plan;
        bool near = plan.streets.Exists(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.Nearest(p.at, out _) <= CityLayouts.MajorWalk);
        if (near && CityFronting.Fronts(plan, p)) return true;
        var edge = p.at + p.front * (p.depth * 0.5f);
        var to = edge + p.front * (w.Rules.majorHalf + CityPlans.StreetClear + 1f);
        var joins = new CityPlaces.Joiner(plan).From(to, null, SpurTries);
        for (int tier = 0; tier < (w.nearestSpur ? 3 : 2); tier++)
            foreach (var from in tier < 2 ? joins : new List<Vector2> { CityRoads.NearestMajor(plan, to) })
            {
                int before = plan.streets.Count;
                bool far = (from - to).magnitude >= CityPlans.LeastStreet;
                if (far && tier < 2) CityRoads.Spur(w, from, to, false, null, tier > 0);
                if (far && tier == 2) CityRoads.Major(w, from, to, null);
                if ((CityFronting.FrontsRank(plan, p, RoadRank.Major) || near && CityFronting.Fronts(plan, p)) && CityRoads.MajorGroups(plan).Count <= 1)
                {
                    plan.spurs += plan.streets.Count - before;
                    if (tier == 2 && plan.streets.Count > before) plan.nearestSpurs++;
                    for (int k = before; k < plan.streets.Count; k++) w.joining.Add(plan.streets[k]);
                    return true;
                }
                while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
            }
        return false;
    }
}
