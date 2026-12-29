// Whether what grows and lives on an island comes before its city (#1807, -life-first): off, every island and every city is as it was to the bit. It is asked for the lands that have it (Of), the green downs alone as yet, where the chalk city stands.
public static class LifeFirst
{
    public const string Flag = "-life-first", Land = "downs";

    public static bool On => CommandLine.Has(Flag);

    public static bool Has(LandRecipe land) => land.biome == Land;

    public static bool Of(CityRecipe recipe) => On && Has(recipe.land);
}
