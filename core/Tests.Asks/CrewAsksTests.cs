// The crew's asks from the token to the purse (#1554): taken, given up and hung back, a thing counted once and for the ask soonest due, laid two at a time, paid once into the purse of whoever collects, a lapsed one paying nothing; and nine game days of a crew that does all it can without a voyage and spends nothing, home still able to pay and every coin kept at each step.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class CrewAsksTests
{
    const string Ann = "ann", Bo = "bo";
    const int Seed = 1, DaysPlayed = 9;

    static double At(int day, double minutes = 1.0) => HomeBoardTests.At(day, minutes);

    static CrewAsks Begun(int seed = Seed)
    {
        var asks = new CrewAsks(seed, HomeBoardTests.SeaOf(seed));
        asks.Advance(At(0));
        return asks;
    }

    public static Ask OfKind(CrewAsks asks, string kind) => asks.board.First(a => a.archetype == kind);

    public static Deed Gave(string what, int count, double when) => new(DeedKind.Gave, what, HomeSea.Home, count, when);

    [Test]
    public void AGatherAskIsTakenLaidAndPaidOnce()
    {
        var asks = Begun();
        long coins = asks.Coins;
        var a = OfKind(asks, "gather");
        int need = a.steps[0].need, pay = a.reward.coins;
        Assert.AreEqual(0, asks.Tell(Gave("coconut", 1, At(0))), "nothing is given to an ask nobody took");
        Assert.AreEqual(-1, asks.Collect(a, Ann));
        Assert.IsTrue(asks.Take(a, Ann, At(0)));
        Assert.IsFalse(asks.Take(a, Bo, At(0)));
        Assert.AreEqual(Ann, asks.TakerOf(a));
        for (int k = 0; k < need - 1; k++) Assert.AreEqual(1, asks.Tell(Gave("coconut", 1, At(0, 2 + k))));
        Assert.AreEqual(-1, asks.Collect(a, Bo), "not done yet");
        Assert.AreEqual(1, asks.Tell(Gave("coconut", 3, At(0, 10))), "only the last one wanted is taken");
        Assert.AreEqual(AskState.Done, a.state);
        Assert.IsFalse(asks.GiveUp(a), "a done ask is not given up");
        Assert.AreEqual(pay, asks.Collect(a, Bo));
        Assert.AreEqual(-1, asks.Collect(a, Ann));
        Assert.AreEqual(pay, asks.Purse(Bo).coins);
        Assert.AreEqual(0, asks.Purse(Ann).coins);
        Assert.IsFalse(asks.Hanging().Contains(a));
        Assert.AreEqual(coins, asks.Coins);
        int standing = asks.journal.Standing(HomeSea.Home);
        Assert.Greater(standing, 0);
        asks.Advance(At(1));
        Assert.IsEmpty(asks.journal.asks);
        Assert.AreEqual(standing, asks.journal.Standing(HomeSea.Home), "the standing outlasts the ask");
    }

    [Test]
    public void WhatIsGivenGoesIntoHomesChest()
    {
        var asks = Begun();
        var a = OfKind(asks, "gather");
        asks.Take(a, Ann, At(0));
        int had = asks.Home.Stock("coconut");
        asks.Tell(Gave("coconut", 50, At(0)));
        Assert.AreEqual(had + a.steps[0].need, asks.Home.Stock("coconut"));
        Assert.AreEqual(0, asks.Tell(new Deed(DeedKind.Gave, "coconut", HomePlaces.Forest, 1, At(0))));
        Assert.AreEqual(0, asks.Tell(new Deed(DeedKind.Got, "coconut", HomeSea.Home, 1, At(0))));
    }

    [Test]
    public void AGivenUpAskHangsAgainWithWhatWasGivenAndAnOldOneGoes()
    {
        var asks = Begun();
        var a = OfKind(asks, "gather");
        Assert.IsFalse(asks.GiveUp(a));
        asks.Take(a, Ann, At(0));
        asks.Tell(Gave("coconut", 1, At(0)));
        Assert.IsTrue(asks.GiveUp(a));
        Assert.IsNull(asks.TakerOf(a));
        Assert.AreEqual(AskState.Offered, a.state);
        Assert.IsTrue(asks.Take(a, Bo, At(0)));
        Assert.AreEqual(1, a.steps[0].done);
        asks.Advance(At(1));
        Assert.AreSame(a, asks.Hanging()[0], "a taken token stays as the day turns");
        Assert.AreSame(a, asks.Find(a.id));
        Assert.IsTrue(asks.GiveUp(a));
        Assert.IsFalse(asks.Hanging().Contains(a));
        Assert.IsFalse(asks.Take(a, Ann, At(1)));
    }

    [Test]
    public void AThingLaidIsCountedOnceAndForTheAskSoonestDue()
    {
        var asks = Begun();
        var first = OfKind(asks, "catch");
        asks.Take(first, Ann, At(0));
        asks.Advance(At(1));
        var second = OfKind(asks, "catch");
        asks.Take(second, Bo, At(1));
        int both = first.steps[0].need + second.steps[0].need;
        Assert.AreEqual(1, asks.Tell(Gave("fish", 1, At(1))));
        Assert.AreEqual((1, 0), (first.steps[0].done, second.steps[0].done));
        Assert.AreEqual(both - 1, asks.Tell(Gave("fish", 20, At(1))));
        Assert.AreEqual((AskState.Done, AskState.Done), (first.state, second.state));
    }

    [Test]
    public void ALapsedAskPaysNothing()
    {
        var asks = Begun();
        var a = OfKind(asks, "catch");
        asks.Take(a, Ann, At(0));
        asks.Tell(Gave("fish", 1, At(0)));
        long coins = asks.Coins;
        Assert.IsTrue(asks.Advance(a.until + 1.0));
        Assert.AreEqual(0, asks.Tell(Gave("fish", 9, a.until + 2.0)));
        Assert.AreEqual(-1, asks.Collect(a, Ann));
        Assert.AreEqual(0, asks.Purse(Ann).coins);
        Assert.AreEqual(coins, asks.Coins);
        Assert.IsFalse(asks.Hanging().Contains(a));
    }

    [Test]
    public void ACrewThatDoesAllThatNeedsNoVoyageForNineDaysStillFindsOneHomeCanPay([Range(1, HomeBoardTests.Seeds)] int seed)
    {
        var sea = HomeBoardTests.SeaOf(seed);
        var asks = new CrewAsks(seed, sea);
        long coins = asks.Coins;
        void Kept() => Assert.AreEqual(coins, asks.Coins);
        for (int day = 0; day < DaysPlayed; day++)
        {
            asks.Advance(At(day));
            Kept();
            var near = asks.board.Where(a => HomeBoardTests.NoVoyage(a, sea)).ToList();
            Assert.IsNotEmpty(near, $"seed {seed} day {day}");
            foreach (var a in near)
            {
                Assert.IsTrue(asks.Take(a, Ann, At(day)));
                while (a.state == AskState.Taken)
                {
                    Assert.Greater(asks.Tell(Gave(a.steps[0].what, 2, At(day, 5))), 0);
                    Kept();
                }
                Assert.AreEqual(a.reward.coins, asks.Collect(a, Ann), "paid whole");
                Kept();
            }
        }
        TestContext.Out?.WriteLine($"seed {seed}: earned {asks.Purse(Ann).coins} in {DaysPlayed} days; home began with {asks.Home.StartCoins}, can spare {asks.economy.Spare(asks.Home)} still");
        Assert.GreaterOrEqual(asks.Home.chest.coins, asks.economy.Reserve(asks.Home));
    }

    [Test]
    public void EveryAskHeldAtOnceIsStillPaidWhole()
    {
        var asks = Begun();
        var held = new List<Ask>();
        for (int day = 0; day < 40; day++)
        {
            asks.Advance(At(day));
            foreach (var a in asks.board.Where(a => double.IsPositiveInfinity(a.until)).ToList())
            {
                asks.Take(a, Ann, At(day));
                held.Add(a);
            }
        }
        Assert.GreaterOrEqual(asks.economy.Spare(asks.Home), held.Sum(a => a.reward.coins));
        foreach (var good in held.Select(a => a.steps[0].what).Distinct().ToList()) asks.Tell(Gave(good, 10000, At(40)));
        foreach (var a in held) Assert.AreEqual(a.reward.coins, asks.Collect(a, Bo));
    }

    [Test]
    public void HomeDrainedOffersLessAndNeverPromisesWhatItCannotPay()
    {
        var asks = Begun();
        var purse = asks.Purse(Ann);
        asks.Home.chest.MoveCoins(purse, asks.Home.chest.coins - asks.economy.Reserve(asks.Home) - 40);
        asks.Advance(At(1));
        Assert.IsNotEmpty(asks.board);
        Assert.IsTrue(asks.board.All(a => a.reward.coins <= 8));
        asks.Home.chest.MoveCoins(purse, 40);
        asks.Advance(At(2));
        Assert.IsEmpty(asks.board);
    }

    [Test]
    public void ACrewThatBeginsLateBeginsWithTodaysBoardAndTheClockNeverRunsBack()
    {
        var asks = new CrewAsks(Seed, HomeBoardTests.SeaOf(Seed));
        asks.Advance(At(50));
        Assert.AreEqual((50, 50), (asks.day, asks.economy.day));
        Assert.IsTrue(asks.board.All(a => a.id.StartsWith("1:50:")));
        Assert.IsFalse(asks.Advance(At(50, 3)));
        Assert.IsFalse(asks.Advance(At(49)));
        Assert.AreEqual(50, asks.day);
        asks.Advance(At(53));
        Assert.AreEqual((53, 53), (asks.day, asks.economy.day));
    }
}
