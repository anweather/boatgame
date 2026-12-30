using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// An island kept on the disk is the island made (brief 572, LandKept): numbers packed by their neighbours come back bit for bit, the strange ones too; a small and a big island read from their files are in every number what they were made as; a part changed on the disk is made again and the others are still read; another version's file is not found; of more than the disk is let hold the one longest not visited goes first; and an island made with the build is read by the player from there, with nothing left to work out.
[NonParallelizable, Property("Alone", "puts its own islands' world and folder in place and turns the islands' own plants on, which every island fixture reads")]
public class LandKeptTests
{
    const int Seed = 1, Pines = 537460773, Downs = 537460688;

    IslandWorld before;
    bool planted;
    string folder;

    [SetUp]
    public void InAFolderOfItsOwn()
    {
        (planted, IslandPlantsSwitch.On) = (IslandPlantsSwitch.On, true);
        before = IslandWorld.Use(new IslandWorld());
        folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "land-kept-" + Guid.NewGuid().ToString("N"));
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
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
    }

    static RaisedIsland Made(int key)
    {
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use();
        (source.Only, source.Warms) = (key, true);
        var p = source.PlacedIn(Seed).First(o => o.key == key);
        var into = new List<IslandPlan>();
        source.In(Seed, p.i, p.j, into);
        var island = new RaisedIsland(into[0], Seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        RaisingStep.TakeAllBack(island);
        WorkKept.Written();
        return island;
    }

    static string[] Printed(RaisedIsland island)
    {
        string Of(string name, object made)
        {
            var sum = new PrintSum();
            sum.Part(name, made);
            return name + " " + sum.Said;
        }
        return new[]
        {
            Of("plan", island.plan), Of("planted", island.plan.planted), Of("heights", island.heights), Of("colours", island.colorBytes), Of("layers", island.layers), Of("standing", island.standing), Of("shade", island.shade),
            Of("ground", island.Of<GroundStep.Made>()), Of("rocks", island.Of<RocksStep.Made>()), Of("plants", island.Of<PlantsStep.Made>()), Of("own plants", island.Of<IslandPlantsStep.Made>()),
            Of("low plants", island.Of<IslandPlantsStep.Made>().low == null ? null : IslandPlantsStep.Whole(island)), Of("stones", island.Of<PathStonesStep.Made>()), Of("underfoot", island.Of<UnderfootStep.Made>()), Of("flax", island.Of<FlaxStep.Made>()),
        };
    }

    [TestCase(Pines, TestName = "ASmallIslandReadBackIsTheIslandMade")]
    [TestCase(Downs, TestName = "ABiggerIslandReadBackIsTheIslandMade")]
    public void ReadBackItIsTheIslandMade(int key)
    {
        var written = Printed(Made(key));
        Assert.That(Directory.GetFiles(folder), Is.Not.Empty);
        var seen = Directory.GetFiles(folder).ToDictionary(f => f, File.ReadAllBytes);
        Assert.That(Printed(Made(key)), Is.EqualTo(written));
        Assert.That(Directory.GetFiles(folder).All(f => seen.TryGetValue(f, out var was) && was.SequenceEqual(File.ReadAllBytes(f))), Is.True, "the second time nothing was left to write");
        Assert.That(RockKept.Refused, Is.Zero, RockKept.LastRefusal);
    }

    [Test]
    public void TheFirstIslandsMadeWithTheBuildAreNotMadeByThePlayer()
    {
        var source = MadeIslands.Use();
        source.Warms = true;
        var first = FirstIslandsKept.Nearest(source, Seed, 2);
        FirstIslandsKept.Keep(source, Seed, first);
        TestContext.Out?.WriteLine($"{Directory.GetFiles(folder).Sum(f => new FileInfo(f).Length) / 1048576.0:0.0} MB for {string.Join(" and ", first.Select(p => $"{p.recipe.biome.id} {p.key}"))}");
        (RockKept.Shipped, RockKept.Folder) = (folder, folder + "-the-players");
        foreach (var p in first) Made(p.key);
        Assert.That(Directory.Exists(RockKept.Folder), Is.False, "something was still worked out");
        Assert.That(RockKept.Refused, Is.Zero, RockKept.LastRefusal);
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

    static readonly float[] Some = Enumerable.Range(0, 400).Select(k => Mathf.Sin(k * 0.1f) * 40f).ToArray();

    [Test]
    public void APartChangedOnTheDiskIsMadeAgainAndTheOthersStand()
    {
        Kept("one", Some);
        Kept("two", Some);
        string file = Directory.GetFiles(folder).Single();
        var bytes = File.ReadAllBytes(file);
        bytes[bytes.Length - 20] ^= 1;
        File.WriteAllBytes(file, bytes);
        Assert.That(Told("one"), Is.EqualTo(Some));
        Assert.That(Told("two"), Is.Null);
        Assert.That(RockKept.Refused, Is.EqualTo(1));
        Kept("two", Some);
        Assert.That(Told("one"), Is.EqualTo(Some));
        Assert.That(Told("two"), Is.EqualTo(Some));
    }

    [TestCase(3)]
    [TestCase(60)]
    [TestCase(1000)]
    public void AFileCutShortIsReadAsFarAsItGoes(int left)
    {
        Kept("one", Some);
        string file = Directory.GetFiles(folder).Single();
        File.WriteAllBytes(file, File.ReadAllBytes(file).Take(left).ToArray());
        Assert.That(Told("one"), Is.Null);
        Kept("one", Some);
        Assert.That(Told("one"), Is.EqualTo(Some));
    }

    [Test]
    public void AnotherVersionsFileIsNotFound()
    {
        Kept("one", Some);
        WorkKept.CodeFrom(() => "the tests, a version on");
        Assert.That(Told("one"), Is.Null);
    }

    [Test]
    public void ThoughCarriedRoundTheWorldAnIslandReadsOnlyWhatWasMadeWhereItLies()
    {
        var plan = new IslandPlan { centre = new Vector2(100f, 200f), kept = LandKept.Of("an island") };
        Assert.That(LandKept.Of(plan, Seed), Is.SameAs(plan.kept));
        Assert.That(LandKept.Of(plan.Moved(World.Around), Seed), Is.SameAs(LandKept.None));
    }

    [Test]
    public void TheOneLongestNotVisitedGoesFirst()
    {
        var old = new DateTime(2026, 1, 1);
        foreach (string name in new[] { "a", "b", "c" }) RockKept.WriteBytes(name, new byte[100]);
        string Of(string name) => Path.Combine(folder, name + RockKept.Extension);
        foreach (var (name, day) in new[] { ("a", 1), ("b", 2), ("c", 3) }) File.SetLastWriteTime(Of(name), old.AddDays(day));
        RockKept.Now = () => old.AddDays(9);
        Assert.That(RockKept.Bytes("a").Length, Is.EqualTo(100));
        RockKept.LetTheOldestGo(folder, RockKept.Extension, 250);
        Assert.That(File.Exists(Of("a")), Is.True, "visited last");
        Assert.That(File.Exists(Of("b")), Is.False);
        Assert.That(File.Exists(Of("c")), Is.True);
    }

    [Test]
    public void StrangeNumbersComeBackBitForBit()
    {
        var odd = new[] { 0f, -0f, 1f, -1f, float.NaN, float.PositiveInfinity, float.NegativeInfinity, float.Epsilon, -float.Epsilon, float.MaxValue, float.MinValue, 99f, -1e6f, 0.1f, 3f };
        foreach (int wide in new[] { 1, 4, 7, 15, 40 })
        {
            using var into = new MemoryStream();
            var w = new BinaryWriter(into);
            w.PutNear(odd, wide);
            w.PutNear(null, wide);
            w.PutNear(new float[9], wide);
            w.PutNear(new[] { 0f, -0f }, wide);
            into.Position = 0;
            var r = new BinaryReader(into);
            Assert.That(r.TakeNear().Select(BitConverter.SingleToInt32Bits), Is.EqualTo(odd.Select(BitConverter.SingleToInt32Bits)));
            Assert.That(r.TakeNear(), Is.Null);
            Assert.That(r.TakeNear(), Is.EqualTo(new float[9]));
            Assert.That(BitConverter.SingleToInt32Bits(r.TakeNear()[1]), Is.EqualTo(BitConverter.SingleToInt32Bits(-0f)));
        }
    }

    [Test]
    public void ColoursComeBackByteForByte()
    {
        var all = Enumerable.Range(0, 4 * 7 * 5).Select(k => (byte)(k * k * 31)).ToArray();
        using var into = new MemoryStream();
        new BinaryWriter(into).PutNearBytes(all, 7, 4);
        into.Position = 0;
        Assert.That(new BinaryReader(into).TakeNearBytes(4), Is.EqualTo(all));
    }
}
