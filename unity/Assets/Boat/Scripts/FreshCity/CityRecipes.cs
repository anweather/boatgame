using System;
using System.IO;

// Where the cities' recipes are kept (#1794): Resources/CityRecipes/<kind>.json, found from wherever a tool stands; the game reads the same file as a resource and hands its text to RecipeRead. Beside it what a recipe's names stand for in the game: its city's theme.
public static class CityRecipes
{
    public const string Folder = "CityRecipes";

    public static CityTheme ThemeOf(CityRecipe recipe) => CityThemes.Find(recipe.theme);

    public static bool HasThing(CityTheme theme, string kind)
    {
        var kit = CityThemes.KitOf(theme);
        return kit != null && kit.StreetPiece(kind) != null;
    }

    public static CityRecipe Kept(string kind)
    {
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            for (var up = new DirectoryInfo(start); up != null; up = up.Parent)
            {
                string file = Path.Combine(up.FullName, "unity/Assets/Resources", Folder, kind + ".json");
                if (File.Exists(file)) return RecipeRead.Of(File.ReadAllText(file), kind + ".json");
            }
        throw new FileNotFoundException($"no recipe {kind}.json in Resources/{Folder}");
    }
}
