// The far villages' barter (K24): a settlement more than 40 km from every city holds no coin, its asks pay in goods, coins buy nothing there, a swap leaves it and the crew each with what they valued more, it makes one good no other settlement has, the same seed gives the same; and on each seed's own sea the computer crew, told by home's elders once it has the ship, makes a trade run a barter village's good pays for within 40 hours.
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class BarterTests
{
    const int City = 0, Near = 1, Far = 2, Seed = 1;

    sealed class Flat : IAskWorld
    {
        public readonly Dictionary<int, Vector2> at = new();
        public readonly Dictionary<int, string[]> goods = new();

        public IReadOnlyList<int> Near(int place, int most)
        {
            var all = new List<int>();
            foreach (var p in at.Keys)
                if (p != place) all.Add(p);
            all.Sort((a, b) => KmBetween(place, a).CompareTo(KmBetween(place, b)));
            return all.GetRange(0, System.Math.Min(most, all.Count));
        }

        public bool Charted(int place) => true;
        public bool Sighted(int place) => true;
        public string[] GoodsOf(int place) => goods[place];
        public string[] FishOf(int place) => new[] { "cod" };
        public string[] BeastsOf(int place) => new string[0];
        public string[] WrecksOf(int place) => new string[0];
        public bool Peopled(int place) => at.ContainsKey(place);
        public float KmBetween(int a, int b) => (at[a] - at[b]).magnitude;
    }

    static (Economy e, Flat world) World(int seed = Seed)
    {
        var w = new Flat();
        var e = new Economy(seed);
        void Put(int place, float km, SettlementKind kind, string[] goods)
        {
            w.at[place] = new Vector2(km, 0f);
            w.goods[place] = goods;
            Barter.Add(e, w, place, kind, goods, new[] { "cod" });
        }
        Put(City, 0f, SettlementKind.City, new[] { "grain", "timber", "salt" });
        Put(Near, 30f, SettlementKind.Village, new[] { "flax", "coconut" });
        Put(Far, 55f, SettlementKind.Village, new[] { "goat hide", "grain" });
        return (e, w);
    }

    [Test]
    public void AVillageBartersOnlyOverFortyKilometresFromEveryCity()
    {
        Assert.IsFalse(Barter.Far(40f));
        Assert.IsTrue(Barter.Far(40.1f));
        var (e, w) = World();
        Assert.AreEqual(55f, Barter.FromCitiesKm(e, w, Far), 1e-4);
        Assert.IsFalse(e.At(City).barters);
        Assert.IsFalse(e.At(Near).barters);
        Assert.IsTrue(e.At(Far).barters);
        Assert.Greater(e.At(Near).chest.coins, 0);
        Assert.AreEqual(0, e.At(Far).chest.coins, "a barter village holds no coin");
    }

    [Test]
    public void ABarterVillageMakesOneGoodNoOtherSettlementHasAndTheCoinMarketsWant()
    {
        var (e, _) = World();
        var far = e.At(Far);
        Assert.IsTrue(Barter.IsSpecial(far.special));
        Assert.Greater(far.Stock(far.special), 0);
        foreach (var s in e.settlements.Values)
            if (s != far) Assert.AreEqual(0, s.Stock(far.special), $"settlement {s.place} has none");
        var city = e.At(City);
        Assert.AreEqual(Goods.Value(far.special) * Market.Most / Market.One, Market.Pays(city, far.special), "a city with none pays four times its worth");
        Assert.AreEqual(Market.LuxuryMilli, Market.UsesMilli(far.special), "the cities use it up");
        Assert.AreEqual(far.special, World().e.At(Far).special, "the same seed gives the same good");
        var specials = new HashSet<string>();
        for (int seed = 1; seed <= 20; seed++) specials.Add(World(seed).e.At(Far).special);
        Assert.Greater(specials.Count, 1, "the seed chooses it");
    }

    [Test]
    public void CoinsBuyNothingThere()
    {
        var (e, _) = World();
        var far = e.At(Far);
        var purse = new Hoard(HoardKind.Purse) { coins = 500 };
        purse.Add("timber", 2);
        long before = e.Coins(purse);
        Assert.AreEqual(0, e.Buy(purse, Far, far.special, 1));
        Assert.AreEqual(0, e.Sell(purse, Far, "timber", 1));
        Assert.IsFalse(e.Spend(purse, Far, 10));
        Assert.AreEqual(0, e.PayWages(new Crewing(), purse, Far, 0.0).paid);
        Assert.AreEqual(500, purse.coins);
        Assert.AreEqual(0, far.chest.coins);
        Assert.AreEqual(before, e.Coins(purse));
    }

    [Test]
    public void AnAskThereIsPaidInItsGoods()
    {
        var (e, w) = World();
        var far = e.At(Far);
        var board = AskBoard.For(Seed, Far, 1, w, AskBoard.Slots, AskPace.Default);
        Assert.Greater(board.Count, 0);
        var journal = new Journal();
        var crew = new Hoard(HoardKind.Strongbox);
        long before = e.Coins(crew);
        int paidInGoods = 0;
        foreach (var a in board)
        {
            int worth = a.reward.coins;
            int notOffered = e.Offer(a);
            TestContext.Out?.WriteLine($"{a} ({worth} in coins at a coin village; {notOffered} beyond its goods to spare)");
            Assert.AreEqual(0, a.reward.coins, $"{a}: no coins");
            if (worth > notOffered) Assert.Greater(a.reward.goods.Count, 0, $"{a}: paid in goods");
            foreach (var g in a.reward.goods) Assert.IsTrue(System.Array.IndexOf(far.wares, g.Key) >= 0 || System.Array.IndexOf(far.crops, g.Key) >= 0 || System.Array.IndexOf(far.fish, g.Key) >= 0, $"{g.Key} is the village's own");
            a.state = AskState.Done;
            Assert.AreEqual(0, journal.Claim(a, a.PaysAt, crew, far.chest));
            foreach (var g in a.reward.goods) paidInGoods += g.Value;
        }
        Assert.Greater(paidInGoods, 0);
        Assert.AreEqual(0, crew.coins);
        Assert.AreEqual(0, far.chest.coins);
        Assert.AreEqual(before, e.Coins(crew));
    }

    [Test]
    public void ASwapLeavesBothSidesWithWhatTheyValuedMore()
    {
        var (e, _) = World();
        var far = e.At(Far);
        var city = e.At(City);
        string get = far.special;
        var crew = new Hoard(HoardKind.Strongbox) { coins = 1000 };
        e.Buy(crew, City, "timber", 4);
        int paid = 1000 - crew.coins;
        long coins = e.Coins(crew);
        int farValues = Barter.WorthOf(far, "timber", 4), farAsks = Barter.AskedFor(far, get, Barter.Quote(far, "timber", 4, get));
        var (got, gave) = Barter.Swap(far, crew, "timber", get);
        TestContext.Out?.WriteLine($"{gave} timber (the crew paid {paid} at the city; the village valued them at {Barter.WorthOf(far, "timber", 0) + farValues}) for {got} {get} (the village asks {farAsks} for them; the city would pay {Barter.WorthOf(city, get, got)})");
        Assert.Greater(got, 0);
        Assert.AreEqual(4, gave);
        Assert.Greater(farValues, farAsks, "the village values what it got more than what it gave");
        Assert.Greater(Barter.WorthOf(city, get, got), paid, "the crew values what it got more than what it gave");
        Assert.AreEqual(got, crew.Has(get));
        Assert.AreEqual(0, crew.Has("timber"));
        Assert.AreEqual(coins, e.Coins(crew), "a swap moves no coin");
        Assert.AreEqual(0, far.chest.coins);

        crew.Add("timber", 4);
        int again = Barter.Quote(far, "timber", 4, get);
        Assert.Less(again, got, "each swap is judged on its own: the village wants timber less, and has less to spare");
    }

    [Test]
    public void TheVillageKeepsAWeeksNeedAndSwapsNothingForWhatItDoesNotWant()
    {
        var (e, _) = World();
        var far = e.At(Far);
        var crew = new Hoard(HoardKind.Strongbox);
        crew.Add("timber", 200);
        Barter.Swap(far, crew, "timber", far.special);
        Assert.AreEqual(Market.NeedAWeek(far, far.special), far.Stock(far.special), "it keeps a week of its own good");
        var more = new Hoard(HoardKind.Strongbox);
        more.Add("timber", 1);
        Assert.AreEqual((0, 0), Barter.Swap(far, more, "timber", far.special));
        Assert.AreEqual(0, Barter.Quote(e.At(Near), "timber", 4, "flax"), "a coin village does not barter");
    }

    [Test]
    public void TheEldersTellOfThemOnceTheCrewHasTheShip()
    {
        var (e, w) = World();
        Assert.IsFalse(Barter.Tells(false, true));
        Assert.IsFalse(Barter.Tells(true, false));
        Assert.IsTrue(Barter.Tells(true, true));
        var tale = Barter.Tale(e, w, Near);
        Assert.AreEqual(1, tale.Count);
        Assert.AreEqual(Far, tale[0].place);
        Assert.AreEqual(e.At(Far).special, tale[0].good);
        Assert.AreEqual(25f, tale[0].km, 1e-4);
    }
}

