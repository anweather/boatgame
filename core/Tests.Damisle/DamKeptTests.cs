// The dam's lake as the crew shares it (702): it goes and comes through its text, a friend who joins sees the same water and stays with it, an unread text changes nothing, two on the wheel are twice as fast and two against each other hold it still, a night slept is stepped whole, and the wheel's rim is held on one side for up and the other for down.
using NUnit.Framework;
using UnityEngine;

public class DamKeptTests
{
    static DamIsle isle;

    [OneTimeSetUp]
    public void Raised() => isle = new DamIsle();

    static DamKept Fresh() => new(isle.stored, isle.StreamNumbers(), DamIsle.BargeLies);

    static void Runs(DamKept k, ref double world, float seconds, float each = 0.05f)
    {
        for (float t = 0f; t < seconds; t += each) k.Step(world += each, each);
    }

    [Test]
    public void AnUntouchedLakeSaysNothingAndReadsBackAsFull()
    {
        var k = Fresh();
        Assert.That(k.Text(), Is.Empty);
        Assert.That(k.Hears(""), Is.True);
        Assert.That(k.water.level, Is.EqualTo(DamWater.Full()).Within(0.01f));
    }

    [Test]
    public void ItComesThroughASaveAsItWas()
    {
        var k = Fresh();
        double world = 100.0;
        k.Hand(0, 1, 0.0);
        k.Decides(0.0);
        Runs(k, ref world, 70f);
        k.Hand(0, 0, 0.0);
        k.Decides(0.0);
        Runs(k, ref world, 120f);
        Assert.That(k.water.level, Is.LessThan(29.5f));
        var again = Fresh();
        Assert.That(again.Hears(k.Text(false)), Is.True);
        Assert.That(again.water.level, Is.EqualTo(k.water.level).Within(1e-3f));
        Assert.That(again.water.opened, Is.EqualTo(k.water.opened).Within(1e-4f));
        Assert.That(again.below.barge, Is.EqualTo(k.below.barge).Within(1e-3f));
        double b = world;
        Runs(k, ref world, 200f);
        Runs(again, ref b, 200f);
        Assert.That(again.water.level, Is.EqualTo(k.water.level).Within(0.02f), "and goes on alike");
    }

    [Test]
    public void AFriendWhoJoinsLaterFindsTheSameWaterAndStaysWithItBetweenTwoTellings()
    {
        DamKept host = Fresh(), friend = Fresh();
        double world = 0.0, real = 0.0;
        host.water.opened = 1f;
        Runs(host, ref world, 90f);
        double its = world;
        friend.Step(its, 0f);
        for (int n = 0; n < 4000; n++, real += 0.05)
        {
            if (n == 400) host.Hand(0, -1, real + 100.0);
            host.Decides(real);
            host.Step(world += 0.05, 0.05f);
            if (host.ToTell(real)) Assert.That(friend.Hears(host.Text()), Is.True);
            friend.Step(its += 0.05, 0.05f);
            if (n < 10) continue;
            Assert.That(friend.water.level, Is.EqualTo(host.water.level).Within(0.03f), $"at {n}");
            Assert.That(friend.water.opened, Is.EqualTo(host.water.opened).Within(0.02f), $"at {n}");
        }
    }

    [TestCase("bridges 1|1,0,0,-1")]
    [TestCase("dam 1 30 0 0")]
    [TestCase("dam 1 x 0 0 34 0")]
    [TestCase("dam 1 NaN 0 0 34 0")]
    public void ATextThatWillNotReadChangesNothing(string text)
    {
        var k = Fresh();
        k.water.opened = 0.5f;
        Assert.That(k.Hears(text), Is.False);
        Assert.That(k.water.opened, Is.EqualTo(0.5f));
    }

    [Test]
    public void TwoTogetherAreTwiceAsQuickTwoAgainstEachOtherHoldItAndWhoGoesSilentLetsGo()
    {
        float After(params int[] ways)
        {
            var k = Fresh();
            double world = 0.0;
            for (int who = 0; who < ways.Length; who++) k.Hand(who, ways[who], 0.0);
            k.Decides(1.0);
            Runs(k, ref world, 15f);
            return k.water.opened;
        }
        Assert.That(After(1), Is.EqualTo(0.25f).Within(0.01f));
        Assert.That(After(1, 1), Is.EqualTo(0.5f).Within(0.01f));
        Assert.That(After(1, 1, 1), Is.EqualTo(0.5f).Within(0.01f));
        Assert.That(After(1, -1), Is.Zero);
        var gone = Fresh();
        gone.Hand(3, 1, 0.0);
        gone.Decides(DamKept.HandsLast + 0.1);
        Assert.That(gone.Turning, Is.Zero);
    }

    [Test]
    public void ANightSleptIsStepped()
    {
        var k = Fresh();
        k.water.Lies(24.3f, 0f, 0f);
        k.Step(0.0, 0.02f);
        k.Step(600.0, 0.02f);
        k.Step(1200.0, 0.02f);
        Assert.That(k.water.level, Is.EqualTo(DamWater.Full()).Within(0.1f));
        k.Step(900.0, 0.02f);
        Assert.That(k.water.level, Is.EqualTo(DamWater.Full()).Within(0.1f), "a clock moved back takes nothing back");
    }

    [Test]
    public void TheRightSideOfTheRimLiftsTheGateAndTheHandGoesDownWithIt()
    {
        var eye = new Vector3(0f, 0f, -1.4f);
        Assert.That(DamWheel.Way(DamWheel.Met(eye, new Vector3(0.6f, 0f, 1f).normalized).Value), Is.EqualTo(1));
        Assert.That(DamWheel.Way(DamWheel.Met(eye, new Vector3(-0.6f, 0f, 1f).normalized).Value), Is.EqualTo(-1));
        Assert.That(DamWheel.Met(eye, Vector3.back), Is.Null);
        Assert.That(DamWheel.Met(new Vector3(0f, 0f, -4f), Vector3.forward), Is.Null, "too far off");
        for (float o = 0.001f; o < 0.02f; o += 0.001f)
        {
            Vector2 a = DamWheel.Grip(1, 1, o), b = DamWheel.Grip(1, 1, o + 0.0005f);
            Assert.That(b.y, Is.LessThan(a.y));
            Assert.That(a.magnitude, Is.EqualTo(DamWheel.Rim).Within(1e-3f));
        }
    }

    [Test]
    public void WhoeverStandsInTheOpenedStreamIsBorneAndTheLakeStandsStill()
    {
        var k = Fresh();
        Assert.That(k.Water(0f, 25f, 0f, out float level, out float east, out float north), Is.True);
        Assert.That((level, east, north), Is.EqualTo((k.water.level, 0f, 0f)));
        Assert.That(k.Water(2f, 3.2f, -182f, out _, out _, out north) && north == 0f, "a man wades it while the gate is shut");
        k.water.Lies(30f, 1f, DamWater.FloodMost);
        Assert.That(k.Water(2f, 3.2f, -182f, out level, out _, out north), Is.True);
        Assert.That(north, Is.LessThan(-1f));
        Assert.That(level, Is.GreaterThan(5f));
        Assert.That(k.Water(100f, 20f, -200f, out _, out _, out _), Is.False);
    }
}
