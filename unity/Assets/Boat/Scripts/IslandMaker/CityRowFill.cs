using System.Collections.Generic;
using UnityEngine;

// The gaps in the rows that matter most (C140): the lanes on the market's terrace and the main street filled with narrow houses, shops and workshops, the outskirts opened by as many homes; and the main street marked and widened from the quay to the great building.
public static class CityRowFill
{
    public const float RowFillNarrower = 1f, RowFillNarrowest = 4.5f;

    internal static int RowsFilled(CityWork w)
    {
        var plan = w.plan;
        if (!TownCore.InPlay(plan) || w.afloat) return 0;
        return Filled(w, CityRows.TerraceLanes(plan), true, TerraceFronted, "along the market's terrace's lanes");
    }

    internal static int MainFilled(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Ordered || w.afloat || plan.Rules.mainStreet.fronts != StreetFronts.Shops) return 0;
        int laid = Filled(w, plan.streets.FindAll(s => s.main && s.way.points.Count >= 2), false, MainFronted, "along the main street", true);
        return laid + MainShops(w);
    }

    static float MainFronted(CityPlan plan)
    {
        float fronted = 0f;
        foreach (var s in plan.streets)
            if (s.main && s.way.points.Count >= 2) fronted += CityRows.Fronted(plan, s, float.PositiveInfinity).fronted;
        return fronted;
    }

    internal static void MainMarked(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Ordered) return;
        int marked = CityMainStreet.Mark(plan);
        int widened = 0;
        foreach (var s in plan.streets)
            if (s.main && s.way.halfWidth < plan.Rules.MainHalf && !s.island && Widens(w, s)) widened++;
        plan.gave.Add($"the main street from the quay through the market to the great building: {marked} pieces of it marked late, {widened} of them widened to {plan.Rules.MainHalf * 2f:0} m");
    }

    static bool Widens(CityWork w, CityStreet s)
    {
        var plan = w.plan;
        float half = plan.Rules.MainHalf;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            float len = (b - a).magnitude;
            if (len < 1e-4f) continue;
            var n = new Vector2(-(b - a).y, (b - a).x) / len;
            for (float t = 0f; t <= len; t += 1f)
                foreach (int side in new[] { 1, -1 })
                    for (float o = s.way.halfWidth; o <= half + CityPlans.StreetClear + 1e-3f; o += 0.5f)
                    {
                        var q = a + (b - a) * (t / len) + n * side * o;
                        if (plan.plots.Exists(p => (p.at - q).magnitude < p.width + p.depth && CityRows.Within(p, q)) || plan.open.Exists(p => (p.at - q).magnitude < p.width + p.depth && CityRows.Within(p, q))) return false;
                    }
        }
        s.way.halfWidth = half;
        for (int k = 1; k < pts.Count; k++) w.Mark(new Vector2(pts[k - 1].x, pts[k - 1].z), new Vector2(pts[k].x, pts[k].z), half + CityPlans.StreetClear, CityWork.Road, CityWork.Free);
        return true;
    }

    static int MainShops(CityWork w)
    {
        var plan = w.plan;
        bool OnMain(CityPlot p) => p.street != null && p.street.main;
        var homes = plan.plots.FindAll(p => CityPlans.Home(p) && OnMain(p));
        var squares = CitySquareFronts.Fronting(plan);
        var trades = plan.plots.FindAll(p => p.type.workshop && !OnMain(p) && !squares.Contains(p) && !CityWorkshops.RowMate(plan, p));
        int swapped = 0;
        foreach (var home in homes)
        {
            int pick = -1;
            for (int k = 0; k < trades.Count; k++)
                if (trades[k].type.width <= home.width + 0.01f && trades[k].type.depth <= home.depth + 0.01f && home.type.width <= trades[k].width + 0.01f && home.type.depth <= trades[k].depth + 0.01f && (pick < 0 || (trades[k].at - home.at).sqrMagnitude < (trades[pick].at - home.at).sqrMagnitude)) pick = k;
            if (pick < 0) continue;
            var trade = trades[pick];
            trades.RemoveAt(pick);
            CitySquareFronts.Swap(w, home, trade);
            swapped++;
        }
        if (swapped > 0) plan.gave.Add($"{swapped} workshops traded plots with houses so they front the main street");
        return swapped;
    }

    static int Filled(CityWork w, List<CityStreet> streets, bool core, System.Func<CityPlan, float> frontedOf, string where, bool shops = false)
    {
        var plan = w.plan;
        var house = plan.theme.Of(BuildingRole.House);
        var laid = LaidInTheGaps(w, streets, core, house);
        if (laid.Count == 0) return 0;
        int opened = shops ? 0 : CityOpen.KeptOpen(w, house, laid.Count);
        var poor = plan.theme.Of(BuildingRole.PoorHouse);
        if (!shops && opened < laid.Count && poor != null)
        {
            opened += CityOpen.KeptOpen(w, poor, laid.Count - opened);
            CityStandings.PoorAgain(w);
        }
        var workshop = System.Array.Find(plan.theme.buildings, b => b.workshop);
        int room = workshop == null ? 0 : shops ? laid.Count : Mathf.Max(0, CityWorkshops.WorkshopsWanted(plan) - plan.plots.FindAll(q => q.type.workshop).Count);
        var spare = laid.GetRange(opened, laid.Count - opened);
        int taken = Mathf.Max(0, spare.Count - room);
        for (int k = 0; k < taken; k++) TakeTheLeastMissed(w, spare, frontedOf);
        foreach (var p in spare)
        {
            p.type = workshop;
            p.zone = workshop.zone;
            p.standing = Standing.Middle;
        }
        int made = spare.Count;
        plan.gave.Add($"{opened + made} row buildings laid in the gaps {where}: {opened} houses, as many homes on the outskirts left open plots for them, and {made} {(shops ? "shops and workshops, the street's own" : "workshops")} ({taken} more fitted, taken up again)");
        return opened + made;
    }

    static List<CityPlot> LaidInTheGaps(CityWork w, List<CityStreet> streets, bool core, BuildingType house)
    {
        var plan = w.plan;
        var reach = w.reach;
        w.reach = null;
        bool Clear(CityPlot q) => !CityPlotRules.OnACliff(w.shape, q) && !CityPlotRules.Across(plan, q) && CityPlotRules.OnTheLine(plan, q) && !(plan.wall != null && CityWallOutside.Crowds(plan.wall, q)) && !plan.furniture.Exists(t => CityPlotRules.Within(q, t.at) || CityPlotRules.AtItsDoor(q, t.at)) && !plan.signs.Exists(t => CityPlotRules.Within(q, t.at)) && !plan.areas.Exists(a => CityPlotRules.OnTheArea(a, q) || CitySquares.IsSquare(a) && CityPlaces.RectOff(q.at, q.front, q.width, q.depth, a.at) <= a.radius + CitySquareFronts.FrontReach);
        var laid = new List<CityPlot>();
        void Take(System.Action lay)
        {
            int before = plan.plots.Count;
            lay();
            for (int k = before; k < plan.plots.Count; k++)
            {
                LikeItsNeighbours(plan, plan.plots[k]);
                laid.Add(plan.plots[k]);
            }
        }
        foreach (var s in streets)
            foreach (float pitch in RowFillPitches(house)) Take(() => TownCore.Rows(w, s, house, pitch, Clear, core));
        foreach (var s in streets) Take(() => TownCore.Gaps(w, s, house, RowFillNarrowest, Clear, core, q => streets.Contains(q.street)));
        w.reach = reach;
        return laid;
    }

    static void TakeTheLeastMissed(CityWork w, List<CityPlot> spare, System.Func<CityPlan, float> frontedOf)
    {
        CityPlot least = null;
        float most = float.MinValue;
        foreach (var p in spare)
        {
            w.Unplace(p);
            float left = frontedOf(w.plan);
            w.PutBack(p);
            if (left <= most) continue;
            most = left;
            least = p;
        }
        spare.Remove(least);
        w.Unplace(least);
    }

    static float TerraceFronted(CityPlan plan)
    {
        float fronted = 0f;
        foreach (var s in CityRows.TerraceLanes(plan)) fronted += CityRows.Fronted(plan, s).fronted;
        return fronted;
    }

    static IEnumerable<float> RowFillPitches(BuildingType house)
    {
        for (float pitch = house.width; pitch >= RowFillNarrowest - 1e-3f; pitch -= RowFillNarrower) yield return pitch;
    }

    static void LikeItsNeighbours(CityPlan plan, CityPlot p)
    {
        CityPlot like = null;
        foreach (var q in plan.plots)
            if (q != p && q.type == p.type && (like == null || (q.at - p.at).sqrMagnitude < (like.at - p.at).sqrMagnitude)) like = q;
        if (like == null) return;
        p.zone = like.zone;
        p.standing = like.standing;
        p.quarter = like.quarter;
    }
}
