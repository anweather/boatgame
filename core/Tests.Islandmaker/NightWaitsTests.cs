// The night waits (NightWaits): only in its deep hours, only for a crew that is at something and stirs, eased in and out, never more than its most; the hour never turns back and never jumps; who lies down till morning, or hurries the world, has no longer night; what was waited is given back in the nights after, never in a day nor to a crew that is at it, and is told and kept as one number.
using NUnit.Framework;

public class NightWaitsTests
{
    const double Day = 1200.0;

    static (NightWaits night, float hours) Goes(float fromHour, float seconds, bool going, bool stirs, float step = 0.25f)
    {
        var night = new NightWaits();
        float hour = fromHour, gone = 0f, pace = 1f;
        for (float s = 0f; s < seconds; s += step)
        {
            if (stirs) night.Stirred();
            float held = night.Step(step, hour % 24f, going, Day), on = (step - held) / (float)Day * 24f;
            Assert.That(on, Is.GreaterThan(0f), "the hour never turns back nor stands");
            Assert.That(System.Math.Abs(night.Pace - pace), Is.LessThan(0.05f), "nor jumps");
            pace = night.Pace;
            hour += on;
            gone += on;
        }
        return (night, gone);
    }

    [Test]
    public void TheDeepNightGoesByAtAThirdForACrewThatIsAtIt()
    {
        var (night, hours) = Goes(24f, 120f, true, true);
        Assert.AreEqual(NightWaits.Slowest, night.Pace, 1e-4f);
        Assert.Less(hours, 120f / 50f * 0.45f);
        Assert.AreEqual(hours - 120f / 50f, night.Behind, 0.01f);
    }

    [TestCase(20f, true, true)]
    [TestCase(6f, true, true)]
    [TestCase(24f, false, true)]
    [TestCase(24f, true, false)]
    public void ElseItGoesOn(float from, bool going, bool stirs) => Assert.AreEqual(0f, Goes(from, 60f, going, stirs).night.Behind);

    [Test]
    public void NeverMoreThanItsMostInANight()
    {
        var night = Goes(24f, 1500f, true, true).night;
        Assert.That(night.Behind / 24f * -Day, Is.InRange(200f, NightWaits.Most + 12f));
        Assert.AreEqual((0f, 1f), (night.Waited, night.Pace), "and the next night has its own");
    }

    [Test]
    public void AHurriedWorldIsNotHeld() => Assert.AreEqual(0f, Goes(24f, 100f, true, true, 2f).night.Behind);

    static NightWaits Behind(float hours)
    {
        var night = new NightWaits();
        night.Read(NightWaits.Written(-hours));
        return night;
    }

    static float GivenBack(NightWaits night, float from, float seconds, float step, bool going, bool stirs, bool hurried)
    {
        float hour = from, gone = 0f, was = night.Behind, pace = 1f;
        for (float s = 0f; s < seconds && NightWaits.IsDeep(hour % 24f); s += step)
        {
            if (stirs) night.Stirred();
            float held = night.Step(step, hour % 24f, going, Day, hurried);
            Assert.That(night.Pace, Is.InRange(going && stirs ? NightWaits.Slowest : 1f, NightWaits.WhileAllSleep));
            if (!hurried) Assert.That(System.Math.Abs(night.Pace - pace), Is.LessThan(0.05f), "eased");
            pace = night.Pace;
            hour += (step - held) / (float)Day * 24f;
            gone += step;
        }
        return night.Behind - was;
    }

    [Test]
    public void WhatWasWaitedIsGivenBackUnseen()
    {
        float awake = GivenBack(Behind(7f), 23.8f, 600f, 0.25f, false, true, false), asleep = GivenBack(Behind(7f), 23.8f, 600f, 1f, false, false, true);
        Assert.That(awake, Is.InRange(1f, 2f));
        Assert.That(asleep, Is.InRange(2f, 4f));
        Assert.AreEqual(0f, GivenBack(Behind(7f), 12f, 100f, 0.25f, false, false, false), "never by day");
        Assert.Less(GivenBack(Behind(7f), 23.8f, 100f, 0.25f, true, true, false), 0f, "a crew at it has a longer night still");
        var little = Behind(0.5f);
        GivenBack(little, 23.8f, 600f, 0.25f, false, false, false);
        Assert.AreEqual(0f, little.Behind, "and no more than was waited");
    }

    [Test]
    public void WhoeverKeepsTheWorldNextGoesOnFromTheNightTheSkyShows()
    {
        var night = new NightWaits();
        night.Follows(-3f);
        Assert.AreEqual(-3f, night.Behind, "the host is gone, and the sun stays where it stood");
        night.Step(1f, 1f, false, 1200.0);
        Assert.That(night.Behind, Is.GreaterThan(-3f).And.LessThan(-2.9f), "and is given back from there");
        float pace = night.Pace;
        night.Follows(night.Behind);
        Assert.AreEqual(pace, night.Pace, "one's own night goes on as it was");
        night.Follows(5f);
        Assert.AreEqual(0f, night.Behind);
    }

    [Test]
    public void TheNightIsTakenFromTheSkyBeforeItIsWrittenThere()
    {
        string play = System.IO.File.ReadAllText(System.IO.Path.Combine(IslandsKeptInTheCore.Root(), "unity/Assets/Boat/Scripts/City/Game/LastBoat/LastBoatInPlay.cs"));
        int follows = play.IndexOf("night.Follows(sky.NightWaits);"), writes = play.IndexOf("sky.NightWaits = night.Behind;");
        Assert.That(follows, Is.Positive.And.LessThan(writes));
        Assert.That(follows, Is.LessThan(play.IndexOf("night.Step(")));
    }

    [Test]
    public void ItIsToldAndKeptAsOneNumber()
    {
        Assert.AreEqual("", new NightWaits().Text);
        Assert.AreEqual(-3.25f, Behind(3.25f).Behind);
        foreach (string bad in new[] { null, "", "x", "3", "-900", "NaN", "-Infinity" }) Assert.AreEqual((1.5f, 0f), NightWaits.Loaded(true, 1.5f, bad));
        Assert.AreEqual((1.5f, -3.25f), NightWaits.Loaded(true, 1.5f, "-3.25"));
        Assert.AreEqual((1.5f - 3.25f, 0f), NightWaits.Loaded(false, 1.5f, "-3.25"), "a game without it has the same sun");
    }

    [Test]
    public void AVillagesDayIsMadeAgainOnlyBeforeAnybodyIsUpAndOnlyIfTheNightMovedIt()
    {
        Assert.IsTrue(NightWaits.MadeAgain(5f, 0.0, -0.1));
        Assert.IsFalse(NightWaits.MadeAgain(5f, -0.1, -0.1));
        foreach (float hour in new[] { 1f, 4.5f, 6f, 12f, 23.9f }) Assert.IsFalse(NightWaits.MadeAgain(hour, 0.0, -0.1));
    }
}
