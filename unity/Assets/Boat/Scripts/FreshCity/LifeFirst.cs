// Whether what grows and lives on an island comes before its city (#1807, -life-first): off, every island and every city is as it was to the bit. It is asked for the lands that have a table of it (LandLife), which are those of every city made land first.
public static class LifeFirst
{
    public const string Flag = "-life-first";

    public static bool On => CommandLine.Has(Flag);

    public static bool Has(LandRecipe land) => LandLife.Known(land.biome);

    public static bool Of(CityRecipe recipe) => On && Has(recipe.land);
}
