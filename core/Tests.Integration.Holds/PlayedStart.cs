// The process started as the play build's whole game is (brief 601): the words of its start file given before anything of the game is asked, more words after them by HELD_WITH (636), the cities, the castles, the valley, the near isle and the cliffs handed to the islands' world as the game hands them.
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
    const string StartFolder = "docs/work/reviews/sixth-build/folder", StartFile = "1 The whole game.cmd";

    static string[] Words() => File.ReadAllLines(Path.Combine(Root(), StartFolder, StartFile)).Single(l => l.StartsWith("start ")).Split('"')[4].Split(' ', StringSplitOptions.RemoveEmptyEntries).TakeWhile(w => w != "-save-folder").Except(More(Without)).ToArray();

    static string[] More(string named) => (Environment.GetEnvironmentVariable(named) ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

    static List<(string, string)> Texts(string folder) => Directory.GetFiles(folder, "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();

    [ModuleInitializer]
    internal static void Given()
    {
        typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, AllNew.Started(Words().Prepend("Boat").Append("-sea-on-the-way").Concat(More(With)).ToArray(), true));
        string kept = Path.Combine(Root(), "unity/Assets/Resources"), recipes = Path.Combine(kept, CityRecipes.Folder);
        LandFirst.By = new HulkCitiesFirst(new LandFirstCities(Texts(recipes), File.ReadAllText(Path.Combine(recipes, LandFirstCities.Chosen + ".txt")), CityRecipes.TownsKept()), Texts(Path.Combine(kept, HulkRecipe.Folder)));
        PlanFacesFilled.Fill();
        BrokenCliffsStep.Folder = Path.Combine(Root(), "unity/Assets/StreamingAssets", WallSets.FolderName);
        HomeVillageLaid.Fill();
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
        Near = NearIsleHanded.HandInLaid(world);
        return world;
    }
}
