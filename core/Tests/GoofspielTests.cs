// Goofspiel's rules (D40): every player lays one tally a turn, hidden from the others until all have laid; the highest alone takes the prize and what rolled on to it, a tie rolls it on, and what rolls past the last is lost; a tally is laid once; the prizes in order or the last loser's; the most points win, a tie shared; 10,000 games of two and three end.
using System.Collections.Generic;
using NUnit.Framework;

public class GoofspielTests
{
    [Test]
    public void TheHighestTakesThePrizeAndATieRollsItOn()
    {
        var g = new Goofspiel(2);
        Assert.AreEqual(1, g.Prize);
        Assert.IsTrue(g.Play(0, new BoardMove(5)));
        Assert.IsFalse(g.ToMove(0), "laid, waiting for the other");
        Assert.IsTrue(g.ToMove(1));
        Assert.IsTrue(g.Play(1, new BoardMove(5)));
        Assert.AreEqual(1, g.RolledOn, "a tie rolls the 1 on");
        Assert.AreEqual(2, g.Prize);
        Assert.IsTrue(g.Play(1, new BoardMove(13)), "either may lay first");
        Assert.IsTrue(g.Play(0, new BoardMove(1)));
        Assert.AreEqual(3, g.Points(1), "the 2 and the 1 rolled on to it");
        Assert.AreEqual(0, g.RolledOn);
        Assert.AreEqual(13, g.Shown(1));
        Assert.AreEqual(1, g.Shown(0));
    }

    [Test]
    public void ATallyIsLaidOnceAndOnlyFromTheHand()
    {
        var g = new Goofspiel(2);
        Assert.IsTrue(g.Play(0, new BoardMove(7)));
        Assert.IsFalse(g.Play(0, new BoardMove(8)), "one a turn");
        Assert.IsTrue(g.Play(1, new BoardMove(2)));
        Assert.IsFalse(g.Play(0, new BoardMove(7)), "already laid");
        Assert.IsFalse(g.Play(0, new BoardMove(0)));
        Assert.IsFalse(g.Play(0, new BoardMove(14)));
        Assert.IsTrue(g.Play(0, new BoardMove(8)));
    }

    [Test]
    public void ALaidTallyIsHiddenFromTheOthersUntilAllHaveLaid()
    {
        var g = new Goofspiel(3);
        Assert.IsTrue(g.Play(2, new BoardMove(9)));
        int at = Goofspiel.Header + Goofspiel.EachPlayer * 2;
        Assert.AreEqual(9, g.SeenBy(2)[at + 1]);
        Assert.AreEqual(Cards.Hidden, g.SeenBy(0)[at + 1]);
        Assert.AreEqual(g.SeenBy(0)[at + 3], (1 << Goofspiel.Turns) - 1, "its hand still looks whole to the others");
        Assert.AreNotEqual(g.SeenBy(2)[at + 3], (1 << Goofspiel.Turns) - 1);
        Assert.IsTrue(g.Play(0, new BoardMove(9)));
        Assert.IsTrue(g.Play(1, new BoardMove(3)));
        Assert.AreEqual(9, g.SeenBy(0)[at + 2], "turned over together");
        Assert.AreEqual(1, g.RolledOn, "two nines tie for the highest; the 3 does not take it");
    }

    [Test]
    public void TheSamePlayEveryTurnTiesAndWhatRollsPastTheLastIsLost()
    {
        var g = new Goofspiel(2);
        for (int r = 1; r <= Goofspiel.Turns; r++)
        {
            Assert.IsTrue(g.Play(0, new BoardMove(r)));
            Assert.IsTrue(g.Play(1, new BoardMove(r)));
        }
        Assert.IsTrue(g.Over);
        Assert.AreEqual(0, g.RolledOn);
        Assert.AreEqual(0, g.Points(0));
        CollectionAssert.AreEqual(new[] { 0, 1 }, g.Winners);
    }

    [Test]
    public void MatchingThePrizeOneHigherWinsEveryPrizeButTheLast()
    {
        var g = new Goofspiel(2);
        for (int r = 1; r <= Goofspiel.Turns; r++)
        {
            Assert.IsTrue(g.Play(0, new BoardMove(r)));
            Assert.IsTrue(g.Play(1, new BoardMove(r == Goofspiel.Turns ? 1 : r + 1)));
        }
        Assert.AreEqual(13, g.Points(0), "the last prize, 13 against 1");
        Assert.AreEqual(78, g.Points(1), "1 to 12");
        CollectionAssert.AreEqual(new[] { 1 }, g.Winners);
    }

    [Test]
    public void TheLastLoserMayLayThePrizesOut()
    {
        var order = new[] { 13, 1, 12, 2, 11, 3, 10, 4, 9, 5, 8, 6, 7 };
        var g = new Goofspiel(2, order);
        Assert.AreEqual(13, g.Prize);
        Assert.Throws<System.ArgumentException>(() => new Goofspiel(2, new[] { 1, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 }));
        Assert.Throws<System.ArgumentException>(() => new Goofspiel(4));
    }

    [Test]
    public void TenThousandGamesOfTwoAndThreeAllEnd()
    {
        foreach (int players in new[] { 2, 3 })
        {
            int most = FixedPlayers.MostToEnd(g => new Goofspiel(players), players * Goofspiel.Turns, out int ties);
            TestContext.Out?.WriteLine($"Goofspiel, {players} players: 10,000 games, {ties} ties");
            Assert.AreEqual(players * Goofspiel.Turns, most);
        }
    }
}
