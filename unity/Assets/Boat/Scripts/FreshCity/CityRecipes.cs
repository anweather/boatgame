using System;
using System.Collections.Generic;
using System.IO;

// Where the cities' recipes are kept (#1794): Resources/CityRecipes/<kind>.json. The game sets Text to read them as it reads any resource; a tool finds the folder from where it stands. Each is read once.
public static class CityRecipes
{
    public const string Folder = "CityRecipes", Chalk = "chalk";

    public static Func<string, string> Text = FromTheFolder;

    static readonly Dictionary<string, CityRecipe> read = new();

    public static CityRecipe Find(string kind)
    {
        lock (read) return read.TryGetValue(kind, out var known) ? known : read[kind] = RecipeRead.Of(Text(kind), kind + ".json");
    }

    static string FromTheFolder(string kind)
    {
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            for (var up = new DirectoryInfo(start); up != null; up = up.Parent)
            {
                string file = Path.Combine(up.FullName, "unity/Assets/Resources", Folder, kind + ".json");
                if (File.Exists(file)) return File.ReadAllText(file);
            }
        throw new FileNotFoundException($"no recipe {kind}.json in Resources/{Folder}");
    }
}
