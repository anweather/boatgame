// The game post's round (G1) and the carved tallies (D40) held to the games' docs where no other test does: a new ribbon stops the count-in and the next counts from one, a strike in play is the game's only from a player in, a win notches only players in and each once, a hold only from a player in and once, a far ribbon untied in the count-in but never in play, the notches kept round after round; every shuffle a whole deck, the same thousandth of a second the same order, the deal running dry.
using System.Collections.Generic;
using NUnit.Framework;

public class RoundAndTallyRulesTests
{
    const int A = 0, B = 1, C = 2, Stranger = 9;

    static GameRound Tied(params int[] players)
    {
        var r = new GameRound();
        foreach (int p in players) r.Strike(p);
        return r;
    }

    [Test]
    public void ANewRibbonStopsTheCountInAndTheNextHoldCountsFromOne()
    {
        var r = Tied(A, B);
        r.Hold(A, 1.0);
        r.Hold(B, 1.0);
        Assert.AreEqual(RoundHeard.Knock, r.Step(1.0));
        Assert.AreEqual(RoundHeard.Knock, r.Step(2.0));
        Assert.AreEqual(2, r.Knock);
        Assert.AreEqual(Struck.Tied, r.Strike(C));
        Assert.AreEqual(0, r.Knock, "a new ribbon stops the count");
        Assert.AreEqual(RoundPhase.Open, r.Phase);
        Assert.AreEqual(RoundHeard.None, r.Step(3.0), "the new player is not holding");
        r.Hold(C, 3.5);
        Assert.AreEqual(RoundHeard.Knock, r.Step(3.5));
        Assert.AreEqual(1, r.Knock, "the count starts again from one");
        Assert.AreEqual(RoundHeard.Knock, r.Step(4.5));
        Assert.AreEqual(RoundHeard.Started, r.Step(5.5));
        Assert.AreEqual(5.5, r.StartedAt, 1e-9);
    }

    [Test]
    public void OnePlayerHoldingAloneNeverStartsARound()
    {
        var r = Tied(A);
        r.Hold(A, 0.0);
        for (int k = 0; k < 10; k++) Assert.AreEqual(RoundHeard.None, r.Step(k));
        Assert.AreEqual(RoundPhase.Open, r.Phase);
    }

    [Test]
    public void InPlayAStrikeIsTheGamesOnlyFromAPlayerIn()
    {
        var r = VillageRounds.Playing(A, B);
        Assert.AreEqual(Struck.ToTheGame, r.Strike(A));
        Assert.AreEqual(Struck.Nothing, r.Strike(Stranger));
        Assert.IsFalse(r.In(Stranger), "no ribbon is tied in play");
        Assert.IsTrue(r.In(A), "nor untied");
        Assert.IsFalse(r.Hold(Stranger, VillageRounds.Start + 1.0), "a player not in cannot hold");
    }

    [Test]
    public void AHoldIsTakenOnceAndRemembersWhenItWasTaken()
    {
        var r = Tied(A, B);
        Assert.IsTrue(double.IsNaN(r.HeldSince(A)));
        Assert.IsTrue(r.Hold(A, 4.0));
        Assert.IsFalse(r.Hold(A, 5.0), "a hand already on");
        Assert.AreEqual(4.0, r.HeldSince(A));
        Assert.IsTrue(r.Holding(A));
        Assert.IsFalse(r.Hold(Stranger, 4.0), "nothing from a player not in");
        Assert.IsTrue(r.Let(A));
        Assert.IsFalse(r.Let(A), "a hand already off");
        Assert.IsFalse(r.Holding(A));
    }

    [Test]
    public void AWinNotchesOnlyPlayersInAndEachOnce()
    {
        var r = VillageRounds.Playing(A, B, C);
        Assert.IsTrue(r.Win(new[] { A, A, Stranger }, VillageRounds.Start + 4.0));
        CollectionAssert.AreEqual(new[] { A }, r.Winners);
        Assert.AreEqual(1, r.Notches(A));
        Assert.AreEqual(0, r.Notches(Stranger));
        Assert.AreEqual(RoundPhase.Over, r.Phase);
        Assert.IsFalse(r.Win(new[] { B }, VillageRounds.Start + 5.0), "a round over is won no more");
        Assert.IsFalse(r.CallOff(VillageRounds.Start + 5.0));
        Assert.AreEqual(0, r.Notches(B));
    }

    [Test]
    public void NoRoundIsWonOrCalledOffBeforeItsPlayed()
    {
        var r = Tied(A, B);
        Assert.IsFalse(r.Win(new[] { A }, 1.0));
        Assert.IsFalse(r.CallOff(1.0));
        Assert.AreEqual(0, r.Notches(A));
        Assert.AreEqual(RoundPhase.Open, r.Phase);
    }

