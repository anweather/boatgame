using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Islands raised with their cliffs broken (#1660, -broken-cliffs) as the game makes them, all but the drawing: the hole left out of the ground near and far, what grows and lies there on the new top, the birds on the new ledges, the far island's outline where the near skin's is, and nothing of it with the switch off.
[NonParallelizable, Property("Alone", "turns the broken cliffs on for every island made while it runs, and puts its own islands' world in place")]
public class BrokenCliffsRaisedTests
{
    static readonly Dictionary<string, RaisedIsland> raised = new();
    IslandWorld before;

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    [OneTimeSetUp]
    public void On()
    {
        before = IslandWorld.Use(new IslandWorld(new IslandOptions(homeGrown: true)));
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder();
        BrokenCliffsStep.On = true;
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        BrokenCliffsStep.On = false;
        BrokenCliffsStep.Folder = null;
        CliffsHanded.AnsweredBy(null);
        IslandWorld.Use(before);
        raised.Clear();
    }

    static IslandPlan Plan(int key)
    {
        var source = MadeIslands.Use(IslandWorld.Current);
        var p = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).First(q => q.key == key);
        source.Only = key;
        var found = new List<IslandPlan>();
        source.In(1, p.i, p.j, found);
        return found[0];
    }

    static RaisedIsland Raised(string which)
    {
        if (raised.TryGetValue(which, out var had)) return had;
        var island = new RaisedIsland(which == "home" ? IslandPlan.Home(1) : Plan(int.Parse(which)), 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var g = island.Of<BrokenCliffsStep.Made>();
        long bytes = g.coarse.Sum(p => (long)p.Bytes) + g.middle.Sum(p => (long)p.Bytes) + g.cores.Sum(c => (long)c.Bytes), solids = g.feet.Sum(f => 12L * f.at.Length + 2L * f.tris.Length);
        TestContext.Out.WriteLine($"{which}: {g.cliffs.holes} squares of ground left out, {g.coarse.Length} chunks at 4 m, {g.middle.Length} at 2 m, {bytes / 1e6:0.0} MB drawn and {solids / 1e6:0.0} MB solid kept");
        return raised[which] = island;
    }

    const string Jungle = "537591792";

    [TestCase("home")]
    [TestCase(Jungle)]
    public void TheGroundLeavesOutTheHoleNearAndFar(string which)
    {
        var island = Raised(which);
        var ground = island.Of<GroundStep.Made>();
        var cliffs = island.Of<BrokenCliffsStep.Made>().cliffs;
        Assert.IsTrue(island.plan.Broken);
        Assert.Greater(cliffs.holes, 1000);
        float shut = island.step * 0.02f;
        bool InHole(Vector3 a, Vector3 b, Vector3 c)
        {
            var m = (a + b + c) / 3f;
            return cliffs.InHole(m.x, m.z) && cliffs.InHole(m.x + shut, m.z + shut);
        }
        for (int t = 0; t < ground.tris.Length; t += 3) Assert.IsFalse(InHole(island.verts[ground.tris[t]], island.verts[ground.tris[t + 1]], island.verts[ground.tris[t + 2]]));
        for (int t = 0; t < ground.farTris.Length; t += 3) Assert.IsFalse(InHole(ground.farVerts[ground.farTris[t]], ground.farVerts[ground.farTris[t + 1]], ground.farVerts[ground.farTris[t + 2]]));
        Assert.AreEqual(ground.farVerts.Length, ground.farNormals.Length);
        Assert.AreEqual(ground.farVerts.Length, ground.farColors.Length);
        if (island.plan.made != null) Assert.AreEqual(ground.farVerts.Length, ground.farLooks.Length);
    }

    [TestCase("home")]
    [TestCase(Jungle)]
    public void WhatGrowsAndLiesOnBrokenGroundIsOnItsTop(string which)
    {
        var island = Raised(which);
        var cliffs = island.Of<BrokenCliffsStep.Made>().cliffs;
        var plants = island.Of<PlantsStep.Made>();
        var at = plants.beach.Select(p => p.at).Concat(plants.inland.Select(p => p.at)).Concat(plants.flora.Select(p => p.at)).ToList();
        int moved = 0;
        foreach (var p in at)
        {
            if (!cliffs.Changed(p.x, p.z)) continue;
            moved++;
            Assert.Less(Mathf.Abs(p.y - cliffs.TopAt(p.x, p.z)), 1.2f, $"a plant at {p}, the rock's top {cliffs.TopAt(p.x, p.z)}");
        }
        foreach (var r in island.Of<RocksStep.Made>().rocks.rocks) Assert.IsFalse(cliffs.Changed(r.at.x, r.at.z), $"an old rock at {r.at} on broken ground");
        int trees = 0;
        float off = 0f;
        foreach (var t in island.Of<BrokenCliffsStep.Made>().trees ?? new List<ForestTrees.Tree>())
        {
            if (!cliffs.InHole(t.Local.x, t.Local.y)) continue;
            trees++;
            off = Mathf.Max(off, Mathf.Abs(cliffs.TopAt(t.Local.x, t.Local.y) - cliffs.Drawn(t.Local.x, t.Local.y)));
        }
        foreach (var p in island.Of<PalmsStep.Made>().palms) Assert.IsFalse(cliffs.Changed(p.Foot.x, p.Foot.y) && Mathf.Abs(cliffs.TopAt(p.Foot.x, p.Foot.y) - cliffs.Drawn(p.Foot.x, p.Foot.y)) > 0.3f, "a palm's ground was cut away");
        TestContext.Out.WriteLine($"{which}: {at.Count} plants, {moved} of them on broken ground; {trees} trees by the cliffs, their ground moved {off:0.00} m at most");
        Assert.Less(off, 0.31f);
    }

    [Test]
    public void TheBirdsSitOnTheNewLedges()
    {
        var island = Raised(Jungle);
        var cliffs = island.Of<BrokenCliffsStep.Made>().cliffs;
        var colonies = new List<Colony>();
        Colony.Of(island.plan, colonies);
        int sitting = 0, ledges = 0;
        foreach (var c in colonies)
            for (int b = 0; b < c.count; b++)
            {
                var now = c.At(b, 0f, 100.0, 0f);
                if (!now.perched) continue;
                sitting++;
                float x = now.at.x - island.plan.centre.x, z = now.at.z - island.plan.centre.y;
                float top = Mathf.Max(0.4f, island.plan.Standing(new Vector2(now.at.x, now.at.z)));
                Assert.Less(Mathf.Abs(now.at.y - top), 0.5f, $"a {c.kind.name} sits {now.at.y - top:0.0} m off the ground under it");
                if (cliffs.Changed(x, z)) ledges++;
            }
        TestContext.Out.WriteLine($"{colonies.Count} colonies, {sitting} birds sitting, {ledges} on broken rock");
        Assert.Greater(sitting, 0);
    }

    [Test]
    public void NothingOfItWithTheSwitchOff()
    {
        BrokenCliffsStep.On = false;
        try
        {
            var plan = IslandPlan.Wreck(1);
            var island = new RaisedIsland(plan, 1);
            foreach (var step in RaisingStep.ByMake) step.Make(island);
            Assert.IsNull(island.Of<BrokenCliffsStep.Made>().cliffs);
            Assert.IsFalse(plan.Broken);
        }
        finally { BrokenCliffsStep.On = true; }
    }
}
