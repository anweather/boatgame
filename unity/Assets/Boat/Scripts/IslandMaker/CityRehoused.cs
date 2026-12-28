using System.Collections.Generic;
using UnityEngine;

// The homes a cliff, the wall, a street or a square takes, given again on the open plots (C30, C87), and the street they left kept to a third of one form.
public static class CityRehoused
{
    public const int KeptOpenLeast = 4;

    internal static void HouseholdsSized(CityWork w)
    {
        var plan = w.plan;
        if (!TownCore.InPlay(plan) || plan.open.Count > 0 || plan.Houses + plan.Count(BuildingRole.Shop) < plan.housesWanted) return;
        int opened = CityOpen.KeptOpen(w, plan.theme.Of(BuildingRole.House), KeptOpenLeast);
        plan.housesWanted -= opened;
        if (opened > 0) plan.gave.Add($"{opened} homes on the outskirts left open plots, the households sized to the homes left");
    }

    internal static int OffCliffs(CityWork w, List<CityStreet> took = null)
    {
        if (w.plan.theme.afloat) return 0;
        int off = 0;
        foreach (var p in w.plan.plots.ToArray())
            if ((p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse) && (CityPlotRules.OffItsGround(w.shape, p) || CityOnTheBeds.OutOfReach(w.shape, w.plan, p)))
            {
                w.Unplace(p);
                off++;
                if (took != null && p.form >= 0 && p.street != null && !took.Contains(p.street)) took.Add(p.street);
            }
        return off;
    }

    internal static int OffCliffsAtTheEnd(CityWork w)
    {
        var took = new List<CityStreet>();
        int off = OffCliffs(w, took);
        var plan = w.plan;
        var house = plan.theme.Of(BuildingRole.House);
        int keep = Mathf.Max(plan.housesWanted, plan.Houses);
        foreach (var street in took) FormsAgain(w, house, street);
        foreach (var q in plan.open.ToArray())
        {
            if (plan.Houses >= keep) break;
            if (q.type != house || q.fallback || CityPlotRules.OnACliff(w.shape, q) || plan.furniture.Exists(t => CityPlotRules.Within(q, t.at) || CityPlotRules.AtItsDoor(q, t.at)) || !CityPlotRules.FormsKept(plan, q) || !CityPlotRules.OnTheLine(plan, q)) continue;
            plan.open.Remove(q);
            plan.plots.Add(q);
            q.use = null;
            plan.gave.Add($"an open plot built on again for a house a cliff took");
        }
        return off;
    }

    internal static int OffTheWall(CityWork w)
    {
        var plan = w.plan;
        if (plan.wall == null || !plan.wall.Stands) return 0;
        plan.suburbs = CityWallOutside.Suburbs(plan.wall, plan);
        foreach (var q in plan.open.ToArray())
            if (CityWallOutside.Crowds(plan.wall, q))
            {
                plan.open.Remove(q);
                plan.gave.Add("an open plot taken off the wall's line");
            }
        foreach (var a in plan.areas.ToArray())
            if (a.kind == CityOpen.Green && !plan.wall.outsideAreas.Contains(a) && !plan.wall.Inside(a.at))
            {
                plan.areas.Remove(a);
                plan.gave.Add("a play green left outside the wall taken off");
            }
        int housed = HousedElsewhere(w, p => CityWallOutside.Crowds(plan.wall, p), "the wall's line", q => plan.wall.Inside(q.at));
        CityFronting.Moved(w, p => CityWallOutside.Crowds(plan.wall, p), "inside, off the wall's line", true);
        return housed;
    }

    internal static int OffTheStreets(CityWork w) => HousedElsewhere(w, p => CityPlotRules.Across(w.plan, p), "a street", q => !CityPlotRules.Across(w.plan, q));

