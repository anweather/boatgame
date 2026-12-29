// A great city's laying takes most of a frame only while the city is what is waited for (#1818): never in the sailing world but for a save loaded at the city, and in the city's own scene no longer than until it stands.
using NUnit.Framework;

public class LayingPaceTests
{
    [TestCase(false, false, false, LayingPace.AwaitedMs, TestName = "TheCitysOwnSceneIsWaitedFor")]
    [TestCase(false, false, true, 2f, TestName = "WhatComesOnceItStandsIsSpared")]
    [TestCase(false, true, false, 2f, TestName = "SeenFromTheSeaItIsSpared")]
    [TestCase(false, true, true, 2f, TestName = "AtSeaOnceItStandsItIsSpared")]
    [TestCase(true, true, false, LayingPace.DarkMs, TestName = "ASaveLoadedAtTheCityIsWaitedFor")]
    public void MostOfAFrameOnlyWhileTheCityIsWaitedFor(bool dark, bool inTheWorld, bool laid, float ms)
    {
        Assert.AreEqual(ms, LayingPace.Ms(dark, inTheWorld, laid));
        Assert.AreEqual(ms > 2f ? int.MaxValue : 8, LayingPace.Colliders(dark, inTheWorld, laid));
    }

    [Test]
    public void APictureStillMovesWhileOneWaits()
    {
        Assert.That(LayingPace.AwaitedMs, Is.InRange(16f, 34f));
        Assert.That(LayingPace.DarkMs, Is.LessThanOrEqualTo(50f));
    }
}
