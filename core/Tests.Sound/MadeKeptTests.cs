// What is the same in every game is made once and read at every later start (MadeKept, 661): a mountain of birds as loud and the same to the last sample, a sheet of leaves to the last byte; half a file, one of another length and another build's are not taken.
using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

[NonParallelizable]
public class MadeKeptTests
{
    string folder;
    (string folder, string shipped) before;

    [SetUp]
    public void Keep()
    {
        before = (RockKept.Folder, RockKept.Shipped);
        folder = Path.Combine(Path.GetTempPath(), "made-kept-" + Guid.NewGuid().ToString("N"));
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

    [Test]
    public void TheMountainOfBirdsIsReadAsItWasMade()
    {
        var recipe = HereRecipes.Rookery;
        var plain = LoopKept.Made(recipe.name, recipe.Looped());
        var first = LoopKept.Of(recipe);
        int made = 0;
        var second = LoopKept.Of(recipe.name, () => { made++; return recipe.Looped(); });
        Assert.AreEqual(0, made, "it was made again");
        foreach (var (loop, lufs) in new[] { first, second })
        {
            Assert.IsTrue(plain.loop.all.AsSpan().SequenceEqual(loop.all));
            Assert.AreEqual(plain.lufs, lufs);
        }
        TestContext.Out?.WriteLine($"{new FileInfo(Directory.GetFiles(folder).Single()).Length / 1e6:0.00} MB");
    }

    [Test, Category("Smoke")]
    public void ASheetOfLeavesIsReadAndHalfAFileAndAnotherBuildsAreNot()
    {
        int painted = 0;
        byte[] Sheet(int length = 5000) => MadeKept.Leaves(LeafSheet.Fells, typeof(MadeKeptTests).Module, length, () => { painted++; return Enumerable.Range(0, length).Select(i => (byte)(i * 7 % 251)).ToArray(); });
        var first = Sheet();
        Assert.IsTrue(first.AsSpan().SequenceEqual(Sheet()));
        Assert.AreEqual(1, painted);
        Sheet(4000);
        Assert.AreEqual(2, painted, "one of another length was taken");
        string file = Directory.GetFiles(folder).Single();
        File.WriteAllBytes(file, File.ReadAllBytes(file).Take(100).ToArray());
        Assert.AreEqual(5000, Sheet().Length);
        Assert.AreEqual(3, painted, "half a file was taken");
        WorkKept.CodeFrom(() => "the next build");
        Sheet();
        Assert.AreEqual(4, painted, "another build's file was taken");
        MadeKept.Leaves(LeafSheet.Fells, typeof(MadeKept).Module == typeof(MadeKeptTests).Module ? typeof(string).Module : typeof(MadeKept).Module, 5000, () => { painted++; return first; });
        Assert.AreEqual(5, painted, "what other code painted was taken");
        WorkKept.CodeFrom(null);
        Sheet();
        Assert.AreEqual(6, painted, "with nowhere to keep it, it is painted");
    }
}
