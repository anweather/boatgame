// The eye used to the dark under a clear sky (NightEye): with the switch off all is as it was; on, things are seen better after half a minute and not at once, a fire takes that away, no colour is left to what is dark and none is taken by day or under a moon that lights.
using NUnit.Framework;
using UnityEngine;

public class NightEyeTests
{
    static float After(float seconds, float fireDim)
    {
        float eye = 0f;
        for (float t = 0f; t < seconds; t += 0.1f) eye = NightClouds.Eye(eye, NightEye.Darkness(0f, true), 1f, 0f, fireDim, 0.1f);
        return eye;
    }

    [Test]
    public void OffItIsAsItWas()
    {
        Assert.That(NightEye.Darkness(0.3f, false), Is.EqualTo(0.3f));
        foreach (float used in new[] { 0f, 0.4f, 1f }) Assert.That(NightEye.Things(used, 0.2f, false), Is.EqualTo(NightClouds.Sees(used)));
        Assert.That(NightEye.NoColour(1f, 1f, 0f, false), Is.Zero);
    }

    [Test]
    public void ItTakesHalfAMinuteUnderTheStars()
    {
        Assert.That(After(5f, 1f), Is.LessThan(0.2f));
        Assert.That(After(NightClouds.GetsUsed + 0.5f, 1f), Is.EqualTo(1f).Within(1e-3f));
        Assert.That(NightEye.Things(1f, 0f, true), Is.EqualTo(NightEye.Clear));
        Assert.That(NightEye.Things(0f, 0f, true), Is.EqualTo(1f));
    }

    [Test]
    public void AFireNearTakesItAway() => Assert.That(After(60f, 0.3f), Is.Zero);

    [Test]
    public void ColourIsLostOnlyInTheDark()
    {
        Assert.That(NightEye.NoColour(1f, 0f, 0f, true), Is.Zero);
        Assert.That(NightEye.NoColour(1f, 1f, 1f, true), Is.Zero);
        Assert.That(NightEye.NoColour(1f, 1f, 0f, true), Is.EqualTo(NightEye.Grey));
        Assert.That(NightEye.NoColour(0f, 1f, 0f, true), Is.LessThan(NightEye.Grey * 0.3f), "by a flame");
        Assert.That(NightEye.GreyWhole, Is.LessThan(NightEye.GreyGone));
    }

    [Test]
    public void UnderCloudItIsNoWorseThanWithoutTheSwitch()
    {
        for (float used = 0f; used <= 1f; used += 0.25f) Assert.That(NightEye.Things(used, 1f, true), Is.GreaterThanOrEqualTo(NightEye.Things(used, 1f, false)));
    }
}
