// The goals module's rules a player meets at a stall, a village's board, a barter village, a dock with hired hands and a shipwright's yard (D25, K22, K24, K27, K28, C37), each held at the number or the edge where no other test looked: what is paid, what is taken, and what is refused leaving everything as it was.
using System.Collections.Generic;
using NUnit.Framework;

public class TradeAndYardRulesTests
{
    const int Here = 1, There = 2, Nowhere = 99;

    static Hoard Purse(int coins) => new Hoard(HoardKind.Purse) { coins = coins };

    static (Economy e, Settlement city) City()
    {
        var e = new Economy(1);
        var city = e.Add(new Settlement(Here, SettlementKind.City, 200, new[] { "timber", "resin", "flax", "sailcloth" }, new[] { "cod" }));
        return (e, city);
    }

    static Ask Taken(Journal journal, params AskStep[] steps)
    {
        var ask = new Ask { id = "an ask", giver = Here };
        ask.steps.AddRange(steps);
        journal.Take(ask, 0);
        return ask;
    }

    [Test]
    public void SellingToAStallPutsItsCoinsInTheSellersPurse()
    {
        var stall = new Stall(1, Here, new[] { "coconut" });
        var purse = Purse(7);
        purse.Add("pearl", 2);
        int paid = stall.Sell(purse, "pearl", 2, 0.0);
        Assert.Greater(paid, 0);
        Assert.AreEqual(7 + paid, purse.coins);
        Assert.AreEqual(0, purse.Has("pearl"));
    }

    [Test]
    public void OnATimberIslandALogIsSoldForNineAndBoughtForFive()
    {
        var stall = new Stall(1, Here, new[] { "timber" });
        Assert.AreEqual(12, Goods.Value("timber"));
        Assert.AreEqual(9, stall.AsksFor("timber"));
        Assert.AreEqual(5, stall.Pays("timber", 0.0));
    }

    [Test]
    public void AVillageBuysEvenACoconutForACoin()
    {
        var village = new Settlement(Here, SettlementKind.Village, 10, new[] { "coconut" }, new[] { "cod" });
        Assert.AreEqual(1, Market.Pays(village, "coconut"));
        Assert.AreEqual(0, Market.Pays(village, "parcel"), "nobody buys the parcel you carry for another");
    }

    [Test]
    public void AnAskForThreeFishIsNotDoneByOne()
    {
        var journal = new Journal();
        var ask = Taken(journal, new AskStep { kind = DeedKind.Caught, what = "tuna", need = 3 });
        journal.Record(new Deed(DeedKind.Caught, "tuna", Deed.AtSea, 1, 1.0));
        Assert.AreEqual(1, ask.steps[0].done);
        Assert.AreEqual(AskState.Taken, ask.state);
        journal.Record(new Deed(DeedKind.Caught, "tuna", Deed.AtSea, 2, 2.0));
        Assert.AreEqual(AskState.Done, ask.state);
    }

    [Test]
    public void ADeliveryAfterTheTimeIsUpFailsTheAskEvenBeforeAnyoneSaysSo()
    {
        var journal = new Journal();
        var ask = new Ask { id = "late", giver = Here, until = 100.0 };
        ask.steps.Add(new AskStep { kind = DeedKind.Gave, what = "flax", where = Here });
        journal.Take(ask, 0);
        CollectionAssert.AreEqual(new[] { ask }, journal.Record(new Deed(DeedKind.Gave, "flax", Here, 1, 101.0)), "the crew is told");
        Assert.AreEqual(AskState.Failed, ask.state);
        Assert.IsFalse(journal.Claim(ask, Here, Purse(0)));
    }

