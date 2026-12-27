// This project's process starts as a player's build does: every new part on (AllNew), given before anything of the game is asked, so each switch kept in a static reads as it does in play, and the islands' world told of them as Islands.Awake tells it (the made cay, home planted, the near isle handed in). A process of its own, for no other test wants them all.
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

static class AsAPlayerStarts
{
    [ModuleInitializer]
    internal static void Given()
    {
        var given = typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);
        given.SetValue(null, AllNew.Started(new[] { "Boat", AllNew.Flag }));
        PlanFacesFilled.Fill();
        BrokenCliffsStep.Folder = Shipped(WallSets.FolderName);
        if (DinosaurSwitch.On) WildWoods.Settles = DinosaurIsle.Settle;
        HomeVillageLaid.Fill();
        Tell(IslandWorld.Current);
        Near = NearIsleHanded.HandInLaid(IslandWorld.Current);
    }

    static string Shipped(string folder)
    {
        var d = new DirectoryInfo(System.AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", folder))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", folder);
    }

    public static NearIsleLaid Near { get; private set; }

    public static IslandWorld Tell(IslandWorld world)
    {
        world.MakeTheCay(CaySwitch.On(CommandLine.Given));
        world.PlantHome(HomePlantedSwitch.On);
        return world;
    }
}
