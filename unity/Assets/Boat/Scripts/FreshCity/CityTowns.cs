using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The towns of a great city (#1794), laid after it on its own island in the order their recipes are given: each finds its place by its reason (TownSite) and is planned there by the city's own planner, on the ground the city left it; then its streets, houses and things are written into the city's plan and its ground into the city's, so that whatever paves, builds, peoples and draws the city does the same for them. A town whose reason the island does not give is left out, and said.
public sealed class FreshTown
{
    public CityRecipe recipe;
    public TownSite site;
    public FreshCity laid;
}

public static class CityTowns
{
    public const int ThingsAtIt = 3, Tries = 24;
    public const float PastATown = 70f;

    public static List<FreshTown> Lay(FreshCity city, IEnumerable<CityRecipe> recipes, int seed)
    {
        var towns = new List<FreshTown>();
        foreach (var r in recipes)
        {
            var site = TownSite.Found(city, r, towns.ConvertAll(t => t.site.at));
            site?.laidBefore.AddRange(towns.ConvertAll(t => t.laid.level).Prepend(city.level));
            var laid = site == null ? null : new FreshCity(city, site, r, seed);
            if (laid == null || laid.plots.Houses < r.Homes * CityPromises.HomesLeast)
            {
                city.Plan.absent.Add($"{r.name}: no place {new TownReasons(city, r.town.by).Said} has room for it");
                continue;
            }
            towns.Add(new FreshTown { recipe = r, site = site, laid = laid });
        }
        foreach (var t in towns) Joined(city, t);
        if (towns.Count > 0) city.Plan.people = CityPlans.Households(city.Plan, seed);
        return towns;
    }

    static void Joined(FreshCity city, FreshTown town)
    {
        CityPlan into = city.Plan, from = town.laid.Plan;
        foreach (var p in from.plots) p.quarter = town.recipe.name;
        foreach (var s in from.streets)
            if (into.streets.Exists(o => o.name == s.name)) s.name = town.recipe.name + " " + s.name;
        into.plots.AddRange(from.plots);
        into.areas.AddRange(from.areas);
        into.furniture.AddRange(from.furniture);
        into.planted.AddRange(from.planted);
        into.streets.AddRange(from.streets);
        into.quarters.Add(new CityQuarter { name = town.recipe.name, kind = "Rows", at = from.market });
        into.housesWanted += from.Houses;
        city.life.towns.Add(town.laid.life);
    }

    public static float Behind(FreshCity city)
    {
        float most = 0f;
        foreach (var t in city.life.towns)
            foreach (var w in t.level.ways)
                foreach (var q in w.line.Points) most = Mathf.Max(most, Vector2.Dot(city.districts.quay - new Vector2(q.x, q.z), city.districts.seaward) + PastATown);
        return most;
    }

    public static void AtItsReason(FreshLife life)
    {
        var asked = life.level.Recipe.town;
        var d = life.plots.districts;
        if (asked.thing == null) return;
        Vector2 to = (d.market - d.thing).normalized, side = new(to.y, -to.x);
        int stood = 0;
        for (int k = 0; k < Tries && stood < ThingsAtIt; k++)
        {
            float a = k * 2.4f, off = 3f + k * 0.9f;
            if (life.Put(asked.thing, d.thing + to * (off * Mathf.Cos(a)) + side * (off * Mathf.Sin(a)), to, side)) stood++;
        }
    }

    public static T Without<T>(CityPlan plan, List<FreshLife> towns, System.Func<T> lay)
    {
        List<CityStreet> streets = Last(plan.streets, towns.Sum(t => t.plan.streets.Count));
        List<CityPlot> plots = Last(plan.plots, towns.Sum(t => t.plan.plots.Count));
        List<CityArea> areas = Last(plan.areas, towns.Sum(t => t.plan.areas.Count));
        var laid = lay();
        plan.streets.AddRange(streets);
        plan.plots.AddRange(plots);
        plan.areas.AddRange(areas);
        return laid;
    }

    static List<T> Last<T>(List<T> of, int many)
    {
        var part = of.GetRange(of.Count - many, many);
        of.RemoveRange(of.Count - many, many);
        return part;
    }
}
