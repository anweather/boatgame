// What an island lets go of once its meshes have it (brief 649), on world 1's fungus island, the vastest: where no grass grows is what the rock says, and whoever asks holds no more than one answer a cell.
using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

[NonParallelizable, Property("Alone", "turns the island plants' and the cliffs' switches and puts its own islands' world in place, which every island fixture reads")]
public class LetGoOnceItStandsTests
{
    IslandWorld before;
    (bool plants, bool cliffs, string folder) was;
    RaisedIsland island;

    [OneTimeSetUp]
    public void Raised()
    {
        was = (IslandPlantsSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder);
        before = IslandWorld.Use(new IslandWorld());
        IslandPlantsSwitch.On = BrokenCliffsStep.On = true;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = BigIslandTests.Walls();
        var plan = BigIslandTests.Plan(BigIslandTests.Vastest);
        plan.planted.bySquares = true;
        island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
    }

    [OneTimeTearDown]
    public void PutBack()
    {
        island = null;
        MadeIslands.Stop();
        IslandWorld.Use(before);
        (IslandPlantsSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder) = was;
    }

    [Test]
    public void WhereNoGrassGrowsIsKeptOnceACell()
    {
        var g = island.Of<BrokenCliffsStep.Made>();
        int q = island.n - 1, holes = 0;
        for (int c = 0; c < q * q; c += 7)
        {
            int i = c % q, j = c / q;
            if (!g.rock.Hole(i, j)) continue;
            holes++;
            bool changed = Enumerable.Range(0, 9).Any(k => g.rock.Changed((i + k % 3 * 0.5f) * island.step - island.plan.half, (j + k / 3 * 0.5f) * island.step - island.plan.half));
            Assert.That(g.bare(i, j), Is.EqualTo(changed), $"cell {i}, {j}");
        }
        Assert.That(holes, Is.GreaterThan(300));
        long held = g.bare.Target.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Select(f => f.GetValue(g.bare.Target)).OfType<Array>().Sum(a => a.LongLength);
        Assert.That(held, Is.EqualTo((long)q * q));
    }
}
