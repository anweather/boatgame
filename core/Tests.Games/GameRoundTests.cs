// The game post's round (G1): three knocks a second apart while every player in holds, then playing; a let-go stops the count, so no false start; a tie cuts a notch for each; a call-off by all holding again cuts none; a player leaving with one other left ends it with no winner; untying a far player's ribbon; the keeper taking out a player no longer in the session, mid-round and between rounds; a strike untying the far ribbons first.
using System.Collections.Generic;
using NUnit.Framework;

public class GameRoundTests
{
    const int A = 0, B = 1, C = 2;

    static GameRound Tied(params int[] players)
    {
        var r = new GameRound();
        foreach (int p in players) Assert.AreEqual(Struck.Tied, r.Strike(p));
        return r;
    }

    [Test]
    public void ThreeKnocksThenPlaying()
    {
        var r = Tied(A, B);
        r.Hold(A, 5.0);
        Assert.AreEqual(RoundHeard.None, r.Step(5.0), "one hand of two starts nothing");
        r.Hold(B, 5.2);
        Assert.AreEqual(RoundHeard.Knock, r.Step(5.2));
        Assert.AreEqual(1, r.Knock);
        Assert.AreEqual(RoundPhase.CountIn, r.Phase);
        Assert.AreEqual(RoundHeard.None, r.Step(5.9));
        Assert.AreEqual(RoundHeard.Knock, r.Step(6.2));
        Assert.AreEqual(2, r.Knock);
        Assert.AreEqual(RoundHeard.Started, r.Step(7.2));
        Assert.AreEqual(RoundPhase.Playing, r.Phase);
        Assert.AreEqual(7.2, r.StartedAt, 1e-9);
    }

    [Test]
    public void ALetGoAtKnockTwoStopsIt()
    {
        var r = Tied(A, B);
        r.Hold(A, 0.0);
        r.Hold(B, 0.0);
        r.Step(0.0);
        r.Step(1.0);
        Assert.AreEqual(2, r.Knock);
        r.Let(B);
        Assert.AreEqual(RoundPhase.Open, r.Phase);
        Assert.AreEqual(0, r.Knock);
        Assert.AreEqual(RoundHeard.None, r.Step(2.0));
        Assert.AreEqual(RoundPhase.Open, r.Phase, "the third knock never comes");
        r.Hold(B, 2.5);
        Assert.AreEqual(RoundHeard.Knock, r.Step(2.5));
        Assert.AreEqual(1, r.Knock, "holding again counts from one");
    }

    [Test]
    public void AFalseStartIsImpossible()
    {
        var r = Tied(A, B, C);
        for (int i = 0; i < 200; i++)
        {
            double t = i * 0.25;
            int who = i % 3;
            if (r.Holding(who)) r.Let(who); else r.Hold(who, t);
            if (i % 7 == 0) { r.Hold(A, t); r.Hold(B, t); }
            r.Step(t);
            Assert.AreNotEqual(RoundPhase.Playing, r.Phase, "never every hand held for two seconds");
        }
        var lone = Tied(A);
        lone.Hold(A, 0.0);
        for (int k = 0; k < 5; k++) lone.Step(k);
        Assert.AreEqual(RoundPhase.Open, lone.Phase, "one ribbon cannot start a round");
        var late = Tied(A, B);
        late.Hold(A, 0.0);
        late.Hold(B, 0.0);
        late.Step(0.0);
        late.Step(1.0);
        Assert.AreEqual(Struck.Tied, late.Strike(C), "a ribbon tied in the count");
        late.Step(2.0);
        Assert.AreEqual(RoundPhase.Open, late.Phase, "stops it: the new player's hand is not on the post");
    }

    [Test]
    public void ATieGivesTwoNotches()
    {
        var r = VillageRounds.Playing(A, B, C);
        Assert.IsTrue(r.Win(new[] { A, B }, 30.0));
        Assert.AreEqual(RoundPhase.Over, r.Phase);
        CollectionAssert.AreEqual(new[] { A, B }, r.Winners);
        Assert.AreEqual(1, r.Notches(A));
        Assert.AreEqual(1, r.Notches(B));
        Assert.AreEqual(0, r.Notches(C));
        foreach (int p in new[] { A, B, C }) r.Hold(p, 40.0);
        for (int k = 0; k < 3; k++) r.Step(40.0 + k);
        Assert.AreEqual(RoundPhase.Playing, r.Phase, "the ribbons stay: a second round");
        r.Win(new[] { A }, 60.0);
        Assert.AreEqual(2, r.Notches(A), "the session's tally");
    }