public partial class PlayedCrewTests
{
    const float FarIslandsKm = 120f;
    static readonly string[] FarFish = { "cod" };

    sealed partial class Sea
    {
        public int far = -1;

        public int AddFar()
        {
            Vector2 best = default;
            string[] goods = null;
            float bestKm = float.PositiveInfinity;
            var home = IslandPlan.Home(seed).centre;
            var avoid = IslandWorld.Current.HandMade(seed);
            foreach (var p in IslandLayout.All(seed, avoid))
            {
                var at = World.Near(p.centre, home);
                float fromHome = (at - home).magnitude / 1000f;
                if (fromHome > FarIslandsKm || p.recipe.biome.goods.Length == 0) continue;
                float fromCities = float.PositiveInfinity;
                foreach (int c in new[] { Rik, Downs, Harbour }) fromCities = Mathf.Min(fromCities, (at - nodes[c]).magnitude / 1000f);
                if (!Barter.Far(fromCities) || fromHome >= bestKm) continue;
                bestKm = fromHome;
                best = at;
                goods = p.recipe.biome.goods;
            }
            if (goods == null) return -1;
            far = nodes.IndexOf(best);
            if (far < 0)
            {
                far = nodes.Count;
                nodes.Add(best);
            }
            islandGoods[far] = goods;
            places.Remove(far);
            places.Add(far);
            return far;
        }
    }

