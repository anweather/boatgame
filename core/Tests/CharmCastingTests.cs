// How a held charm is used (X28, CharmCasting): the gather's three stages and its cast only when full, a tap a drop and a longer hold a throw that flies farther the longer the hold up to its most, and each charm's icon its symbol's paints.
using NUnit.Framework;
using UnityEngine;

public class CharmCastingTests
{
    [Test]
    public void TheGatherCastsOnlyWhenFull()
    {
        Assert.That(CharmCasting.StageOf(-1f), Is.EqualTo(CharmCasting.Stage.None));
        Assert.That(CharmCasting.StageOf(0f), Is.EqualTo(CharmCasting.Stage.Begun));
        Assert.That(CharmCasting.StageOf(CharmCasting.GatherSeconds * 0.49f), Is.EqualTo(CharmCasting.Stage.Begun));
        Assert.That(CharmCasting.StageOf(CharmCasting.GatherSeconds * 0.5f), Is.EqualTo(CharmCasting.Stage.Half));
        Assert.That(CharmCasting.StageOf(CharmCasting.GatherSeconds), Is.EqualTo(CharmCasting.Stage.Full));
        Assert.That(CharmCasting.Casts(CharmCasting.GatherSeconds - 0.01f), Is.False);
        Assert.That(CharmCasting.Casts(CharmCasting.GatherSeconds), Is.True);
        Assert.That(CharmCasting.Share(CharmCasting.GatherSeconds * 0.5f), Is.EqualTo(0.5f).Within(1e-6f));
        Assert.That(CharmCasting.Share(5f), Is.EqualTo(1f));
    }

    [Test]
    public void ATapDropsAndAHoldThrowsFartherTheLongerItIs()
    {
        Assert.That(CharmCasting.Throws(CharmCasting.TapSeconds - 0.01f), Is.False);
        Assert.That(CharmCasting.ThrowSpeed(0.1f), Is.EqualTo(0f));
        Assert.That(CharmCasting.ThrowSpeed(CharmCasting.TapSeconds), Is.EqualTo(CharmCasting.ThrowLeast));
        Assert.That(CharmCasting.ThrowSpeed(CharmCasting.TapSeconds + CharmCasting.ThrowWindUp), Is.EqualTo(CharmCasting.ThrowMost));
        Assert.That(CharmCasting.ThrowSpeed(10f), Is.EqualTo(CharmCasting.ThrowMost));
        var look = new Vector3(0f, 0f, 1f);
        float last = 0f;
        foreach (var held in new[] { 0.3f, 0.6f, 0.9f, 1.25f })
        {
            float d = CharmCasting.LandsAlong(new Vector3(0f, 1.4f, 0f), CharmCasting.ThrowVelocity(look, held), 0f);
            Assert.That(d, Is.GreaterThan(last + 0.5f), $"held {held} s");
            last = d;
        }
        Assert.That(last, Is.InRange(12f, 25f), "a full throw lands a stone's throw off");
    }

    [Test]
    public void EachCharmsIconIsItsSymbolsPaints()
    {
        foreach (var kind in CharmShelfPlan.Kinds)
        {
            var px = CharmCasting.Icon(kind, 32);
            Assert.That(px.Length, Is.EqualTo(32 * 32));
            int painted = 0;
            foreach (var c in px)
                if (c.a > 0f) painted++;
            Assert.That(painted, Is.InRange(32 * 32 / 12, 32 * 32 * 2 / 3), kind);
        }
    }
}
