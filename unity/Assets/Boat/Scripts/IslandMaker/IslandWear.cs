// Whether the made islands are worn by their age and their weather side (experiment #1301, off by default; -island-age turns it on): each placed island's recipe takes its age (IslandRecipe.AgeOf) and the world's weather side (WorldSites.WeatherFrom), and IslandShape cuts its valleys from them.
public static class IslandWear
{
    public const string Asked = "-island-age";

    public static bool On;

    public static bool Given(string[] args) => System.Array.IndexOf(args, Asked) >= 0;

    public static IslandRecipe Of(IslandRecipe recipe, int worldSeed) => On ? recipe.Worn(WorldSites.WeatherFrom(worldSeed)) : recipe;
}