    [Test]
    public void TheCrewMakesATradeRunABarterVillagesGoodPaysForInFortyHours()
    {
        var sb = new StringBuilder();
        int runs = 0;
        for (int seed = 1; seed <= 3; seed++)
        {
            var sea = new Sea(seed);
            int far = sea.AddFar();
            Assert.GreaterOrEqual(far, 0, $"seed {seed}: an island over 40 km from every city within {FarIslandsKm} km of home");
            var e = EconomyOf(seed);
            var village = Barter.Add(e, sea, far, SettlementKind.Village, sea.GoodsOf(far), FarFish);
            Assert.IsTrue(village.barters, $"seed {seed}: {Barter.FromCitiesKm(e, sea, far):0} km from the nearest city");
            var c = new PlayedCrew(e, sea, Home, Downs);
            var log = new List<string>();
            c.says = line =>
            {
                if (line.Contains("swap") || line.Contains("elders") || line.Contains("sold")) log.Add($"    {c.played / Hour:0.0} h: {line.Trim()}");
            };
            long start = e.Coins(c.Hoards);
            c.check = () =>
            {
                Assert.AreEqual(start, e.Coins(c.Hoards), $"seed {seed}, day {c.day}");
                Assert.AreEqual(0, village.chest.coins, $"seed {seed}, day {c.day}: the barter village holds no coin");
            };
            c.Play(40 * Hour);
            sb.AppendLine($"  seed {seed}: the barter village {far} ({string.Join(", ", sea.GoodsOf(far))} and {village.special}), {sea.KmBetween(Home, far):0} km from home, {Barter.FromCitiesKm(e, sea, far):0} km from the nearest city; the ship launched at {(c.tally.reached.TryGetValue(PlayedCrew.ShipLaunched, out var h) ? $"{h / Hour:0.0} h" : "-")}; {c.tally.swapRuns} trade runs paid {c.tally.swapGain} over the goods swapped");
            foreach (var l in log) sb.AppendLine(l);
            Assert.AreEqual(start, e.Coins(c.Hoards));
            if (c.told) Assert.IsTrue(c.tally.reached.ContainsKey(PlayedCrew.ShipLaunched), $"seed {seed}: told only once it has the ship");
            if (c.tally.swapRuns > 0) Assert.IsTrue(c.told, $"seed {seed}: no barter run before the elders tell of it");
            runs += c.tally.swapRuns;
            if (seed == 1) Assert.GreaterOrEqual(c.tally.swapRuns, 1, "seed 1: at least one trade run a barter village's good pays for\n" + sb);
        }
        TestContext.Out?.WriteLine("40 hours of the crew that does everything, with one barter village on each seed's sea:");
        TestContext.Out?.WriteLine(sb.ToString());
    }
}
