using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;

// The start kept short (#1708), on a jungle of world 1, 281 m in radius, with its cliffs broken and its woods planted: only the far rock is made with the island and the near rock after it stands; the rock and the woods are to the bit what they were before the making was made quicker (Rock, taken with the cliffs' middle size in, #1661, which bites their edges on purpose), whether worked out or read from the files kept of them, and a file that is cut short is as good as none; and what the making uses up (memory passed through, and in the long set its time beside a plain sum's) grows by less than a tenth. The time is a coarse guard: its median of seven has been seen from 14.6 to 15.6 and its slowest at 17, which the limit stands on; the memory and the counts are exact to a hundredth. What a whole start costs: `dotnet run --project core/Islands -c Release -- start-cost home`.
[NonParallelizable, Property("Alone", "turns the broken cliffs and the islands' own plants on for every island made while it runs, puts its own islands' world in place and counts all the memory the process asks for")]
public class StartsQuicklyTests
{
    const int Jungle = 537460720;
    const string Rock = "f3a067f9871714a3";
    const double MegabytesThrough = 381, TimesThePlainSum = 16;
    const int BlocksFathomed = 3693, TilesHeld = 933;

    IslandWorld before;
    bool plants;
    string folder;

    [SetUp]
    public void On()
    {
        before = IslandWorld.Use(new IslandWorld());
        plants = IslandPlantsSwitch.On;
        IslandPlantsSwitch.On = true;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Walls();
        BrokenCliffsStep.On = true;
        folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "rock-kept-" + Guid.NewGuid().ToString("N"));
    }

    [TearDown]
    public void AsItWas()
    {
        WorkKept.CodeFrom(null);
        RockKept.Folder = RockKept.Shipped = null;
        BrokenCliffsStep.On = CliffLayersSwitch.On = false;
        BrokenCliffsStep.Folder = null;
        CliffsHanded.AnsweredBy(null);
        IslandPlantsSwitch.On = plants;
        MadeIslands.Stop();
        IslandWorld.Use(before);
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
    }

    static string Walls()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    static IslandPlan Plan()
    {
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = Jungle;
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).First(q => q.key == Jungle);
        var found = new List<IslandPlan>();
        source.In(1, placed.i, placed.j, found);
        return found[0];
    }

    static RaisedIsland Raised(IslandPlan plan)
    {
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        island.Kept.LetGo();
        return island;
    }

    static string PrintOf(RaisedIsland island)
    {
        MadeWhole.Fill(island);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        void Bits<T>(T[] all) where T : struct
        {
            hash.AppendData(BitConverter.GetBytes(all?.Length ?? -1));
            if (all != null) hash.AppendData(MemoryMarshal.AsBytes(all.AsSpan()));
        }
        var g = island.Of<BrokenCliffsStep.Made>();
        Bits(island.Of<GroundStep.Made>().tris);
        foreach (var p in g.kept.Concat(g.later.Whole()).OrderBy(p => (p.key.level, p.key.x, p.key.y, p.key.z)))
        {
            Bits(new[] { p.key.level, p.key.x, p.key.y, p.key.z });
            Bits(p.rock.corners);
            Bits(p.rock.tris);
            Bits(p.core.corners);
            Bits(p.core.tris);
            Bits(p.madeTurf);
            Bits(p.turfTris);
            Bits(p.solid?.at);
            Bits(p.solid?.tris);
        }
        int q = island.n - 1;
        Bits(Enumerable.Range(0, q * q).Select(k => g.bare(k % q, k / q)).ToArray());
        Bits(island.Of<IslandPlantsStep.Made>().planting.pieces.Select(p => p.at).ToArray());
        return Convert.ToHexString(hash.GetHashAndReset()).Substring(0, 16).ToLowerInvariant();
    }

    [Test]
    public void OnlyTheFarRockIsMadeWithTheIslandAndEveryStoneIsWhereItWas()
    {
        var island = Raised(Plan());
        var g = island.Of<BrokenCliffsStep.Made>();
        Assert.IsTrue(g.kept.All(p => p.key.level == CliffKey.Coarsest), "rock seen only from near is made before the island stands");
        Assert.AreEqual(g.rock.Chunks.At(CliffKey.Coarsest).Count, g.kept.Length);
        Assert.AreEqual(g.rock.Chunks.At(CliffKey.Feet).Count, g.later.Left);
        Assert.AreEqual(Rock, PrintOf(island), "a stone moved");
    }

    [Test]
    public void AnIslandReadFromItsFilesIsTheSameAndACutFileIsNone([Values(false, true)] bool inLayers)
    {
        CliffLayersSwitch.On = inLayers;
        RockKept.Folder = folder;
        WorkKept.CodeFrom(() => "the tests");
        var plan = Plan();
        var first = Raised(plan);
        Assert.IsFalse(first.Of<BrokenCliffsStep.Made>().read);
        string made = PrintOf(first);
        Assert.AreEqual(!inLayers, made == Rock);
        Assert.AreEqual(inLayers, ((IslandCliffs)first.Of<BrokenCliffsStep.Made>().rock).cliffs.layers != null);
        var files = Directory.GetFiles(folder, "*" + RockKept.Extension);
        Assert.AreEqual(4, files.Length, "the land with its rock, the woods, and the two ways up home's hill, which every island's plan asks for (655); only an island of 400 m or more makes its woods anew");
        TestContext.Out.WriteLine($"{files.Sum(f => new FileInfo(f).Length) / 1e6:0.0} MB kept");
        var second = Raised(plan);
        Assert.IsTrue(second.Of<BrokenCliffsStep.Made>().read);
        Assert.AreEqual(inLayers, ((IslandCliffs)second.Of<BrokenCliffsStep.Made>().rock).cliffs.layers != null);
        Assert.AreEqual(first.Of<BrokenCliffsStep.Made>().look.old, second.Of<BrokenCliffsStep.Made>().look.old);
        Assert.AreEqual(made, PrintOf(second), "read from its files");
        RockKept.Folder = folder + "-new";
        RockKept.Shipped = folder;
        Assert.IsTrue(Raised(plan).Of<BrokenCliffsStep.Made>().read, "read from the files that came with the game");
        Assert.IsFalse(Directory.Exists(RockKept.Folder));
        (RockKept.Folder, RockKept.Shipped) = (folder, null);
        foreach (string file in files) File.WriteAllBytes(file, File.ReadAllBytes(file).Take(5000).ToArray());
        var third = Raised(plan);
        Assert.IsFalse(third.Of<BrokenCliffsStep.Made>().read);
        Assert.AreEqual(made, PrintOf(third), "with its files cut short");
        Assert.IsTrue(Raised(plan).Of<BrokenCliffsStep.Made>().read, "a file cut short is not made again");
        WorkKept.CodeFrom(() => "the tests, a version on");
        Assert.IsFalse(Raised(Plan()).Of<BrokenCliffsStep.Made>().read, "another version's file");
    }

    [Test]
    public void AFullDiskIsNotFilledFurtherByHalfFiles()
    {
        RockKept.Folder = folder;
        for (int start = 0; start < 3; start++)
            RockKept.Write("a rock", w =>
            {
                w.Write(new byte[300000]);
                throw new IOException("There is not enough space on the disk.");
            });
        Assert.IsEmpty(Directory.GetFiles(folder), "nothing of what could not be written whole");
    }

    [Test]
    public void TheSwitchesOfOneMachineAloneMakeNoFilesOfTheirOwn()
    {
        var plain = WorkKept.Shaping(new[] { "C:/Boat/Boat.exe", "-all-new" });
        Assert.AreEqual(plain, WorkKept.Shaping(new[] { "D:/elsewhere/Boat.exe", "-logFile", "D:/a log/Boat.log", "-timestamps", "-screen-width", "1920", "-screen-height", "1080", "-all-new", "-started-new" }));
        Assert.AreNotEqual(plain, WorkKept.Shaping(new[] { "C:/Boat/Boat.exe", "-all-new", "-not", "trade" }));
        var asked = WorkKept.Shaping(new[] { "Boat.exe", "-town", "bone", "-old-land" });
        Assert.AreEqual(asked, WorkKept.Shaping(new[] { "Boat.exe", "-start-hour", "8.5", "-old-land", "-join-code", "BCD678", "-town", "bone" }), "nor the order they stand in, the hour or who is joined");
        Assert.AreNotEqual(asked, WorkKept.Shaping(new[] { "Boat.exe", "-town", "salt", "-old-land" }));
        Assert.AreNotEqual(asked, WorkKept.Shaping(new[] { "Boat.exe", "-town", "bone" }));
    }

    [Test]
    public void MakingAnIslandAsksForNoMoreMemoryThanATenthMore()
    {
        var plan = Plan();
        Raised(plan);
        long from = GC.GetTotalAllocatedBytes(true);
        Raised(plan);
        double through = (GC.GetTotalAllocatedBytes(true) - from) / 1e6;
        TestContext.Out.WriteLine($"{through:0} MB asked for");
        Assert.Less(through, MegabytesThrough * 1.1);
    }

    [Test]
    public void TheRockIsLookedIntoInNoMoreThanATenthMorePlaces()
    {
        var island = Raised(Plan());
        var cliffs = ((IslandCliffs)island.Of<BrokenCliffsStep.Made>().rock).cliffs;
        int tiles = cliffs.Hold(4f).Tiles + cliffs.Hold(2f).Tiles;
        TestContext.Out.WriteLine($"{cliffs.Fathomed} blocks of rock fathomed, {tiles} tiles of it asked what holds");
        Assert.Less(cliffs.Fathomed, BlocksFathomed * 1.1);
        Assert.Less(tiles, TilesHeld * 1.1);
        Assert.AreEqual(0, cliffs.Hold(1f).Tiles, "the finest rock is asked before anyone is near");
    }

    static double Seconds(Action work)
    {
        double from = Worked();
        work();
        return Worked() - from;
    }

    static double Worked() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static void PlainSum()
    {
        var sums = new float[600];
        LowWork.For(0, sums.Length, k =>
        {
            float sum = 0f;
            for (int i = 0; i < 30000; i++) sum += BrokenCliffs.Noise(i * 0.37f, k * 0.61f, 3);
            sums[k] = sum;
        });
    }

    [Test, Category("Long")]
    public void MakingAnIslandTakesNoMoreThanATenthLonger()
    {
        var plan = Plan();
        Raised(plan);
        PlainSum();
        var each = Enumerable.Range(0, 7).Select(_ => Seconds(() => Raised(plan)) / (0.5 * (Seconds(PlainSum) + Seconds(PlainSum)))).OrderBy(x => x).ToArray();
        TestContext.Out.WriteLine($"beside the plain sum: {string.Join(", ", each.Select(x => $"{x:0.00}"))}");
        Assert.Less(each[each.Length / 2], TimesThePlainSum * 1.1);
    }
}
