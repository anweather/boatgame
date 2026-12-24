// The first hand raised to a newcomer (HandFirst): the nearest who is free, held until it is answered, once.
using NUnit.Framework;
using UnityEngine;

public class HandFirstTests
{
    static readonly Vector2[] People = { new Vector2(0f, 0f), new Vector2(3f, 0f), new Vector2(30f, 0f) };

    [Test]
    public void TheNearestWhoIsFreeRaisesAHandAndHoldsItUntilItIsAnswered()
    {
        var rule = new HandFirst();
        var free = new[] { true, true, true };
        Assert.AreEqual(-1, rule.Step(People, free, new Vector2(12f, 0f), false), "nobody is within five metres");
        Assert.AreEqual(1, rule.Step(People, free, new Vector2(4f, 0f), false));
        Assert.AreEqual(1, rule.Step(People, free, new Vector2(-1f, 0f), false), "it stays with whoever began");
        Assert.AreEqual(1, rule.Step(People, free, new Vector2(-1f, 0f), true));
        Assert.IsTrue(rule.Met);
        Assert.AreEqual(-1, rule.Step(People, free, new Vector2(4f, 0f), false), "it is done once");
    }

    [Test]
    public void AHandSinksWhenOneWalksAwayAndRisesAgain()
    {
        var rule = new HandFirst();
        var free = new[] { false, true, false };
        Assert.AreEqual(1, rule.Step(People, free, Vector2.zero, false));
        Assert.AreEqual(1, rule.Step(People, free, new Vector2(3f, 11f), false));
        Assert.AreEqual(-1, rule.Step(People, free, new Vector2(3f, 13f), false));
        Assert.AreEqual(1, rule.Step(People, free, new Vector2(3f, 1f), false));
        free[1] = false;
        Assert.AreEqual(-1, rule.Step(People, free, new Vector2(3f, 1f), false), "called away");
    }

    [Test]
    public void AHandRaisedToNobodyMeetsNobody()
    {
        var rule = new HandFirst();
        Assert.AreEqual(-1, rule.Step(People, new[] { true, true, true }, new Vector2(100f, 0f), true));
        Assert.IsFalse(rule.Met);
    }
}