    [Test]
    public void ACallOffGivesNone()
    {
        var r = VillageRounds.PlayingLetGo(A, B);
        double s = VillageRounds.Start;
        r.Hold(A, s + 5.0);
        r.Hold(B, s + 5.5);
        Assert.AreEqual(RoundHeard.FallingKnock, r.Step(s + 5.5));
        Assert.AreEqual(RoundHeard.FallingKnock, r.Step(s + 6.5));
        Assert.AreEqual(RoundHeard.CalledOff, r.Step(s + 7.5));
        Assert.AreEqual(RoundPhase.Over, r.Phase);
        Assert.AreEqual(0, r.Winners.Count);
        Assert.AreEqual(0, r.Notches(A) + r.Notches(B));

        var held = VillageRounds.Playing(A, B);
        for (int k = 0; k < 5; k++) Assert.AreEqual(RoundHeard.None, held.Step(VillageRounds.Start + k), "hands still on from the start do not call it off");
        var stopped = VillageRounds.PlayingLetGo(A, B);
        stopped.Hold(A, s + 1.0);
        stopped.Hold(B, s + 1.0);
        stopped.Step(s + 1.0);
        stopped.Step(s + 2.0);
        stopped.Let(A);
        stopped.Step(s + 3.0);
        Assert.AreEqual(RoundPhase.Playing, stopped.Phase, "a let-go stops the falling knocks");
    }

    [Test]
    public void APlayerLeavingMidRoundWithOneOtherLeftGivesNoWinner()
    {
        var r = VillageRounds.Playing(A, B);
        r.Leave(B, 20.0);
        Assert.AreEqual(RoundPhase.Over, r.Phase);
        Assert.AreEqual(0, r.Winners.Count);
        Assert.IsFalse(r.Win(new[] { A }, 21.0), "too late to win it");
        Assert.AreEqual(0, r.Notches(A));
        var three = VillageRounds.Playing(A, B, C);
        three.Leave(C, 20.0);
        Assert.AreEqual(RoundPhase.Playing, three.Phase, "two still in play on");
        three.Win(new[] { A, C }, 25.0);
        CollectionAssert.AreEqual(new[] { A }, three.Winners, "one who left wins nothing");
    }

    [Test]
    public void AFarRibbonCanBeUntiedAndANearOneCannot()
    {
        var r = Tied(A, B);
        Assert.IsFalse(r.Untie(A, B, 12f));
        Assert.IsTrue(r.Untie(A, B, GameRound.UntieFrom + 1f));
        Assert.IsFalse(r.In(B));
        Assert.AreEqual(Struck.Untied, r.Strike(A), "a second strike unties your own");
        var playing = VillageRounds.Playing(A, B);
        Assert.IsFalse(playing.Untie(A, B, 500f), "not in play: racers are far off");
        Assert.AreEqual(Struck.ToTheGame, playing.Strike(A));
        Assert.AreEqual(Struck.Nothing, playing.Strike(C));
    }

    [Test]
    public void APlayerGoneFromTheSessionMidRoundEndsItAndTheNextCountsIn()
    {
        var r = VillageRounds.Playing(A, B);
        r.KeepOnly(new[] { A, C }, 20.0);
        Assert.AreEqual(RoundPhase.Over, r.Phase, "one left in play: no round");
        Assert.AreEqual(0, r.Winners.Count);
        Assert.IsFalse(r.In(B));
        Assert.AreEqual(Struck.Untied, r.Strike(A));
        Assert.AreEqual(Struck.Tied, r.Strike(A));
        Assert.AreEqual(Struck.Tied, r.Strike(C));
        r.Hold(A, 30.0);
        r.Hold(C, 30.0);
        r.Step(30.0);
        r.Step(31.0);
        Assert.AreEqual(RoundHeard.Started, r.Step(32.0));
    }

    [Test]
    public void ARibbonOfAPlayerGoneFromTheSessionIsTakenOffBetweenRounds()
    {
        var r = Tied(A, B, C);
        int version = r.Version;
        r.KeepOnly(new[] { A, C }, 5.0);
        Assert.IsFalse(r.In(B));
        CollectionAssert.AreEqual(new[] { A, C }, r.Players);
        Assert.Greater(r.Version, version, "the post's state is sent again");
        r.Hold(A, 6.0);
        r.Hold(C, 6.0);
        r.Step(6.0);
        r.Step(7.0);
        Assert.AreEqual(RoundHeard.Started, r.Step(8.0));
        version = r.Version;
        r.KeepOnly(new[] { A, C }, 9.0);
        Assert.AreEqual(version, r.Version, "everyone still here changes nothing");
        Assert.AreEqual(RoundPhase.Playing, r.Phase);
    }

    [Test]
    public void AStrikeUntiesTheFarRibbonsBeforeItsOwn()
    {
        var r = Tied(A, B, C);
        var apart = new Dictionary<int, float> { [A] = 1f, [B] = GameRound.UntieFrom + 5f, [C] = 2f };
        Assert.AreEqual(Struck.Untied, r.StrikeAmong(A, p => apart[p]));
        CollectionAssert.AreEqual(new[] { A, C }, r.Players, "the far one's ribbon off, the striker's own still tied");
        Assert.AreEqual(Struck.Untied, r.StrikeAmong(A, p => apart[p]));
        CollectionAssert.AreEqual(new[] { C }, r.Players, "none far: the strike is the striker's own");
        Assert.AreEqual(Struck.Tied, r.StrikeAmong(A, p => apart[p]));
        apart[B] = 1f;
        Assert.AreEqual(Struck.Tied, r.StrikeAmong(B, p => apart[p]));
        var playing = VillageRounds.Playing(A, B);
        Assert.AreEqual(Struck.ToTheGame, playing.StrikeAmong(A, p => 500f), "in play racers are far off: nothing untied");
        Assert.AreEqual(2, playing.Players.Count);
    }
}