    [Test]
    public void OneDeedMovesOneStepOfAnAskDoneInOrderAndOnlyTheAsksItMovedAreTold()
    {
        var journal = new Journal();
        var twice = Taken(journal, new AskStep { kind = DeedKind.Reached, where = There }, new AskStep { kind = DeedKind.Reached, where = There });
        var other = new Ask { id = "another", giver = Here };
        other.steps.Add(new AskStep { kind = DeedKind.Caught, what = "tuna" });
        journal.Take(other, 0);
        CollectionAssert.AreEqual(new[] { twice }, journal.Record(new Deed(DeedKind.Reached, "", There, 1, 1.0)));
        Assert.AreEqual(1, twice.Current, "going there once is not going there twice");
        Assert.AreEqual(AskState.Taken, twice.state);
        journal.Record(new Deed(DeedKind.Reached, "", There, 1, 2.0));
        Assert.AreEqual(AskState.Done, twice.state);
    }

    [Test]
    public void AStrongboxGoneDownWithTheShipIsInTheWreckAndNoLongerAboard()
    {
        var box = new Hoard(HoardKind.Strongbox) { coins = 30 };
        box.Add("pearl", 2);
        var wreck = box.Sunk();
        Assert.AreEqual(30, wreck.coins);
        Assert.AreEqual(2, wreck.Has("pearl"));
        Assert.AreEqual(0, box.coins);
        Assert.AreEqual(0, box.Has("pearl"));
    }

    static Settlement BarterVillage(Economy e)
    {
        var s = e.Add(new Settlement(There, SettlementKind.Village, 10, new[] { "flax", "felted wool" }, new[] { "cod" }));
        s.barters = true;
        s.special = "felted wool";
        s.chest.coins = 0;
        return s;
    }

    [Test]
    public void OnePearlBuysSomethingAtABarterVillageAtWhatTheVillageWouldPayForIt()
    {
        var village = BarterVillage(new Economy(1));
        var crew = Purse(0);
        crew.Add("pearl", 1);
        int worth = Market.Pays(village, "pearl"), price = Market.AsksFor(village, "flax");
        Assert.Greater(worth, 0);
        var (got, gave) = Barter.Swap(village, crew, "pearl", "flax");
        Assert.AreEqual(1, gave);
        Assert.Greater(got, 0);
        Assert.Less(got * price, worth, "the village gives a little less than the pearl is worth to it, the first bundle's price counted");
        Assert.AreEqual(got, crew.Has("flax"));
    }

    [Test]
    public void NoCoinChangesHandsAtABarterVillageNorWhereNobodyLives()
    {
        var e = new Economy(1);
        var village = BarterVillage(e);
        village.chest.coins = 500;
        foreach (int place in new[] { There, Nowhere })
        {
            var crew = Purse(100);
            crew.Add("pearl", 1);
            Assert.AreEqual(0, e.Sell(crew, place, "pearl", 1));
            Assert.AreEqual(0, e.Buy(crew, place, "flax", 1));
            Assert.IsFalse(e.Spend(crew, place, 10));
            var hands = new Crewing();
            hands.Hire(new Hireling { name = "Aru", wage = 4 }, 0.0);
            Assert.AreEqual(0, e.PayWages(hands, crew, place, Stall.Day).paid);
            Assert.AreEqual(4, hands.Owed(Stall.Day), "the wage waits for a port that takes coins");
            Assert.AreEqual(100, crew.coins);
            Assert.AreEqual(1, crew.Has("pearl"));
        }
    }

    [Test]
    public void ALoneHermitStillGathersFromTheirIsland()
    {
        var e = new Economy(1);
        var hermit = e.Add(new Settlement(Here, SettlementKind.Hermit, 1, new[] { "coconut" }, new string[0]));
        hermit.chest.Take("coconut", hermit.Stock("coconut"));
        hermit.chest.Add("salted fish", 50);
        e.Day();
        Assert.AreEqual(1, hermit.Stock("coconut"));
    }

    [Test]
    public void AHoleInTheShipIsMendedForTwelveHoursWorkAndTheRaftsForFour()
    {
        var (e, city) = City();
        var kit = new Hoard(HoardKind.Strongbox);
        kit.Add("timber", 10);
        kit.Add("resin", 10);
        Assert.AreEqual(12, Shipyard.CostOf(e, kit, Here, Harm.Holed, Shipyard.RaftSize));
        Assert.AreEqual(36, Shipyard.CostOf(e, kit, Here, Harm.Holed, Shipyard.ShipSize));
        var crew = Purse(36);
        Assert.AreEqual(36, Shipyard.Mend(e, crew, kit, Here, Harm.Holed, Shipyard.ShipSize), "the last coin will do");
        Assert.AreEqual(0, crew.coins);
        Assert.AreEqual(7, kit.Has("timber"));
        Assert.AreEqual(4, kit.Has("resin"));
    }

