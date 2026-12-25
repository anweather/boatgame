// The goals module's smaller rules (D25, K17, K22, K28, K35) held to the docs: coins said as a hand counts them, a deed on the deadline still counts and steps in any order, standing only once paid and at the place it belongs to, a reward received whole, the ledger writing only coins moved, goods unlisted and spoiling by the day, a stall's glut a twentieth a unit halving each day, the boats' reaches at their edges, and a settlement's people and count by its kind.
using System.Collections.Generic;
using NUnit.Framework;

public class GoalsRulesTests
{
    [Test]
    public void CoinsAreSaidAsAHandCountsThemOut()
    {
        Assert.AreEqual(Coins.Silver, 10 * Coins.Bronze);
        Assert.AreEqual(Coins.Gold, 10 * Coins.Silver);
        Assert.AreEqual(123, Coins.Of(1, 2, 3));
        Assert.AreEqual("no coins", Coins.Say(0));
        Assert.AreEqual("1 gold, 2 silver, 3 bronze", Coins.Say(123));
        Assert.AreEqual("1 gold, 5 bronze", Coins.Say(105));
        Assert.AreEqual("1 silver", Coins.Say(10));
        Assert.AreEqual("6 gold", Coins.Say(600));
    }

    static Ask Two(bool inOrder, double until = double.PositiveInfinity)
    {
        var a = new Ask { id = "two", archetype = "carry", giver = 1, inOrder = inOrder, until = until };
        a.steps.Add(new AskStep { kind = DeedKind.Got, what = "parcel", where = 1 });
        a.steps.Add(new AskStep { kind = DeedKind.Gave, what = "parcel", where = 2 });
        return a;
    }

    [Test]
    public void ADeedOnTheDeadlineStillCountsAndOnePastItFails()
    {
        var on = Two(true, 100.0);
        var j = new Journal();
        j.Take(on, 0);
        j.Record(new Deed(DeedKind.Got, "parcel", 1, 1, 50.0));
        j.Record(new Deed(DeedKind.Gave, "parcel", 2, 1, 100.0));
        Assert.AreEqual(AskState.Done, on.state, "a deed at the deadline is in time");
        Assert.IsEmpty(j.Lapse(100.0), "nothing lapses at the deadline");

        var late = Two(true, 100.0);
        var k = new Journal();
        k.Take(late, 0);
        k.Record(new Deed(DeedKind.Got, "parcel", 1, 1, 50.0));
        Assert.IsEmpty(k.Lapse(100.0));
        Assert.AreEqual(1, k.Lapse(100.5).Count);
        Assert.AreEqual(AskState.Failed, late.state);
        k.Record(new Deed(DeedKind.Gave, "parcel", 2, 1, 101.0));
        Assert.AreEqual(AskState.Failed, late.state, "a failed ask moves no more");
    }

    [Test]
    public void StepsInAnyOrderMayBeDoneBackwardAndAStepCountsOnlyItsOwnDeed()
    {
        var a = Two(false);
        var j = new Journal();
        j.Take(a, 0);
        j.Record(new Deed(DeedKind.Gave, "parcel", 3, 1, 1.0));
        Assert.AreEqual(0, a.steps[1].done, "given at the wrong place");
        j.Record(new Deed(DeedKind.Gave, "flax", 2, 1, 2.0));
        Assert.AreEqual(0, a.steps[1].done, "the wrong good");
        j.Record(new Deed(DeedKind.Got, "parcel", 2, 1, 3.0));
        Assert.AreEqual(0, a.steps[1].done, "the wrong kind of deed");
        j.Record(new Deed(DeedKind.Gave, "parcel", 2, 1, 4.0));
        Assert.AreEqual(1, a.steps[1].done);
        Assert.AreEqual(AskState.Taken, a.state);
        j.Record(new Deed(DeedKind.Got, "parcel", 1, 1, 5.0));
        Assert.AreEqual(AskState.Done, a.state);

        var any = new Ask { id = "any", giver = 1 };
        any.steps.Add(new AskStep { kind = DeedKind.Caught, need = 3 });
        var k = new Journal();
        k.Take(any, 0);
        k.Record(new Deed(DeedKind.Caught, "tuna", Deed.AtSea, 2, 1.0));
        k.Record(new Deed(DeedKind.Caught, "cod", 7, 5, 2.0));
        Assert.AreEqual(3, any.steps[0].done, "any thing anywhere counts, never past the need");
        Assert.AreEqual(AskState.Done, any.state);
    }

