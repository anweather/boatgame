using NUnit.Framework;

// The fluffy heaps and the sea of cloud from above: each off unless asked for, whole with no number, and the kept picture blended slower only under the fluff.
public class CloudFluffAndSeaTests
{
    [TearDown]
    public void AsBefore() => CloudFluff.Strength = 0f;

    [Test]
    public void EachOnWithNoSwitchAndLeftOutByItsOwnName()
    {
        Assert.That(CloudFluff.Asked(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(CloudFluff.Asked(new[] { "Boat.exe", CloudFluff.Flag, "0.5" }), Is.EqualTo(0.5f));
        Assert.That(CloudFluff.Asked(new[] { "Boat.exe", "-not", "cloud-fluff" }), Is.EqualTo(0f));
        Assert.That(CloudSea.Asked(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(CloudSea.Asked(new[] { "Boat.exe", "-not", "cloud-fluff" }), Is.EqualTo(1f));
        Assert.That(CloudSea.Asked(new[] { "Boat.exe", "-not", "cloud-sea" }), Is.EqualTo(0f));
    }

    [Test]
    public void TheKeptCloudsAreBlendedSlowerUnderTheFluff()
    {
        CloudFluff.Strength = 0f;
        Assert.That(CloudFluff.Blended(0.15f), Is.EqualTo(0.15f));
        CloudFluff.Strength = 1f;
        Assert.That(CloudFluff.Blended(0.15f), Is.EqualTo(0.15f * CloudFluff.BlendKept));
    }

    [Test]
    public void WhatHasJustComeIntoViewIsSoftenedOnlyUnderTheFluff()
    {
        CloudFluff.Strength = 0f;
        Assert.That(CloudFluff.FreshSoft, Is.EqualTo(0f));
        CloudFluff.Strength = 1f;
        Assert.That(CloudFluff.FreshSoft, Is.EqualTo(1f));
    }

    [TestCase(1600f, true)]
    [TestCase(1500f, false)]
    [TestCase(2f, false)]
    public void TheSeaOfCloudIsSeenFromOverItsBaseAlone(float eye, bool seen) => Assert.That(CloudSea.SeenFrom(eye, Sky.DefaultCloudBase), Is.EqualTo(seen));

    [Test]
    public void FromTheSeaTheKeptPictureIsBlendedAsBefore()
    {
        Assert.That(CloudSea.Untraced(false, false), Is.Zero);
        Assert.That(CloudSea.Untraced(true, false), Is.EqualTo(CloudsLight.UntracedShare));
        Assert.That(CloudSea.Blend(false, false, 0.15f), Is.EqualTo(0.15f));
        Assert.That(CloudSea.Blend(true, true, 0.2f), Is.EqualTo(0.2f));
    }

    [Test]
    public void FromAboveTheKeptPictureIsHeldLonger()
    {
        Assert.That(CloudSea.Blend(false, true, 0.15f), Is.EqualTo(CloudSea.BlendFromAbove));
        Assert.That(CloudSea.Untraced(false, true), Is.EqualTo(CloudSea.HeldFromAbove));
    }
}
