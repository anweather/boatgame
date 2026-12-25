using System.Collections.Generic;
using UnityEngine;

// What fronts a city's squares (C126): the trades first, each trading its plot with a home that stands there, and the homes turned to face it.
public static class CitySquareFronts
{
    public const float FrontReach = 6f, SwapWithin = 400f;

    public static int Trade(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.edgeTrades) return 0;
        var type = System.Array.Find(plan.theme.buildings, b => b.workshop);
        if (type == null) return 0;
        int traded = 0;
        foreach (var p in Fronting(plan))
        {
            if (!CityPlans.Home(p) || !Fits(type, p)) continue;
            p.type = type;
            p.zone = type.zone;
            p.standing = Standing.Middle;
            p.form = -1;
            p.mirrored = false;
            p.fallback = false;
            p.byYard = false;
            traded++;
        }
        if (traded > 0) plan.gave.Add($"{traded} homes on the squares' edges made workshops");
        return traded;
    }

    public static bool Trades(CityPlot p) => p.type.workshop;

    public static List<CityPlot> Fronting(CityPlan plan)
    {
        var found = new List<CityPlot>();
        foreach (var a in plan.areas)
            if (CitySquares.IsSquare(a))
                foreach (var p in plan.plots)
                    if (!found.Contains(p) && (CityPlans.Home(p) || Trades(p)) && CityPlaces.RectOff(p.at, p.front, p.width, p.depth, a.at) <= a.radius + FrontReach) found.Add(p);
        return found;
    }

    public static int Front(CityWork w)
    {
        var plan = w.plan;
        var fronting = Fronting(plan);
        var homes = fronting.FindAll(CityPlans.Home);
        var trades = plan.plots.FindAll(p => Trades(p) && !fronting.Contains(p) && !CityWorkshops.RowMate(plan, p));
        int swapped = 0;
        foreach (var home in homes)
        {
            int pick = -1;
            for (int k = 0; k < trades.Count; k++)
                if ((trades[k].at - home.at).magnitude <= SwapWithin && Fits(trades[k].type, home) && Fits(home.type, trades[k]) && (pick < 0 || (trades[k].at - home.at).sqrMagnitude < (trades[pick].at - home.at).sqrMagnitude)) pick = k;
            if (pick < 0) continue;
            var trade = trades[pick];
            trades.RemoveAt(pick);
            Swap(w, home, trade);
            swapped++;
        }
        if (swapped > 0) plan.gave.Add($"{swapped} shops and works traded plots with houses so they front the squares");
        return swapped;
    }

    static bool Fits(BuildingType type, CityPlot p) => type.width <= p.width + 0.01f && type.depth <= p.depth + 0.01f;

    public static void Swap(CityWork w, CityPlot a, CityPlot b)
    {
        w.Unplace(a);
        w.Unplace(b);
        (a.at, b.at) = (b.at, a.at);
        (a.front, b.front) = (b.front, a.front);
        (a.width, b.width) = (b.width, a.width);
        (a.depth, b.depth) = (b.depth, a.depth);
        (a.floor, b.floor) = (b.floor, a.floor);
        (a.street, b.street) = (b.street, a.street);
        (a.side, b.side) = (b.side, a.side);
        (a.quarter, b.quarter) = (b.quarter, a.quarter);
        (a.byYard, b.byYard) = (b.byYard, a.byYard);
        (a.row, b.row) = (b.row, a.row);
        w.MarkPlot(a);
        w.MarkPlot(b);
        w.plan.plots.Add(a);
        w.plan.plots.Add(b);
    }
}
