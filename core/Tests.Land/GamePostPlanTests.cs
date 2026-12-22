// The game post's plain parts (R47, GamePostPlan): a quick close and open of the hand strikes, a long one holds and then lets go, and the round's state as the keeper sends it is read whole by a joined player, once, with the knocks it makes heard.
using System.Collections.Generic;
using NUnit.Framework;

public class GamePostPlanTests
{
    [Test]
    public void AQuickCloseStrikes()
    {
        var hand = new GamePostHand();
        Assert.AreEqual(GamePostHand.None, hand.Step(true, true, 10.0, out _));
        Assert.AreEqual(GamePostHand.Strike, hand.Step(true, false, 10.2, out double stamp));
        Assert.AreEqual(10.0, stamp);
    }

    [Test]
    public void ALongCloseHoldsThenLetsGo()
    {
        var hand = new GamePostHand();
        hand.Step(true, true, 5.0, out _);
        Assert.AreEqual(GamePostHand.Hold, hand.Step(true, true, 5.5, out double held));
        Assert.AreEqual(5.0, held);
        Assert.AreEqual(GamePostHand.None, hand.Step(true, true, 6.0, out _));
        Assert.AreEqual(GamePostHand.Let, hand.Step(false, false, 7.0, out double let));
        Assert.AreEqual(7.0, let);
    }

    [Test]
    public void AHandClosedOffThePostDoesNothing()
    {
        var hand = new GamePostHand();
        Assert.AreEqual(GamePostHand.None, hand.Step(false, true, 1.0, out _));
        Assert.AreEqual(GamePostHand.None, hand.Step(false, false, 1.1, out _));
    }

    [Test]
    public void TheRoundsStateIsReadWholeAndOnce()
    {
        var seen = new GamePostState();
        var heard = new List<string>();
        const string state = "2;1;0;12.5;3,8;8;3:2,5:1;5";
        Assert.IsTrue(seen.Take(state, (name, pitch) => heard.Add(name), 2, 3, 3));
        Assert.AreEqual(2, seen.Phase);
        Assert.AreEqual(1, seen.Knock);
        Assert.AreEqual(12.5, seen.StartedAt);
        CollectionAssert.AreEqual(new[] { 3, 8 }, seen.players);
        CollectionAssert.AreEqual(new[] { 8 }, seen.holding);
        Assert.AreEqual(2, seen.Notches(3));
        Assert.AreEqual(1, seen.Notches(5));
        CollectionAssert.AreEqual(new[] { 5 }, seen.winners);
        CollectionAssert.AreEqual(new[] { "Game: knock" }, heard);
        Assert.IsFalse(seen.Take(state, (name, pitch) => heard.Add(name), 2, 3, 3), "the same state twice is drawn once");
    }

    [Test]
    public void AFallingKnockEndingTheRoundIsHeard()
    {
        var seen = new GamePostState();
        var heard = new List<(string, float)>();
        seen.Take("2;3;2;1;3,8;;;", (name, pitch) => heard.Add((name, pitch)), 2, 3, 3);
        heard.Clear();
        seen.Take("3;3;2;1;3,8;;;8", (name, pitch) => heard.Add((name, pitch)), 2, 3, 3);
        Assert.AreEqual(1, heard.Count);
        Assert.AreEqual("Game: falling knock", heard[0].Item1);
        Assert.AreEqual(1f - 0.12f * 3, heard[0].Item2);
    }
}
