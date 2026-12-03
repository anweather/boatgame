// The sandcastle contest the sea judges (G6): a castle the sea took does not count; the lowest standing over the still water wins for its maker; 0.8 cm apart is a tie; a castle stamped before the round is ignored; in the round another player's feet leave your castle standing, and out of a round feet knock any down as before; a castle stamped as play stamps it today is nobody's.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SandcastleContestTests
{
    const int A = 0, B = 1, C = 2;
    const float Still = 0f;

    static double S => VillageRounds.Start;

    static List<SandcastleContest.Castle> Castles(SandcastleBook book)
    {
        var all = new List<SandcastleContest.Castle>();
        foreach (var h in book.heaps) all.Add(new SandcastleContest.Castle { maker = h.maker, stampedAt = h.stampedAt, footY = h.at.y, standing = h.castle });
        return all;
    }

    static int Castle(SandcastleBook book, float x, float y, int maker, double at)
    {
        var where = new Vector3(x, y, 0f);
        int id = -1;
        for (int i = 0; i < 4; i++) id = book.Scoop(where);
        Assert.IsTrue(book.Stamp(id, 0f, maker, at));
        return id;
    }

    [Test]
    public void ACastleTakenByTheSeaDoesNotCount()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var contest = new SandcastleContest(round);
        var book = new SandcastleBook();
        int low = Castle(book, 0f, 0.10f, B, S + 30.0);
        Castle(book, 5f, 0.30f, A, S + 40.0);
        book.Wash(book.Find(low), 0.1f, out bool fell);
        Assert.IsTrue(fell);
        Assert.IsTrue(contest.Step(S + SandcastleContest.BuildFor, Castles(book), Still));
        CollectionAssert.AreEqual(new[] { A }, round.Winners);
    }

    [Test]
    public void TheLowestStandingWins()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var contest = new SandcastleContest(round);
        var book = new SandcastleBook();
        Castle(book, 0f, 0.50f, A, S + 10.0);
        Castle(book, 2f, 0.20f, A, S + 20.0);
        Castle(book, 4f, 0.35f, B, S + 30.0);
        Castle(book, 6f, 0.25f, C, S + 40.0);
        Assert.IsFalse(contest.Step(S + SandcastleContest.BuildFor - 0.1, Castles(book), Still), "still building");
        Assert.AreEqual(4, contest.MinuteKnocks(S + 299.0));
        contest.Step(S + SandcastleContest.BuildFor, Castles(book), Still);
        CollectionAssert.AreEqual(new[] { A }, round.Winners);
    }

    [Test]
    public void EightMillimetresApartIsATie()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var contest = new SandcastleContest(round);
        var book = new SandcastleBook();
        Castle(book, 0f, 0.200f, A, S + 10.0);
        Castle(book, 3f, 0.208f, B, S + 20.0);
        CollectionAssert.AreEqual(new[] { A, B }, contest.Winners(Castles(book), Still));
        var apart = new SandcastleBook();
        Castle(apart, 0f, 0.200f, A, S + 10.0);
        Castle(apart, 3f, 0.212f, B, S + 20.0);
        CollectionAssert.AreEqual(new[] { A }, contest.Winners(Castles(apart), Still));
    }

    [Test]
    public void ACastleFromBeforeTheRoundIsIgnored()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var contest = new SandcastleContest(round);
        var book = new SandcastleBook();
        Castle(book, 0f, 0.05f, B, S - 60.0);
        Castle(book, 2f, 0.30f, A, S + 60.0);
        int id = -1;
        for (int i = 0; i < 4; i++) id = book.Scoop(new Vector3(8f, 0.01f, 0f));
        book.Stamp(id, 0f);
        Assert.AreEqual(Heap.Nobody, book.heaps[book.Find(id)].maker, "stamped as play stamps it today: nobody's");
        CollectionAssert.AreEqual(new[] { A }, contest.Winners(Castles(book), Still));
    }

    [Test]
    public void AnotherPlayersFeetLeaveYoursStanding()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var contest = new SandcastleContest(round);
        var book = new SandcastleBook();
        int mine = Castle(book, 0f, 0f, A, S + 10.0);
        var feet = new Vector3(0f, 0.1f, 0f);
        Assert.AreEqual(0, book.Trample(feet, B, contest.OnlyOwnKnock));
        Assert.IsTrue(book.heaps[book.Find(mine)].castle);
        Assert.AreEqual(1, book.Trample(feet, A, contest.OnlyOwnKnock), "your own feet knock yours down");
        Assert.IsFalse(book.heaps[book.Find(mine)].castle);

        var after = new SandcastleBook();
        int left = Castle(after, 0f, 0f, A, S + 10.0);
        contest.Step(S + SandcastleContest.BuildFor, Castles(after), Still);
        Assert.AreEqual(RoundPhase.Over, round.Phase);
        Assert.AreEqual(1, after.Trample(feet, B, contest.OnlyOwnKnock), "out of a round, feet knock any castle down as now");
        Assert.IsFalse(after.heaps[after.Find(left)].castle);
    }

    [Test]
    public void APouredCastleKnowsItsMakerToo()
    {
        var book = new SandcastleBook();
        int id = book.Pour(Vector3.zero, 0.2f, 0f, B, 42.0);
        var h = book.heaps[book.Find(id)];
        Assert.AreEqual(B, h.maker);
        Assert.AreEqual(42.0, h.stampedAt);
        int plain = book.Pour(Vector3.right * 3f, 0.2f, 0f);
        Assert.AreEqual(Heap.Nobody, book.heaps[book.Find(plain)].maker);
        Assert.AreEqual(Heap.Nobody, SandcastleContest.Nobody, "a heap's maker goes to the contest as it is");
    }
}
