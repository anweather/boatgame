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

    public FreshCity(IslandShape shape, Vector2 weatherFrom, string name, int seed, CityRecipe recipe = null)
    {
        land = new FreshLand(shape, weatherFrom, recipe);
        read = new LandRead(land);
        districts = new Districts(read);
        ways = new MainWays(districts);
        level = new Levelled(ways);
        streets = new SideStreets(level);
        plots = new FreshPlots(streets);
        life = new FreshLife(plots, name, seed);
    }

    public CityPlan Plan => life.plan;
}
