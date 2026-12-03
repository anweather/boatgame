// The passage measurer's helm off the land (B365): a coast across the way wanted is tacked away from on a beat, and swung clear of off the wind.
using System;
using NUnit.Framework;
using UnityEngine;

public class PassageHelmTests
{
    static readonly Func<Vector2, float> NorthCoast = q => q.y > 300f ? 5f : -20f;

    [Test]
    public void OpenSeaKeepsTheHeadingWanted()
    {
        Assert.AreEqual(30f, PassageHelm.Heading(q => -50f, Vector2.zero, 30f, 300f, 52f, 500f), 1e-3f);
    }

    [Test]
    public void OnABeatAtACoastAheadTheHelmTacksAwayAndHoldsTheOtherTackOnlyWhenItIsClear()
    {
        Func<Vector2, float> eastCoast = q => q.x > 300f ? 5f : -20f;
        Assert.IsTrue(PassageHelm.TackAway(eastCoast, Vector2.zero, 0f, 52f, 1f, 500f), "starboard runs at the coast east, port is open");
        Func<Vector2, float> bay = q => q.x > 300f || q.x < -300f ? 5f : -20f;
        Assert.IsFalse(PassageHelm.TackAway(bay, Vector2.zero, 0f, 52f, 1f, 500f), "both tacks blocked: stay");
        Assert.IsFalse(PassageHelm.TackAway(q => -50f, Vector2.zero, 0f, 52f, 1f, 500f), "open sea: no tack");
    }

    [Test]
    public void OffTheWindTheHelmSwingsToTheNearestClearHeadingItCanSail()
    {
        float h = PassageHelm.Heading(NorthCoast, Vector2.zero, 0f, 180f, 52f, 500f);
        Assert.IsTrue(PassageHelm.Clear(NorthCoast, Vector2.zero, h, 500f), $"clear at {h}");
        Assert.IsTrue(PassageHelm.Sailable(h, 180f, 52f));
        Assert.AreEqual(60f, Mathf.Abs(Mathf.DeltaAngle(0f, h)), 0.01f, "the least swing that clears 500 m of a coast 300 m north");
        Assert.AreEqual(300f, PassageHelm.Heading(NorthCoast, Vector2.zero, 0f, 90f, 52f, 500f), 0.01f, "60 degrees toward the wind is inside the beat; the other way");
    }

    [Test]
    public void TheLookGrowsWithTheBoatsSpeedPastTheHurrysOwnStop()
    {
        Assert.Greater(PassageHelm.Look(1.5f), Hurry.Ahead(1.5f));
        Assert.Greater(PassageHelm.Look(8f), PassageHelm.Look(1.5f));
    }
}
