// One stick that says where to, and the hands on the oars do the rest (OarsInHand): she is turned on the spot for a place far off to a side, rowed straight for one ahead, eased before she swings past, backed for one right behind, and what one looks at stays while she turns.
using NUnit.Framework;
using UnityEngine;

public class OarsInHandTests
{
    [Test]
    public void APlaceAheadIsRowedForWithBothOarsAlikeAndAsHardAsTheStickIsPushed()
    {
        Assert.AreEqual(new Vector2(1f, 1f), OarsInHand.Toward(0f, 0f, 1f));
        Assert.AreEqual(new Vector2(0.5f, 0.5f), OarsInHand.Toward(360f, 0f, 0.5f));
        Assert.AreEqual(Vector2.zero, OarsInHand.Toward(40f, 10f, OarsInHand.Dead * 0.5f));
    }

    [Test]
    public void APlaceToStarboardIsTurnedToByThePortOarAndTheOtherWayRound([Values(15f, 45f, 90f, 140f)] float off)
    {
        var starboard = OarsInHand.Toward(off, 0f, 1f);
        var port = OarsInHand.Toward(-off, 0f, 1f);
        Assert.Greater(starboard.x, starboard.y);
        Assert.AreEqual(starboard.x, port.y, 1e-5f);
        Assert.AreEqual(starboard.y, port.x, 1e-5f);
        Assert.LessOrEqual(Mathf.Max(Mathf.Abs(starboard.x), Mathf.Abs(starboard.y)), 1f);
        if (off >= OarsInHand.Pivots) Assert.AreEqual(-starboard.x, starboard.y, 1e-5f, "she is turned on the spot");
    }

    [Test]
    public void ASwingThatWouldCarryHerPastIsHeldAgainst()
    {
        var swings = OarsInHand.Toward(10f, 30f, 1f);
        Assert.Less(swings.x, swings.y);
    }

    [Test]
    public void APlaceRightBehindIsBackedTo()
    {
        var back = OarsInHand.Toward(180f, 0f, 1f);
        Assert.AreEqual(new Vector2(-1f, -1f), back);
    }

    [Test]
    public void WhatOneLooksAtStaysWhileSheTurnsUnderOne()
    {
        Assert.AreEqual(20f, OarsInHand.LookKept(30f, 350f, 0f), 1e-4f);
        Assert.AreEqual(90f, OarsInHand.Way(new Vector2(1f, 0f)), 1e-4f);
    }
}