    [Test]
    public void AnAskIsTakenOnceAndADoneAskMovesNoMore()
    {
        var a = Two(true);
        var j = new Journal();
        Assert.IsTrue(j.Take(a, 0));
        Assert.IsFalse(j.Take(a, 0));
        var again = Two(true);
        Assert.IsFalse(j.Take(again, 0), "the same id twice");
        j.Record(new Deed(DeedKind.Got, "parcel", 1, 1, 1.0));
        j.Record(new Deed(DeedKind.Gave, "parcel", 2, 1, 2.0));
        Assert.AreEqual(AskState.Done, a.state);
        Assert.IsEmpty(j.Record(new Deed(DeedKind.Gave, "parcel", 2, 1, 3.0)));
    }

    [Test]
    public void StandingIsGotOnlyWhenPaidWithTheGiverAndThePlaceDeliveredTo()
    {
        var a = Two(true);
        a.onDelivery = true;
        a.reward.standing = 2;
        a.reward.coins = 10;
        var j = new Journal { deliveredStanding = 1 };
        j.Take(a, 0);
        j.Record(new Deed(DeedKind.Got, "parcel", 1, 1, 1.0));
        j.Record(new Deed(DeedKind.Gave, "parcel", 2, 1, 2.0));
        Assert.AreEqual(0, j.Standing(1), "done is not yet paid");
        Assert.AreEqual(0, j.Standing(2));
        var purse = new Hoard(HoardKind.Purse);
        Assert.IsFalse(j.Claim(a, 1, purse), "a delivery is paid where it is delivered");
        Assert.IsTrue(j.Claim(a, 2, purse));
        Assert.IsFalse(j.Claim(a, 2, purse), "paid once");
        Assert.AreEqual(10, purse.coins);
        Assert.AreEqual(2, j.Standing(1), "the giver's standing");
        Assert.AreEqual(1, j.Standing(2), "the place the delivery reached");
        Assert.AreEqual(0, j.Standing(3));

        var home = new Ask { id = "home", giver = 5, onDelivery = true };
        home.steps.Add(new AskStep { kind = DeedKind.Gave, what = "flax", where = 5 });
        home.reward.standing = 1;
        var k = new Journal { deliveredStanding = 1 };
        k.Take(home, 0);
        k.Record(new Deed(DeedKind.Gave, "flax", 5, 1, 1.0));
        k.Claim(home, 5, purse);
        Assert.AreEqual(1, k.Standing(5), "delivered to the giver is the giver's standing alone, not counted twice");
    }

    [Test]
    public void AClaimFromAPoorChestPaysWhatItHasAndTheAskIsPaid()
    {
        var a = Two(true);
        a.reward.coins = 50;
        a.reward.goods.Add(new KeyValuePair<string, int>("salt", 4));
        var j = new Journal();
        j.Take(a, 0);
        j.Record(new Deed(DeedKind.Got, "parcel", 1, 1, 1.0));
        j.Record(new Deed(DeedKind.Gave, "parcel", 2, 1, 2.0));
        var chest = new Hoard(HoardKind.Chest) { coins = 30 };
        chest.Add("salt", 1);
        var purse = new Hoard(HoardKind.Purse);
        Assert.AreEqual(-1, j.Claim(a, 2, purse, chest), "not where it pays");
        Assert.AreEqual(30, j.Claim(a, 1, purse, chest));
        Assert.AreEqual(30, purse.coins);
        Assert.AreEqual(0, chest.coins);
        Assert.AreEqual(1, purse.Has("salt"));
        Assert.AreEqual(AskState.Paid, a.state);
        Assert.AreEqual(31, purse.coins + purse.Has("salt"), "no coin or good made from nothing");
    }

    [Test]
    public void ARewardIsReceivedWhole()
    {
        var r = new Reward { coins = 7 };
        r.goods.Add(new KeyValuePair<string, int>("pearl", 2));
        r.goods.Add(new KeyValuePair<string, int>("salt", 3));
        var purse = new Hoard(HoardKind.Purse) { coins = 1 };
        purse.Add("salt", 1);
        purse.Receive(r);
        Assert.AreEqual(8, purse.coins);
        Assert.AreEqual(2, purse.Has("pearl"));
        Assert.AreEqual(4, purse.Has("salt"));
    }

