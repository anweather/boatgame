// Mū tōrere's rules (G17): a stone steps to the empty point beside it, into the middle only beside one of the other's, out of the middle anywhere empty; the player who can't move loses; a position come round a third time ties; 10,000 games end.
using System.Collections.Generic;
using NUnit.Framework;

public class MuTorereTests
{
    const int E = GameBoard.Empty, A = 1, B = 2;

    [Test]
    public void TheOpeningsMovesAreTheTwoStonesBesideTheOthersIntoTheMiddle()
    {
        var m = new MuTorere();
        var choices = new List<BoardMove>();
        m.Choices(0, choices);
        CollectionAssert.AreEquivalent(new[] { new BoardMove(0, MuTorere.Middle), new BoardMove(3, MuTorere.Middle) }, choices);
        Assert.IsFalse(m.Play(0, new BoardMove(1, MuTorere.Middle)), "a stone with only its own beside it may not go in");
        Assert.IsFalse(m.Play(1, new BoardMove(4, MuTorere.Middle)), "not its turn");
        Assert.IsTrue(m.Play(0, new BoardMove(3, MuTorere.Middle)));
        m.Choices(1, choices);
        CollectionAssert.AreEquivalent(new[] { new BoardMove(4, 3) }, choices);
    }

    [Test]
    public void FromTheMiddleAStoneGoesToAnyEmptyPoint()
    {
        var m = new MuTorere(new[] { A, A, A, E, B, B, B, A, B }, 1);
        Assert.IsTrue(m.Legal(1, new BoardMove(MuTorere.Middle, 3)));
        Assert.IsFalse(m.Legal(1, new BoardMove(MuTorere.Middle, 2)));
        Assert.IsFalse(m.Legal(1, new BoardMove(4, 2)), "not beside, and not empty");
    }

    [Test]
    public void APlayerWhoCantMoveLoses()
    {
        var m = new MuTorere(new[] { B, E, A, A, A, A, B, B, B }, 1);
        Assert.IsTrue(m.Play(1, new BoardMove(0, 1)));
        Assert.IsTrue(m.Over, "the empty point has white on both sides and white holds the middle");
        CollectionAssert.AreEqual(new[] { 1 }, m.Winners);
        var blocked = new MuTorere(new[] { E, B, A, A, A, A, B, B, B }, 0);
        Assert.IsTrue(blocked.Over);
        CollectionAssert.AreEqual(new[] { 1 }, blocked.Winners);
    }

    [Test]
    public void APositionComeRoundAThirdTimeIsATie()
    {
        var m = new MuTorere();
        var cycle = new[] { (0, 3, MuTorere.Middle), (1, 4, 3), (0, MuTorere.Middle, 4), (1, 3, MuTorere.Middle), (0, 4, 3), (1, MuTorere.Middle, 4) };
        for (int round = 0; round < 2; round++)
            foreach (var (p, from, to) in cycle)
            {
                Assert.IsFalse(m.Over, $"over early, round {round}");
                Assert.IsTrue(m.Play(p, new BoardMove(from, to)), $"round {round}: {from} to {to}");
            }
        Assert.IsTrue(m.Over, "the opening's position a third time");
        Assert.AreEqual(12, m.Played);
        CollectionAssert.AreEqual(new[] { 0, 1 }, m.Winners);
    }

    [Test]
    public void TenThousandGamesAllEnd()
    {
        int most = FixedPlayers.MostToEnd(g => new MuTorere(), 100000, out int ties);
        TestContext.Out?.WriteLine($"Mū tōrere: 10,000 games, the longest {most} moves, {ties} ties");
        Assert.Greater(ties, 0, "some games go round to a tie");
    }
}
