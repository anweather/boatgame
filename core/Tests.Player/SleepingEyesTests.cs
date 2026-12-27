// One's own eyes in a bed (SleepingEyes): they close by themselves with the sound, show by the light through the lids that time runs on, and open when one gets up or the time that ran on has stopped.
using NUnit.Framework;
using UnityEngine;

public class SleepingEyesTests
{
    const float Dt = 1f / 60f;

    static SleepingEyes Lying(float seconds, bool runsOn, SleepingEyes eyes = null)
    {
        eyes ??= new SleepingEyes();
        for (float t = 0f; t < seconds; t += Dt) eyes.Step(true, runsOn, Dt);
        return eyes;
    }

    [Test]
    public void InABedTheEyesCloseWithinFourSecondsAndTheSoundWithThem()
    {
        Assert.AreEqual(0f, Lying(0.8f, false).Shut, "not the moment one lies down");
        var eyes = Lying(4f, true);
        Assert.AreEqual(1f, eyes.Shut, 1e-3f);
        Assert.Less(eyes.Loud, 0.5f);
        Assert.Less(eyes.Hz, 1000f);
    }

    [Test]
    public void OutOfABedNothingIsChanged()
    {
        var eyes = new SleepingEyes();
        for (int k = 0; k < 600; k++) eyes.Step(false, true, Dt);
        Assert.AreEqual(0f, eyes.Shut);
        Assert.AreEqual(1f, eyes.Loud);
    }

    [Test]
    public void GettingUpOpensThemInUnderASecond()
    {
        var eyes = Lying(20f, true);
        for (float t = 0f; t < 0.8f; t += Dt) eyes.Step(false, false, Dt);
        Assert.AreEqual(0f, eyes.Shut);
    }

    [Test]
    public void TheMorningThatStopsTheTimeWakesOne()
    {
        var eyes = Lying(20f, true);
        Assert.AreEqual(0f, Lying(3f, false, eyes).Shut);
        Assert.AreEqual(0f, Lying(20f, false, eyes).Shut, "and one is not put to sleep again without getting up");
    }

    [Test]
    public void WhileAFriendIsUpAndTimeKeepsItsPaceTheyStayShut() => Assert.AreEqual(1f, Lying(60f, false).Shut);

    [Test]
    public void TheLightThroughTheLidsSaysNightFromDay()
    {
        float Bright(float hour) => SleepingEyes.Lids(hour).r;
        Assert.Less(Bright(2f), 0.03f);
        Assert.Greater(Bright(12f), 0.4f);
        for (float h = 4.8f; h < 7f; h += 0.2f) Assert.GreaterOrEqual(Bright(h + 0.2f), Bright(h), "it grows as the morning comes");
        Assert.Greater(Bright(6f), Bright(5f) + 0.1f);
    }

    [Test]
    public void TimeRunsOnWhenTheWorldGoesFasterThanTheFrames()
    {
        Assert.IsFalse(SleepingEyes.RunsOn(0.016, 0.016f));
        Assert.IsTrue(SleepingEyes.RunsOn(0.4, 0.016f));
        Assert.IsFalse(SleepingEyes.RunsOn(4000.0, 0.016f), "a clock set anew is no night slept");
        Assert.IsFalse(SleepingEyes.RunsOn(0.0, 0f));
    }
}