    internal static int HousedElsewhere(CityWork w, System.Func<CityPlot, bool> off, string what, System.Func<CityPlot, bool> fits)
    {
        var plan = w.plan;
        var took = new List<CityStreet>();
        int taken = 0;
        foreach (var p in plan.plots.ToArray())
            if ((p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse) && off(p))
            {
                w.Unplace(p);
                taken++;
                plan.gave.Add($"a {p.type.name} taken off {what}");
                if (p.form >= 0 && p.street != null && !took.Contains(p.street)) took.Add(p.street);
            }
        if (taken == 0) return 0;
        var house = plan.theme.Of(BuildingRole.House);
        foreach (var street in took) FormsAgain(w, house, street, what);
        foreach (var q in plan.open.ToArray())
        {
            if (plan.Houses >= plan.housesWanted) break;
            if (q.type != house || q.fallback || CityPlotRules.OnACliff(w.shape, q) || !fits(q) || plan.wall != null && CityWallOutside.Crowds(plan.wall, q) || plan.furniture.Exists(t => CityPlotRules.Within(q, t.at) || CityPlotRules.AtItsDoor(q, t.at)) || !CityPlotRules.FormsKept(plan, q) || !CityPlotRules.OnTheLine(plan, q)) continue;
            plan.open.Remove(q);
            plan.plots.Add(q);
            q.use = null;
            plan.gave.Add($"an open plot built on again for a house {what} took");
        }
        CityStandings.PoorAgain(w);
        return taken;
    }