    [Test]
    public void ACrewWithNoPartsAboardPaysThePortForThem()
    {
        var (e, _) = City();
        int parts = e.CostOf(Here, "timber", 1) + e.CostOf(Here, "resin", 2);
        Assert.Greater(parts, 0);
        Assert.AreEqual(parts + 12, Shipyard.CostOf(e, null, Here, Harm.Holed, Shipyard.RaftSize));
        var crew = Purse(500);
        Assert.AreEqual(parts + 12, Shipyard.Mend(e, crew, null, Here, Harm.Holed, Shipyard.RaftSize));
        Assert.AreEqual(500 - parts - 12, crew.coins);
    }

    [Test]
    public void ARefitTheCrewCannotPayForLeavesTheShipWornAndItsPartsAboard()
    {
        var (e, _) = City();
        var yard = new Shipyard(Here);
        var wear = new Wear(Shipyard.ShipSize) { days = 5 };
        var kit = new Hoard(HoardKind.Strongbox);
        kit.Add("sailcloth", 6);
        kit.Add("flax", 9);
        Assert.AreEqual(36, yard.RefitCost(e, kit, Shipyard.ShipSize), "six sailcloth, nine flax and twelve hours' work");
        Assert.AreEqual(-1, yard.Refit(e, Here, Purse(35), kit, Shipyard.ShipSize, wear));
        Assert.AreEqual(5, wear.days);
        Assert.AreEqual(6, kit.Has("sailcloth"));
        var crew = Purse(36);
        Assert.AreEqual(36, yard.Refit(e, Here, crew, kit, Shipyard.ShipSize, wear));
        Assert.AreEqual(0, crew.coins);
        Assert.AreEqual(0, wear.days);
        Assert.AreEqual(0, kit.Has("sailcloth"));
        Assert.AreEqual(0, kit.Has("flax"));
    }

    static Journal WellKnown()
    {
        var journal = new Journal();
        var ask = Taken(journal, new AskStep { kind = DeedKind.Reached, where = Here });
        ask.reward.standing = ShipPrice.Default.standing;
        journal.Record(new Deed(DeedKind.Reached, "", Here, 1, 1.0));
        journal.Claim(ask, Here, Purse(0));
        return journal;
    }

    [Test]
    public void TheShipsQuoteIsHerWholePriceAndTheLastCoinBuysHer()
    {
        var (e, city) = City();
        var kit = new Hoard(HoardKind.Strongbox);
        kit.Add("timber", 10);
        kit.Add("resin", 6);
        kit.Add("woven sail", 3);
        var journal = WellKnown();
        var yard = new Shipyard(Here);
        Assert.AreEqual(600, yard.CostOf(e, Here, journal, kit));
        Assert.AreEqual(-1, yard.Order(e, Here, journal, Purse(599), kit, 0.0));
        Assert.AreEqual(10, kit.Has("timber"), "a refused order takes nothing");
        var crew = Purse(600);
        int chest = city.chest.coins;
        Assert.AreEqual(600, yard.Order(e, Here, journal, crew, kit, 0.0));
        Assert.AreEqual(0, crew.coins);
        Assert.AreEqual(chest + 600, city.chest.coins);
        Assert.AreEqual(0, kit.Has("woven sail"));
    }

    [Test]
    public void TheYardNamesEveryThingStillMissing()
    {
        var lacks = new Shipyard(Here).Lacks(Here, WellKnown(), Purse(0), Purse(0));
        Assert.AreEqual("6 gold, 10 timber, 6 resin, 3 woven sails", lacks);
    }

