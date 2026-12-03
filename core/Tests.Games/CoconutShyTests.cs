// The coconut shy (G11): turns by ribbon order, three throws each, a throw out of turn refused; a hit counted by the thrower's id and one by the wind for no one; most knocked wins, a tie shares it; the shy stands back up at the end.
using NUnit.Framework;

public class CoconutShyTests
{
    const int A = 4, B = 2, C = 9;

    static double S => VillageRounds.Start;

    [Test]
    public void TurnsGoByRibbonOrderThreeEach()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var shy = new CoconutShy(round);
        Assert.AreEqual(A, shy.ToThrow, "A's ribbon was tied first");
        Assert.IsFalse(shy.Throw(B, S + 1.0), "out of turn: the plain drop");
        double t = S;
        for (int i = 0; i < CoconutShy.ThrowsEach; i++)
        {
            Assert.IsTrue(shy.Throw(A, t += 2.0));
            Assert.IsTrue(shy.Throw(B, t += 2.0));
        }
        Assert.AreEqual(CoconutShy.Nobody, shy.ToThrow);
        Assert.IsFalse(shy.Throw(A, t + 1.0), "the basket is empty");
        Assert.AreEqual(0, shy.Left(A));
    }

    [Test]
    public void AHitCountsForItsThrowerAndTheWindsForNoOne()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var shy = new CoconutShy(round);
        Assert.IsFalse(shy.Hit(4, A), "no coconut of A's thrown yet: it falls for no one");
        Assert.AreEqual(CoconutShy.Nobody, shy.KnockedBy(4));
        shy.Throw(A, S + 1.0);
        Assert.IsTrue(shy.Hit(0, A));
        Assert.IsFalse(shy.Hit(0, A), "already down");
        Assert.IsFalse(shy.Hit(1, CoconutShy.Nobody));
        Assert.IsFalse(shy.Standing(1));
        Assert.AreEqual(CoconutShy.Nobody, shy.KnockedBy(1));
        Assert.AreEqual(A, shy.KnockedBy(0));
        Assert.AreEqual(1, shy.Knocked(A));
    }

    [Test]
    public void MostKnockedWinsATieSharesAndTheShyStandsBackUp()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var shy = new CoconutShy(round);
        double t = S;
        for (int i = 0; i < CoconutShy.ThrowsEach; i++)
            foreach (int p in new[] { A, B, C })
            {
                shy.Throw(p, t += 2.0);
                if (i == 0 && p != C) shy.Hit(p == A ? 0 : 1, p);
                if (i == 1 && p == A) shy.Hit(2, p);
                if (i == 2 && p == B) shy.Hit(3, p);
            }
        Assert.IsFalse(shy.Step(t + 1.0), "the last coconut still flying");
        Assert.IsTrue(shy.Step(t + CoconutShy.SettleFor));
        CollectionAssert.AreEqual(new[] { A, B }, round.Winners);
        for (int i = 0; i < CoconutShy.Targets; i++) Assert.IsTrue(shy.Standing(i));
    }

    [Test]
    public void NoneKnockedIsNoWinner()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var shy = new CoconutShy(round);
        double t = S;
        for (int i = 0; i < 2 * CoconutShy.ThrowsEach; i++) shy.Throw(shy.ToThrow, t += 2.0);
        shy.Step(t + CoconutShy.SettleFor);
        Assert.AreEqual(RoundPhase.Over, round.Phase);
        Assert.AreEqual(0, round.Winners.Count);
    }
}