    internal static void Squared(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Squares) return;
        plan.squaresCut += CitySquareStreets.Cut(w);
        for (int pass = 0; pass < CitySquares.MostPasses; pass++)
        {
            int laid = CitySquares.Lay(w) + CitySquares.Crossed(w);
            if (laid == 0) break;
            plan.squares += laid;
            plan.squaresCut += CitySquareStreets.Cut(w);
            HousedAgain(w);
        }
        CitySquares.Covered(plan);
    }

    internal static void HousedAgain(CityWork w)
    {
        var plan = w.plan;
        var house = plan.theme.Of(BuildingRole.House);
        foreach (var q in plan.open.ToArray())
        {
            if (plan.Houses >= plan.housesWanted) break;
            if (q.type != house || q.fallback || CityPlotRules.OnACliff(w.shape, q) || !CityPlotRules.FormsKept(plan, q) || !CityPlotRules.OnTheLine(plan, q) || plan.wall != null && CityWallOutside.Crowds(plan.wall, q)) continue;
            plan.open.Remove(q);
            plan.plots.Add(q);
            q.use = null;
            plan.gave.Add("an open plot built on again for a house a place took");
        }
        CityStandings.PoorAgain(w);
    }

    internal static void NoFrontWhollyOpen(CityWork w)
    {
        var plan = w.plan;
        var house = plan.theme.Of(BuildingRole.House);
        foreach (var q in plan.open.ToArray())
        {
            if (q.street == null || q.fallback || !plan.open.Contains(q) || plan.plots.Exists(p => p.street == q.street && p.side == q.side)) continue;
            bool outside = plan.wall != null && plan.wall.Stands && !plan.wall.Inside(q.at);
            if (!outside && CityPlotRules.OnTheLine(plan, q) && q.type == house && !CityPlotRules.OnACliff(w.shape, q) && !plan.furniture.Exists(t => CityPlotRules.Within(q, t.at) || CityPlotRules.AtItsDoor(q, t.at)) && CityPlotRules.FormsKept(plan, q))
            {
                plan.open.Remove(q);
                plan.plots.Add(q);
                q.use = null;
                plan.gave.Add("an open plot built on again, the last of its street's front");
                continue;
            }
            foreach (var r in plan.open.ToArray())
                if (r.street == q.street && r.side == q.side && !r.fallback)
                {
                    plan.open.Remove(r);
                    plan.wall?.outside.Remove(r);
                    plan.gave.Add("an open plot taken off, the whole of its street's front open outside the wall");
                }
        }
    }

    internal static void FrontsBuiltAgain(CityWork w, List<CityPlot> was)
    {
        var plan = w.plan;
        var house = plan.theme.Of(BuildingRole.House);
        var lost = new HashSet<(CityStreet, int)>();
        foreach (var p in was)
            if (p.street != null && !plan.plots.Contains(p)) lost.Add((p.street, p.side));
        foreach (var q in plan.open.ToArray())
        {
            if (q.street == null || !lost.Contains((q.street, q.side)) || plan.plots.Exists(p => p.street == q.street && p.side == q.side)) continue;
            if (q.type != house || q.fallback || CityPlotRules.OnACliff(w.shape, q) || plan.furniture.Exists(t => CityPlotRules.Within(q, t.at) || CityPlotRules.AtItsDoor(q, t.at)) || !CityPlotRules.FormsKept(plan, q) || !CityPlotRules.OnTheLine(plan, q)) continue;
            plan.open.Remove(q);
            plan.plots.Add(q);
            q.use = null;
            plan.gave.Add("an open plot built on again, as a street bed's cut face took the rest of its street's front");
        }
        foreach (var q in plan.open.ToArray())
        {
            if (q.street == null || !lost.Contains((q.street, q.side)) || plan.plots.Exists(p => p.street == q.street && p.side == q.side) || !CityPlotRules.OnACliff(w.shape, q)) continue;
            plan.open.Remove(q);
            plan.gave.Add("an open plot taken off a street bed's cut face, with the houses of its street's front");
        }
    }

    internal static void FormsAgain(CityWork w, BuildingType house, CityStreet street, string took = "a cliff")
    {
        var plan = w.plan;
        if (house?.forms == null) return;
        for (int over = OverAThird(plan, house, street); over >= 0; over = OverAThird(plan, house, street))
        {
            var row = plan.plots.FindAll(p => p.street == street && p.form == over && (p.type == house || p.type.role == BuildingRole.PoorHouse) && !p.byYard);
            row.Sort((a, b) => (b.at - plan.market).sqrMagnitude.CompareTo((a.at - plan.market).sqrMagnitude));
            if (row.Count == 0) return;
            if (row.Exists(p => Widen(w, house, p))) plan.gave.Add($"a house laid wider for another form, as {took} left its street with over a third of one form");
            else
            {
                var given = row.Find(p => plan.plots.Exists(q => q != p && q.street == p.street && q.side == p.side)) ?? row[0];
                CityOpen.Open(w, given);
                plan.gave.Add($"a house given to the open plots, as {took} left its street with over a third of one form");
            }
        }
    }

    static int OverAThird(CityPlan plan, BuildingType house, CityStreet street)
    {
        var row = plan.plots.FindAll(p => p.street == street && p.form >= 0);
        for (int f = 0; f < house.forms.Length; f++)
            if (row.FindAll(p => p.form == f).Count > HouseForms.MostOfOne(row.Count)) return f;
        return -1;
    }

    static bool Widen(CityWork w, BuildingType house, CityPlot p)
    {
        var plan = w.plan;
        var row = plan.plots.FindAll(x => x.street == p.street && x.form >= 0);
        var (at, width, form, mirrored, floor) = (p.at, p.width, p.form, p.mirrored, p.floor);
        int index = plan.plots.IndexOf(p);
        w.Unplace(p);
        for (int g = 0; g < house.forms.Length; g++)
        {
            var f = house.forms[g];
            if (g == form || f.width <= width + 1e-4f || f.depth > p.depth + 1e-4f || row.FindAll(x => x.form == g).Count + 1 > HouseForms.MostOfOne(row.Count)) continue;
            foreach (float toward in new[] { 1f, -1f })
                foreach (bool hand in new[] { mirrored, !mirrored })
                {
                    p.at = at + p.Side * (toward * (f.width - width) * 0.5f);
                    p.width = f.width;
                    p.form = g;
                    p.mirrored = hand;
                    if (!StandsWider(w, p)) continue;
                    plan.plots.Insert(index, p);
                    w.MarkPlot(p);
                    return true;
                }
        }
        (p.at, p.width, p.form, p.mirrored, p.floor) = (at, width, form, mirrored, floor);
        plan.plots.Insert(index, p);
        w.MarkPlot(p);
        return false;
    }

    static bool StandsWider(CityWork w, CityPlot p)
    {
        var plan = w.plan;
        if (!w.Fits(p) || CityPlotRules.OnACliff(w.shape, p) || CityYard.OverWater(w.shape, plan, p)) return false;
        if (plan.plots.Exists(x => x.type.forms == p.type.forms && x.form == p.form && x.mirrored == p.mirrored && HouseForms.SideBySide(p, x))) return false;
        var door = p.Building + p.front * (p.BuildingDepth * 0.5f);
        if (plan.furniture.Exists(t => CityPlotRules.Within(p, t.at) || CityClear.InADoorway(t.at, door, p.front))) return false;
        foreach (var q in p.Points(CityPlans.Cell, true))
            if (CityClear.AtTheWall(plan, q)) return false;
        return true;
    }
}
