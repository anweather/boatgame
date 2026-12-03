// Tug of war (G8): two equal players stroking at the same rate draw; a pair in time beats a pair out of time over 30 s; a player who hauls fast tires and loses to a steady one over 60 s; a side letting go at once tumbles the other; the rag past a stake wins; at 90 s the nearer side wins.
using NUnit.Framework;

public class TugTests
{
    const int A = 0, B = 1, C = 2, D = 3;

    static double S => VillageRounds.Start;

    static TugOfWar Rope(GameRound round, int[] left, int[] right)
    {
        var tug = new TugOfWar(round);
        foreach (int p in left) Assert.IsTrue(tug.Take(p, TugSide.Left, S));
        foreach (int p in right) Assert.IsTrue(tug.Take(p, TugSide.Right, S));
        return tug;
    }

    static void Haul(TugOfWar tug, double from, double seconds, params (int player, double every, double offset)[] haulers)
    {
        double step = 0.01;
        int steps = (int)System.Math.Round(seconds / step);
        var next = new double[haulers.Length];
        for (int i = 0; i < haulers.Length; i++) next[i] = from + haulers[i].offset;
        for (int k = 0; k < steps && tug.Ended == TugEnd.None; k++)
        {
            double now = from + k * step;
            for (int i = 0; i < haulers.Length; i++)
                if (now >= next[i] - 1e-9)
                {
                    tug.Stroke(haulers[i].player, next[i]);
                    next[i] += haulers[i].every;
                }
            tug.Step(now);
        }
    }

    [Test]
    public void TwoEqualPlayersAtTheSameRateDraw()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var tug = Rope(round, new[] { A }, new[] { B });
        Haul(tug, S, 60.0, (A, 0.8, 0.0), (B, 0.8, 0.0));
        Assert.AreEqual(0f, tug.Middle, 1e-5f);
        Assert.AreEqual(TugEnd.None, tug.Ended);
        tug.Step(S + TugOfWar.LastFor);
        Assert.AreEqual(TugEnd.Time, tug.Ended);
        Assert.IsTrue(tug.Tie);
        CollectionAssert.AreEqual(new[] { A, B }, round.Winners);
    }

    [Test]
    public void APairInTimeBeatsAPairOutOfTimeOverThirtySeconds()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C, D);
        var tug = Rope(round, new[] { A, B }, new[] { C, D });
        Haul(tug, S, 30.0, (A, 1.0, 0.0), (B, 1.0, 0.05), (C, 1.0, 0.0), (D, 1.0, 0.5));
        TestContext.Out?.WriteLine($"the rag after 30 s: {tug.Middle:0.000} m");
        Assert.Less(tug.Middle, -0.5f, "toward the pair in time");
    }

    [Test]
    public void AFastHaulerTiresAndLosesToASteadyOneOverSixtySeconds()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var tug = Rope(round, new[] { A }, new[] { B });
        Haul(tug, S, 8.0, (A, 1.0 / 3.0, 0.0), (B, 1.0, 0.0));
        float early = tug.Middle;
        Haul(tug, S + 8.0, 52.0, (A, 1.0 / 3.0, 0.0), (B, 1.0, 0.0));
        TestContext.Out?.WriteLine($"after 8 s {early:0.000} m, after 60 s {tug.Middle:0.000} m, the fast one {tug.Weary(A):0.00} weary, the steady {tug.Weary(B):0.00}");
        Assert.Less(early, 0f, "mashing leads at first");
        Assert.Greater(tug.Weary(A), 0.9f);
        Assert.Less(tug.Weary(B), 0.1f, "one a second rests as fast as it tires");
        Assert.Greater(tug.Middle, 0f, "the steady one has it at 60 s");
    }

    [Test]
    public void ALetGoTumblesTheOtherSide()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var tug = Rope(round, new[] { A, B }, new[] { C });
        Haul(tug, S, 5.0, (A, 1.0, 0.0), (C, 1.0, 0.0));
        Assert.IsTrue(tug.Let(A, S + 6.0));
        Assert.AreEqual(TugEnd.None, tug.Ended, "one of two letting go is not the side letting go");
        tug.Take(A, TugSide.Left, S + 6.1);
        tug.Let(A, S + 7.0);
        tug.Let(B, S + 7.2);
        Assert.AreEqual(TugEnd.LetGo, tug.Ended);
        Assert.IsTrue(tug.Tumbled(TugSide.Right));
        Assert.IsFalse(tug.Tumbled(TugSide.Left));
        CollectionAssert.AreEqual(new[] { C }, round.Winners);

        var slow = VillageRounds.PlayingLetGo(A, B, C);
        var t2 = Rope(slow, new[] { A, B }, new[] { C });
        t2.Let(A, S + 3.0);
        t2.Let(B, S + 9.0);
        Assert.AreEqual(TugEnd.Dropped, t2.Ended, "one at a time: no tumble, the rope just dropped");
        Assert.IsFalse(t2.Tumbled(TugSide.Right));
    }

    [Test]
    public void TheRagPastAStakeWinsAndTimeGoesToTheNearerSide()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var tug = Rope(round, new[] { A, B }, new[] { C });
        Haul(tug, S, 80.0, (A, 1.0, 0.0), (B, 1.0, 0.0));
        Assert.AreEqual(TugEnd.AtStake, tug.Ended);
        Assert.AreEqual(TugSide.Left, tug.Winner);
        Assert.LessOrEqual(tug.Middle, -TugOfWar.StakeAt);
        CollectionAssert.AreEqual(new[] { A, B }, round.Winners);

        var timed = VillageRounds.PlayingLetGo(A, B);
        var t2 = Rope(timed, new[] { A }, new[] { B });
        Haul(t2, S, TugOfWar.LastFor, (A, 1.0, 0.0), (B, 1.0, 0.5), (B, 7.0, 0.25));
        t2.Step(S + TugOfWar.LastFor);
        Assert.AreEqual(TugEnd.Time, t2.Ended);
        Assert.AreEqual(TugSide.Right, t2.Winner);
        Assert.Less(System.Math.Abs(t2.Middle), TugOfWar.StakeAt);
    }
}
