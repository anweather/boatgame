using NUnit.Framework;

// The fluffy heaps and the sea of cloud from above: each off unless asked for, whole with no number, and the kept picture blended slower only under the fluff.
public class CloudFluffAndSeaTests
{
    [TearDown]
    public void AsBefore() => CloudFluff.Strength = 0f;

    [Test]
    public void OffUnlessAskedFor()
    {
        Assert.That(CloudFluff.Asked(new[] { "Boat.exe", CloudSea.Flag }), Is.EqualTo(0f));
        Assert.That(CloudFluff.Asked(new[] { "Boat.exe", CloudFluff.Flag }), Is.EqualTo(1f));
        Assert.That(CloudFluff.Asked(new[] { "Boat.exe", CloudFluff.Flag, "0.5" }), Is.EqualTo(0.5f));
        Assert.That(CloudSea.Asked(new[] { "Boat.exe", CloudFluff.Flag }), Is.EqualTo(0f));
        Assert.That(CloudSea.Asked(new[] { "Boat.exe", CloudSea.Flag, CloudFluff.Flag }), Is.EqualTo(1f));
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
}
