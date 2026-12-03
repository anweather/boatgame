// Casino's rules (D40): a tally takes its pairs, sets that add up to it and builds of its value; a build needs the value still in hand, can be raised by another while single and doubled into a compound that can't; one who owns a build and holds its value may not trail; a sweep counts but on the last play; the mat goes to the last to take; the points and a tie; a hand is seen only by its holder; the same shuffle deals the same; 10,000 games of two, three and four players end with every tally counted.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class CasinoTests
{
    static int T(Suit s, int rank) => Cards.Of(s, rank);

    static Casino Table(int[] hand0, int[] hand1, params int[] mat) => new Casino(2, 1, new[] { hand0, hand1 }, mat, 0);

    [Test]
    public void ATallyTakesItsPairAndSetsThatAddUpToIt()
    {
        var c = Table(new[] { T(Suit.Fish, 5) }, new[] { T(Suit.Bird, 9) }, T(Suit.Shell, 5), T(Suit.Bird, 3), T(Suit.Star, 2), T(Suit.Star, 9));
        Assert.IsTrue(c.Legal(0, Casino.Take(0, 0b0001)));
        Assert.IsTrue(c.Legal(0, Casino.Take(0, 0b0110)));
        Assert.IsFalse(c.Legal(0, Casino.Take(0, 0b0010)), "3 is not 5");
        Assert.IsFalse(c.Legal(0, Casino.Take(0, 0b1001)), "9 is not 5");
        Assert.IsFalse(c.Legal(0, Casino.Take(0, 0b10000)), "no fifth pile");
        Assert.IsTrue(c.Play(0, Casino.Take(0, 0b0111)));
        Assert.AreEqual(4, c.TakenBy(0).Count);
        Assert.AreEqual(1, c.Mat.Count);
        Assert.AreEqual(0, c.Sweeps(0));
        Assert.AreEqual(0, c.LastTaker);
    }

    [Test]
    public void ABuildNeedsItsValueInHandAndItsOwnerMayNotTrail()
    {
        var c = new Casino(2, 1, new[] { new[] { T(Suit.Bird, 3), T(Suit.Shell, 8), T(Suit.Fish, 6) }, new[] { T(Suit.Fish, 2), T(Suit.Bird, 10), T(Suit.Star, 12) } }, new[] { T(Suit.Fish, 5), T(Suit.Star, 4) }, 0);
        Assert.IsFalse(c.Legal(0, Casino.Build(0, 7, 0b01)), "no 7 in hand, and 3 and 5 are 8");
        Assert.IsFalse(c.Legal(0, Casino.Build(0, 9, 0b01)), "no 9 in hand");
        Assert.IsTrue(c.Play(0, Casino.Build(0, 8, 0b01)));
        var built = c.Mat.Single(p => !p.Loose);
        Assert.AreEqual(8, built.value);
        Assert.AreEqual(0, built.owner);
        Assert.IsFalse(built.compound);
        Assert.IsTrue(c.Play(1, Casino.Build(0, 10, 0b10)), "the other raises the single build of 8 to 10");
        built = c.Mat.Single(p => !p.Loose);
        Assert.AreEqual(10, built.value);
        Assert.AreEqual(1, built.owner);
        Assert.AreEqual(3, built.tallies.Count);
        Assert.IsFalse(c.Legal(0, Casino.Take(0, 0b10)), "an 8 can't take a build of 10");
        Assert.IsTrue(c.Play(0, Casino.Trail(1)));
        Assert.IsFalse(c.Legal(1, Casino.Trail(1)), "white owns the 10 and holds a 10");
        Assert.IsTrue(c.Play(1, Casino.Take(0, 0b10)));
        Assert.AreEqual(4, c.TakenBy(1).Count, "the 10 and the build's three");
    }

    [Test]
    public void ACompoundBuildOfTwoEights()
    {
        var c = new Casino(2, 1, new[] { new[] { T(Suit.Bird, 3), T(Suit.Shell, 8), T(Suit.Fish, 8) }, new[] { T(Suit.Fish, 2), T(Suit.Bird, 10), T(Suit.Star, 12) } }, new[] { T(Suit.Fish, 5), T(Suit.Star, 4), T(Suit.Bird, 4) }, 0);
        Assert.IsTrue(c.Play(0, Casino.Build(0, 8, 0b111)), "3 and 5, and 4 and 4: two eights");
        var built = c.Mat.Single();
        Assert.AreEqual(8, built.value);
        Assert.IsTrue(built.compound);
        Assert.AreEqual(4, built.tallies.Count);
        Assert.IsFalse(c.Legal(1, Casino.Build(0, 10, 0b1)), "a compound build is not raised");
        Assert.IsTrue(c.Play(1, Casino.Trail(0)));
        Assert.IsTrue(c.Play(0, Casino.Take(0, 0b01)), "one 8 takes the compound 8 whole");
        Assert.AreEqual(5, c.TakenBy(0).Count);
    }

    [Test]
    public void ASweepCountsButOnTheLastPlayAndTheMatGoesToTheLastToTake()
    {
        var c = Table(new[] { T(Suit.Shell, 10), T(Suit.Bird, 6) }, new[] { T(Suit.Fish, 2), T(Suit.Star, 8) }, T(Suit.Bird, 10));
        Assert.IsTrue(c.Play(0, Casino.Take(0, 0b1)));
        Assert.AreEqual(1, c.Sweeps(0), "the mat cleared");
        Assert.IsTrue(c.Play(1, Casino.Trail(0)));
        Assert.IsTrue(c.Play(0, Casino.Trail(0)));
        Assert.IsTrue(c.Play(1, Casino.Take(0, 0b11)), "the 8 takes the 2 and the 6, the last play clears the mat, no sweep");
        Assert.AreEqual(0, c.Sweeps(1));
        Assert.IsTrue(c.Over);
    }

    [Test]
    public void TheRoundsPoints()
    {
        var c = Table(new[] { T(Suit.Shell, 10) }, new[] { T(Suit.Fish, 2) }, T(Suit.Bird, 10), T(Suit.Fish, 1));
        Assert.IsTrue(c.Play(0, Casino.Take(0, 0b01)));
        Assert.IsTrue(c.Play(1, Casino.Trail(0)));
        Assert.IsTrue(c.Over);
        Assert.AreEqual(4, c.TakenBy(0).Count, "the mat's last two go to the last to take");
        Assert.AreEqual(Casino.MostTalliesPoints + Casino.MostFishPoints + Casino.BigTallyPoints + Casino.LittleTallyPoints + Casino.OnePoints, c.Points(0));
        Assert.AreEqual(0, c.Points(1));
        CollectionAssert.AreEqual(new[] { 0 }, c.Winners);

        var d = Table(new[] { T(Suit.Shell, 10) }, new[] { T(Suit.Fish, 1) }, T(Suit.Bird, 10), T(Suit.Star, 1));
        Assert.IsTrue(d.Play(0, Casino.Take(0, 0b01)));
        Assert.IsTrue(d.Play(1, Casino.Take(0, 0b1)));
        Assert.AreEqual(Casino.BigTallyPoints, d.Points(0), "two tallies each: no one has the most");
        Assert.AreEqual(Casino.MostFishPoints + 2 * Casino.OnePoints, d.Points(1));
        CollectionAssert.AreEqual(new[] { 1 }, d.Winners);
    }

    [Test]
    public void EvenPointsAreATie()
    {
        var c = Table(new[] { T(Suit.Star, 7) }, new[] { T(Suit.Bird, 4) }, T(Suit.Bird, 7), T(Suit.Shell, 4));
        Assert.IsTrue(c.Play(0, Casino.Take(0, 0b01)));
        Assert.IsTrue(c.Play(1, Casino.Take(0, 0b1)));
        Assert.IsTrue(c.Over);
        Assert.AreEqual(0, c.Points(0));
        Assert.AreEqual(0, c.Points(1));
        CollectionAssert.AreEqual(new[] { 0, 1 }, c.Winners);
    }

    [Test]
    public void AHandIsSeenOnlyByItsHolder()
    {
        var c = new Casino(3, 0, Cards.Shuffled(5, 77.0, 30));
        var host = c.SeenBy(GameBoard.Everyone);
        var mine = c.SeenBy(1);
        Assert.AreEqual(host.Length, mine.Length);
        int hidden = mine.Count(v => v == Cards.Hidden);
        Assert.AreEqual(2 * Casino.HandSize, hidden, "the other two hands, face down");
        Assert.AreEqual(0, host.Count(v => v == Cards.Hidden));
        CollectionAssert.IsSubsetOf(c.Hand(1), mine);
    }

    [Test]
    public void TheSameShuffleDealsTheSameHands()
    {
        var a = new Casino(2, 0, Cards.Shuffled(9, 300.25, 12));
        var b = new Casino(2, 0, Cards.Shuffled(9, 300.25, 12));
        var other = new Casino(2, 0, Cards.Shuffled(9, 300.25, 13));
        CollectionAssert.AreEqual(a.SeenBy(GameBoard.Everyone), b.SeenBy(GameBoard.Everyone));
        CollectionAssert.AreNotEqual(a.SeenBy(GameBoard.Everyone), other.SeenBy(GameBoard.Everyone));
        Assert.AreEqual(Cards.DeckSize - 2 * Casino.HandSize - Casino.MatFirst, a.DeckLeft);
        Assert.AreEqual(1, a.Mover, "the player after the dealer leads");
    }

    [TestCase(2)]
    [TestCase(3)]
    [TestCase(4)]
    public void TenThousandGamesEndWithEveryTallyCounted(int players)
    {
        int ties = 0;
        for (int g = 0; g < FixedPlayers.GamesEach; g++)
        {
            var c = new Casino(players, g % players, Cards.Shuffled(g, g * 1.5, 1 + g % 51));
            int moves = FixedPlayers.PlayOut(c, g, 1000);
            Assert.IsTrue(c.Over, $"{players} players, game {g}");
            Assert.AreEqual(Cards.DeckSize, Enumerable.Range(0, players).Sum(p => c.TakenBy(p).Count), $"game {g}: every tally taken");
            Assert.AreEqual(Cards.DeckSize - Casino.MatFirst, moves);
            if (c.Winners.Count > 1) ties++;
        }
        TestContext.Out?.WriteLine($"Casino, {players} players: 10,000 games, {ties} ties");
    }
}
