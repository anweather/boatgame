using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// Nothing that happens to the kept files stops the game or spoils an island (brief 586): a folder nobody can write in, a disk that fills up in the middle of a file, a file cut short or changed at any place, one part that will not pack, two copies of the game writing and reading the same files at once, halves a crash left behind. What is read is what was written, or nothing is read and it is made.
[NonParallelizable, Property("Alone", "puts its own islands' world and folder in place and turns the islands' own plants on, which every island fixture reads")]
public class KeptFilesHurtTests
{
    const int Seed = 1, Pines = 537460773;

    IslandWorld before;
    bool planted;
    string folder;

    [SetUp]
    public void InAFolderOfItsOwn()
    {
        (planted, IslandPlantsSwitch.On) = (IslandPlantsSwitch.On, true);
        before = IslandWorld.Use(new IslandWorld());
        folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "kept-hurt-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        RockKept.Folder = folder;
        RockKept.Refused = 0;
        WorkKept.CodeFrom(() => "the tests");
    }

    [TearDown]
    public void AsItWas()
    {
        WorkKept.CodeFrom(null);
        (RockKept.Folder, RockKept.Shipped, RockKept.Now) = (null, null, null);
        MadeIslands.Stop();
        IslandWorld.Use(before);
        IslandPlantsSwitch.On = planted;
        Directory.Delete(folder, true);
    }

