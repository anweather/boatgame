// What islands weigh on the disk (brief 572, StandWait): `ashorelaid.dll stand-disk <seed> <how many> [--every <n>] [switches]` makes the islands nearest home (every nth of them), keeps each as the game does, and says how large its files are, a line an island by its kind, then what each part of the land's file takes over all of them.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static partial class StandWait
{
    public static int Weighed(int seed, int many, int every)
    {
        AsTheGame();
        IslandWorld.Use(new IslandWorld());
        var keys = MadeIslands.Use().PlacedIn(seed).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Where((_, k) => k % every == 0).Take(many).Select(p => (p.key, p.recipe.biome.id, p.recipe.radius)).ToList();
        var parts = new Dictionary<string, long>();
        var sizes = new List<double>();
        foreach (var (key, kind, radius) in keys)
        {
            string at = KeptIn("stand-disk");
            var (island, _) = MadeOnce(seed, key);
            Settled(island);
            RaisingStep.TakeAllBack(island);
            foreach (var (part, bytes) in island.Kept.Weighed()) parts[part] = parts.GetValueOrDefault(part) + bytes;
            string own = Directory.GetFiles(at, $"*k{key}-*{IslandsKept.Extension}", SearchOption.AllDirectories).FirstOrDefault();
            double shape = own == null ? 0.0 : new FileInfo(own).Length / 1048576.0, land = OnDisk(RockKept.Folder) / 1048576.0;
            sizes.Add(shape + land);
            Console.WriteLine($"{key}\t{kind}\tradius {radius:0}\tshape {shape:0.00}\tland {land:0.00}\tMB");
            Directory.Delete(at, true);
        }
        sizes.Sort();
        Console.WriteLine($"{sizes.Count} islands: {sizes.Average():0.00} MB each, the middle one {sizes[sizes.Count / 2]:0.00}, the largest {sizes[^1]:0.00}, a hundred {100 * sizes.Average():0}");
        foreach (var (part, bytes) in parts.OrderByDescending(p => p.Value)) Console.WriteLine($"  {part}: {bytes / 1048576.0 / sizes.Count:0.000} MB an island");
        return 0;
    }
}
