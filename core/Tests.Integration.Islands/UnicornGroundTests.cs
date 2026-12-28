using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The unicorn's ground as the game makes it (K45, #1802): its island raised with its broken cliffs, its planting let go, and only then its ground asked for: it still knows every trunk, stone and log that stands there, no place it may walk is inside one, no print is, and it still has its nights.
[NonParallelizable, Property("Alone", "turns the broken cliffs and the islands' own plants on for every island made while it runs, and puts its own islands' world in place")]
public class UnicornGroundTests
{
    IslandWorld before;
    (bool plants, bool cliffs, string folder) was;

    [SetUp]
    public void On()
    {
        was = (IslandPlantsSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder);
        before = IslandWorld.Use(new IslandWorld());
        IslandPlantsSwitch.On = BrokenCliffsStep.On = true;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Walls();
    }

    [TearDown]
    public void AsItWas()
    {
        CliffsHanded.AnsweredBy(null);
        MadeIslands.Stop();
        IslandWorld.Use(before);
        (IslandPlantsSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder) = was;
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

    static System.Func<Vector2, bool> Inside(List<Vector3> solids)
    {
        const float Wide = 8f;
        var near = solids.ToLookup(s => (Mathf.FloorToInt(s.x / Wide), Mathf.FloorToInt(s.y / Wide)));
        return at =>
        {
            var (x, y) = (Mathf.FloorToInt(at.x / Wide), Mathf.FloorToInt(at.y / Wide));
            return Enumerable.Range(0, 9).Any(k => near[(x + k % 3 - 1, y + k / 3 - 1)].Any(s => (new Vector2(s.x, s.y) - at).sqrMagnitude < s.z * s.z));
        };
    }

    static RaisedIsland LetGoAsInPlay(int world, PlacedIsland there, MadeIslands source, out List<PlantedPiece> stood)
    {
        source.Only = there.key;
        var found = new List<IslandPlan>();
        source.In(world, there.i, there.j, found);
        var island = new RaisedIsland(found[0], world);
        Assert.Throws<System.InvalidOperationException>(() => LegendIsle.Solids(island), "asked before its plants are made, it says so");
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        stood = IslandPlantsStep.Whole(island).Where(p => p.stem > 0f || WalkedRound.Lies(p.kind)).ToList();
        IslandPlantsStep.LetGo(island);
        Assert.IsNull(island.Of<IslandPlantsStep.Made>().planting);
        return island;
    }

    static int Known(List<Vector3> solids, List<PlantedPiece> stood, string what, System.Func<PlantedPiece, bool> of)
    {
        var at = solids.Select(s => new Vector2(s.x, s.y)).ToHashSet();
        var all = stood.Where(of).ToList();
        Assert.IsNotEmpty(all, what);
        Assert.AreEqual(all.Count, all.Count(p => at.Contains(p.Local)), $"{what} its ground knows of");
        return all.Count;
    }

    [TestCase(1, 534577264)]
    [TestCase(2, 538116240)]
    [TestCase(1, 538116176, TestName = "OfABigIslandWorkedOutBySquares")]
    public void ItsGroundKnowsAllThatStandsOnceThePlantingIsLetGo(int world, int key)
    {
        var source = MadeIslands.Use(IslandWorld.Current);
        var there = IslandLayout.All(world, IslandWorld.Current.HandMade(world)).First(p => p.key == key);
        var island = LetGoAsInPlay(world, there, source, out var stood);
        var solids = LegendIsle.Solids(island);
        int trunks = Known(solids, stood, "trunks", p => p.stem > 0f), stones = Known(solids, stood, "stones", p => p.kind == IslandPlant.GreyStones), logs = Known(solids, stood, "logs", p => p.kind == IslandPlant.MossLog);

        var inside = Inside(solids);
        var shape = ((MadeGround)island.plan.made).shape;
        var ground = LegendIsle.Walked(shape, island, solids);
        var open = Enumerable.Range(0, ground.Cells).Where(ground.Open).Select(ground.At).ToList();
        Assert.IsNotEmpty(open);
        Assert.IsEmpty(open.Where(inside), "a place it may walk, inside what stands there");

        var isle = LegendIsle.Of(world, there, shape, source.SitesOf(world, key), island, PaceSettings.Default, 0f, LegendSettings.Default);
        Assert.AreEqual(solids.Count, isle.solids.Count);
        var unicorn = isle.unicorn;
        var nights = Enumerable.Range(1, 30).Select(k => unicorn.On(k)).Where(t => t != null).ToList();
        Assert.That(nights.Count, Is.InRange(8, 12), "it still has its nights");
        Assert.IsEmpty(nights.SelectMany(t => t.prints).Select(p => p.at).Where(inside), "a hoofprint inside what stands there");
        TestContext.Out.WriteLine($"world {world}, island {key}: {trunks} trunks, {stones} stones, {logs} logs; {open.Count} places to walk; {nights.Count} nights in 30, {nights.Sum(t => t.prints.Count)} prints");
    }
}
