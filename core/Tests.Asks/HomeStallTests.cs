// Home's stall (#1562): on seeds 1 to 5 the woven sail at 48 bronze from the first day and food beside it by the third, never what the voyages bring nor anything home is short of; the sail within five days' asks at home and never from one; a dozen flax sold dear and each cheaper than the last; nothing gained by buying and selling back; two hands on one answer making one trade; home never paying out what its asks are promised; and the world's coins the same at every step.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class HomeStallTests
{
    const string Ann = "ann", Bo = "bo";

    static double At(int day, double minutes = 1.0) => HomeBoardTests.At(day, minutes);

    static CrewAsks Begun(int seed = 1, int day = 0)
    {
        var asks = new CrewAsks(seed, HomeBoardTests.SeaOf(seed));
        for (int d = 0; d <= day; d++) asks.Advance(At(d));
        return asks;
    }

    static void Give(CrewAsks asks, string player, int coins) => asks.Home.chest.MoveCoins(asks.Purse(player), coins, "handed out");

    static void Lay(CrewAsks asks, string good, int count, double now, int from = 100)
    {
        for (int k = 0; k < count; k++) asks.stall.Lay(from + k, good, now);
    }

    static int DoesAllAtHome(CrewAsks asks, int day)
    {
        int most = 0;
        foreach (var a in asks.board.Where(a => HomeBoardTests.NoVoyage(a, (HomeSea)asks.sea)).ToList())
        {
            asks.Take(a, Ann, At(day));
            asks.Tell(CrewAsksTests.Gave(a.steps[0].what, a.steps[0].need, At(day, 5)));
            most = System.Math.Max(most, asks.Collect(a, Ann));
        }
        return most;
    }

    [Test]
    public void TheSailIsThereFromTheFirstDayAndFoodByTheThird([Range(1, HomeBoardTests.Seeds)] int seed)
    {
        var asks = new CrewAsks(seed, HomeBoardTests.SeaOf(seed));
        var lines = new List<string>();
        for (int day = 0; day < HomeBoardTests.Days; day++)
        {
            asks.Advance(At(day));
            var sale = asks.stall.ForSale();
            if (day < 6) lines.Add(string.Join(", ", sale));
            Assert.AreEqual((HomeStall.Sail, 48), (sale[0].good, sale[0].coins));
            Assert.LessOrEqual(sale.Count, HomeStall.Places);
            foreach (var o in sale.Skip(1))
            {
                CollectionAssert.DoesNotContain(new[] { "timber", "resin", "flax" }, o.good);
                Assert.Greater(asks.Home.Stock(o.good), Market.NeedAWeek(asks.Home, o.good), o.good);
                Assert.AreEqual(asks.economy.CostOf(HomeSea.Home, o.good, 1), o.coins);
            }
        }
        TestContext.Out?.WriteLine($"seed {seed}: {string.Join(" | ", lines)}");
        Assert.IsTrue(lines.Take(3).Any(l => l.Contains(',')), "food by the third day");
    }

    [Test]
    public void TheLastWeeksFoodIsNotSold()
    {
        var asks = Begun(1, 3);
        Give(asks, Ann, 200);
        int bought = 0;
        while (asks.stall.ForSale().Find(o => o.good == "coconut") is { good: not null } nut && bought < 500)
        {
            Assert.IsTrue(asks.stall.Buy(nut, Ann));
            bought++;
        }
        Assert.Greater(bought, 0);
        Assert.AreEqual(Market.NeedAWeek(asks.Home, "coconut"), asks.Home.Stock("coconut"));
    }

    [Test]
    public void TheSailIsWithinFiveDaysOfAsksAtHomeAndNeverFromOne([Range(1, HomeBoardTests.Seeds)] int seed)
    {
        var asks = new CrewAsks(seed, HomeBoardTests.SeaOf(seed));
        long coins = asks.Coins;
        int boughtOn = -1, most = 0;
        for (int day = 0; day < HomeBoardTests.Days; day++)
        {
            asks.Advance(At(day));
            most = System.Math.Max(most, DoesAllAtHome(asks, day));
            if (boughtOn < 0 && asks.stall.Buy(asks.stall.ForSale()[0], Ann)) boughtOn = day;
            Assert.AreEqual(coins, asks.Coins);
        }
        TestContext.Out?.WriteLine($"seed {seed}: the sail bought on day {boughtOn + 1}; the best ask at home pays {most}");
        Assert.That(boughtOn + 1, Is.InRange(1, 5));
        Assert.Less(most, HomeStall.SailPrice);
        Assert.AreEqual(0, asks.stall.sails, "no second sail without flax");
    }

    [Test]
    public void TwelveFlaxOnTheSixthDaySellDearAndEachForNoMoreThanTheLast([Range(1, HomeBoardTests.Seeds)] int seed, [Values] bool worked)
    {
        var asks = new CrewAsks(seed, HomeBoardTests.SeaOf(seed));
        for (int day = 0; day < 6; day++)
        {
            asks.Advance(At(day));
            if (worked) DoesAllAtHome(asks, day);
        }
        long coins = asks.Coins;
        int earned = asks.Purse(Ann).coins;
        var each = new List<int>();
        for (int k = 0; k < 12; k++)
        {
            asks.stall.Lay(k, "flax", At(5));
            each.Add(asks.stall.Answers(At(5)).Single().coins - each.Sum());
        }
        var answer = asks.stall.Answers(At(5)).Single();
        Assert.AreEqual(12, answer.count);
        CollectionAssert.AreEqual(Enumerable.Range(0, 12), asks.stall.Sell(answer, Ann, At(5)));
        int fetched = asks.Purse(Ann).coins - earned;
        TestContext.Out?.WriteLine($"seed {seed}: {fetched} bronze, {string.Join(" ", each)}");
        Assert.AreEqual(answer.coins, fetched);
        Assert.That(fetched, Is.InRange(60, 140));
        for (int k = 1; k < 12; k++) Assert.LessOrEqual(each[k], each[k - 1]);
        Assert.Less(each[11] * 2, each[0]);
        Assert.AreEqual(coins, asks.Coins);
        Assert.IsEmpty(asks.stall.Answers(At(5)));
    }

    [Test]
    public void BuyingAThingAndSellingItBackNeverGains([Range(1, HomeBoardTests.Seeds)] int seed)
    {
        var asks = new CrewAsks(seed, HomeBoardTests.SeaOf(seed));
        int traded = 0;
        for (int day = 0; day < HomeBoardTests.Days; day++)
        {
            asks.Advance(At(day));
            if (day == 0) Give(asks, Ann, 100);
            foreach (string good in HomeStall.Sells)
            {
                int before = asks.Purse(Ann).coins;
                long coins = asks.Coins;
                int bought = 0;
                while (bought < 5 && asks.stall.ForSale().FindIndex(o => o.good == good) is >= 0 and var at && asks.stall.Buy(asks.stall.ForSale()[at], Ann))
                {
                    bought++;
                    Assert.AreEqual(coins, asks.Coins);
                }
                if (bought == 0) continue;
                Lay(asks, good, bought, At(day));
                foreach (var a in asks.stall.Answers(At(day))) asks.stall.Sell(a, Ann, At(day));
                Assert.LessOrEqual(asks.Purse(Ann).coins, before);
                Assert.AreEqual(coins, asks.Coins);
                traded++;
            }
        }
        Assert.Greater(traded, 10);
    }

    [Test]
    public void TwoHandsOnOneAnswerMakeOneTradeAndTheCoinsAreTheFirsts()
    {
        var asks = Begun(1, 5);
        Lay(asks, "flax", 3, At(5));
        var seen = asks.stall.Answers(At(5)).Single();
        Assert.AreEqual(3, asks.stall.Sell(seen, Bo, At(5)).Count);
        Assert.IsEmpty(asks.stall.Sell(seen, Ann, At(5)));
        Lay(asks, "flax", 3, At(5));
        Assert.IsEmpty(asks.stall.Sell(seen, Ann, At(5)), "nor on the next three laid there");
        Assert.AreEqual((seen.coins, 0), (asks.Purse(Bo).coins, asks.Purse(Ann).coins));

        Give(asks, Ann, 60);
        Give(asks, Bo, 60);
        var sail = asks.stall.ForSale()[0];
        Assert.AreEqual((true, false), (asks.stall.Buy(sail, Ann), asks.stall.Buy(sail, Bo)));
        Assert.AreEqual((12, 60 + seen.coins), (asks.Purse(Ann).coins, asks.Purse(Bo).coins));
    }

    [Test]
    public void AnAnswerFollowsWhatLiesThereAndGoesWithIt()
    {
        var asks = Begun(1, 5);
        double now = At(5);
        asks.stall.Lay(1, "flax", now);
        int one = asks.stall.Answers(now).Single().coins;
        asks.stall.Lay(2, "flax", now);
        var two = asks.stall.Answers(now).Single();
        Assert.Greater(two.coins, one);
        Assert.IsTrue(asks.stall.TakeBack(2));
        Assert.IsEmpty(asks.stall.Sell(two, Ann, now), "one was taken back since");
        Assert.AreEqual(one, asks.stall.Answers(now).Single().coins);
        asks.stall.Lay(3, "resin", now);
        Assert.AreEqual(2, asks.stall.Answers(now).Count, "an answer a kind");
        asks.stall.TakeBack(1);
        asks.stall.TakeBack(3);
        Assert.IsEmpty(asks.stall.Answers(now));
    }

    [Test]
    public void AFishPastItsKeepingAndAThingHomeHasNoUseForAreNotAnswered()
    {
        var asks = Begun(1, 5);
        double now = At(5);
        asks.stall.Lay(1, "fish", now - Goods.FreshFishMinutes * 60.0 - 1.0);
        asks.stall.Lay(2, HomeStall.Sail, now);
        asks.stall.Lay(3, "torch", now);
        Assert.IsEmpty(asks.stall.Answers(now));
        asks.stall.Lay(4, "fish", now);
        var fresh = asks.stall.Answers(now).Single();
        Assert.AreEqual(1, fresh.count);
        CollectionAssert.AreEqual(new[] { 4 }, asks.stall.Sell(fresh, Ann, now), "the old fish stays on the mat");
        Assert.IsTrue(asks.stall.TakeBack(1));
    }

    [Test]
    public void HomePaysNothingItHasPromisedForItsAsks()
    {
        var asks = Begun(1, 5);
        double now = At(5);
        var held = asks.board[0];
        asks.Take(held, Ann, now);
        Lay(asks, "resin", 1, now);
        int one = asks.stall.Answers(now).Single().coins;
        asks.Home.chest.MoveCoins(asks.hoards.chest, asks.HomesAsks.Unpromised - one, "handed out");
        Assert.AreEqual(1, asks.stall.Answers(now).Count, "just enough");
        asks.Home.chest.MoveCoins(asks.hoards.chest, 1, "handed out");
        Assert.IsEmpty(asks.stall.Answers(now));
        asks.Tell(CrewAsksTests.Gave(held.steps[0].what, held.steps[0].need, now));
        Assert.AreEqual(held.reward.coins, asks.Collect(held, Ann), "the ask is paid whole");
    }

    [Test]
    public void AHandWithTooFewCoinsTakesNothing()
    {
        var asks = Begun();
        Give(asks, Ann, 47);
        Assert.IsFalse(asks.stall.Buy(asks.stall.ForSale()[0], Ann));
        Assert.AreEqual((47, 1), (asks.Purse(Ann).coins, asks.stall.sails));
        Give(asks, Ann, 1);
        Assert.IsTrue(asks.stall.Buy(asks.stall.ForSale()[0], Ann));
        Assert.AreEqual(0, asks.Purse(Ann).coins);
        Assert.AreEqual(48, asks.economy.ledger.Between("purse ann", "settlement 1", "bought at the stall: woven sail"));
    }

    [Test]
    public void AnotherSailIsWovenOnlyFromFlaxTheCrewBrought()
    {
        var asks = Begun(1, 5);
        Give(asks, Ann, 48);
        Assert.IsTrue(asks.stall.Buy(asks.stall.ForSale()[0], Ann));
        int day = 5, brought = 0;
        long coins = asks.Coins;
        for (; day < 60 && asks.stall.sails == 0; day++)
        {
            Lay(asks, "flax", 12, At(day));
            foreach (var a in asks.stall.Answers(At(day))) brought += asks.stall.Sell(a, Ann, At(day)).Count;
            asks.Advance(At(day + 1));
            Assert.AreEqual(coins, asks.Coins);
        }
        TestContext.Out?.WriteLine($"another sail after {day - 5} days and {brought} flax, for which the crew had {asks.Purse(Ann).coins} bronze");
        Assert.AreEqual(1, asks.stall.sails);
        Assert.GreaterOrEqual(asks.Home.Stock(HomeStall.Cloth), Market.NeedAWeek(asks.Home, HomeStall.Cloth));
        Assert.AreEqual(HomeStall.SailPrice, asks.stall.ForSale()[0].coins);
    }

    [Test]
    public void HomeAsksNobodyToFetchWhatItsStallHasForSale([Range(1, HomeBoardTests.Seeds)] int seed)
    {
        var asks = new CrewAsks(seed, HomeBoardTests.SeaOf(seed));
        int fetches = 0;
        for (int day = 0; day < 20; day++)
        {
            asks.Advance(At(day));
            foreach (var a in asks.board.Where(a => a.archetype == FetchAsk.Kind))
            {
                fetches++;
                Assert.Less(asks.stall.Spare(a.steps[0].what), a.steps[0].need, $"day {day}: {a.words}");
            }
        }
        Assert.Greater(fetches, 5, "it still asks for what it has not");
    }
}
