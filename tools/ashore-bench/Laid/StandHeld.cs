// What an island leaves behind in memory once it is let go (brief 561, StandWait): `ashorelaid.dll stand-held <seed> <key,key,...> [switches]` flies over them one after another as the game makes and lets go, and says the managed memory with each standing and after it was left; `--kept` with their files written; `--wait` holds the program at the end for a dump of its heap.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public static partial class StandWait
{
    static double Held()
    {
        for (int k = 0; k < 3; k++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        return GC.GetTotalMemory(true) / 1048576.0;
    }

    public static int Left(int seed, string[] keys, bool wait, bool kept = false)
    {
        AsTheGame();
        string at = kept ? KeptIn("stand-held") : null;
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use(true);
        var placed = source.PlacedIn(seed);
        var world = IslandWorld.Current;
        world.FocusSeed = seed;
        world.Focus = new Vector2(0f, 9000000f);
        Console.WriteLine($"the world laid: {Held():0} MB");
        foreach (string key in keys)
        {
            source.Only = int.Parse(key);
            Stood(source, seed, placed.First(p => p.key == source.Only));
            world.Focus = new Vector2(0f, 9000000f);
            source.LetGoFarFrom(world.Focus);
            Console.WriteLine($"{key} left behind: {Held():0} MB; {source.Holding()}");
        }
        if (wait) Thread.Sleep(60000);
        if (kept) System.IO.Directory.Delete(at, true);
        return 0;
    }

    static void Stood(MadeIslands source, int seed, PlacedIsland p)
    {
        IslandWorld.Current.Focus = p.centre;
        var into = new List<IslandPlan>();
        do
        {
            Thread.Sleep(20);
            into.Clear();
            source.In(seed, p.i, p.j, into);
        } while (source.Failed == null && (into[0].outline || into[0].coarse));
        var island = new RaisedIsland(into[0], seed);
        LowWork.Run(() =>
        {
            foreach (var step in RaisingStep.ByMake) step.Make(island);
        }).Wait();
        Console.WriteLine($"{p.key} {p.recipe.biome.id} whole and made: {Held():0} MB");
        island.Kept.LetGo();
        if (WorkKept.On) Settled(island);
        RaisingStep.TakeAllBack(island);
    }
}
