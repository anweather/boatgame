// What the sun meets first of a village's shade, kept on the disk (SunStretchesKept, 655): the second start reads the very same bits and looks for nothing; another village, another sun or another build of the game has a file of its own, and a file cut short is none.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class SunStretchesKeptTests
{
    string folder;
    (string folder, string shipped) before;

    [SetUp]
    public void Keep()
    {
        before = (RockKept.Folder, RockKept.Shipped);
        folder = Path.Combine(Path.GetTempPath(), "sun-kept-" + Guid.NewGuid().ToString("N"));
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

    static ShadeCells.Skin Board(float up, float wide)
    {
        var at = new[] { new Vector3(0f, up, 0f), new Vector3(wide, up, 0f), new Vector3(0f, up, 2f), new Vector3(wide, up, 2f) };
        return new ShadeCells.Skin(at, new[] { 0, 2, 1, 1, 2, 3 }, false);
    }

    static SunStretches Village(float leaning = 0f, float wide = 2f) => new(new ShadeCells(new[] { Board(1f, wide), Board(0.4f, 1f), Board(2f, 0.7f) }).cells,
        hour => Quaternion.Euler(leaning, 0f, 0f) * new Vector3(-Mathf.Sin((hour - 12f) * 15f * Mathf.Deg2Rad), Mathf.Cos((hour - 12f) * 15f * Mathf.Deg2Rad), 0f));

    static string Worked(SunStretches of)
    {
        string print = SunStretchesKept.Print(of);
        Assert.IsFalse(SunStretchesKept.Read(of, print));
        for (int s = of.Next(Vector3.up); s >= 0; s = of.Next(Vector3.up)) of.Make(s);
        of.Made();
        SunStretchesKept.Keep(of, print);
        return print;
    }

    static List<uint> Bits(SunStretches of) => Enumerable.Range(0, SunStretches.Count).SelectMany(s => of.Told(s)).SelectMany(t => t.only.Append((uint)t.triangles)).ToList();

    [Test]
    public void TheSecondStartReadsTheSameBitsAndLooksForNothing()
    {
        var first = Village();
        string print = Worked(first);
        var second = Village();
        Assert.AreEqual(print, SunStretchesKept.Print(second));
        Assert.IsTrue(SunStretchesKept.Read(second, print));
        Assert.AreEqual(-1, second.Next(Vector3.up), "an hour is left to look for");
        CollectionAssert.AreEqual(Bits(first), Bits(second));
        Assert.IsTrue(Bits(first).Exists(b => b != 0));
        second.Made();
        Assert.GreaterOrEqual(second.Of(Vector3.up), 0);
    }

    [Test]
    public void AnotherVillageAnotherSunOrAnotherBuildHasAFileOfItsOwn()
    {
        string print = Worked(Village());
        Assert.AreNotEqual(print, SunStretchesKept.Print(Village(leaning: 1f)));
        Assert.AreNotEqual(print, SunStretchesKept.Print(Village(wide: 2.001f)));
        WorkKept.CodeFrom(() => "the next build");
        Assert.AreNotEqual(print, SunStretchesKept.Print(Village()));
    }

    [Test]
    public void AFileCutShortIsNoneAndWithoutAFolderNothingIsKept()
    {
        string print = Worked(Village());
        string file = Directory.GetFiles(folder).Single();
        File.WriteAllBytes(file, File.ReadAllBytes(file).Take(40).ToArray());
        var second = Village();
        Assert.IsFalse(SunStretchesKept.Read(second, print));
        Assert.GreaterOrEqual(second.Next(Vector3.up), 0, "half a file was taken");
        RockKept.Folder = null;
        Assert.IsNull(SunStretchesKept.Print(second));
        Assert.DoesNotThrow(() => SunStretchesKept.Keep(second, null));
    }
}
