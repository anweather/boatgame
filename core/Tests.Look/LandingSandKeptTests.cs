// The sand one lands on is drawn once and read at every later start (LandingSandKept, 655): the same bytes in every size of it, and another build's file is not taken.
using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

[NonParallelizable]
public class LandingSandKeptTests
{
    string folder;
    (string folder, string shipped) before;

    [SetUp]
    public void Keep()
    {
        before = (RockKept.Folder, RockKept.Shipped);
        folder = Path.Combine(Path.GetTempPath(), "sand-kept-" + Guid.NewGuid().ToString("N"));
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
    public void TheSecondStartReadsTheSameSandInEverySize()
    {
        var drawn = LandingSandKept.Levels();
        string file = Directory.GetFiles(folder).Single();
        var written = File.GetLastWriteTimeUtc(file);
        var read = LandingSandKept.Levels();
        Assert.AreEqual(LandingSand.Sizes, read.Length);
        for (int level = 0; level < read.Length; level++) Assert.IsTrue(drawn[level].AsSpan().SequenceEqual(read[level]), $"size {level} is another");
        Assert.AreEqual(1, Directory.GetFiles(folder).Length, "it was drawn again");
        Assert.Less(new FileInfo(file).Length, 10_000_000);
        File.WriteAllBytes(file, File.ReadAllBytes(file).Take(5000).ToArray());
        Assert.IsTrue(LandingSandKept.Levels()[0].AsSpan().SequenceEqual(drawn[0]), "half a file was taken");
        WorkKept.CodeFrom(() => "the next build");
        LandingSandKept.Levels();
        Assert.AreEqual(2, Directory.GetFiles(folder).Length, "another build's file was taken");
    }
}
