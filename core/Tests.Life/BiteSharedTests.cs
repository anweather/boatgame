using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A bite on a trailed line in play shared and kept (B293, ChancesInPlay): the keeper's line begins the moment and sends its book once it changes, and again only after ResendEvery; a joiner that hears it waits on the same moment, bobbing the same float, begins none of its own, and drops it when the keeper's has settled; a budget loaded before the game's book is begun is kept for it.
public class BiteSharedTests
{
    const int Seed = 7;
    const long Place = 4242;

    [SetUp]
    public void Clear() => ChancesInPlay.Forget();

    [TearDown]
    public void After() => ChancesInPlay.Forget();

    static (ChanceBook host, FishingLine line, double at) BiteOnTheHost(double from = 0)
    {
        var host = new ChanceBook(Seed);
        var line = new FishingLine(Place);
        for (double t = from; t < from + 3600; t += 1)
            if (line.Step(host, t, 3f) == ChanceEnd.Waiting && line.Waiting(host)) return (host, line, t);
        Assert.Fail("no bite in an hour over three schools");
        return default;
    }

    [Test]
    public void AJoinerWaitsOnTheKeepersBiteAndBeginsNone()
    {
        var (host, line, at) = BiteOnTheHost();
        var joiner = ChancesInPlay.Of(Seed, at);
        ChancesInPlay.Share(at, false, true, _ => Assert.Fail("a joiner sends nothing"));
        ChancesInPlay.Heard(host.Shared, at, false);
        Assert.IsTrue(line.Waiting(joiner), "the joiner's float bobs on the same moment");
        Assert.AreEqual(host.Waiting, joiner.Waiting);
        Assert.IsFalse(joiner.CanBegin(at + 1), "a joiner begins no moment of its own");
        var own = new FishingLine(Place + 1);
        for (double t = at; t < at + 1200; t += 5) own.Step(joiner, t, 5f);
        Assert.AreEqual(0, own.Twitches, "no bite begun on a joiner's own line");

        double t2 = at;
        while (line.Waiting(host) && t2 < at + 120) line.Step(host, t2 += 1, 3f);
        Assert.IsFalse(host.IsWaiting, "the keeper's moment settled");
        ChancesInPlay.Heard(host.Shared, t2, false);
        Assert.IsFalse(line.Waiting(joiner), "settled on the keeper, the joiner's float still");
    }

    [Test]
    public void AJoinerFollowsTheKeepersBookWhenALoadTakesTheClockBack()
    {
        var (host, line, at) = BiteOnTheHost(2 * 3600);
        var joiner = ChancesInPlay.Of(Seed, at);
        ChancesInPlay.Share(at, false, true, _ => { });
        ChancesInPlay.Heard(host.Shared, at, false);
        Assert.IsTrue(line.Waiting(joiner));
        double t = at;
        while (line.Waiting(host) && t < at + 120) line.Step(host, t += 1, 3f);
        ChancesInPlay.Heard(host.Shared, t, false);
        Assert.Greater(joiner.Shared.quietUntil, t, "the joiner holds the keeper's quiet after the bite");

        double back = t - 3600;
        var keeper = new ChanceBook(Seed);
        keeper.Load(default, back);
        ChancesInPlay.Heard(keeper.Shared, back, false);
        Assert.AreEqual(keeper.Shared, joiner.Shared, "the keeper loaded an hour back: the joiner takes its book whole");

        var baited = new FishingLine(Place);
        double next = back;
        while (!baited.Waiting(keeper) && next < back + 3600) baited.Step(keeper, next += 1, 3f);
        Assert.IsTrue(baited.Waiting(keeper), "a bite on the keeper's line after the load");
        Assert.Less(keeper.Waiting.began + ChanceBook.Gap, t, "begun where the joiner's old quiet would have refused it");
        ChancesInPlay.Heard(keeper.Shared, next, false);
        Assert.IsTrue(baited.Waiting(joiner), "the joiner's float bobs on it too");
        Assert.AreEqual(keeper.Waiting, joiner.Waiting);
    }

    [Test]
    public void TheKeeperSendsItsBookOnceItChangesAndAgainOnlyAfterAWhile()
    {
        var book = ChancesInPlay.Of(Seed, 0);
        var line = new FishingLine(Place);
        var sent = new List<ChanceShared>();
        ChancesInPlay.Share(0, true, true, sent.Add);
        Assert.AreEqual(1, sent.Count, "the first look sends the book");
        ChancesInPlay.Share(1, true, true, sent.Add);
        Assert.AreEqual(1, sent.Count, "unchanged, not again so soon");
        double t = 0;
        while (!line.Waiting(book) && t < 3600) line.Step(book, t += 1, 3f);
        ChancesInPlay.Share(t, true, true, sent.Add);
        Assert.AreEqual(2, sent.Count, "a bite begun is sent at once");
        Assert.AreEqual(book.Waiting, sent[^1].waiting);
        ChancesInPlay.Share(t + ChancesInPlay.ResendEvery, true, true, sent.Add);
        Assert.AreEqual(3, sent.Count, "and again after ResendEvery, for one who joins late");
        ChancesInPlay.Share(t + 20, true, false, sent.Add);
        Assert.AreEqual(3, sent.Count, "alone, nothing sent");
    }

    [Test]
    public void ABudgetLoadedBeforeTheBookIsKeptForIt()
    {
        var saved = new ChanceShared { quietUntil = 900 };
        ChancesInPlay.Load(saved, 0);
        var book = ChancesInPlay.Of(Seed, 10);
        Assert.AreEqual(900, book.Shared.quietUntil);
        Assert.IsFalse(book.CanBegin(500), "no moment before the saved budget allows");
        Assert.AreEqual(900, ChancesInPlay.Saved.quietUntil);
    }
}
