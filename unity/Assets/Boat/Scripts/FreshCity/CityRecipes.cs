using System;
using System.Collections.Generic;
using System.IO;

// Where the cities' recipes are kept (#1794): Resources/CityRecipes/<kind>.json, found from wherever a tool stands; the game reads the same file as a resource and hands its text to RecipeRead. Beside it what a recipe's names stand for in the game: its city's theme.
public static class CityRecipes
{
    public const string Folder = "CityRecipes";

    public static BuildingType TypeOf(CityTheme theme, string name)
    {
        foreach (var b in theme.buildings)
            if (b.name == name) return b;
        return CityThemes.Second(theme) is { } mark && mark.name == name ? mark : null;
    }

    public static CityTheme ThemeOf(CityRecipe recipe) => CityThemes.Find(recipe.theme);

    public static bool HasThing(CityTheme theme, string kind)
    {
        var kit = CityThemes.KitOf(theme);
        return kit != null && kit.StreetPiece(kind) != null;
    }

    public const string TownFolder = "TownRecipes";

    public static CityRecipe Kept(string kind) => RecipeRead.Of(TextOf(Folder, kind), kind + ".json");

    public static CityRecipe KeptTown(string kind, string town) => RecipeRead.Town(TextOf(Folder, kind), TextOf(TownFolder, kind + "-" + town), kind + "-" + town + ".json");

    public static string TextOfCity(string kind) => TextOf(Folder, kind);

    static string TextOf(string folder, string kind)
    {
        string file = Path.Combine(FolderOf(folder), kind + ".json");
        return File.Exists(file) ? File.ReadAllText(file) : throw new FileNotFoundException($"no recipe {kind}.json in Resources/{folder}");
    }

    public static List<(string file, string text)> TownsKept()
    {
        var files = Directory.GetFiles(FolderOf(TownFolder), "*.json");
        Array.Sort(files, string.CompareOrdinal);
        return new List<string>(files).ConvertAll(f => (Path.GetFileName(f), File.ReadAllText(f)));
    }

    static string FolderOf(string folder)
    {
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            for (var up = new DirectoryInfo(start); up != null; up = up.Parent)
                if (Path.Combine(up.FullName, "unity/Assets/Resources", folder) is var here && Directory.Exists(here)) return here;
        throw new DirectoryNotFoundException($"no folder Resources/{folder}");
    }
}
