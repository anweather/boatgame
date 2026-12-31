using System.IO;
using UnityEngine;

// The valley isle handed to the islands' plan as the game loads (I24, D55): before the scene loads, in every world and with the island maker's islands on or off, its file is read from StreamingAssets/ValleyIsle, dressed by the island maker (ValleyIsleDress) and set as the world's IslandWorld.ValleyGround, so IslandPlan.Near hands it out from then on; how long the read and the dress took is logged.
public static class ValleyIsleInPlay
{
    public static float Seconds { get; private set; }

    public static string Folder => Path.Combine(Application.streamingAssetsPath, "ValleyIsle");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void Begin()
    {
        string folder = Folder;
        var world = IslandWorld.Current;
        world.ReadsTheValley(LowWork.First(() => HandIn(world, folder)));
    }

    static void HandIn(IslandWorld world, string folder)
    {
        double began = GameClock.WorkerSeconds;
        try
        {
            var dress = ValleyIsleDress.HandIn(world, folder, RiverSwitch.OnIn(CommandLine.Given), WornValleySwitch.OnIn(CommandLine.Given), ValleyRockSwitch.In(CommandLine.Given));
            Seconds = (float)(GameClock.WorkerSeconds - began);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "VALLEY ISLE handed in: read and dressed ({0}, {1} places) in {2:0.00} s", dress.biome.id, dress.places.Count, Seconds));
        }
        catch (System.Exception e)
        {
            Debug.LogError("VALLEY ISLE not handed in: " + e.Message);
        }
    }
}