    [Test]
    public void NotchesAreKeptRoundAfterRoundAndTheRibbonsStayTied()
    {
        var r = Tied(A, B);
        double t = 0.0;
        for (int round = 1; round <= 3; round++)
        {
            r.Hold(A, t);
            r.Hold(B, t);
            for (int k = 0; k < GameRound.CountTo; k++) r.Step(t + k);
            Assert.AreEqual(RoundPhase.Playing, r.Phase, $"round {round}");
            r.Win(new[] { round == 2 ? B : A }, t + 10.0);
            t += 20.0;
        }
        Assert.AreEqual(2, r.Notches(A));
        Assert.AreEqual(1, r.Notches(B));
        Assert.AreEqual(3, r.Rounds);
        Assert.IsTrue(r.In(A) && r.In(B), "the ribbons stay tied for the next round");
        Assert.IsFalse(r.Holding(A) || r.Holding(B), "every hand comes off at the end");
        Assert.AreEqual(Struck.Untied, r.Strike(B), "after a round a strike unties");
        Assert.AreEqual(1, r.Notches(B), "a notch is the session's, kept when the ribbon comes off");
    }

    [Test]
    public void AFarRibbonIsUntiedInTheCountInButNeverInPlay()
    {
        var r = Tied(A, B, C);
        r.Hold(A, 0.0);
        r.Hold(B, 0.0);
        r.Hold(C, 0.0);
        Assert.AreEqual(RoundHeard.Knock, r.Step(0.0));
        Assert.IsFalse(r.Untie(A, A, GameRound.UntieFrom + 5f), "not one's own");
        Assert.IsFalse(r.Untie(A, C, GameRound.UntieFrom), "not at the distance itself");
        Assert.IsTrue(r.Untie(A, C, GameRound.UntieFrom + 5f));
        Assert.IsFalse(r.In(C));
        Assert.AreEqual(0, r.Knock, "taking a player out stops the count");

        var playing = VillageRounds.Playing(A, B, C);
        Assert.IsFalse(playing.Untie(A, C, GameRound.UntieFrom + 50f));
        Assert.IsTrue(playing.In(C));
    }

    [Test]
    public void EveryChangeMovesTheVersionToSend()
    {
        var r = new GameRound();
        int v = r.Version;
        r.Strike(A);
        Assert.Greater(r.Version, v);
        v = r.Version;
        r.Strike(B);
        Assert.Greater(r.Version, v);
        v = r.Version;
        r.Hold(A, 0.0);
        Assert.Greater(r.Version, v);
        v = r.Version;
        r.Step(0.0);
        Assert.AreEqual(v, r.Version, "nothing heard, nothing to send");
        r.Hold(B, 0.0);
        v = r.Version;
        r.Step(0.0);
        Assert.Greater(r.Version, v, "a knock");
        v = r.Version;
        r.Let(A);
        Assert.Greater(r.Version, v);
    }

    [Test]
    public void EveryShuffleIsTheWholeDeckOnce()
    {
        for (int cut = 0; cut < 50; cut++)
        {
            var order = Cards.Shuffled(7, 1234.5678, cut);
            Assert.AreEqual(Cards.DeckSize, order.Length);
            var seen = new HashSet<int>(order);
            Assert.AreEqual(Cards.DeckSize, seen.Count, $"cut {cut}");
            foreach (int t in order) Assert.That(t, Is.InRange(0, Cards.DeckSize - 1));
        }
    }

    [Test]
    public void TheMomentIsTheSharedClockToTheThousandth()
    {
        CollectionAssert.AreEqual(Cards.Shuffled(3, 50.0001, 4), Cards.Shuffled(3, 50.0009, 4), "within the same thousandth of a second");
        CollectionAssert.AreNotEqual(Cards.Shuffled(3, 50.000, 4), Cards.Shuffled(3, 50.001, 4), "the next thousandth");
        CollectionAssert.AreNotEqual(Cards.Shuffled(3, 50.0, 4), Cards.Shuffled(4, 50.0, 4), "another world");
        Assert.AreEqual(50001, Cards.Moment(50.0019));
    }

    [Test]
    public void ASuitIsItsThirteenRanksInOrder()
    {
        foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
        {
            var tallies = Cards.OfSuit(suit);
            Assert.AreEqual(Cards.Ranks, tallies.Length);
            for (int r = 0; r < tallies.Length; r++)
            {
                Assert.AreEqual(suit, Cards.SuitOf(tallies[r]));
                Assert.AreEqual(r + Cards.LowRank, Cards.RankOf(tallies[r]));
            }
        }
        Assert.AreEqual("13 Star", Cards.Name(Cards.DeckSize - 1));
        Assert.AreEqual("1 Fish", Cards.Name(0));
    }

    [Test]
    public void TheDeckRunsDryAndThenGivesNoTally()
    {
        var deck = new Deck(Cards.Fresh());
        for (int k = 0; k < Cards.DeckSize; k++) Assert.AreEqual(k, deck.Draw());
        Assert.AreEqual(0, deck.Left);
        Assert.AreEqual(Cards.NoTally, deck.Draw());
        Assert.AreEqual(0, deck.Left);
        var order = Cards.Fresh();
        var kept = new Deck(order);
        order[0] = 40;
        Assert.AreEqual(0, kept.Draw(), "a deck keeps its own order");
    }
}
