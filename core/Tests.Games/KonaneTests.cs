// Kōnane's rules (G19): black lifts from the middle or a corner, white beside the gap; every move then jumps the other's stones in one straight line, never turning, and one who can't jump loses; 6 by 6 and 8 by 8; 10,000 games of each end, never tied.
using System.Collections.Generic;
using NUnit.Framework;

public class KonaneTests
{
    const int E = GameBoard.Empty, K = 1, W = 2;

    static List<BoardMove> Choices(Konane k, int player)
    {
        var choices = new List<BoardMove>();
        k.Choices(player, choices);
        return choices;
    }

    [Test]
    public void BlackLiftsFromTheMiddleOrACornerAndWhiteBesideTheGap()
    {
        var k = new Konane();
        CollectionAssert.AreEquivalent(new[] { new BoardMove(0), new BoardMove(14), new BoardMove(21), new BoardMove(35) }, Choices(k, 0));
        Assert.IsFalse(k.Play(0, new BoardMove(2)), "not the middle nor a corner");
        Assert.IsFalse(k.Play(0, new BoardMove(5)), "a white corner");
        Assert.IsTrue(k.Play(0, new BoardMove(0)));
        Assert.AreEqual(Konane.Phase.WhiteLifts, k.Now);
        CollectionAssert.AreEquivalent(new[] { new BoardMove(1), new BoardMove(6) }, Choices(k, 1));
        Assert.IsTrue(k.Play(1, new BoardMove(1)));
        Assert.AreEqual(Konane.Phase.Jumping, k.Now);
        CollectionAssert.AreEquivalent(new[] { new BoardMove(12, 0) }, Choices(k, 0));
        Assert.IsTrue(k.Play(0, new BoardMove(12, 0)));
        Assert.AreEqual(E, k[6], "the jumped stone is taken");
        Assert.AreEqual(K, k[0]);
        CollectionAssert.AreEquivalent(new[] { new BoardMove(3, 1), new BoardMove(13, 1), new BoardMove(8, 6) }, Choices(k, 1));
    }

    [Test]
    public void JumpsChainInAStraightLineAndEveryMoveTakes()
    {
        var start = new int[36];
        start[0] = K;
        start[1] = W;
        start[3] = W;
        start[6] = W;
        start[30] = W;
        var k = new Konane(Konane.Small, start, 0);
        CollectionAssert.AreEquivalent(new[] { new BoardMove(0, 2), new BoardMove(0, 4), new BoardMove(0, 12) }, Choices(k, 0));
        Assert.IsFalse(k.Legal(0, new BoardMove(0, 5)), "an odd length");
        Assert.IsFalse(k.Legal(0, new BoardMove(0, 14)), "a slant");
        Assert.IsFalse(k.Legal(0, new BoardMove(0, 24)), "on over an empty place");
        Assert.AreEqual(2, k.Captures(0, 4));
        Assert.IsTrue(k.Play(0, new BoardMove(0, 4)));
        Assert.AreEqual(E, k[1]);
        Assert.AreEqual(E, k[3]);
        Assert.AreEqual(K, k[4]);
        Assert.IsTrue(k.Over, "white's two stones left have nothing beside them to jump");
        CollectionAssert.AreEqual(new[] { 0 }, k.Winners);
    }

    [Test]
    public void TheLargeBoardIsEightByEight()
    {
        var k = new Konane(Konane.Large);
        Assert.AreEqual(64, k.Cells);
        CollectionAssert.AreEquivalent(new[] { new BoardMove(0), new BoardMove(27), new BoardMove(36), new BoardMove(63) }, Choices(k, 0));
        Assert.Throws<System.ArgumentException>(() => new Konane(7));
    }

    [Test]
    public void TenThousandGamesOfEachSizeAllEndWithNoTie()
    {
        foreach (int size in new[] { Konane.Small, Konane.Large })
        {
            int most = FixedPlayers.MostToEnd(g => new Konane(size), size * size, out int ties);
            TestContext.Out?.WriteLine($"Kōnane {size} by {size}: 10,000 games, the longest {most} moves");
            Assert.AreEqual(0, ties);
            Assert.LessOrEqual(most, size * size);
        }
    }
}
