// Home's sailcloth goes to market (K23): home's weavers turn 4 flax into a sailcloth a game day each; the market run is offered on home's board to the ship only, names the settlement within 40 km whose chest can spare most for up to ten of each of home's spare goods, takes them out of home's chest, sells them there unit by unit, gives home three quarters and the crew a quarter, sends back what was not bought, keeps every coin in the world, plays the same for the same seed, and two runs bring home under a tenth of the world's coins.
using System.Collections.Generic;
using NUnit.Framework;

public class MarketRunTests
{
    const int Seed = 1, Home = 0, Rik = 1, Downs = 2, Cove = 3, Harbour = 4, Far = 5, DaysBefore = 30, Runs = 2, TenthOf = 10;

    static readonly (SettlementKind kind, string[] goods, string[] fish, float x, float z)[] Places =
    {
        (SettlementKind.Village, new[] { "flax", "coconut", "salted fish" }, new[] { "parrotfish", "reef snapper" }, 0f, 0f),
        (SettlementKind.City, new[] { "coconut", "resin", "salt" }, new[] { "tuna" }, 22f, 0f),
        (SettlementKind.City, new[] { "grain", "flax", "wool", "cheese" }, new[] { "cod" }, 40f, 25f),
        (SettlementKind.SmallVillage, new[] { "timber", "resin", "honey" }, new[] { "reef snapper" }, 8f, 12f),
        (SettlementKind.City, new[] { "timber", "pearl", "seal oil" }, new[] { "herring", "cod" }, -30f, 20f),
        (SettlementKind.City, new[] { "grain", "timber" }, new[] { "cod" }, 90f, 0f),
    };

    sealed class Sea : IAskWorld
    {
        public IReadOnlyList<int> Near(int place, int most)
        {
            var all = new List<int>();
            for (int p = 0; p < Places.Length; p++)
                if (p != place) all.Add(p);
            all.Sort((a, b) => KmBetween(place, a).CompareTo(KmBetween(place, b)));
            return all.GetRange(0, System.Math.Min(most, all.Count));
        }

        public bool Charted(int place) => true;
        public bool Sighted(int place) => true;
        public bool Peopled(int place) => true;
        public string[] GoodsOf(int place) => Places[place].goods;
        public string[] FishOf(int place) => Places[place].fish;
        public string[] BeastsOf(int place) => new string[0];
        public string[] WrecksOf(int place) => new string[0];

        public float KmBetween(int a, int b)
        {
            float dx = Places[a].x - Places[b].x, dz = Places[a].z - Places[b].z;
            return (float)System.Math.Sqrt(dx * dx + dz * dz);
        }
    }

    static Economy World(int seed, int days = DaysBefore)
    {
        var e = new Economy(seed);
        for (int p = 0; p < Places.Length; p++) e.Add(Settlement.Make(seed, p, Places[p].kind, Places[p].goods, Places[p].fish));
        e.At(Home).works = new VillageWorks(Home, Downs);
        e.Lane(Rik, Downs);
        e.Lane(Rik, Harbour);
        e.Lane(Downs, Harbour);
        e.Lane(Downs, Far);
        for (int d = 0; d < days; d++) e.Day();
        return e;
    }

    static int Sail(Economy e, MarketRun run, Journal journal, Hoard crew)
    {
        Assert.IsTrue(journal.Take(run.ask, run.ask.offered));
        journal.Record(new Deed(DeedKind.Got, MarketRun.Load, Home, 1, run.ask.offered));
        run.Take(e);
        journal.Record(new Deed(DeedKind.Gave, MarketRun.Load, run.market, 1, run.ask.offered + 3600.0));
        return run.Sell(e, journal, run.market, crew);
    }

    [Test]
    public void HomesWeaversTurnFourFlaxIntoASailclothADayEach()
    {
        var e = World(Seed, 0);
        var home = e.At(Home);
        int weavers = home.Of(Job.Weaver);
        Assert.Greater(weavers, 0);
        home.chest.Add("flax", 1000);
        int flax = home.Stock("flax"), cloth = home.Stock("sailcloth");
        e.Day();
        int made = home.Stock("sailcloth") - cloth + (int)((home.Counted * Market.UsesMilli("sailcloth") + Market.Milli - 1) / Market.Milli);
        Assert.AreEqual(weavers, made, "a sailcloth a weaver a day");
        Assert.AreEqual(Economy.FlaxForACloth, 4);
        TestContext.Out?.WriteLine($"home's {weavers} weavers wove {made} sailcloth from {made * Economy.FlaxForACloth} of {flax} flax in a game day");
    }

