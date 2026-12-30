// The ground has no hole beside its broken rock on worn land (#1770): seen first in the game, the sea through the pine island's hill beside its path. Every square taken out of the ground is covered by the pieces that are drawn, a worn gorge's and the cliffs' joined, and the bank under the ground's edge is shut by a drawn face; on the pine island plain, on every worn island of worlds 1 to 3 long.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the worn gorges on and its own islands' world in place")]
public class WornGorgeWholeTests
{
    const int Pines = 537460770, PinesWithNoGorge = 535756864, LooksLeft = 30, TallLeft = 8, BareLeft = 2;
    const float OpenShare = 0.004f;

    (bool gorge, bool on, string folder, IslandWorld world) before;

    [SetUp]
    public void Put()
    {
        before = (GorgeSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder, IslandWorld.Use(new IslandWorld()));
        GorgesAnswered.Fill();
        CliffsAnswered.Fill();
        (GorgeSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder) = (true, true, Folder());
        IslandWorld.Current.OldLand = true;
    }

    [TearDown]
    public void PutBack()
    {
        (GorgeSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder) = (before.gorge, before.on, before.folder);
        IslandWorld.Use(before.world);
    }

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    static RaisedIsland Raised(MadeIslands source, int world, PlacedIsland placed)
    {
        var into = new List<IslandPlan>();
        lock (source)
        {
            source.Only = placed.key;
            source.In(world, placed.i, placed.j, into);
        }
        var island = new RaisedIsland(into[0], world);
        foreach (var step in RaisingStep.ByMake)
            if (step is GroundStep) step.Make(island);
        return island;
    }

    static bool Shut(RaisedIsland island, IBrokenRock rock, int level, out string said)
    {
        var whole = new PiecesWhole(rock, island.n, island.step, island.plan.half, level);
        var edges = new EdgesWhole(rock, island.n, island.step, island.plan.half, level);
        said = $"{CliffKey.CellOf(level)} m: {whole}; {edges}";
        return whole.bare <= BareLeft && whole.most < CliffPacked.MostCorners && edges.tall <= TallLeft && edges.open <= LooksLeft + OpenShare * whole.places / 16;
    }

    [Test]
    public void ThePineIslandsHillIsWholeWhereItsGorgeAndItsCliffsMeet()
    {
        var source = MadeIslands.Use();
        var island = Raised(source, 1, source.PlacedIn(1).First(p => p.key == Pines));
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        Assert.IsInstanceOf<JoinedRock>(rock);
        for (int level = CliffKey.Feet; level <= CliffKey.Finest; level++)
        {
            bool shut = Shut(island, rock, level, out string said);
            TestContext.Out?.WriteLine(said);
            Assert.IsTrue(shut, said);
        }
    }

    [Test]
    public void TheRockOfAWornHillReadBackIsTheRockThatWasMade()
    {
        var source = MadeIslands.Use();
        var g = Raised(source, 1, source.PlacedIn(1).First(p => p.key == PinesWithNoGorge)).Of<BrokenCliffsStep.Made>();
        var made = ((IslandCliffs)g.rock).cliffs;
        var file = new MemoryStream();
        new BinaryWriter(file).Put(made.Worked());
        file.Position = 0;
        var again = new BrokenCliffs(made.heights, made.n, made.step, made.half, made.seed, WallSets.Of(Folder(), g.asked.rock), g.asked.kept, default, null, g.asked.wet, new BinaryReader(file).TakeWorked());
        Assert.IsTrue(again.shut);
        CollectionAssert.AreEqual(made.hole, again.hole);
        Assert.AreEqual(made.holes, again.holes);
        for (int k = 0; k < made.hole.Length; k += 3)
        {
            if (!made.hole[k]) continue;
            float x = (k % (made.n - 1) + 0.5f) * made.step - made.half, z = (k / (made.n - 1) + 0.5f) * made.step - made.half;
            Assert.AreEqual(made.TopAt(x, z), again.TopAt(x, z), $"{x} {z}");
        }
    }

    [Test]
    public void AGorgesNearestStretchIsTheOneASearchOfItsWholeLineFinds()
    {
        var source = MadeIslands.Use();
        var gorge = JoinedRock.GorgeIn(Raised(source, 1, source.PlacedIn(1).First(p => p.key == Pines)).Of<BrokenCliffsStep.Made>().rock);
        for (float z = gorge.solid.Lo.y; z < gorge.solid.Hi.y; z += 3f)
            for (float x = gorge.solid.Lo.x; x < gorge.solid.Hi.x; x += 3f)
            {
                gorge.solid.Where(x, z, out float s, out float n);
                Assert.AreEqual(Searched(gorge.line, new Vector2(x, z)), (s, n), $"{x} {z}");
            }
    }

    static (float, float) Searched(GorgeLine line, Vector2 p)
    {
        float least = float.MaxValue, s = 0f, n = 0f;
        var steps = line.steps;
        for (int k = 0; k + 1 < steps.Length; k++)
        {
            Vector2 a = steps[k].at, ab = steps[k + 1].at - a;
            float t = Mathf.Clamp(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f), k == 0 ? -60f : 0f, k + 2 == steps.Length ? 60f : 1f);
            var off = p - a - ab * t;
            if (off.sqrMagnitude >= least) continue;
            least = off.sqrMagnitude;
            (s, n) = (k + t, Mathf.Sqrt(least) * (Vector2.Dot(off, line.Across(k)) >= 0f ? 1f : -1f));
        }
        return (s, n);
    }

    [TestCase(1), TestCase(2), TestCase(3), Category("Long")]
    public void EveryWornIslandsHillsAreWhole(int world)
    {
        var source = MadeIslands.Use();
        var open = new System.Collections.Concurrent.ConcurrentBag<string>();
        int cliffs = 0;
        System.Threading.Tasks.Parallel.ForEach(source.PlacedIn(world).Where(p => p.recipe.aged).ToList(), new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 4 }, placed =>
        {
            var island = Raised(source, world, placed);
            if (island.Of<BrokenCliffsStep.Made>().rock is not { } rock) return;
            System.Threading.Interlocked.Increment(ref cliffs);
            bool shut = Shut(island, rock, CliffKey.Near, out string said);
            TestContext.Progress.WriteLine($"{(shut ? "shut" : "OPEN")} {world}:{placed.key} {placed.recipe.biome.id} {said}");
            if (!shut) open.Add($"{world}:{placed.key} {placed.recipe.biome.id} {said}");
        });
        TestContext.Out?.WriteLine($"world {world}: {cliffs} worn islands with cliffs, {open.Count} open\n{string.Join("\n", open)}");
        Assert.IsEmpty(open);
    }
}
