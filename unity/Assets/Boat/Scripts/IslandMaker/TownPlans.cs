using System.Collections.Generic;
using UnityEngine;

// A town laid after its great city by the fading rule (C32): near its city (a share under CityRegions.PlanBelow) it takes the city's plan, house, roof, colour and mark; further out the plan, then the house, then the roof fall back to the town's own island's best theme, and at the edge only the colour and the mark remain; its materials are always its own biome's, its buildings the themes' own types by name with their kit recipes, its ground levelled as a city's where its plan's theme levels one, laid by the city's layout rule at a town's size, its people as many as its ground holds.
public static class TownPlans
{
    public const float Radius = 110f, LandingInland = 40f, MarketRadius = 14f, FullAt = 0.6f, LandStep = 10f;
    public const int SizeFrom = 150, SizeTo = 400, HousesLeast = 6, MostShops = 2, MostWorks = 2, InlandTries = 4;

    public static CityTheme Own(Biome biome, Landform form)
    {
        CityTheme best = null;
        float most = -1f;
        foreach (var t in CityThemes.All)
        {
            if (t.ownBiome != null || t.afloat) continue;
            float f = t.Fit(biome.id, form);
            if (f > most)
            {
                most = f;
                best = t;
            }
        }
        return best;
    }

    static bool Lays(CityTheme t) => t.layout != CityLayout.Girths && t.layout != CityLayout.Hulks;

    public static CityTheme PlanOf(CityTraits traits, CityTheme own) => traits.plan != null && Lays(traits.plan) ? traits.plan : own;

    public static CityTheme HouseOf(CityTraits traits, CityTheme own) => traits.house != null && Lays(traits.house) ? traits.house : own;

    public static CityTheme ThemeOf(CityTheme city, CityTraits traits, Biome biome, Landform form)
    {
        var own = Own(biome, form);
        var plan = PlanOf(traits, own);
        var house = HouseOf(traits, own);
        var roof = traits.roof ?? own;
        var t = new CityTheme
        {
            id = "town",
            name = $"a town after {city.name}",
            layout = plan.layout,
            plan = plan.plan,
            house = house.house,
            roof = roof.roof,
            roofOfStone = roof.roofOfStone,
            colour = (traits.colour ?? own).colour,
            mark = (traits.mark ?? own).mark,
            majors = plan.majors,
            zoning = plan.zoning,
            zoneBy = plan.zoneBy,
            rules = CityPlanRules.ForTown(plan.Rules),
            levels = plan.levels,
            shipyard = false,
            yardInstead = city.buildsShips ? $"a town has no yard: the ship is ordered at {city.name}'s" : $"a town has no yard: {city.name}'s yard mends ships but builds none",
            buildsShips = false,
            quarterWords = plan.quarterWords,
            kit = plan.kit,
            leastFront = house.leastFront,
        };
        var list = new List<BuildingType> { house.Of(BuildingRole.House), house.Of(BuildingRole.PoorHouse), plan.Of(BuildingRole.Great), plan.Of(BuildingRole.Store), plan.Of(BuildingRole.Sacred) };
        var shops = plan.All(BuildingRole.Shop);
        var inn = shops.Find(b => b.name == "inn");
        if (inn != null) list.Add(inn);
        foreach (var b in shops.FindAll(b => b != inn).GetRange(0, Mathf.Min(MostShops, shops.Count - (inn != null ? 1 : 0)))) list.Add(b);
        var works = plan.All(BuildingRole.Works).FindAll(b => !b.smoky);
        foreach (var b in works.GetRange(0, Mathf.Min(MostWorks, works.Count))) list.Add(b);
        t.buildings = list.FindAll(b => b != null).ToArray();
        return t;
    }

    public static int HousesOf(int seed, float landShare) => Mathf.Max(HousesLeast, Mathf.RoundToInt((SizeFrom + (int)(Seeded.Plan(seed, 1291) * (SizeTo - SizeFrom + 1))) * Mathf.Min(1f, landShare / FullAt)) / CityPlans.SizeAHouse);

    public static float LandShare(IslandShape shape, Vector2 at)
    {
        int land = 0, all = 0;
        for (float y = -Radius; y <= Radius; y += LandStep)
            for (float x = -Radius; x <= Radius; x += LandStep)
            {
                if (x * x + y * y > Radius * Radius) continue;
                all++;
                if (shape.Height(at + new Vector2(x, y)) > CityPlans.PlotLowest + 0.5f) land++;
            }
        return all == 0 ? 0f : land / (float)all;
    }

    public static CityPlan Lay(IslandShape shape, IslandSites sites, CityTheme city, CityTraits traits, string name, Vector2 weatherFrom)
    {
        var theme = ThemeOf(city, traits, shape.recipe.biome, shape.recipe.form);
        IslandSite home = null;
        foreach (var s in sites.sites)
            if (s.type.kind == SiteKind.Settlement && (home == null || s.type.tier > home.type.tier)) home = s;
        var at = home?.at ?? Inland(shape);
        var site = new IslandSite { type = home?.type, at = at };
        if (theme.levels)
        {
            float ground = shape.Natural(at);
            shape.works.Add(new Earthwork { kind = EarthworkKind.Level, at = at, radius = Radius * IslandMaker.LevelShare, rim = Radius * IslandMaker.RimShare, level = Mathf.Clamp(ground, 2.5f, 12f), terraces = 1, terrace = theme.Rules.terrace > 0f ? theme.Rules.terrace : Mathf.Clamp(shape.recipe.peak * 0.05f, 2.5f, 4.5f), seed = shape.recipe.seed, shore = IslandMaker.CityShore });
        }
        var order = new CityOrder { theme = theme, name = name, weatherFrom = weatherFrom, key = shape.recipe.seed, radius = Radius, marketRadius = MarketRadius, houses = HousesOf(shape.recipe.seed, LandShare(shape, at)) };
        var others = new IslandSites();
        foreach (var s in sites.sites)
            if (s != home) others.sites.Add(s);
        var plan = CityLayouts.Lay(shape, others, site, order);
        if (plan.Houses >= plan.housesWanted) return plan;
        order.houses = Mathf.Max(HousesLeast, plan.Houses);
        plan = CityLayouts.Lay(shape, others, site, order);
        plan.gave.Add($"its ground holds fewer houses than its seed's size wants, so it lays as many as it holds ({order.houses}), {plan.people} people");
        return plan;
    }

    static Vector2 Inland(IslandShape shape)
    {
        var a = ShipAccess.Best(shape);
        if (a == null) return Vector2.zero;
        var dir = a.landing.sqrMagnitude > 1f ? -a.landing.normalized : Vector2.up;
        var best = a.landing + dir * LandingInland;
        float most = -1f;
        for (int k = 1; k <= InlandTries; k++)
        {
            var p = a.landing + dir * (LandingInland * k);
            float share = LandShare(shape, p);
            if (share > most + 0.02f)
            {
                most = share;
                best = p;
            }
        }
        return best;
    }
}
