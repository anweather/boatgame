// This project's process starts as the play build's whole game does (brief 559): the words of its start file given before anything of the game is asked, so each switch kept in a static reads as it does in play, and the castle town, the castle island and the cities made land first handed to the islands' world as the game hands them.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

static class EverythingOn
{
    public static string Root()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets"))) d = d.Parent;
        return d.FullName;
    }

    static string Folder => Path.Combine(Root(), "docs/work/reviews/seventh-build/folder");

    public static string[] WordsOf(string file)
    {
        string line = File.ReadAllLines(Path.Combine(Folder, file)).Single(l => l.StartsWith("start "));
        return line.Split('"')[4].Split(' ', StringSplitOptions.RemoveEmptyEntries).TakeWhile(w => w != "-save-folder").ToArray();
    }

    public static string[] Files => Directory.GetFiles(Folder, "*.cmd").Select(Path.GetFileName).OrderBy(f => f, StringComparer.Ordinal).ToArray();

    public const string Whole = "1 The whole game.cmd";

    static List<(string file, string text)> Texts(string folder) => Directory.GetFiles(folder, "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();

    [ModuleInitializer]
    internal static void Given()
    {
        typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, AllNew.Started(WordsOf(Whole).Prepend("Boat").Append("-sea-on-the-way").ToArray(), true));
        string kept = Path.Combine(Root(), "unity/Assets/Resources"), recipes = Path.Combine(kept, CityRecipes.Folder);
        var cities = Texts(recipes);
        LandFirst.By = new HulkCitiesFirst(new LandFirstCities(cities, File.ReadAllText(Path.Combine(recipes, LandFirstCities.Chosen + ".txt")), CityRecipes.TownsKept()), Texts(Path.Combine(kept, HulkRecipe.Folder)));
        Tell(IslandWorld.Current);
    }

    public static IslandWorld Tell(IslandWorld world)
    {
        new CastleHanded(world, () => new CastlePlan(CastleRecipe.Kept("castle"))).HandIn();
        new CastleIslesHanded(world).HandIn();
        new DamIslesHanded(world).HandIn();
        world.Assets = Path.Combine(Root(), "unity/Assets/StreamingAssets");
        return world;
    }
}
