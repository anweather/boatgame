// The process started as the play build's whole game is (brief 601): the words of all its ten start files, but for those that say where and when one begins, given before anything of the game is asked, more words after them by HELD_WITH (636), the cities, the castles, the valley, the near isle and the cliffs handed to the islands' world as the game hands them.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

public static class PlayedStart
{
    public static string Root()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets"))) d = d.Parent;
        return d.FullName;
    }

    public const string With = "HELD_WITH", Without = "HELD_WITHOUT";
    const string StartFolder = "docs/work/reviews/seventh-build/folder", WholeGame = "1 The whole game.cmd";
    static readonly string[] WhereOneStarts = { "-aboard", "-new-game", "-start-hour", "-day-minutes", "-castle-start", "-castle-town-start", "-valley-start", "-great-fall-start", "-plank-walk-start", "-dam-start", "-city-above-the-clouds", "-city-in-the-cave", "-city-under-the-sea", "-sail-in", "-sail-in-ship", "-sail-in-bay" };

    static List<List<string>> Switches(string file)
    {
        var all = new List<List<string>>();
        foreach (string word in File.ReadAllLines(file).Single(l => l.StartsWith("start ")).Split('"')[4].Split(' ', StringSplitOptions.RemoveEmptyEntries).TakeWhile(w => w != "-save-folder"))
            if (word[0] == '-') all.Add(new List<string> { word });
            else all[^1].Add(word);
        return all;
    }

    static string[] Words()
    {
        var files = Directory.GetFiles(Path.Combine(Root(), StartFolder), "*.cmd").OrderBy(f => Path.GetFileName(f) != WholeGame).ThenBy(f => f, StringComparer.Ordinal);
        return files.SelectMany(Switches).GroupBy(s => s[0]).Where(s => !WhereOneStarts.Contains(s.Key)).SelectMany(s => s.First()).Except(More(Without)).ToArray();
    }

    static string[] More(string named) => (Environment.GetEnvironmentVariable(named) ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

    static List<(string, string)> Texts(string folder) => Directory.GetFiles(folder, "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();

    [ModuleInitializer]
    internal static void Given()
    {
        typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, AllNew.Started(Words().Prepend("Boat").Concat(More(With)).ToArray(), true));
        string kept = Path.Combine(Root(), "unity/Assets/Resources"), recipes = Path.Combine(kept, CityRecipes.Folder);
        LandFirst.By = new HulkCitiesFirst(new LandFirstCities(Texts(recipes), File.ReadAllText(Path.Combine(recipes, LandFirstCities.Chosen + ".txt")), CityRecipes.TownsKept()), Texts(Path.Combine(kept, HulkRecipe.Folder)));
        PlanFacesFilled.Fill();
        BrokenCliffsStep.Folder = Path.Combine(Root(), "unity/Assets/StreamingAssets", WallSets.FolderName);
        HomeVillageLaid.Fill();
        MadeIslands.TownStands = CityStands.Of;
        CliffsAnswered.Fill();
        Tell(IslandWorld.Current);
    }

    public static NearIsleLaid Near { get; private set; }

    public static IslandWorld Tell(IslandWorld world)
    {
        world.MakeTheCay(CaySwitch.On(CommandLine.Given));
        world.PlantHome(HomePlantedSwitch.On);
        ValleyIsleDress.HandIn(world, Path.Combine(Root(), "unity/Assets/StreamingAssets/ValleyIsle"), RiverSwitch.OnIn(CommandLine.Given), true);
        new CastleHanded(world, () => new CastlePlan(CastleRecipe.Kept("castle"))).HandIn();
        new CastleIslesHanded(world).HandIn();
        new DamIslesHanded(world).HandIn();
        world.Assets = Path.Combine(Root(), "unity/Assets/StreamingAssets");
        Near = NearIsleHanded.HandInLaid(world);
        return world;
    }
}
