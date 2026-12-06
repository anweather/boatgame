// How a held charm is used (X28, CharmCasting): the gather's three stages and its cast only when full, a tap a drop and a longer hold a throw that flies farther the longer the hold up to its most, the gather's glow kept small from the caster's own eyes (X29), and each charm's icon its symbol's paints.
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
    public void FromTheEyesTheFullGlowKeepsToItsShareOfTheView()
    {
        float most = CharmShelfPlan.StoneSize * 6f;
        foreach (var d in new[] { 0.3f, 0.5f, 0.8f })
        {
            float eyes = CharmCasting.EyesSizeMost(d, 60f, 16f / 9f);
            Assert.That(CharmCasting.ShareOfView(eyes, d, 60f, 16f / 9f), Is.EqualTo(CharmCasting.EyesShare).Within(1e-5f), $"{d} m off");
            Assert.That(eyes, Is.LessThan(most), $"{d} m off the eyes the six-fold glow is cut down");
            Assert.That(CharmCasting.ShareOfView(most, d, 60f, 16f / 9f), Is.GreaterThan(0.08f), $"{d} m off the uncut glow fills more than 8% of the view");
        }
        Assert.That(CharmCasting.EyesSizeMost(1f, 60f, 16f / 9f), Is.GreaterThan(CharmCasting.EyesSizeMost(0.5f, 60f, 16f / 9f)));
        Assert.That(CharmCasting.EyesShare, Is.LessThan(0.08f));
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