    [Test]
    public void AHoardRefusesNothingAndLessThanNothing()
    {
        var a = new Hoard(HoardKind.Purse) { coins = 5 };
        var b = new Hoard(HoardKind.Chest);
        Assert.IsFalse(a.Spend(-1));
        Assert.IsFalse(a.MoveCoins(b, -3));
        Assert.AreEqual(5, a.coins);
        Assert.AreEqual(0, b.coins);
        a.Add("salt", 0);
        a.Add("salt", -2);
        Assert.AreEqual(0, a.Has("salt"));
        Assert.IsFalse(a.goods.ContainsKey("salt"));
        a.Add("salt", 2);
        Assert.IsFalse(a.Take("salt", 0));
        Assert.IsFalse(a.Take("salt", -1));
        Assert.IsTrue(a.Take("salt", 2));
        Assert.IsFalse(a.goods.ContainsKey("salt"), "a good taken to the last is gone from the list");
    }

    [Test]
    public void AWashedUpPurseKeepsTheSmallerHalfOfAnOddSumAndLosesNoGoodItHasOneOf()
    {
        var purse = new Hoard(HoardKind.Purse) { coins = 1 };
        purse.Add("lens", 1);
        var lost = purse.WashedUp();
        Assert.AreEqual(1, purse.coins + lost.coins, "every coin is somewhere");
        Assert.AreEqual(1, purse.Has("lens") + lost.Has("lens"));
        var box = new Hoard(HoardKind.Strongbox) { coins = 9 };
        Assert.AreEqual(0, box.WashedUp().coins, "only a purse is lost in the surf");
        Assert.AreEqual(9, box.coins);
    }

    [Test]
    public void TheLedgerWritesOnlyCoinsMoved()
    {
        var book = new Ledger();
        var a = new Hoard(HoardKind.Purse) { coins = 10 };
        var b = new Hoard(HoardKind.Chest);
        book.Name(a, "the crew");
        book.Name(b, "home");
        Assert.IsFalse(a.MoveCoins(b, 11, "too much"));
        Assert.IsTrue(a.MoveCoins(b, 0, "nothing"));
        Assert.IsEmpty(book.Flows(), "a refused move or none at all is not written");
        a.MoveCoins(b, 4, "provisions");
        a.MoveCoins(b, 2, "provisions");
        book.why = "ask";
        a.MoveCoins(b, 1);
        Assert.AreEqual(6, book.Between("the crew", "home", "provisions"));
        Assert.AreEqual(1, book.Between("the crew", "home", "ask"));
        Assert.AreEqual(7, book.Between("the crew", "home"));
        Assert.AreEqual(0, book.Between("home", "the crew"));
        var stranger = new Hoard(HoardKind.Purse);
        b.MoveCoins(stranger, 3, "dropped");
        Assert.AreEqual(3, book.Between("home", Ledger.Unnamed, "dropped"));
        book.Clear();
        Assert.IsEmpty(book.Flows());
        Assert.AreEqual(0, a.coins + b.coins + stranger.coins - 10, "the book moved nothing");
    }

    [Test]
    public void AnUnlistedGoodIsWorthTheDefaultAndNeitherSpoilsNorFeeds()
    {
        Assert.AreEqual(Goods.Default, Goods.Value("driftwood carving"));
        Assert.IsFalse(Goods.Spoils("driftwood carving"));
        Assert.IsFalse(Goods.Food("driftwood carving"));
        Assert.IsTrue(Goods.Food("tuna"), "a fish is food");
        Assert.IsTrue(Goods.Food("coconut"));
        Assert.IsFalse(Goods.Food("timber"));
        Assert.AreEqual(Goods.FreshFishMinutes, Goods.KeepsMinutes("driftwood carving", fish: true), "a settlement's own fish keeps as a fresh fish");
        Assert.AreEqual(0f, Goods.KeepsMinutes("salted fish", fish: false), "salted fish keeps");
        Assert.AreEqual(90.0 * 60.0, Goods.KeepsSeconds("tuna", 5.0));
        Assert.AreEqual(5.0, Goods.KeepsSeconds("salt", 5.0));
    }

    [Test]
    public void AStockOfFishLosesTwoNinthsADayAndWhatKeepsLosesNothing()
    {
        Assert.AreEqual(7, Goods.LeftAfterADay(9, Goods.FreshFishMinutes));
        Assert.AreEqual(70, Goods.LeftAfterADay(90, Goods.FreshFishMinutes));
        Assert.AreEqual(12, Goods.LeftAfterADay(12, 0f));
        Assert.AreEqual(0, Goods.LeftAfterADay(0, Goods.FreshFishMinutes));
        Assert.AreEqual(0, Goods.LeftAfterADay(5, GameDay.Minutes), "what keeps a day is gone after one");
    }

