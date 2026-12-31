// Home's broken rock from near is read whole at the second start (CliffsLaterKept, 655): every corner, every edge of turf and all that is solid as it was made, and only for home; a file cut short is made again.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "keeps its files in a folder of its own, for every island made while it runs")]
public class HomeNearRockKeptTests
{
    const int Some = 40;
    string folder;
    (string folder, string shipped) before;

    [SetUp]
    public void Keep()
    {
        before = (RockKept.Folder, RockKept.Shipped);
        folder = Path.Combine(Path.GetTempPath(), "near-rock-" + Guid.NewGuid().ToString("N"));
    }

    [TearDown]
    public void LetGo()
    {
        (RockKept.Folder, RockKept.Shipped) = before;
        WorkKept.CodeFrom(null);
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
    }

    static void Same(BrokenCliffsStep.Handed made, BrokenCliffsStep.Handed read)
    {
        Assert.AreEqual(made.key, read.key);
        Assert.IsTrue(made.rock.corners.SequenceEqual(read.rock.corners), "a corner of the rock moved");
        CollectionAssert.AreEqual(made.rock.tris, read.rock.tris);
        Assert.AreEqual(made.Turfed, read.Turfed);
        if (made.Turfed)
        {
            Assert.IsTrue(made.turf.SequenceEqual(read.turf), "the turf is another");
            CollectionAssert.AreEqual(made.turfTris, read.turfTris);
        }
        Assert.IsTrue(made.solid.at.SequenceEqual(read.solid.at), "what one stands on moved");
        CollectionAssert.AreEqual(made.solid.tris, read.solid.tris);
        Assert.AreEqual((made.lo, made.hi, made.solid.lo, made.solid.hi), (read.lo, read.hi, read.solid.lo, read.solid.hi));
        Assert.AreEqual(made.Bytes, read.Bytes);
    }

    [Test]
    public void TheSecondStartReadsEveryPieceAsItWasMade()
    {
        var world = AsAPlayerStarts.Tell(new IslandWorld());
        var home = new RaisedIsland(world.Home(1), 1);
        RaisingStep.MakeAll(home, () => 0.0);
        var rock = home.Of<BrokenCliffsStep.Made>().rock;
        (RockKept.Folder, RockKept.Shipped) = (folder, null);
        WorkKept.CodeFrom(() => "one build");
        var all = rock.Chunks.At(CliffKey.Feet);
        var keys = Enumerable.Range(0, Some).Select(k => all[k * all.Count / Some]).ToList();
        string print = CliffsLaterKept.Print(home.plan, keys);
        Assert.IsNull(CliffsLaterKept.Read(print, keys));
        var made = new CliffsLater(home.plan, rock, keys).Whole();
        Assert.IsTrue(made.Any(m => m.Turfed) && made.Any(m => !m.solid.Empty));
        var read = CliffsLaterKept.Read(print, keys);
        Assert.IsNotNull(read, "nothing was kept");
        for (int k = 0; k < Some; k++) Same(made[k], read[k]);
        var second = new CliffsLater(home.plan, rock, keys).Whole();
        for (int k = 0; k < Some; k++) Same(made[k], second[k]);
        Assert.IsNull(CliffsLaterKept.Print(world.Wreck(1), keys), "another island's rock is kept");
        Assert.AreNotEqual(print, CliffsLaterKept.Print(home.plan, keys.Skip(1).ToList()));
        string file = Directory.GetFiles(folder).Single();
        File.WriteAllBytes(file, File.ReadAllBytes(file).Take(3000).ToArray());
        Assert.IsNull(CliffsLaterKept.Read(print, keys), "half a file");
    }
}
