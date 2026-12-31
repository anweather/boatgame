// A hurried passage eases to plain time before the dangers a charm puts on the sea (R46): a cast iceberg (X25) and a rogue wave (X23), each made from the game's strike rules as the meteor makes it and put on the sea's list as the meteor puts it (SeaDangers), met head on at a slow, a fair and a fast pace; none of it is felt once the list is empty.
using System.IO;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts dangers on the sea's one list, which every hurry's look reads")]
public class HurryCastDangersTests
{
    const int Tps = 6;
    static readonly Vector2 Open = new(2600f, -9000f);

    static StrikeRules rules;

    static StrikeRules Rules()
    {
        if (rules != null) return rules;
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        string rel = Path.Combine("unity", "Assets", "StreamingAssets", "Chemistry");
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, rel, StrikeRules.FileName))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, "the game's strike rules, " + rel);
        return rules = StrikeRules.FromJson(File.ReadAllText(Path.Combine(dir.FullName, rel, StrikeRules.FileName)));
    }

    static long CastTick => (long)(HurryDangersTests.WorldNow * Tps) - Tps;

    static void PutBerg(Iceberg berg) => SeaDangers.Put(berg, new SeaDangers.Danger(SeaDangers.Kind.Ice, new Vector2((float)berg.X, (float)berg.Z), (float)berg.DangerReach, berg.GoneSeconds));

    static void PutRogue(WaveGroup wave) => SeaDangers.Put(wave, new SeaDangers.Danger(SeaDangers.Kind.Wave, new Vector2((float)wave.X, (float)wave.Z), (float)wave.DangerReach, wave.EndSeconds));

    [SetUp]
    public void Empty() => SeaDangers.Reset();

    [TearDown]
    public void EmptyAfter() => SeaDangers.Reset();

    [Test]
    public void TheOpenWaterChosenHoldsNoDangerOfItsOwn()
    {
        var d = new HurryDangers();
        for (float y = -3000f; y <= 600f; y += 300f)
        {
            var at = Open + new Vector2(0f, y);
            d.Look(HurryDangersTests.Seed, at, Vector2.up, Hurry.Ahead(9f), HurryDangersTests.WorldNow);
            Assert.AreEqual(Hurry.Why.None, d.At(at, HurryDangersTests.NoLand), $"at ({at.x:0}, {at.y:0})");
            Assert.AreEqual(Hurry.Why.None, d.Ahead(HurryDangersTests.NoLand, at, Vector2.up, 9f), $"ahead of ({at.x:0}, {at.y:0})");
        }
    }

    [TestCase(2.5f)]
    [TestCase(4.6f)]
    [TestCase(9f)]
    public void HurriedAtACastIcebergItIsBackAtPlainTimeBeforeTheBerg(float speed)
    {
        var berg = Iceberg.Of(new MeteorCast(Open.x - 100.0, Open.y, Open.x, Open.y, CastTick), Rules(), Tps);
        Assert.Greater(berg.GoneSeconds, HurryDangersTests.WorldNow, "the berg is afloat when the passage meets it");
        Assert.AreEqual(42.0, berg.DangerReach, 1e-9, "half its 84 m");
        PutBerg(berg);
        var at = new Vector2((float)berg.X, (float)berg.Z);
        var start = at - Vector2.up * (Hurry.Ahead(speed) + 2000f);
        var (why, plain) = HurryDangersTests.Hurried(start, Vector2.up, speed, (d, p) => World.Distance(p, at) <= berg.DangerReach);
        Assert.IsTrue(plain, "it came to the cast berg at speed");
        Assert.AreEqual(Hurry.Why.Ice, why);
    }

    [TestCase(2.5f)]
    [TestCase(9f)]
    public void HurriedAtARockOnTheWayItIsBackAtPlainTimeBeforeIt(float speed)
    {
        const float reach = 10.8f;
        SeaDangers.Put("a rock", new SeaDangers.Danger(SeaDangers.Kind.Rock, Open, reach, double.PositiveInfinity));
        var start = Open - Vector2.up * (Hurry.Ahead(speed) + 2000f);
        var (why, plain) = HurryDangersTests.Hurried(start, Vector2.up, speed, (d, p) => World.Distance(p, Open) <= reach);
        Assert.IsTrue(plain, "it came to the rock at speed");
        Assert.AreEqual(Hurry.Why.Land, why);
        SeaDangers.Put("a rock", new SeaDangers.Danger(SeaDangers.Kind.Rock, Open + Vector2.right * 46f, reach, double.PositiveInfinity));
        Assert.AreEqual(Hurry.Why.None, HurryDangersTests.Hurried(start, Vector2.up, speed, (d, p) => p.y > Open.y + 200f).why, "a rock beside the way stops nobody");
    }

    [TestCase(2.5f)]
    [TestCase(4.6f)]
    [TestCase(9f)]
    public void HurriedAtARogueWaveItIsBackAtPlainTimeBeforeItsReach(float speed)
    {
        var wave = RogueWave.Of(new MeteorCast(Open.x - 100.0, Open.y, Open.x, Open.y, CastTick), Rules(), Tps);
        Assert.Greater(wave.EndSeconds, HurryDangersTests.WorldNow, "the wave is running when the passage meets it");
        Assert.AreEqual(Rules().RogueStartRadius + Rules().RogueLength, wave.DangerReach, 1e-9, "as far as it rises beyond its focus and a wave's length more");
        PutRogue(wave);
        var focus = new Vector2((float)wave.X, (float)wave.Z);
        var start = focus - Vector2.up * ((float)wave.DangerReach + Hurry.Ahead(speed) + 2000f);
        var (why, plain) = HurryDangersTests.Hurried(start, Vector2.up, speed, (d, p) => World.Distance(p, focus) <= wave.DangerReach);
        Assert.IsTrue(plain, "it came into the rogue wave's reach at speed");
        Assert.AreEqual(Hurry.Why.Rogue, why);
    }

    [Test]
    public void AWaveOverOrADangerTakenAwayIsNoLongerSeen()
    {
        var wave = RogueWave.Of(new MeteorCast(Open.x - 100.0, Open.y, Open.x, Open.y, CastTick), Rules(), Tps);
        PutRogue(wave);
        var focus = new Vector2((float)wave.X, (float)wave.Z);
        var d = new HurryDangers();
        d.Look(HurryDangersTests.Seed, focus, Hurry.Ahead(4f), HurryDangersTests.WorldNow);
        Assert.AreEqual(Hurry.Why.Rogue, d.At(focus, HurryDangersTests.NoLand));
        d.Look(HurryDangersTests.Seed, focus, Hurry.Ahead(4f), wave.EndSeconds);
        Assert.AreEqual(Hurry.Why.None, d.At(focus, HurryDangersTests.NoLand), "over at its end");
        SeaDangers.Remove(wave);
        d.Look(HurryDangersTests.Seed, focus, Hurry.Ahead(4f), HurryDangersTests.WorldNow);
        Assert.AreEqual(Hurry.Why.None, d.At(focus, HurryDangersTests.NoLand), "taken away");
    }
}
