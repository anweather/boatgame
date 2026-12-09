using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A breaking crest's lip (B161): where a line read across the sea finds its crests, the way the lip is thrown, and its curl over the face.
public class CrestLipsTests
{
    [Test]
    public void ALinesCrestsAreItsPeaksOverTheLeast()
    {
        var height = new float[] { 0f, 1f, 3f, 1f, 0f, 0.5f, 0.2f, 2f, 4f, 4f, 1f };
        var crests = new List<CrestLips.Crest>();
        CrestLips.CrestsOf(height, 0, height.Length, 2f, -10f, 1.5f, crests);
        Assert.That(crests.Count, Is.EqualTo(2), "the low bump at 0.5 is not a crest");
        Assert.That(crests[0].at, Is.EqualTo(-6f).Within(1e-4f));
        Assert.That(crests[0].height, Is.GreaterThanOrEqualTo(3f));
        Assert.That(crests[1].at, Is.InRange(5f, 7f), "a flat top found between its two points");
    }

    [Test]
    public void ACrestFoundBetweenItsReadsIsWhereItPeaks()
    {
        var height = new float[5];
        for (int i = 0; i < 5; i++) height[i] = 5f - (i - 2.3f) * (i - 2.3f);
        var crests = new List<CrestLips.Crest>();
        CrestLips.CrestsOf(height, 0, 5, 1f, 0f, 0f, crests);
        Assert.That(crests.Count, Is.EqualTo(1));
        Assert.That(crests[0].at, Is.EqualTo(2.3f).Within(1e-3f));
        Assert.That(crests[0].height, Is.EqualTo(5f).Within(1e-3f));
    }

    [Test]
    public void TheLipIsThrownForwardAndCurlsDownTheFace()
    {
        var top = CrestLips.ProfileAt(3, 1f);
        var tip = CrestLips.ProfileAt(CrestLips.Profile - 1, 1f);
        Assert.That(top.y, Is.GreaterThan(0.3f), "it rises over the crest");
        Assert.That(tip.x, Is.GreaterThan(0.8f), "its tip is out in front of the crest");
        Assert.That(tip.y, Is.LessThan(-1f), "and down the face");
        var low = CrestLips.ProfileAt(CrestLips.Profile - 1, 0f);
        Assert.That(low.x, Is.LessThan(tip.x * 0.5f), "a crest that barely breaks leans less far over");
    }

    [Test]
    public void TheCurlFallsNoFurtherThanTheFaceBelowIt()
    {
        float size = 3f, deepest = -CrestLips.ProfileAt(CrestLips.Profile - 1, 1f).y * size;
        float falls = CrestLips.Falls(1.3f, size, 0.3f);
        Assert.That(-CrestLips.ProfileAt(CrestLips.Profile - 1, 1f, falls).y * size, Is.EqualTo(1f).Within(1e-4f), "its tip 0.3 m over a face 1.3 m under the crest");
        Assert.That(CrestLips.Falls(20f, size, 0.3f), Is.EqualTo(1f), "over a steep face it falls its whole way");
        Assert.That(CrestLips.Falls(0f, size, 0.3f), Is.EqualTo(0.15f), "over a flat one it still curls a little");
        Assert.That(CrestLips.ProfileAt(3, 1f, 0.2f), Is.EqualTo(CrestLips.ProfileAt(3, 1f)), "what rises over the crest is not lowered");
        Assert.That(deepest, Is.GreaterThan(1f));
    }

    [Test]
    public void TheLipGrowsWithTheSeaAndHowHardItBreaksWithinItsBounds()
    {
        Assert.That(CrestLips.Size(10f, 1f, 0.22f, 0.5f, 3.5f), Is.EqualTo(2.2f).Within(1e-5f));
        Assert.That(CrestLips.Size(10f, 0f, 0.22f, 0.5f, 3.5f), Is.EqualTo(1.32f).Within(1e-5f));
        Assert.That(CrestLips.Size(1f, 1f, 0.22f, 0.5f, 3.5f), Is.EqualTo(0.5f));
        Assert.That(CrestLips.Size(30f, 1f, 0.22f, 0.5f, 3.5f), Is.EqualTo(3.5f));
    }

    [Test]
    public void ALipIsThrownDownTheWindAsAStormsWavesRun()
    {
        var way = CrestLips.CrestWay(new Vector3(0f, 0f, -4f), new Vector2(3f, 4f));
        Assert.That(way.x, Is.EqualTo(0.6f).Within(1e-5f));
        Assert.That(way.y, Is.EqualTo(0.8f).Within(1e-5f), "the wind's way, though the crests' mean velocity says otherwise");
        Assert.That(CrestLips.CrestWay(new Vector3(0f, 0f, -2f), Vector2.zero), Is.EqualTo(new Vector2(0f, -1f)), "with no wind, the way the crests run");
        Assert.That(CrestLips.CrestWay(Vector3.zero, Vector2.zero), Is.EqualTo(Vector2.up));
    }
}