    [Test]
    public void HomesShipwrightsShedHalvesTheUpkeepOfABoat()
    {
        var wear = new Wear(Shipyard.ShipSize) { days = 4 };
        var village = new Settlement(Here, SettlementKind.Village, 10, new[] { "timber" }, new[] { "cod" });
        Assert.AreEqual(36, wear.Owed(village));
        village.works = new VillageWorks(Here);
        village.works.builtOn[(int)VillageWork.ShipwrightsShed] = 0;
        Assert.AreEqual(18, wear.Owed(village));
    }

    [Test]
    public void AnOldBoatBrokenAtTheHulksGivesMorePartsTheBiggerSheIs()
    {
        var (e, _) = City();
        var yard = new Shipyard(Here, offer: YardOffers.Breaks("hulks"));
        (int timber, int cloth, int flax, int anchor) Parts() => (yard.salvage.Has("timber"), yard.salvage.Has("sailcloth"), yard.salvage.Has("flax"), yard.salvage.Has("old anchor"));
        var before = Parts();
        yard.BuyOld(e, Here, Build.Canoe, 0, Purse(0));
        var canoe = Parts();
        Assert.AreEqual((1, 0, 2, 0), (canoe.timber - before.timber, canoe.cloth - before.cloth, canoe.flax - before.flax, canoe.anchor - before.anchor));
        yard.BuyOld(e, Here, Build.SecondShip, 0, Purse(0));
        var ship = Parts();
        Assert.AreEqual((6, 4, 6, 1), (ship.timber - canoe.timber, ship.cloth - canoe.cloth, ship.flax - canoe.flax, ship.anchor - canoe.anchor));
    }

    [Test]
    public void OnlyAHandWithTheKnackCounts()
    {
        var crew = new Crewing();
        crew.Hire(new Hireling { name = "Aru", knack = Knack.Fishes, wage = 3 }, 0.0);
        crew.Hire(new Hireling { name = "Tama", knack = Knack.Rows, wage = 3 }, 0.0);
        crew.Hire(new Hireling { name = "Hine", knack = Knack.Rows, wage = 3 }, 0.0);
        Assert.AreEqual(2, crew.Can(Knack.Rows));
        Assert.AreEqual(1, crew.Can(Knack.Fishes));
        Assert.AreEqual(0, crew.Can(Knack.Dives));
    }

    [Test]
    public void AHandAsksThreeToSixADayAndADiverTwoMoreAndTheyAreNotAllCalledTheSame()
    {
        var names = new HashSet<string>();
        for (int place = 0; place < 40; place++)
            for (int slot = 0; slot < 4; slot++)
            {
                var h = Crewing.ForHire(1, place, 3, slot);
                int diver = h.knack == Knack.Dives ? 2 : 0;
                Assert.That(h.wage - diver, Is.InRange(3, 6));
                names.Add(h.name);
            }
        Assert.Greater(names.Count, 8);
    }

    [Test]
    public void AnUnpaidHandWaitsTwoDaysAndLeavesAfterThat()
    {
        var crew = new Crewing();
        crew.Hire(new Hireling { name = "Aru", wage = 4 }, 0.0);
        Assert.IsEmpty(crew.PayDay(Purse(0), 2 * Stall.Day));
        Assert.AreEqual(1, crew.hands.Count);
        Assert.AreEqual(1, crew.PayDay(Purse(0), 2.25 * Stall.Day).Count);
        Assert.IsEmpty(crew.hands);
    }

    [Test]
    public void TheStoresAreLowUnderTwoDaysAndNotAtTwo()
    {
        var stores = new Provisions();
        stores.Stow("salted fish", 6);
        Assert.IsFalse(stores.Low(3), "two days for three mouths");
        Assert.IsTrue(stores.Low(4));
    }

    [Test]
    public void ACrewEatsItsCheapestFoodFirstAndKeepsTheDear()
    {
        var stores = new Provisions();
        stores.Stow("salted fish", 3);
        stores.Stow("coconut", 3);
        stores.Eat(3);
        Assert.AreEqual(0, stores.stores.Has("coconut"));
        Assert.AreEqual(3, stores.stores.Has("salted fish"));
    }

