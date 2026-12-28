using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A city of lashed hulks from its recipe (#1794), in the order it was made: the water read and the place found (HulkWater), the pack laid in its own frame (HulkPack), and set on the sea bows to the swell that place gets. Swell is that swell in the quarter's own terms, Burns the side the smoke is carried to.
public sealed class HulkCity
{
    public readonly HulkRecipe recipe;
    public readonly FreshLand land;
    public readonly HulkWater water;
    public readonly HulkWater.Place place;
    public readonly HulkPack pack;

    public HulkLandingPlan Plan => pack.plan;

    public HulkCity(IslandShape shape, Vector2 weatherFrom, int seed, HulkRecipe recipe)
    {
        this.recipe = recipe;
        var asked = new CityRecipe { land = recipe.land };
        asked.read.shipDeep = recipe.water.ships;
        land = new FreshLand(shape, weatherFrom, asked);
        water = new HulkWater(land, null, recipe);
        var tried = new HulkPack(recipe, seed, 1);
        var all = tried.plan.buildings.Select(b => b.at).Concat(tried.plan.ways.SelectMany(w => w.line)).ToList();
        Vector2 low = new(all.Min(p => p.x), all.Min(p => p.y)), high = new(all.Max(p => p.x), all.Max(p => p.y));
        place = water.Best(low, high, p => Vector2.Distance(p, HulkLanding.FlagAt) < 26f ? recipe.water.deepest : recipe.water.deep);
        var carried = -land.weatherFrom;
        pack = Vector2.Dot(carried, place.east) >= 0f ? tried : new HulkPack(recipe, seed, -1);
        HulkShoreWalk.Lay(pack, p => water.Under(place.World(p)));
    }

    public HulkSwell Swell(float phase) => new(place.swell * 0.5f, recipe.water.length, phase * recipe.water.length);

    public Vector3 World(Vector3 local)
    {
        var p = place.World(new Vector2(local.x, local.z));
        return new Vector3(p.x, local.y, p.y);
    }

    public Quaternion Turn => Quaternion.Euler(0f, place.Turn, 0f);

    public static float NeedsUnder(SettlementBuilding b, HulkRecipe recipe) => b.kit == HulkLandingKit.Flagship ? recipe.water.deepest : b.kit is HulkLandingKit.Broadside or HulkLandingKit.HighStern ? recipe.water.deep : 2.2f;
}