    [Test]
    public void EachUnitSoldToAStallLowersItsPriceATwentiethAndTheGlutHalvesADay()
    {
        var stall = new Stall(3, 11, new[] { "coconut" });
        const string good = "pearl";
        double t = 1000.0;
        var crew = new Hoard(HoardKind.Purse);
        crew.Add(good, 4);
        stall.Sell(crew, good, 4, t);
        Assert.AreEqual(4.0, stall.Glut(good, t), 1e-9);
        Assert.AreEqual(2.0, stall.Glut(good, t + Stall.Day), 1e-9);
        Assert.AreEqual(1.0, stall.Glut(good, t + 2 * Stall.Day), 1e-9);
        Assert.AreEqual(0.0, stall.Glut("salt", t), "a good never sold has no glut");

        var fresh = new Stall(3, 11, new[] { "coconut" });
        int first = fresh.Pays(good, t);
        var one = new Hoard(HoardKind.Purse);
        one.Add(good, 1);
        Assert.AreEqual(first, fresh.Sell(one, good, 1, t));
        int second = fresh.Pays(good, t);
        Assert.Less(second, first);
        Assert.GreaterOrEqual(second, (int)System.Math.Floor(first * 0.95) - 1);
        Assert.LessOrEqual(second, (int)System.Math.Ceiling(first * 0.95));
    }

    [Test]
    public void AStallSellsOnlyWhatItsBuyerCanPayForWhole()
    {
        var stall = new Stall(3, 11, new[] { "coconut" });
        int price = stall.AsksFor("timber");
        var purse = new Hoard(HoardKind.Purse) { coins = price * 2 - 1 };
        Assert.IsFalse(stall.Buy(purse, "timber", 2));
        Assert.AreEqual(price * 2 - 1, purse.coins);
        Assert.AreEqual(0, purse.Has("timber"));
        Assert.IsTrue(stall.Buy(purse, "timber", 1));
        Assert.AreEqual(price - 1, purse.coins);
        Assert.AreEqual(1, purse.Has("timber"));
        var empty = new Hoard(HoardKind.Purse);
        Assert.AreEqual(0, stall.Sell(empty, "timber", 3, 0.0), "nothing sold, nothing paid");
    }

    [Test]
    public void WhatAnIslandHasIsCheapThereAndWhatItLacksIsDear()
    {
        for (int place = 0; place < 40; place++)
        {
            var has = new Stall(5, place, new[] { "timber" });
            var lacks = new Stall(5, place, new[] { "coconut" });
            Assert.Less(has.AsksFor("timber"), lacks.AsksFor("timber"), $"place {place}");
            Assert.Less(has.Pays("timber", 0.0), lacks.Pays("timber", 0.0), $"place {place}");
            Assert.Less(lacks.Pays("timber", 0.0), lacks.AsksFor("timber"), $"place {place}: a stall pays less than it asks");
        }
    }

    [Test]
    public void TheRaftAndTheCanoeEachDoTheWorkUpToTheirReachExactly()
    {
        var p = AskPace.Default;
        Assert.AreEqual(AskBoat.Raft, p.SlowestThatCan(p.raftReachKm));
        Assert.AreEqual(AskBoat.Canoe, p.SlowestThatCan(p.raftReachKm + 0.01f));
        Assert.AreEqual(AskBoat.Canoe, p.SlowestThatCan(p.canoeReachKm));
        Assert.AreEqual(AskBoat.Ship, p.SlowestThatCan(p.canoeReachKm + 0.01f));
        Assert.AreEqual(1.7f, p.MetresASecond(AskBoat.Raft), 1e-4f);
        Assert.AreEqual(2.6f, p.MetresASecond(AskBoat.Canoe), 1e-4f);
        Assert.AreEqual(4.8f, p.MetresASecond(AskBoat.Ship), 1e-4f);
        Assert.AreEqual(p.Seconds(8f) / 60.0, p.Minutes(8f), 1e-9);
        Assert.AreEqual(GameDay.Minutes * 60.0, p.DaySeconds, 1e-9);
    }

