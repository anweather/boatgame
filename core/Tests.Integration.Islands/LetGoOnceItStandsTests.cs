// What an island lets go of once its meshes have it (brief 649), on world 1's fungus island, the vastest: where no grass grows is what the rock says, and whoever asks holds no more than one answer a cell. The second look at its rock gives back what it worked with. And a fine skin, its mesh made, gives back its looks and its earth, and still says how high it is.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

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

    [Test, Order(1)]
    public void ItsSecondLookAtTheRockLeavesNoScratchBehind()
    {
        IslandPlan.MakingBegins();
        var g = island.Of<BrokenCliffsStep.Made>();
        Assert.That(g.later, Is.Not.Null);
        Assert.That(CliffHold.Resting, Is.GreaterThan(0), "what the making left on the shelf");
        IslandPlan.MakingEnds();
        Assert.That(CliffHold.Resting, Is.Zero);
        g.later.Whole();
        Assert.That(CliffHold.Resting, Is.Zero, "10 MB a thread");
        var lowest = typeof(BrokenCliffs).GetField("lowest", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(lowest.GetValue(((IslandCliffs)g.rock).cliffs), Is.Null);
    }

    [Test]
    public void OnceItsMeshHasItTheSkinKeepsItsShapeAndWhatTheGrassAsks()
    {
        const int n = 41;
        const float half = 60f, step = 3f;
        var pad = new FineArea(new Vector2(3.4f, -5.1f), 7.8f, 7.8f, 63.6f);
        float Worked(Vector2 at, out float coral, out float rock)
        {
            (coral, rock) = (0.2f, 0.1f);
            return pad.Outside(at) <= 0f ? 4f : 4f + at.x * 0.25f + at.y * 0.1f;
        }
        var heights = Enumerable.Range(0, n * n).Select(k => Worked(new Vector2(k % n * step - half, k / n * step - half), out _, out _)).ToArray();
        var g = FineGround.Of(new List<FineArea> { pad }, heights, new Color[n * n], n, step, half, default, Worked);
        var made = new GroundStep.Made { skin = g, skinLooks = new Vector4[g.verts.Length], skinOvers = new Vector4[g.verts.Length], skinCells = UnderfootCells.Sort(g.verts, g.tris, null, null) };
        float High(Vector2 at) => g.HeightAt(at, out float h) ? h : float.NaN;
        var asked = new List<Vector2>();
        for (float a = -9f; a <= 9f; a += 0.7f)
            for (float b = -9f; b <= 9f; b += 0.7f) asked.Add(pad.centre + new Vector2(a, b));
        var high = asked.ConvertAll(High);
        made.SkinHandedOver();
        Assert.That(made.skinLooks, Is.Null);
        Assert.That(made.skinOvers, Is.Null);
        Assert.That(made.skinCells, Is.Null);
        Assert.That(g.earth, Is.Null);
        Assert.That(g.worked, Is.Null);
        Assert.That(asked.ConvertAll(High), Is.EqualTo(high));
        Assert.That(g.grassless.Length, Is.EqualTo(g.verts.Length));
        Assert.That(g.normals.Length, Is.EqualTo(g.verts.Length));
    }
}