    [Test]
    public void HungryHandsStayTwoDaysAndWalkOffAfterTheThird()
    {
        var stores = new Provisions();
        var crew = new Crewing();
        crew.Hire(new Hireling { name = "Aru", wage = 4 }, 0.0);
        stores.Eat(3);
        stores.Eat(3);
        Assert.IsEmpty(stores.LeaveIfHungry(crew));
        stores.Eat(3);
        Assert.AreEqual(1, stores.LeaveIfHungry(crew).Count);
    }

    [Test]
    public void ACrewStocksJustTheDaysItAskedFor()
    {
        var e = new Economy(1);
        e.Add(new Settlement(Here, SettlementKind.Village, 10, new[] { "coconut" }, new[] { "cod" }));
        var stores = new Provisions();
        var purse = Purse(500);
        int spent = stores.Stock(e, purse, Here, 2, 4);
        Assert.AreEqual(8, stores.Food());
        Assert.AreEqual(500 - spent, purse.coins);
    }

    [Test]
    public void AVillageTakesNoMoreOfTheCrewsGoodsThanTheNextWorkNeeds()
    {
        var works = new VillageWorks(Here);
        var crew = Purse(0);
        crew.Add("timber", 9);
        Assert.AreEqual(2, works.GiveIn(crew, "timber", 9));
        Assert.AreEqual(7, crew.Has("timber"));
        Assert.AreEqual(0, works.GiveIn(crew, "timber", 7));
        Assert.AreEqual(7, crew.Has("timber"));
    }

    sealed class Sea : IAskWorld
    {
        static readonly string[] Shore = { "coconut", "flax", "resin" };
        static readonly string[] Fish = { "tuna", "cod" };

        public IReadOnlyList<int> Near(int place, int most)
        {
            var all = new List<int>();
            for (int p = 1; p <= 6 && all.Count < most; p++)
                if (p != place) all.Add(p);
            return all;
        }

        public bool Charted(int place) => true;
        public bool Sighted(int place) => true;
        public bool Peopled(int place) => true;
        public string[] GoodsOf(int place) => Shore;
        public string[] FishOf(int place) => Fish;
        public string[] BeastsOf(int place) => new string[0];
        public string[] WrecksOf(int place) => new string[0];
        public float KmBetween(int a, int b) => a == b ? 0f : 3f + System.Math.Abs(a - b);
    }

    [Test]
    public void ABoardNeverShowsTheSameErrandTwice()
    {
        var sea = new Sea();
        for (int day = 0; day < 200; day++)
        {
            var seen = new HashSet<string>();
            foreach (var ask in AskBoard.For(1, Here, day, sea))
                Assert.IsTrue(seen.Add($"{ask.archetype} {ask.steps[0].what} {ask.steps[ask.steps.Count - 1].where}"), $"day {day}: {ask}");
        }
    }

    [Test]
    public void TheVillagesLoadForMarketIsTakenAboardOnceAndNoRunIsOfferedFromACutOffHome()
    {
        var e = new Economy(1);
        var home = e.Add(new Settlement(Here, SettlementKind.Village, 10, new[] { "sailcloth" }, new[] { "cod" }));
        e.Add(new Settlement(There, SettlementKind.City, 200, new[] { "timber" }, new[] { "cod" }));
        home.chest.Add("sailcloth", 60);
        var run = MarketRun.Offer(e, Here, 4, new Sea(), AskBoat.Ship);
        Assert.AreEqual(4 * GameDay.Seconds, run.ask.offered, 1e-6);
        int took = run.Take(e), left = home.Stock("sailcloth");
        Assert.Greater(took, 0);
        Assert.AreEqual(0, run.Take(e));
        Assert.AreEqual(left, home.Stock("sailcloth"));
        Assert.AreEqual(-1, run.Sell(e, new Journal(), There, Purse(0)), "nothing is sold before it is delivered");
        Assert.AreEqual(took, Sum(run.load));
        e.CutOff(Here);
        Assert.IsNull(MarketRun.Offer(e, Here, 5, new Sea(), AskBoat.Ship));
    }

    static int Sum(Hoard hoard)
    {
        int n = 0;
        foreach (int count in hoard.goods.Values) n += count;
        return n;
    }
}
