using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A worn gorge and the broken cliffs beside it on worn land (#203, #1770): the ground the two leave out never touches, for along such a seam each rock ends at a height of its own and the sea shows between them, as on the pine island nearest home.
[NonParallelizable, Property("Alone", "turns the broken cliffs and the gorges on for every island made while it runs, and puts its own islands' world in place")]
public class RockByGorgeTests
{
    const int Pines = 537460770;

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    static void Steps(RaisedIsland island, IBrokenRock rock)
    {
        float step = island.step, half = island.plan.half;
        var worst = new List<(float off, float x, float z)>();
        int edges = 0;
        for (int j = 1; j < island.n - 2; j++)
            for (int i = 1; i < island.n - 2; i++)
                for (int c = 0; c < 4; c++)
                {
                    int a = c == 0 ? 1 : c == 1 ? -1 : 0, b = c == 2 ? 1 : c == 3 ? -1 : 0;
                    if (!rock.Hole(i, j) || rock.Hole(i + a, j + b)) continue;
                    edges++;
                    for (int t = -2; t <= 2; t++)
                    {
                        float x = (i + 0.5f + 0.48f * a + (a == 0 ? 0.24f * t : 0f)) * step - half, z = (j + 0.5f + 0.48f * b + (b == 0 ? 0.24f * t : 0f)) * step - half;
                        worst.Add((rock.TopAt(x, z) - rock.Drawn(x, z), x, z));
                    }
                }
        worst.Sort((p, q) => p.off.CompareTo(q.off));
        TestContext.Out.WriteLine($"{edges} edges, the lowest: " + string.Join("; ", worst.Take(5).Select(w => $"{w.off:0.0} m at {w.x:0} {w.z:0}")));
        Assert.That(worst[0].off, Is.GreaterThan(-1f), "the rock begins at the height the ground leaves off at, so that nobody looks between them");
    }

    [TestCase(false), TestCase(true)]
    public void TheirHolesNeverTouch(bool worn)
    {
        var before = IslandWorld.Use(new IslandWorld { OldLand = worn });
        try
        {
            CliffsAnswered.Fill();
            GorgesAnswered.Fill();
            (BrokenCliffsStep.Folder, BrokenCliffsStep.On, GorgeSwitch.On, CliffLayersSwitch.On) = (Folder(), true, true, true);
            var p = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).First(q => q.key == Pines);
            var source = MadeIslands.Use();
            source.Only = Pines;
            var found = new List<IslandPlan>();
            source.In(1, p.i, p.j, found);
            var island = new RaisedIsland(found[0], 1);
            foreach (var step in RaisingStep.ByMake)
                if (step is GroundStep or GorgeRaisingStep) step.Make(island);
            var rock = island.Of<BrokenCliffsStep.Made>().rock as JoinedRock;
            Assert.NotNull(rock, "the island has a gorge and broken cliffs");
            if (worn) Steps(island, rock);
            int seams = 0, both = 0, cliffs = 0;
            float worst = 0f;
            string where = "";
            for (int j = 1; j < island.n - 2; j++)
                for (int i = 1; i < island.n - 2; i++)
                {
                    if (!rock.CliffHole(i, j)) continue;
                    cliffs++;
                    if (rock.gorge.Hole(i, j))
                    {
                        both++;
                        continue;
                    }
                    if (!rock.gorge.Hole(i + 1, j) && !rock.gorge.Hole(i - 1, j) && !rock.gorge.Hole(i, j + 1) && !rock.gorge.Hole(i, j - 1)) continue;
                    seams++;
                    float x = (i + 0.5f) * island.step - island.plan.half, z = (j + 0.5f) * island.step - island.plan.half, off = Mathf.Abs(rock.TopAt(x, z) - rock.Drawn(x, z));
                    if (off <= worst) continue;
                    (worst, where) = (off, $"{x:0} {z:0}");
                }
            TestContext.Out.WriteLine($"worn {worn}: {cliffs} squares broken, {both} in the gorge's too, {seams} at its edge, the rock there off the ground by {worst:0.0} m at most, at {where}");
            Assert.AreEqual(0, seams + both);
        }
        finally
        {
            (BrokenCliffsStep.Folder, BrokenCliffsStep.On, GorgeSwitch.On, CliffLayersSwitch.On) = (null, false, false, false);
            CliffsHanded.AnsweredBy(null);
            IslandWorld.Use(before);
        }
    }
}
