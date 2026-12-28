using System.Collections.Generic;
using NUnit.Framework;

// The chance moments in play (ChancesInPlay, D23, B289, B293): one book a game, begun from the world's seed; a keeper with nobody else here sends nothing; a player who is not the keeper follows and begins none; a follower made keeper leaves off following and may begin again; another seed is another book; forgetting lets the book and the freak waves go; what a keeper hears of another is not taken.
[NonParallelizable]
public class ChancesInPlayTests
{
    const int Seed = 7;

    [SetUp]
    public void Clear() => ChancesInPlay.Forget();

    [TearDown]
    public void After() => ChancesInPlay.Forget();

    [Test]
    public void OneBookAGameBegunFromTheWorldsSeed()
    {
        Assert.That(ChancesInPlay.Book, Is.Null);
        var book = ChancesInPlay.Of(Seed, 0);
        Assert.That(book.Seed, Is.EqualTo(Seed));
        Assert.That(ChancesInPlay.Of(Seed, 50), Is.SameAs(book));
        var other = ChancesInPlay.Of(Seed + 1, 60);
        Assert.That(other, Is.Not.SameAs(book));
        Assert.That(other.Seed, Is.EqualTo(Seed + 1));
    }

    [Test]
    public void AKeeperAloneSendsNothing()
    {
        var book = ChancesInPlay.Of(Seed, 0);
        Assert.That(book.Begin(ChanceKind.Lightning, 3, 10, 1f), Is.True);
        ChancesInPlay.Share(10, true, false, _ => Assert.Fail("nobody else is here"));
        ChancesInPlay.Share(100, true, false, _ => Assert.Fail("nobody else is here"));
    }

    [Test]
    public void APlayerWhoIsNotTheKeeperBeginsNone()
    {
        var book = ChancesInPlay.Of(Seed, 0);
        ChancesInPlay.Share(1, false, true, _ => Assert.Fail("a follower sends nothing"));
        Assert.That(book.Follows, Is.True);
        Assert.That(book.CanBegin(1000), Is.False);
        Assert.That(book.Begin(ChanceKind.Lightning, 3, 1000, 2f), Is.False);
    }

    [Test]
    public void AFollowerMadeKeeperBeginsAgainAndSends()
    {
        var book = ChancesInPlay.Of(Seed, 0);
        ChancesInPlay.Share(1, false, true, _ => { });
        Assert.That(book.Follows, Is.True);
        var sent = new List<ChanceShared>();
        ChancesInPlay.Share(2, true, true, sent.Add);
        Assert.That(book.Follows, Is.False, "the keeper follows nobody");
        Assert.That(book.Begin(ChanceKind.Lightning, 3, 5, 2f), Is.True);
        ChancesInPlay.Share(5, true, true, sent.Add);
        Assert.That(sent[^1].waiting.Waiting, Is.True, "the new keeper's moment is sent");
    }

    [Test]
    public void WhatAKeeperHearsOfAnotherIsNotTaken()
    {
        var book = ChancesInPlay.Of(Seed, 0);
        var other = new ChanceBook(Seed);
        Assert.That(other.Begin(ChanceKind.Lightning, 9, 20, 2f), Is.True);
        ChancesInPlay.Heard(other.Shared, 21, true);
        Assert.That(book.IsWaiting, Is.False);
        Assert.That(book.Follows, Is.False);
        Assert.That(book.Shared.quietUntil, Is.EqualTo(0.0));
    }

    [Test]
    public void ForgettingLetsTheBookTheBudgetAndTheFreakWavesGo()
    {
        var book = ChancesInPlay.Of(Seed, 0);
        Assert.That(book.Begin(ChanceKind.Lightning, 3, 10, 2f), Is.True);
        var freaks = ChancesInPlay.Freaks;
        ChancesInPlay.Forget();
        Assert.That(ChancesInPlay.Book, Is.Null);
        Assert.That(ChancesInPlay.Freaks, Is.Not.SameAs(freaks));
        Assert.That(ChancesInPlay.Saved, Is.EqualTo(default(ChanceShared)));
        var again = ChancesInPlay.Of(Seed, 11);
        Assert.That(again.IsWaiting, Is.False);
        Assert.That(again.CanBegin(11), Is.True, "a new game's budget is its own");
    }
}
