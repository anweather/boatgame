using UnityEngine;

// A whole fresh city (#1792): the eight steps one after the other from an island and where its weather comes from, each kept so it can be drawn alone. The same island gives the same city.
public sealed class FreshCity
{
    public readonly FreshLand land;
    public readonly LandRead read;
    public readonly Districts districts;
    public readonly MainWays ways;
    public readonly Levelled level;
    public readonly SideStreets streets;
    public readonly FreshPlots plots;
    public readonly FreshLife life;

    public FreshCity(IslandShape shape, Vector2 weatherFrom, int seed, CityRecipe recipe) : this(shape, weatherFrom, seed, recipe, LifeFirst.Of(recipe)) { }

    public FreshCity(IslandShape shape, Vector2 weatherFrom, int seed, CityRecipe recipe, bool lifeFirst)
    {
        shape.recipe.folded = recipe.land.body && lifeFirst;
        land = new FreshLand(shape, weatherFrom, recipe);
        read = new LandRead(land, lifeFirst);
        districts = new Districts(read);
        ways = new MainWays(districts);
        level = new Levelled(ways);
        streets = new SideStreets(level);
        plots = new FreshPlots(streets);
        life = new FreshLife(plots, recipe.name, seed);
    }

    public FreshCity(FreshCity city, TownSite site, CityRecipe recipe, int seed)
    {
        land = new FreshLand(city.land, site, recipe);
        read = new LandRead(city.read, land, site);
        districts = new Districts(read);
        ways = new MainWays(districts);
        level = new Levelled(ways);
        streets = new SideStreets(level);
        plots = new FreshPlots(streets);
        life = new FreshLife(plots, recipe.name, seed);
    }

    public CityPlan Plan => life.plan;
}
