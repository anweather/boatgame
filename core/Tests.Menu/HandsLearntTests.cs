// The mouse in the ring (HandsLearnt): the left hand's button until a thing has been carried three metres, the other hand's the first time one is full, and never again once learnt, in that save; which hand comes first does not matter, and a leap or a short lift teaches nothing.
using NUnit.Framework;
using UnityEngine;

public class HandsLearntTests
{
    HandsLearnt hands;
    Vector3 at;

    [SetUp]
    public void Fresh()
    {
        hands = new HandsLearnt();
        at = new Vector3(5f, 1f, 5f);
        hands.Step(false, false, at);
    }

    void Walk(float metres, bool left, bool right)
    {
        for (int i = 0; i < 20; i++)
        {
            at += Vector3.forward * (metres / 20f);
            hands.Step(left, right, at);
        }
    }

    [Test, Category("Smoke")]
    public void ItIsShownUntilOneThingHasBeenCarriedThreeMetresAndNeverAgain()
    {
        Assert.AreEqual(HandShown.None, hands.Shown(false, false, false), "nothing there to take");
        Assert.AreEqual(HandShown.Left, hands.Shown(true, false, false));
        Walk(10f, false, false);
        Walk(2f, true, false);
        Walk(1f, false, false);
        Walk(2f, true, false);
        Assert.AreEqual(HandShown.Left, hands.Shown(true, false, false), "let go after two metres, twice");
        Walk(1.2f, true, false);
        for (int i = 0; i < 5; i++) Assert.AreEqual(HandShown.None, hands.Shown(true, false, false));
    }

    [Test, Category("Smoke")]
    public void TheOtherHandIsShownTheFirstTimeOneIsFull()
    {
        Assert.AreEqual(HandShown.Right, hands.Shown(true, true, false));
        Walk(4f, true, false);
        Assert.AreEqual(HandShown.Right, hands.Shown(true, true, false));
        Assert.AreEqual(HandShown.None, hands.Shown(true, true, true));
        Walk(4f, true, true);
        Assert.AreEqual(HandShown.None, hands.Shown(true, true, false));
        Assert.AreEqual(3, hands.Bits);
    }

    [Test]
    public void WhoeverBeginsWithTheRightHandIsShownTheLeft()
    {
        Walk(4f, false, true);
        Assert.AreEqual(HandShown.None, hands.Shown(true, false, false));
        Assert.AreEqual(HandShown.Left, hands.Shown(true, false, true));
        Assert.AreEqual(2, hands.Bits);
    }

    [Test]
    public void ALeapOrALiftIsNoWayGone()
    {
        at += Vector3.right * 400f;
        hands.Step(true, false, at);
        for (int i = 0; i < 40; i++) hands.Step(true, false, at + Vector3.up * i);
        Assert.AreEqual(0, hands.Bits);
    }

    [Test]
    public void ASaveKeepsIt()
    {
        Walk(4f, true, false);
        var loaded = new HandsLearnt();
        loaded.Take(hands.Bits);
        Assert.AreEqual(HandShown.None, loaded.Shown(true, false, false));
        Assert.AreEqual(HandShown.Right, loaded.Shown(true, true, false));
        loaded.Take(0);
        Assert.AreEqual(HandShown.Left, loaded.Shown(true, false, false), "another save, another player's hands");
    }
}
