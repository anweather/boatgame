// This project's process starts as a player's build does: every new part on (AllNew), given before anything of the game is asked, so each switch kept in a static reads as it does in play. A process of its own, for no other test wants them all.
using System.Reflection;
using System.Runtime.CompilerServices;

static class AsAPlayerStarts
{
    [ModuleInitializer]
    internal static void Given()
    {
        var given = typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);
        given.SetValue(null, AllNew.Started(new[] { "Boat", AllNew.Flag }));
        HomeVillageLaid.Fill();
    }
}
