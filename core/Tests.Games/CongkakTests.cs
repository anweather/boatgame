// Congkak's rules (G13): the last shell in the store goes again, in a pit with shells sows on, in an empty pit of one's own takes it and the one opposite; a known opening after three moves (its arrays from a second model of the rules written apart, in Python); a long relay ends; the end sweeps the rest to its side's store; an even split ties; 10,000 games end; the path is given out shell by shell.
using System.Linq;
using NUnit.Framework;

public class CongkakTests
{
    static int[] Board(params int[] cells) => cells;

    [Test]
    public void TheFirstPitSownEndsInTheStoreAndGoesAgain()
    {
        var c = new Congkak();
        Assert.IsTrue(c.Play(0, new BoardMove(0)));
        CollectionAssert.AreEqual(Board(0, 8, 8, 8, 8, 8, 8, 1, 7, 7, 7, 7, 7, 7, 7, 0), c.SeenBy(0).Take(Congkak.Cells).ToArray());
        Assert.AreEqual(0, c.Mover);
        Assert.AreEqual(Congkak.Step.Lift, c.Path[0].step);
        Assert.AreEqual(7, c.Path[0].shells);
        CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, c.Path.Where(s => s.step == Congkak.Step.Drop).Select(s => s.pit).ToArray());
        Assert.AreEqual(Congkak.Step.Again, c.Path[c.Path.Count - 1].step);
    }

    [Test]
    public void AKnownOpeningAfterThreeMoves()
    {
        var c = new Congkak();
        Assert.IsTrue(c.Play(0, new BoardMove(0)));
        Assert.IsTrue(c.Play(0, new BoardMove(2)));
        CollectionAssert.AreEqual(Board(2, 10, 2, 1, 11, 11, 11, 4, 9, 9, 1, 9, 9, 0, 9, 0), c.SeenBy(0).Take(Congkak.Cells).ToArray());
        Assert.AreEqual(0, c.Mover);
        Assert.AreEqual(35, c.Path.Count(s => s.step == Congkak.Step.Drop));
        Assert.IsTrue(c.Play(0, new BoardMove(1)));
        CollectionAssert.AreEqual(Board(9, 7, 0, 3, 4, 18, 2, 28, 1, 2, 1, 0, 0, 7, 16, 0), c.SeenBy(0).Take(Congkak.Cells).ToArray());
        Assert.AreEqual(106, c.Path.Count(s => s.step == Congkak.Step.Drop), "a relay of over a hundred drops ends");
        Assert.AreEqual(1, c.Mover);
        Assert.AreEqual(Congkak.Shells, c.SeenBy(0).Take(Congkak.Cells).Sum());
        Assert.IsTrue(c.Play(1, new BoardMove(8)));
        CollectionAssert.AreEqual(Board(9, 7, 0, 3, 4, 18, 2, 28, 0, 0, 2, 1, 0, 7, 16, 1), c.SeenBy(0).Take(Congkak.Cells).ToArray());
        Assert.AreEqual(Congkak.Step.Take, c.Path[c.Path.Count - 1].step);
        Assert.AreEqual(12, c.Path[c.Path.Count - 1].pit);
    }

    [Test]
    public void ALastShellInAnEmptyPitOfOnesOwnTakesItAndTheOneOpposite()
    {
        var c = new Congkak(Board(0, 1, 0, 0, 0, 0, 0, 0, 3, 3, 3, 5, 3, 3, 3, 0), 0);
        Assert.IsTrue(c.Play(0, new BoardMove(1)));
        Assert.AreEqual(0, c[2]);
        Assert.AreEqual(0, c[Congkak.Opposite(2)]);
        Assert.AreEqual(12, Congkak.Opposite(2));
        Assert.AreEqual(4, c[Congkak.Store(0)]);
        Assert.AreEqual(1, c.Mover);
    }

    [Test]
    public void ALastShellInAnEmptyPitOfTheOthersEndsTheTurn()
    {
        var c = new Congkak(Board(0, 0, 0, 0, 0, 0, 2, 0, 0, 3, 3, 3, 3, 3, 3, 0), 0);
        Assert.IsTrue(c.Play(0, new BoardMove(6)));
        Assert.AreEqual(1, c[Congkak.Store(0)]);
        Assert.AreEqual(1, c[8]);
        Assert.AreEqual(1, c.Mover);
    }

    [Test]
    public void SowingSkipsTheOthersStore()
    {
        var c = new Congkak(Board(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10, 0), 1);
        Assert.IsTrue(c.Play(1, new BoardMove(14)));
        CollectionAssert.AreEqual(new[] { 15, 0, 1, 2, 3, 4, 5, 6, 8, 9 }, c.Path.Where(s => s.step == Congkak.Step.Drop).Select(s => s.pit).ToArray());
        Assert.AreEqual(0, c[Congkak.Store(0)]);
        Assert.AreEqual(3, c[Congkak.Store(1)]);
        Assert.AreEqual(0, c[5]);
        Assert.AreEqual(1, c[8]);
        Assert.AreEqual(0, c[9]);
    }

    [Test]
    public void AnEmptyPitAndAPitOfTheOthersAreRefused()
    {
        var c = new Congkak(Board(0, 2, 0, 0, 0, 0, 0, 0, 3, 3, 3, 3, 3, 3, 3, 0), 0);
        Assert.IsFalse(c.Play(0, new BoardMove(0)));
        Assert.IsFalse(c.Play(0, new BoardMove(9)));
        Assert.IsFalse(c.Play(0, new BoardMove(Congkak.Store(0))));
        Assert.IsFalse(c.Play(1, new BoardMove(9)));
        Assert.IsTrue(c.Play(0, new BoardMove(1)));
    }

    [Test]
    public void TheRoundEndsWhenTheMoverHasNoShellsAndTheRestGoToTheirStore()
    {
        var c = new Congkak(Board(0, 0, 0, 0, 0, 0, 1, 40, 0, 0, 0, 5, 0, 0, 2, 50), 0);
        Assert.IsTrue(c.Play(0, new BoardMove(6)));
        Assert.IsTrue(c.Over);
        Assert.AreEqual(41, c[Congkak.Store(0)]);
        Assert.AreEqual(57, c[Congkak.Store(1)]);
        CollectionAssert.AreEqual(new[] { 1 }, c.Winners);
        Assert.AreEqual(Congkak.Step.Sweep, c.Path[c.Path.Count - 1].step);
    }

    [Test]
    public void FortyNineEachIsATie()
    {
        var c = new Congkak(Board(0, 0, 0, 0, 0, 0, 1, 48, 0, 0, 0, 0, 0, 0, 0, 49), 0);
        Assert.IsTrue(c.Play(0, new BoardMove(6)));
        Assert.IsTrue(c.Over);
        CollectionAssert.AreEqual(new[] { 0, 1 }, c.Winners);
    }

    [Test]
    public void TenThousandGamesAllEnd()
    {
        int most = FixedPlayers.MostToEnd(g => new Congkak(), Congkak.TurnsAtMost, out int ties);
        TestContext.Out?.WriteLine($"Congkak: 10,000 games, the longest {most} turns, {ties} ties");
        Assert.Less(most, Congkak.TurnsAtMost, "no game reached the guard");
    }
}
