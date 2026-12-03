// Nine men's morris's rules (G21): the board's lines and mills; a mill laid takes a stone, never from a mill unless all are in one; three stones fly; two left or no move loses; fifty moves without a mill or a third repeat ties; 10,000 games end.
using System.Collections.Generic;
using NUnit.Framework;

public class MorrisTests
{
    const int E = GameBoard.Empty, A = 1, B = 2;

    static int[] Board(int[] ofA, int[] ofB)
    {
        var points = new int[Morris.Points];
        foreach (int p in ofA) points[p] = A;
        foreach (int p in ofB) points[p] = B;
        return points;
    }

    [Test]
    public void TheLinesGoBothWaysAndEachMillRunsAlongThem()
    {
        int ends = 0;
        for (int a = 0; a < Morris.Points; a++)
            foreach (int b in Morris.Lines[a])
            {
                CollectionAssert.Contains(Morris.Lines[b], a);
                ends++;
            }
        Assert.AreEqual(2 * 32, ends, "32 lines between points");
        Assert.AreEqual(16, Morris.Mills.Length);
        foreach (var mill in Morris.Mills)
        {
            CollectionAssert.Contains(Morris.Lines[mill[0]], mill[1]);
            CollectionAssert.Contains(Morris.Lines[mill[1]], mill[2]);
        }
    }

    [Test]
    public void AMillLaidTakesOneOfTheOthersStones()
    {
        var m = new Morris();
        foreach (var (p, at) in new[] { (0, 0), (1, 3), (0, 1), (1, 4) }) Assert.IsTrue(m.Play(p, new BoardMove(at)));
        Assert.IsFalse(m.Play(0, new BoardMove(0)), "taken");
        Assert.IsTrue(m.Play(0, new BoardMove(2)));
        Assert.IsTrue(m.MustTake);
        Assert.IsTrue(m.ToMove(0));
        Assert.IsFalse(m.Play(0, new BoardMove(1)), "one's own");
        Assert.IsFalse(m.Play(0, new BoardMove(5)), "an empty point");
        Assert.IsTrue(m.Play(0, new BoardMove(3)));
        Assert.AreEqual(E, m[3]);
        Assert.IsFalse(m.MustTake);
        Assert.IsTrue(m.ToMove(1));
        Assert.AreEqual(Morris.StonesEach - 3, m.InHand(0));
        Assert.AreEqual(Morris.StonesEach - 2, m.InHand(1));
    }

    [Test]
    public void AStoneInAMillIsTakenOnlyWhenAllAreAndTwoLeftLoses()
    {
        var m = new Morris(Board(new[] { 3, 5, 7, 23 }, new[] { 0, 1, 2, 9 }), 0, 0, 0);
        Assert.IsTrue(m.Play(0, new BoardMove(7, 4)));
        Assert.IsTrue(m.MustTake);
        Assert.IsFalse(m.Play(0, new BoardMove(0)), "in a mill, while 9 is not");
        Assert.IsTrue(m.Play(0, new BoardMove(9)));
        Assert.IsFalse(m.Over);

        var n = new Morris(Board(new[] { 3, 5, 7, 23 }, new[] { 0, 1, 2 }), 0, 0, 0);
        Assert.IsTrue(n.Play(0, new BoardMove(7, 4)));
        Assert.IsTrue(n.Play(0, new BoardMove(0)), "all three are in the mill");
        Assert.IsTrue(n.Over);
        Assert.AreEqual(Morris.End.TwoLeft, n.Ended);
        CollectionAssert.AreEqual(new[] { 0 }, n.Winners);
    }

    [Test]
    public void ThreeStonesFlyAndFourStep()
    {
        var m = new Morris(Board(new[] { 0, 13, 23 }, new[] { 9, 10, 11, 18 }), 0, 0, 0);
        Assert.IsTrue(m.Legal(0, new BoardMove(0, 7)));
        Assert.IsTrue(m.Play(0, new BoardMove(0, 7)));
        Assert.IsFalse(m.Legal(1, new BoardMove(18, 22)), "not along a line");
        Assert.IsTrue(m.Legal(1, new BoardMove(18, 19)));
    }

    [Test]
    public void APlayerWithNoMoveLoses()
    {
        var m = new Morris(Board(new[] { 1, 9, 22, 13, 4, 10 }, new[] { 0, 2, 21, 3 }), 0, 0, 0);
        Assert.IsTrue(m.Play(0, new BoardMove(13, 14)));
        Assert.IsTrue(m.Over);
        Assert.AreEqual(Morris.End.NoMove, m.Ended);
        CollectionAssert.AreEqual(new[] { 0 }, m.Winners);
    }

    [Test]
    public void FiftyMovesWithoutAMillIsATie()
    {
        var m = new Morris(Board(new[] { 0, 4, 8, 20 }, new[] { 21, 23, 15, 3 }), 0, 0, 0, Morris.MovesWithoutMillForTie - 2);
        Assert.IsTrue(m.Play(0, new BoardMove(0, 1)));
        Assert.IsFalse(m.Over);
        Assert.IsTrue(m.Play(1, new BoardMove(21, 22)));
        Assert.IsTrue(m.Over);
        Assert.AreEqual(Morris.End.FiftyMoves, m.Ended);
        CollectionAssert.AreEqual(new[] { 0, 1 }, m.Winners);
    }

    [Test]
    public void AMillSetsTheCountBack()
    {
        var m = new Morris(Board(new[] { 0, 1, 14 }, new[] { 21, 23, 15, 3 }), 0, 0, 0, Morris.MovesWithoutMillForTie - 1);
        Assert.IsTrue(m.Play(0, new BoardMove(14, 2)));
        Assert.AreEqual(0, m.SinceMill);
        Assert.IsFalse(m.Over);
    }

    [Test]
    public void APositionComeRoundAThirdTimeIsATie()
    {
        var m = new Morris(Board(new[] { 0, 4, 8, 20 }, new[] { 21, 23, 15, 3 }), 0, 0, 0);
        var cycle = new[] { (0, 0, 1), (1, 21, 22), (0, 1, 0), (1, 22, 21) };
        for (int round = 0; round < 2; round++)
            foreach (var (p, from, to) in cycle)
            {
                Assert.IsFalse(m.Over);
                Assert.IsTrue(m.Play(p, new BoardMove(from, to)));
            }
        Assert.IsTrue(m.Over);
        Assert.AreEqual(Morris.End.Repeat, m.Ended);
        CollectionAssert.AreEqual(new[] { 0, 1 }, m.Winners);
    }

    [Test]
    public void TenThousandGamesAllEnd()
    {
        var ends = new Dictionary<Morris.End, int>();
        int longest = 0;
        var choices = new List<BoardMove>();
        for (int g = 0; g < FixedPlayers.GamesEach; g++)
        {
            var m = new Morris();
            int moves = FixedPlayers.PlayOut(m, g, 100000);
            Assert.IsTrue(m.Over, $"game {g}");
            ends.TryGetValue(m.Ended, out int n);
            ends[m.Ended] = n + 1;
            longest = System.Math.Max(longest, moves);
        }
        TestContext.Out?.WriteLine($"Morris: 10,000 games, the longest {longest} moves; ends {string.Join(", ", ends)}");
        Assert.IsFalse(ends.ContainsKey(Morris.End.None));
    }
}