    [Test]
    public void ASettlementsPeopleAndCountAreInItsKindsRangeForEverySeedAndPlace()
    {
        var people = new Dictionary<SettlementKind, (int lo, int hi)>
        {
            [SettlementKind.City] = (180, 450),
            [SettlementKind.Village] = (9, 12),
            [SettlementKind.SmallVillage] = (7, 12),
        };
        var counted = new Dictionary<SettlementKind, (int lo, int hi)>
        {
            [SettlementKind.City] = (180, 450),
            [SettlementKind.Village] = (36, 48),
            [SettlementKind.SmallVillage] = (14, 24),
        };
        foreach (var kind in people.Keys)
        {
            int seenLo = int.MaxValue, seenHi = int.MinValue;
            for (int seed = 1; seed <= 6; seed++)
                for (int place = 0; place < 200; place++)
                {
                    int n = Settlement.PeopleOf(seed, place, kind), c = Settlement.CountOf(seed, place, kind);
                    Assert.That(n, Is.InRange(people[kind].lo, people[kind].hi), $"{kind} people, seed {seed} place {place}");
                    Assert.That(c, Is.InRange(counted[kind].lo, counted[kind].hi), $"{kind} counted, seed {seed} place {place}");
                    seenLo = System.Math.Min(seenLo, c);
                    seenHi = System.Math.Max(seenHi, c);
                    Assert.AreEqual(c, Settlement.CountOf(seed, place, kind), "the same seed and place, the same count");
                }
            if (kind == SettlementKind.City) continue;
            Assert.AreEqual(counted[kind].lo, seenLo, $"{kind}: the least is drawn");
            Assert.AreEqual(counted[kind].hi, seenHi, $"{kind}: the most is drawn");
        }
    }

    [Test]
    public void AMadeSettlementCountsItsSeededCountAndStartsWithTwentyCoinsAHead()
    {
        var v = Settlement.Make(2, 31, SettlementKind.Village, new[] { "flax" }, new[] { "cod" });
        Assert.AreEqual(Settlement.CountOf(2, 31, SettlementKind.Village), v.Counted);
        Assert.AreEqual(Settlement.PeopleOf(2, 31, SettlementKind.Village), v.people);
        Assert.AreEqual(v.Counted * Settlement.CoinsEach, v.chest.coins);
        Assert.GreaterOrEqual(v.Stock("flax"), v.Counted * Settlement.StartStockEach, "two of its own goods a head");
        Assert.GreaterOrEqual(v.Stock("cod"), v.Counted * Settlement.StartStockEach);
        for (int k = 0; k < Market.WantedCount; k++)
            Assert.GreaterOrEqual(v.Stock(Market.Wanted(k)), Market.NeedAWeek(v, Market.Wanted(k)), $"a week of {Market.Wanted(k)}");
        int sum = 0;
        foreach (int n in v.jobs) sum += n;
        Assert.AreEqual(v.Counted, sum, "its jobs are shared over its count");
    }

    [Test]
    public void TheLonghouseBringsThreePeopleCountedTwelveInAVillage()
    {
        var v = new Settlement(9, SettlementKind.Village, 10, new[] { "flax" }, new string[0]);
        Assert.AreEqual(10, v.people);
        Assert.AreEqual(40, v.Counted);
        v.Grow(3);
        Assert.AreEqual(13, v.people);
        Assert.AreEqual(52, v.Counted);
        int sum = 0;
        foreach (int n in v.jobs) sum += n;
        Assert.AreEqual(52, sum);
        v.Grow(0);
        v.Grow(-4);
        Assert.AreEqual(13, v.people, "a settlement never shrinks by growing");
        var city = new Settlement(9, SettlementKind.City, 200, new[] { "flax" }, new string[0]);
        city.Grow(3);
        Assert.AreEqual(203, city.Counted, "a city is counted as its people");
    }

    [Test]
    public void ASettlementsFishAreFoodThereAndItsGoodsSortIntoCropsAndWares()
    {
        var s = new Settlement(4, SettlementKind.Village, 10, new[] { "tuna", "coconut", "timber", "", "timber" }, new[] { "tuna", "eel" });
        CollectionAssert.AreEqual(new[] { "tuna", "eel" }, s.fish);
        CollectionAssert.AreEqual(new[] { "coconut" }, s.crops);
        CollectionAssert.AreEqual(new[] { "timber" }, s.wares);
        Assert.IsTrue(s.Eats("eel"), "an unlisted fish of its own is eaten");
        Assert.IsTrue(s.Spoils("eel"), "and keeps as a fresh fish");
        Assert.IsFalse(s.Eats("timber"));
    }

    [Test]
    public void ACutOffPlaceIsReopened()
    {
        var e = new Economy(1);
        Assert.IsFalse(e.IsCutOff(3));
        e.CutOff(3);
        Assert.IsTrue(e.IsCutOff(3));
        Assert.IsFalse(e.IsCutOff(4));
        e.Reopen(3);
        Assert.IsFalse(e.IsCutOff(3));
    }
}
