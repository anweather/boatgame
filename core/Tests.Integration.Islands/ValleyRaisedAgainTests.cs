// The Valley Island started again and again on one PC (-worn-valley): its rock comes from the file handed with the game, what was worked out goes into the player's own folder, and each later start reads it from there and stands the same; a file with parts missing, as an earlier build wrote, is thrown away and made anew.
using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class ValleyRaisedAgainTests
{
    (string folder, string shipped, string walls, bool on, bool gorge, bool layers, IslandWorld world) before;
    string at;

    [SetUp]
    public void HandedIn()
    {
        before = (RockKept.Folder, RockKept.Shipped, BrokenCliffsStep.Folder, BrokenCliffsStep.On, GorgeSwitch.On, CliffLayersSwitch.On, IslandWorld.Current);
        at = Path.Combine(TestContext.CurrentContext.WorkDirectory, "valley-again-" + Guid.NewGuid().ToString("N"));
        (RockKept.Folder, RockKept.Shipped) = (at, null);
        (BrokenCliffsStep.Folder, BrokenCliffsStep.On, GorgeSwitch.On, CliffLayersSwitch.On) = (Streamed(WallSets.FolderName), true, true, true);
        WorkKept.CodeFrom(() => "the tests");
        CliffsAnswered.Fill();
    }

    [TearDown]
    public void PutBack()
    {
        WorkKept.CodeFrom(null);
        (RockKept.Folder, RockKept.Shipped, BrokenCliffsStep.Folder, BrokenCliffsStep.On, GorgeSwitch.On, CliffLayersSwitch.On, _) = before;
        IslandWorld.Use(before.world);
        if (Directory.Exists(at)) Directory.Delete(at, true);
    }

    static string Streamed(string name)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", name))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", name);
    }

    LandKept land;

    BrokenCliffsStep.Made Started(bool feet = false)
    {
        var world = IslandWorld.Use(new IslandWorld { OldLand = true, CliffFeet = feet });
        ValleyIsleDress.HandIn(world, Streamed("ValleyIsle"), true, true);
        var island = new RaisedIsland(world.Valley(1), 1);
        land = LandKept.Of(island.plan, 1);
        BrokenCliffsStep.Begin(island);
        foreach (var step in RaisingStep.ByMake)
            if (step is GroundStep or BrokenCliffsStep) step.Make(island);
        var made = island.Of<BrokenCliffsStep.Made>();
        made.later.Whole();
        return made;
    }

    static void Same(BrokenCliffs a, BrokenCliffs b)
    {
        Assert.That(b.hole, Is.EqualTo(a.hole));
        for (int k = 0; k < a.heights.Length; k++)
            if (a.HeapAt(k) != b.HeapAt(k)) Assert.Fail($"heaped otherwise at {k}");
    }

    static byte[] Told(BrokenCliffs cliffs) => Told(cliffs.Worked());

    [Test]
    public void TheValleyStandsTheSameAtItsFirstSecondAndThirdStart([Values] bool feet)
    {
        BrokenCliffsStep.Made first = Started(feet), second = Started(feet), third = Started(feet);
        Assert.That((first.read, second.read, third.read), Is.EqualTo((false, true, true)), "worked out, then read twice");
        var cliffs = ((IslandCliffs)first.rock).cliffs;
        Assert.That(cliffs.feet, Is.False, "its own broken rock has no such ground");
        Assert.That(cliffs.Worked().filled, Is.Not.Null);
        foreach (var later in new[] { second, third })
        {
            Assert.That(((IslandCliffs)later.rock).cliffs.feet, Is.False);
            Same(cliffs, ((IslandCliffs)later.rock).cliffs);
            Assert.That(Told(((IslandCliffs)later.rock).cliffs), Is.EqualTo(Told(cliffs)));
        }
    }

    static byte[] Told(RockWorked worked)
    {
        using var into = new MemoryStream();
        using (var w = new BinaryWriter(into)) w.Put(worked);
        return into.ToArray();
    }

    [Test]
    public void AFileWithPartsMissingIsMadeAnew()
    {
        var first = Started();
        var rock = (IslandCliffs)first.rock;
        var hurt = rock.cliffs.Worked();
        (hurt.bare, hurt.hollow, hurt.left, hurt.filled, hurt.fills) = (null, null, null, null, null);
        RockParts.Keep(land, first.asked, hurt, ((CliffChunks)rock.Chunks).Told(), first.noGrass);
        WorkKept.Written();
        var second = Started();
        Assert.That(second.read, Is.False);
        Same(rock.cliffs, ((IslandCliffs)second.rock).cliffs);
        Assert.That(Started().read, Is.True);
    }
}
