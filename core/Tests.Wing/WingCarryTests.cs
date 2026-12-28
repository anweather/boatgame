using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A wing of sailcloth in the hands (WingCarry) and as the eyes read it (WingSeen, WingRound): both hands together and never one, looked at and near, a leap only where nothing is underfoot; the drops to the low side and the ribbon to the high one, within the arms' reach the bar, and a white with no hole in it.
public class WingCarryTests
{
    [Test]
    public void ItTakesBothHandsClosingTogether()
    {
        Assert.IsFalse(WingCarry.BothClose(true, false, true, false));
        Assert.IsTrue(WingCarry.BothClose(true, true, false, true), "the second hand after the first");
        Assert.IsFalse(WingCarry.BothClose(true, true, false, false), "held shut it asks once");
        Assert.AreEqual(WingHeld.Deed.Take, WingCarry.Asks(true, false, 1, true));
        Assert.IsNull(WingCarry.Asks(true, false, -1, true));
        Assert.IsNull(WingCarry.Asks(false, false, 1, true));
        Assert.AreEqual(WingHeld.Deed.PutBack, WingCarry.Asks(true, true, -1, true));
        Assert.AreEqual(WingHeld.Deed.LayDown, WingCarry.Asks(true, true, -1, false));
    }

    [Test]
    public void OnlyWhatOneLooksAtAndIsNearIsReached()
    {
        var eyes = new Vector3(0f, 1.6f, 0f);
        Assert.IsTrue(WingCarry.Reaches(eyes, Vector3.forward, new Vector3(0.2f, 1.2f, 1.8f)));
        Assert.IsFalse(WingCarry.Reaches(eyes, Vector3.back, new Vector3(0.2f, 1.2f, 1.8f)));
        Assert.IsFalse(WingCarry.Reaches(eyes, Vector3.forward, new Vector3(0f, 1.6f, 4f)));
    }

    [Test]
    public void OneLeapsWhereNothingIsUnderfoot()
    {
        Assert.IsTrue(WingCarry.Leaps(true, false, false, 2000f));
        Assert.IsFalse(WingCarry.Leaps(true, false, false, 1.1f), "a hop on the boards is a hop");
        Assert.IsFalse(WingCarry.Leaps(false, false, false, 2000f), "without a wing one falls");
        Assert.IsFalse(WingCarry.Leaps(true, true, false, 9f), "off a deck with a wing one goes for a swim");
    }

    [Test]
    public void ItOpensWhereThereIsRoomAndFoldsWhereThereIsNone()
    {
        var c = new WingCarry();
        Assert.AreEqual(WingCarry.Folded, c.Wide, 1e-4f);
        for (int i = 0; i < 90; i++) c.Goes(1f / 60f, true);
        Assert.AreEqual(1f, c.Wide, 1e-4f);
        for (int i = 0; i < 90; i++) c.Goes(1f / 60f, false);
        Assert.AreEqual(WingCarry.Folded, c.Wide, 1e-4f);
    }

    [Test]
    public void TheDropsGatherOnTheLowSideAndTheRibbonStreamsToTheHighOne()
    {
        var w = new ClothWing(new Vector3(0f, 1800f, 0f), 0f) { stage = WingStage.Aloft, fast = 11f };
        for (int i = 0; i < 240; i++) w.Flies(1f / 60f, 0f, 1f, 0f, 2, Vector3.zero, 0f, 0f, 1800f, 1800f);
        Assert.Greater(w.bank, 0.2f, "leaning right it banks right");
        float quick = Mathf.Clamp(w.DropsRun * WingFlight.Drops, -0.9f, 0.9f);
        int Many(bool low) => Enumerable.Range(0, 400).Count(k => WingSeen.Drop(k % WingSeen.Drops, 0.7f, k * 0.11f, quick) is { there: true } d && d.along > 0f == low);
        Assert.Greater(Many(true), 1.3f * Many(false), "right is the low side");
        Assert.Less(Enumerable.Range(0, WingSeen.Pieces).Sum(k => WingSeen.Streams(k, w.RibbonTo, 11f, 3f).x), 0f);
        Assert.IsFalse(Enumerable.Range(0, WingSeen.Drops).Any(k => WingSeen.Drop(k, 0f, 1f, 0f).there), "a dry wing drips");
    }

    [Test]
    public void TheBarIsWithinTheArmsAsTheyAreLaid([Values(-1f, 0f, 1f)] float bar, [Values(-1f, 0f, 1f)] float lean)
    {
        for (int hand = 0; hand < 2; hand++)
        {
            var shoulder = new Vector3(hand == 0 ? -0.19f : 0.19f, -0.14f, WingSeen.BodyAhead - 0.22f);
            Assert.Less((WingSeen.Hand(hand, bar, lean) - shoulder).magnitude, 0.79f);
        }
    }

    [Test]
    public void TheWhiteHasNoHole()
    {
        WingRound.Laid(out var at, out var triangles);
        double all = 0.0;
        for (int i = 0; i < triangles.Length; i += 3)
        {
            Vector3 a = at[triangles[i]], b = at[triangles[i + 1]], c = at[triangles[i + 2]];
            all += 2.0 * System.Math.Atan2(System.Math.Abs(Vector3.Dot(a, Vector3.Cross(b, c))), 1.0 + Vector3.Dot(a, b) + Vector3.Dot(b, c) + Vector3.Dot(c, a));
        }
        Assert.AreEqual(4.0 * System.Math.PI, all, 1e-2);
        Assert.IsTrue(at.All(p => Mathf.Abs(p.magnitude - 1f) < 1e-4f));
    }
}
