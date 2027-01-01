using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

// The light in a home's room worked out once and kept on the disk (LightKept, #647): the second time it is read and not laid, the same light; another door, another room or another build of the game has a file of its own, and a spoilt file is laid anew.
[NonParallelizable]
public class HomeLightKeptTests
{
    string folder;
    (string folder, string shipped) before;

    [SetUp]
    public void Keep()
    {
        before = (RockKept.Folder, RockKept.Shipped);
        folder = Path.Combine(Path.GetTempPath(), "home-light-" + Guid.NewGuid().ToString("N"));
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

    static DarkAsk Room(float door = 0.2f) => VillageLights.Dark(new Vector4(40f, 6f, 12f, Mathf.Cos(1f)), new Vector4(3.9f, 4.8f, 2f, Mathf.Sin(1f)), new Vector4(40f + door, 7f, 10.3f, 2f));

    static readonly Func<DarkAsk, DarkBox> Never = _ => throw new AssertionException("it was laid again");

    [Test]
    public void TheSecondStartReadsItAndLaysNothing()
    {
        var first = LightKept.Of(Room());
        var second = LightKept.Of(Room(), Never);
        Assert.AreEqual(first.Count, second.Count);
        for (int i = 0; i < first.Count; i++) Assert.AreEqual(first.light[i].a, second.light[i].a, 2);
        Assert.Less(new DirectoryInfo(folder).GetFiles()[0].Length, 20_000);
    }

    [Test]
    public void AnotherDoorOrAnotherBuildIsLaidAnew()
    {
        LightKept.Of(Room());
        int laid = 0;
        DarkBox Counted(DarkAsk ask)
        {
            laid++;
            return ask.Lay();
        }
        LightKept.Of(Room(0.5f), Counted);
        WorkKept.CodeFrom(() => "the next build");
        LightKept.Of(Room(), Counted);
        Assert.AreEqual(2, laid);
    }

    [Test]
    public void ASpoiltFileIsLaidAnewAndKeptAgain()
    {
        LightKept.Of(Room());
        var file = new DirectoryInfo(folder).GetFiles()[0].FullName;
        File.WriteAllBytes(file, new byte[] { 1, 2, 3 });
        LightKept.Of(Room());
        Assert.DoesNotThrow(() => LightKept.Of(Room(), Never));
    }

    [Test]
    public void WhereNothingIsKeptItIsLaidAsEver()
    {
        WorkKept.CodeFrom(null);
        Assert.Greater(LightKept.Of(Room()).Count, 1000);
        Assert.IsFalse(Directory.Exists(folder));
    }
}
