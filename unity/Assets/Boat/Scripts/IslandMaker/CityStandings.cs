using System.Collections.Generic;
using UnityEngine;

// Who lives and trades in which house (C30): the poor low or downwind, the high above or upwind of the smoke and away from noise, the inn by the quay, the shops at the market.
public static class CityStandings
{
    public const float InnFromQuay = 160f, QuietApart = 40f, HighShare = 0.2f;

    internal static void PoorAgain(CityWork w)
    {
        var plan = w.plan;
        var poorType = plan.theme.Of(BuildingRole.PoorHouse);
        int wanting = plan.poorWanted - plan.Count(BuildingRole.PoorHouse);
        if (poorType == null || wanting <= 0) return;
        var homes = plan.plots.FindAll(p => p.type.role == BuildingRole.House && p.standing != Standing.High);
        homes.Sort((a, b) => PoorScore(plan, a).CompareTo(PoorScore(plan, b)));
        for (int k = 0; k < Mathf.Min(wanting, homes.Count); k++)
        {
            homes[k].type = poorType;
            homes[k].standing = Standing.Low;
        }
    }

    public static float Upwind(CityPlan plan, Vector2 p) => Vector2.Dot(p - plan.centre, plan.wind);

    internal static void Rank(CityWork w)
    {
        var plan = w.plan;
        var theme = w.theme;
        var homes = plan.plots.FindAll(p => p.type.role == BuildingRole.House);
        if (homes.Count == 0) return;
        var foul = plan.plots.FindAll(p => p.type.smoky);
        var loud = plan.plots.FindAll(p => p.type.noisy || p.type.smoky);
        bool byHeight = theme.zoneBy == ZoneBy.Height;
        float line = float.MinValue;
        foreach (var f in foul) line = Mathf.Max(line, byHeight ? f.floor : Upwind(plan, f.at));
        homes.Sort((a, b) => PoorScore(plan, a).CompareTo(PoorScore(plan, b)));
        int poor = Mathf.Min(plan.poorWanted, homes.Count / 3);
        var poorType = theme.Of(BuildingRole.PoorHouse);
        var poorest = TownCore.InPlay(plan) ? TownCore.RowsLast(homes) : homes;
        for (int k = 0; k < poor; k++)
        {
            poorest[k].type = poorType;
            poorest[k].standing = Standing.Low;
        }
        int high = Mathf.RoundToInt(homes.Count * HighShare);
        for (int k = homes.Count - 1, made = 0; k >= 0 && made < high; k--)
        {
            var p = homes[k];
            if (p.type == poorType) continue;
            float mine = byHeight ? p.floor : Upwind(plan, p.at);
            if (mine <= line + (byHeight ? 1f : 10f)) continue;
            bool quiet = true;
            foreach (var l in loud) quiet &= (l.at - p.at).magnitude >= QuietApart;
            if (!quiet) continue;
            p.standing = Standing.High;
            made++;
        }
    }

    static float PoorScore(CityPlan plan, CityPlot p) => plan.theme.zoneBy == ZoneBy.Height ? p.floor : Upwind(plan, p.at) / Mathf.Max(plan.radius, 1f) * 10f + p.floor * 0.3f;

    internal static void Shops(CityWork w)
    {
        var plan = w.plan;
        var shops = w.theme.All(BuildingRole.Shop);
        var homes = plan.plots.FindAll(p => p.type.role == BuildingRole.House && p.standing == Standing.Middle);
        var inn = shops.Find(s => s.name == "inn");
        if (inn != null)
        {
            homes.Sort((a, b) => (a.at - plan.quay).sqrMagnitude.CompareTo((b.at - plan.quay).sqrMagnitude));
            CityPlot put = null;
            bool spareStore = plan.Count(BuildingRole.Store) > 1;
            var near = plan.plots.FindAll(p => !p.row && (p.type.role == BuildingRole.House || spareStore && p.type.role == BuildingRole.Store) && (p.at - plan.quay).magnitude <= InnFromQuay);
            if (near.Count == 0) near = plan.plots.FindAll(p => !p.row && p.type.role == BuildingRole.PoorHouse && (p.at - plan.quay).magnitude <= InnFromQuay);
            near.Sort((a, b) => (a.at - plan.quay).sqrMagnitude.CompareTo((b.at - plan.quay).sqrMagnitude));
            if (near.Count > 0)
            {
                put = near[0];
                if (put.type.role == BuildingRole.PoorHouse)
                {
                    var middle = homes.FindAll(p => p != put);
                    middle.Sort((a, b) => PoorScore(plan, a).CompareTo(PoorScore(plan, b)));
                    if (middle.Count > 0)
                    {
                        middle[0].type = put.type;
                        middle[0].standing = Standing.Low;
                        homes.Remove(middle[0]);
                    }
                }
                put.type = inn;
                put.standing = Standing.Middle;
                homes.Remove(put);
            }
            else put = w.PlaceNear(inn, plan.quay, null, InnFromQuay, p => (p.at - plan.quay).magnitude <= InnFromQuay);
            if (put != null) put.name = w.Name(30, inn.word, true);
            shops.Remove(inn);
        }
        homes.Sort((a, b) => (a.at - plan.market).sqrMagnitude.CompareTo((b.at - plan.market).sqrMagnitude));
        for (int k = 0; k < Mathf.Min(shops.Count, Mathf.Min(CityPlans.MostShops, homes.Count)); k++)
        {
            homes[k].type = shops[k];
            homes[k].name = w.Name(31 + k, shops[k].word, true);
        }
        foreach (var p in plan.plots)
        {
            if (p.type.role == BuildingRole.Shop) p.sign = p.type.sign;
            p.zone = p.type.zone;
        }
    }
}
