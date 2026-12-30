using System;
using System.Collections.Generic;
using UnityEngine;

// The city of ships answered to the island maker beside the cities on land (#1794, -land-first): the one door both go through (ILandFirst), the land's kinds handed on to their own planner and the ships' kinds laid here. An island takes a city of ships when every promise of HulkPromises is kept in the game's own wind and a ship gets out of its yard; its ground is the land worn by water, and nothing of it is cut or raised for the city.
public sealed class HulkCitiesFirst : ILandFirst
{
    readonly LandFirstCities land;
    readonly Dictionary<string, (HulkRecipe recipe, string print, string words)> byTheme = new();

    public HulkCitiesFirst(LandFirstCities land, IEnumerable<(string file, string text)> recipes)
    {
        this.land = land;
        string code = typeof(HulkCitiesFirst).Assembly.ManifestModule.ModuleVersionId.ToString("N");
        foreach (var (file, text) in recipes)
        {
            var recipe = HulkRecipe.Of(text, file);
            recipe.land.DirtStays = land.dirtStays;
            byTheme[recipe.kind] = (recipe, IslandsKept.Short(code + text), IslandsKept.Short(text.Replace("\r", "")));
        }
    }

    public string Shipped => land.Shipped;

    public string WordsOf(CityTheme theme) => byTheme.TryGetValue(theme.id, out var known) ? known.words + DirtStays.Said(land.dirtStays) : land.WordsOf(theme);

    public string PrintOf(CityTheme theme) => byTheme.TryGetValue(theme.id, out var known) ? known.print + DirtStays.Said(land.dirtStays) : land.PrintOf(theme);

    public IslandRecipe Island(CityTheme theme, int worldSeed, int key, int turn)
    {
        if (!byTheme.TryGetValue(theme.id, out var known)) return land.Island(theme, worldSeed, key, turn);
        return FreshIsland.Shape(known.recipe.land, LandFirstCities.SeedOf(known.recipe.seed, worldSeed, key, turn)).recipe;
    }

    public LaidFirst Lay(IslandShape shape, CityOrder order) => byTheme.TryGetValue(order.theme.id, out var known) ? Laid(shape, order, known.recipe, out _) : land.Lay(shape, order);

    public ShipsMade Ships(CityPlan plan) => plan.ships == null ? null : HulkBodies.Of(new HulkCity(byTheme[plan.ships.kind].recipe, plan.ships), plan);

    public static LaidFirst Laid(IslandShape shape, CityOrder order, HulkRecipe recipe, out List<string> refused)
    {
        refused = new List<string>();
        var city = new HulkCity(shape, order.weatherFrom, order.key, recipe);
        if (!city.Moored)
        {
            refused.Add(city.NoWater);
            return null;
        }
        foreach (var p in new HulkPromises(city).all)
            if (p.wrong.Count > 0) refused.Add($"{p.name}: {p.wrong[0]}{(p.wrong.Count > 1 ? $" and {p.wrong.Count - 1} more" : "")}");
        if (refused.Count > 0) return null;
        var read = new LandRead(city.land);
        var ground = new FirstGround { land = city.land.worn, streams = new StreamCells(read.toStream, read.overStream) { runs = city.land.Runs } };
        var plan = HulkTold.Of(city, order);
        var on = new IslandShape(shape.recipe) { worn = ground, beds = new StreetBeds() };
        if (plan.slip != null)
        {
            plan.slip.depth = CityYard.Depth(on, plan.slip.foot);
            plan.slip.wayOut.AddRange(CityYard.WayOut(on, plan, plan.slip.foot));
            if (!plan.slip.Holds) refused.Add($"no way out of the breaking yard, {plan.slip.depth:0.0} m of water at its end");
        }
        return refused.Count > 0 ? null : new LaidFirst { plan = plan, ground = ground, beds = on.beds, works = new List<Earthwork>() };
    }
}