    [Test]
    public void TheRunIsForTheShipOnlyAndGoesWhereAChestPaysMostWithinFortyKm()
    {
        var e = World(Seed);
        var sea = new Sea();
        Assert.IsNull(MarketRun.Offer(e, Home, DaysBefore, sea, AskBoat.Raft));
        Assert.IsNull(MarketRun.Offer(e, Home, DaysBefore, sea, AskBoat.Canoe));
        var run = MarketRun.Offer(e, Home, DaysBefore, sea, AskBoat.Ship);
        Assert.IsNotNull(run);
        Assert.AreEqual(Home, run.ask.giver);
        Assert.AreEqual(run.market, run.ask.PaysAt);
        Assert.LessOrEqual(sea.KmBetween(Home, run.market), MarketTerms.Default.reachKm);
        Assert.Greater(sea.KmBetween(Home, Far), MarketTerms.Default.reachKm);
        int best = 0;
        for (int p = 1; p < Places.Length; p++)
            if (sea.KmBetween(Home, p) <= MarketTerms.Default.reachKm) best = System.Math.Max(best, MarketRun.WorthAt(e, e.At(p), run.goods));
        Assert.AreEqual(best, MarketRun.WorthAt(e, e.At(run.market), run.goods));
        Assert.LessOrEqual(best, e.Spare(e.At(run.market)), "only what its chest can spare");
        Assert.AreEqual(best / 4, run.ask.reward.coins, "a quarter of what they would fetch");
        var home = e.At(Home);
        foreach (var g in run.goods)
        {
            Assert.LessOrEqual(g.Value, MarketTerms.Default.mostEach);
            Assert.LessOrEqual(g.Value, home.Stock(g.Key) - Market.NeedAWeek(home, g.Key), $"{g.Key}: only what is spare");
            Assert.IsFalse(home.Spoils(g.Key), g.Key);
        }
        Assert.IsTrue(run.goods.Exists(g => g.Key == "sailcloth"), "home's sailcloth goes to market");
        TestContext.Out?.WriteLine(run.ask);
    }

    [Test]
    public void TheSaleGivesHomeThreeQuartersAndTheCrewAQuarterAndKeepsEveryCoin()
    {
        var e = World(Seed);
        var crew = new Hoard(HoardKind.Strongbox);
        long world = e.Coins(crew);
        var run = MarketRun.Offer(e, Home, DaysBefore, new Sea(), AskBoat.Ship);
        var home = e.At(Home);
        var market = e.At(run.market);
        int homeBefore = home.chest.coins, marketBefore = market.chest.coins, cloth = home.Stock("sailcloth"), clothThere = market.Stock("sailcloth");
        var journal = new Journal();
        int paid = Sail(e, run, journal, crew);
        Assert.Greater(run.fetched, 0);
        Assert.AreEqual(run.fetched / 4, paid);
        Assert.AreEqual(paid, crew.coins);
        Assert.AreEqual(run.fetched - paid, run.homeKept);
        Assert.AreEqual(homeBefore + run.homeKept, home.chest.coins);
        Assert.AreEqual(marketBefore - run.fetched, market.chest.coins);
        Assert.AreEqual(world, e.Coins(crew), "every coin is still in the world");
        Assert.AreEqual(AskState.Paid, run.ask.state);
        Assert.AreEqual(0, run.load.goods.Count, "what was not bought went back home");
        int sold = market.Stock("sailcloth") - clothThere;
        Assert.Greater(sold, 0);
        Assert.AreEqual(cloth - sold, home.Stock("sailcloth"));
        Assert.AreEqual(-1, run.Sell(e, journal, run.market, crew), "sold once");
    }

    [Test]
    public void WhatTheMarketCannotPayForGoesBackHome()
    {
        var e = World(Seed);
        var crew = new Hoard(HoardKind.Strongbox);
        long world = e.Coins(crew);
        var run = MarketRun.Offer(e, Home, DaysBefore, new Sea(), AskBoat.Ship);
        var market = e.At(run.market);
        var home = e.At(Home);
        int keep = 20, cloth = home.Stock("sailcloth"), clothThere = market.Stock("sailcloth");
        market.chest.MoveCoins(home.chest, e.Spare(market) - keep);
        Sail(e, run, new Journal(), crew);
        Assert.LessOrEqual(run.fetched, keep);
        int sold = market.Stock("sailcloth") - clothThere;
        Assert.Less(sold, run.goods.Find(g => g.Key == "sailcloth").Value);
        Assert.AreEqual(cloth - sold, home.Stock("sailcloth"));
        Assert.AreEqual(0, run.load.goods.Count);
        Assert.AreEqual(world, e.Coins(crew));
    }

    [Test]
    public void TheSameSeedOffersTheSameRun()
    {
        var a = MarketRun.Offer(World(Seed), Home, DaysBefore, new Sea(), AskBoat.Ship);
        var b = MarketRun.Offer(World(Seed), Home, DaysBefore, new Sea(), AskBoat.Ship);
        Assert.AreEqual(a.ask.ToString(), b.ask.ToString());
        Assert.AreEqual(a.market, b.market);
    }

    [Test]
    public void TwoMarketRunsBringHomeUnderATenthOfTheWorldsCoins()
    {
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var e = World(seed);
            var crew = new Hoard(HoardKind.Strongbox);
            long world = e.Coins(crew);
            int kept = 0, fetched = 0;
            for (int n = 0; n < Runs; n++)
            {
                var run = MarketRun.Offer(e, Home, DaysBefore + n, new Sea(), AskBoat.Ship);
                Assert.IsNotNull(run, $"seed {seed}, run {n + 1}");
                Sail(e, run, new Journal(), crew);
                kept += run.homeKept;
                fetched += run.fetched;
                e.Day();
            }
            Assert.AreEqual(world, e.Coins(crew));
            Assert.Greater(kept, 0);
            Assert.Less(kept * TenthOf, world, $"seed {seed}: two runs bring home {kept} of the world's {world}");
            TestContext.Out?.WriteLine($"seed {seed}: two market runs fetched {fetched}, home kept {kept} ({kept * 100.0 / world:0.0}% of the world's {world} coins), the crew {crew.coins}");
        }
    }
}
