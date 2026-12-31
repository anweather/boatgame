// Home's hill path is found once and read at every later start (HillPathKept, 655): home planned from the files is the home it was, step for step and height for height, in two worlds, and nothing is written twice.
using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HillPathKeptTests
{
    string folder;
    (string folder, string shipped) before;

    [SetUp]
    public void Keep()
    {
        before = (RockKept.Folder, RockKept.Shipped);
        folder = Path.Combine(Path.GetTempPath(), "hill-path-" + Guid.NewGuid().ToString("N"));
        (RockKept.Folder, RockKept.Shipped) = (folder, null);
        WorkKept.CodeFrom(() => "one build");
    }

    [TearDown]
    public void LetGo()
    {
        (RockKept.Folder, RockKept.Shipped) = before;
        WorkKept.CodeFrom(null);
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
    }

    [TestCase(1)]
    [TestCase(5)]
    public void HomePlannedFromTheFilesIsTheHomeItWas(int seed)
    {
        var found = IslandPlan.MakeHome(seed);
        WorkKept.Written();
        int kept = Directory.GetFiles(folder).Length;
        Assert.GreaterOrEqual(kept, 2, "both paths, and the first world's too where another world's home is measured by it");
        var read = IslandPlan.MakeHome(seed);
        WorkKept.Written();
        Assert.AreEqual(kept, Directory.GetFiles(folder).Length, "a path was looked for again");
        CollectionAssert.AreEqual(found.path.points, read.path.points);
        Assert.AreEqual((found.path.top, found.path.grade, found.path.length, found.path.straight, found.path.turns), (read.path.top, read.path.grade, read.path.length, read.path.straight, read.path.turns));
        for (float x = -found.half; x < found.half; x += 23f)
            for (float z = -found.half; z < found.half; z += 23f)
            {
                var at = found.centre + new Vector2(x, z);
                Assert.AreEqual(found.Height(at), read.Height(at), $"{at}");
            }
        Assert.AreEqual(0, HillPathKept.Of(seed, HillPathKept.Today, () => throw new AssertionException("it was looked for again")).turns - HillPathKept.Of(seed, HillPathKept.Today, null).turns);
    }

    [Test]
    public void AnotherWorldFindsItsOwnAndSoDoesAnotherBuild()
    {
        IslandPlan.MakeHome(1);
        WorkKept.Written();
        int looked = 0;
        HillPath Counted()
        {
            looked++;
            return null;
        }
        HillPathKept.Of(2, HillPathKept.Again, Counted);
        WorkKept.CodeFrom(() => "the next build");
        HillPathKept.Of(1, HillPathKept.Again, Counted);
        Assert.AreEqual(2, looked);
    }
}