    static string[] Made()
    {
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use();
        (source.Only, source.Warms) = (Pines, true);
        var p = source.PlacedIn(Seed).First(o => o.key == Pines);
        var into = new List<IslandPlan>();
        source.In(Seed, p.i, p.j, into);
        var island = new RaisedIsland(into[0], Seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        RaisingStep.TakeAllBack(island);
        WorkKept.Written();
        string Of(object made)
        {
            var sum = new PrintSum();
            sum.Part("it", made);
            return sum.Said;
        }
        return new object[] { island.plan, island.heights, island.colorBytes, island.standing, island.Of<GroundStep.Made>(), island.Of<RocksStep.Made>(), island.Of<PlantsStep.Made>(), island.Of<IslandPlantsStep.Made>(), island.Of<PathStonesStep.Made>() }.Select(Of).ToArray();
    }

    string Unwritable()
    {
        string file = Path.Combine(folder, "a file and no folder");
        File.WriteAllText(file, "here nobody can make a folder");
        return Path.Combine(file, "IslandCache");
    }

    [Test]
    public void AnIslandIsTheSameWithAFolderNobodyCanWriteInAndWithEveryFileHurt()
    {
        var made = Made();
        Assert.That(Directory.GetFiles(folder), Is.Not.Empty);
        foreach (string file in Directory.GetFiles(folder))
        {
            var bytes = File.ReadAllBytes(file);
            for (int k = 40; k < bytes.Length; k += 9973) bytes[k] ^= 0x10;
            File.WriteAllBytes(file, bytes);
        }
        Assert.That(Made(), Is.EqualTo(made), "every file changed in many places");
        Assert.That(RockKept.Refused, Is.GreaterThan(0));
        foreach (string file in Directory.GetFiles(folder)) File.WriteAllBytes(file, File.ReadAllBytes(file).Take((int)(new FileInfo(file).Length / 2)).ToArray());
        Assert.That(Made(), Is.EqualTo(made), "every file cut in half");
        RockKept.Folder = Unwritable();
        Assert.That(Made(), Is.EqualTo(made), "nowhere to write");
    }

    static LandKept Kept(string part, float[] numbers)
    {
        var land = LandKept.Of("an island");
        land.Keep(part, w => w.PutNear(numbers, 16));
        WorkKept.Written();
        return land;
    }

    static float[] Told(string part)
    {
        float[] read = null;
        return LandKept.Of("an island").Read(part, r => read = r.TakeNear()) ? read : null;
    }

    static float[] Some(int which) => Enumerable.Range(0, 400).Select(k => Mathf.Sin(k * 0.1f + which) * 40f).ToArray();

    [Test]
    public void CutShortAtAnyPlaceEachPartIsRightOrNotThere()
    {
        Kept("one", Some(1));
        Kept("two", Some(2));
        string file = Directory.GetFiles(folder).Single();
        var whole = File.ReadAllBytes(file);
        int both = 0, first = 0;
        for (int left = 0; left <= whole.Length; left++)
        {
            File.WriteAllBytes(file, whole.Take(left).ToArray());
            var (one, two) = (Told("one"), Told("two"));
            if (one != null) Assert.That(one, Is.EqualTo(Some(1)), $"cut at {left}");
            if (two != null) Assert.That(two, Is.EqualTo(Some(2)), $"cut at {left}");
            if (one != null && two != null) both++;
            else if (one != null) first++;
        }
        Assert.That(both, Is.EqualTo(1), "only the whole file holds both");
        Assert.That(first, Is.GreaterThan(0), "the part before the cut is still read");
    }

    [Test]
    public void ChangedAtAnyPlaceEachPartIsRightOrNotThere()
    {
        Kept("one", Some(1));
        string file = Directory.GetFiles(folder).Single();
        var whole = File.ReadAllBytes(file);
        for (int k = 0; k < whole.Length; k++)
            foreach (byte flip in new byte[] { 1, 0x80 })
            {
                var hurt = (byte[])whole.Clone();
                hurt[k] ^= flip;
                File.WriteAllBytes(file, hurt);
                if (Told("one") is { } one) Assert.That(one, Is.EqualTo(Some(1)), $"byte {k}");
            }
    }

    [Test]
    public void ADiskThatFillsUpInTheMiddleLeavesNoHalfAndTheLastFileStands()
    {
        RockKept.Write("whole", w => w.Put(Some(1)));
        RockKept.Write("half", w =>
        {
            w.Put(new float[200000]);
            throw new IOException("There is not enough space on the disk");
        });
        Assert.That(Directory.GetFiles(folder).Select(Path.GetFileName), Is.EqualTo(new[] { "whole" + RockKept.Extension }));
        Assert.That(RockKept.Read("half", _ => { }), Is.False);
        float[] read = null;
        Assert.That(RockKept.Read("whole", r => read = r.Take<float>()), Is.True);
        Assert.That(read, Is.EqualTo(Some(1)));
        Assert.That(RockKept.Refused, Is.EqualTo(1));
    }

    [Test]
    public void OnePartThatWillNotPackTakesNoOtherWithIt()
    {
        var land = LandKept.Of("an island");
        land.Keep("one", w => w.PutNear(Some(1), 16));
        land.Keep("bad", _ => throw new OutOfMemoryException());
        land.Keep("two", w => w.PutNear(Some(2), 16));
        WorkKept.Later(() => throw new InvalidOperationException());
        LandKept.Of("another island").Keep("one", w => w.PutNear(Some(3), 16));
        Assert.DoesNotThrow(WorkKept.Written);
        Assert.That((Told("one"), Told("bad"), Told("two")), Is.EqualTo((Some(1), (float[])null, Some(2))).Using<(float[], float[], float[])>((a, b) => Same(a.Item1, b.Item1) && Same(a.Item2, b.Item2) && Same(a.Item3, b.Item3)));
        Assert.That(Directory.GetFiles(folder), Has.Length.EqualTo(2));
    }

    static bool Same(float[] a, float[] b) => a == null || b == null ? a == b : a.SequenceEqual(b);

    [Test]
    public void TwoCopiesOfTheGameAtOnceReadWhatWasWrittenOrNothing()
    {
        var wrong = new List<string>();
        int read = 0, over = 0;
        void Copy(int which)
        {
            for (int k = 0; k < 120; k++)
            {
                string part = "part " + (k + which) % 3;
                var land = LandKept.Of("an island");
                land.Keep(part, w => w.PutNear(Some(part[^1]), 16));
                WorkKept.Written();
            }
            Interlocked.Increment(ref over);
        }
        void Look()
        {
            while (Volatile.Read(ref over) < 2)
                for (int k = 0; k < 3; k++)
                    if (Told("part " + k) is { } one)
                    {
                        Interlocked.Increment(ref read);
                        if (!one.SequenceEqual(Some("part " + k is var name ? name[^1] : 0)))
                            lock (wrong) wrong.Add("part " + k);
                    }
        }
        Task.WaitAll(Task.Run(() => Copy(0)), Task.Run(() => Copy(1)), Task.Run(Look), Task.Run(Look));
        Assert.That(wrong, Is.Empty);
        Assert.That(read, Is.GreaterThan(0));
        Assert.That(Directory.GetFiles(folder), Has.Length.EqualTo(1), "no half is left");
        for (int k = 0; k < 3; k++) Kept("part " + k, Some(k));
        for (int k = 0; k < 3; k++) Assert.That(Told("part " + k), Is.EqualTo(Some(k)));
    }

    [Test]
    public void HalvesACrashLeftBehindGoAfterADayAndYoungOnesStay()
    {
        RockKept.WriteBytes("a", new byte[100]);
        var now = File.GetLastWriteTimeUtc(Path.Combine(folder, "a" + RockKept.Extension));
        string Half(string name, double days)
        {
            string at = Path.Combine(folder, name + RockKept.HalfWritten);
            File.WriteAllBytes(at, new byte[10]);
            File.SetLastWriteTimeUtc(at, now.AddDays(-days));
            return at;
        }
        string old = Half("old", 2), young = Half("young", 0.01);
        RockKept.WriteBytes("b", new byte[100]);
        Assert.That((File.Exists(old), File.Exists(young)), Is.EqualTo((false, true)));
    }
}
