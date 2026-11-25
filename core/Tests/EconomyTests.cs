// The closed economy (K22): every coin is counted at every step of a computer crew's 40 hours; the same seed plays the same; buying a village out costs more for the last than the first; a broke village pays what it can; selling back loses; trade ships spend their profit in port; a hundred days of five settlements, and one cut off.
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;

public class EconomyTests
{
    const int Seed = 1, Home = 0, Rik = 1, Downs = 2, Cove = 3, Harbour = 4, MinutesADay = 20, HoldMost = 20, CanoeCoins = 30, ShipCoins = 500;

    static readonly (int place, SettlementKind kind, string[] goods, string[] fish, float x, float z)[] Places =
    {
        (Home, SettlementKind.Village, new[] { "flax", "coconut", "salted fish" }, new[] { "parrotfish", "reef snapper" }, 0f, 0f),
        (Rik, SettlementKind.City, new[] { "coconut", "resin", "salt" }, new[] { "tuna" }, 22f, 0f),
        (Downs, SettlementKind.City, new[] { "grain", "flax", "wool", "cheese" }, new[] { "cod" }, 40f, 25f),
        (Cove, SettlementKind.SmallVillage, new[] { "timber", "resin", "honey" }, new[] { "reef snapper" }, 8f, 12f),
        (Harbour, SettlementKind.City, new[] { "timber", "pearl", "seal oil" }, new[] { "herring", "cod" }, -30f, 20f),
    };

    static readonly int[] Route = { Home, Cove, Rik, Downs, Harbour };

    sealed class Sea : IAskWorld
    {
        public IReadOnlyList<int> Near(int place, int most)
        {
            var all = new List<int>();
            foreach (var p in Places)
                if (p.place != place) all.Add(p.place);
            all.Sort((a, b) => KmBetween(place, a).CompareTo(KmBetween(place, b)));
            return all.GetRange(0, System.Math.Min(most, all.Count));
        }

        public bool Charted(int place) => true;
        public bool Sighted(int place) => true;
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

    static Economy World(int seed)
    {
        var e = new Economy(seed);
        foreach (var p in Places) e.Add(Settlement.Make(seed, p.place, p.kind, p.goods, p.fish));
        e.Lane(Rik, Downs);
        e.Lane(Rik, Harbour);
        e.Lane(Downs, Harbour);
        return e;
    }

    sealed class Crew
    {
        public readonly Hoard purse = new(HoardKind.Purse), strongbox = new(HoardKind.Strongbox);
        public readonly Journal journal = new();
        public readonly Crewing hands = new();
        public int at = Home, stop, canoeDay = -1, shipDay = -1, earnedAsks, earnedTrade, shortPaid;
        readonly Sea sea = new();

        public Hoard[] Hoards => new[] { purse, strongbox };

        public void Visit(Economy e, System.Action check)
        {
            double now = e.day * (double)Stall.Day;
            foreach (var ask in journal.asks)
            {
                if (ask.giver != at || ask.state != AskState.Taken) continue;
                foreach (var s in ask.steps) journal.Record(new Deed(s.kind, s.what == AskStep.AnyThing ? "x" : s.what, s.where, s.need, ask.offered + 1));
                if (ask.state != AskState.Done) continue;
                int paid = e.Claim(journal, ask, at, strongbox);
                earnedAsks += paid;
                shortPaid += ask.reward.coins - paid;
                check();
            }
            hands.PayDay(strongbox, now, e.At(at).chest);
            check();
            foreach (var g in new List<string>(strongbox.goods.Keys)) earnedTrade += e.Sell(strongbox, at, g, strongbox.Has(g));
            check();
            int next = Route[(stop + 1) % Route.Length];
            if (!e.IsCutOff(next)) BuyFor(e, next);
            check();
            var board = AskBoard.For(e.worldSeed, at, e.day, sea);
            if (board.Count > 0) journal.Take(board[0], now);
            if (e.day == 5) hands.Hire(Crewing.ForHire(e.worldSeed, at, e.day, 0), now);
            if (strongbox.coins > 50) strongbox.MoveCoins(purse, 10);
            if (e.day == 33) e.Lies(purse.WashedUp());
            check();
            if (canoeDay < 0 && at == Home && strongbox.coins >= CanoeCoins && e.Spend(strongbox, Home, CanoeCoins)) canoeDay = e.day;
            else if (canoeDay >= 0 && shipDay < 0 && at == Home && strongbox.coins >= ShipCoins && e.Spend(strongbox, Home, ShipCoins)) shipDay = e.day;
            check();
            do
            {
                stop = (stop + 1) % Route.Length;
                at = Route[stop];
            } while (e.IsCutOff(at));
        }

        void BuyFor(Economy e, int next)
        {
            var here = e.At(at);
            var there = e.At(next);
            string best = null;
            int gain = 0;
            foreach (var g in here.chest.goods)
            {
                int d = Market.Pays(there, g.Key) - Market.AsksFor(here, g.Key);
                if (d > gain)
                {
                    gain = d;
                    best = g.Key;
                }
            }
            if (best == null) return;
            int before = strongbox.coins;
            for (int n = 0; n < HoldMost && strongbox.coins > 20; n++)
            {
                if (Market.Pays(there, best) <= Market.AsksFor(here, best)) break;
                if (e.Buy(strongbox, at, best, 1) == 0) break;
            }
            earnedTrade -= before - strongbox.coins;
        }
    }

    static string Fingerprint(Economy e, Crew c)
    {
        var sb = new StringBuilder();
        foreach (var s in e.settlements.Values)
        {
            sb.Append(s.place).Append(':').Append(s.chest.coins).Append(',').Append(s.hungryDays);
            foreach (var g in s.chest.goods) sb.Append(',').Append(g.Key).Append('=').Append(g.Value).Append('@').Append(Market.Price(s, g.Key));
            sb.Append('|');
        }
        foreach (var t in e.traders) sb.Append(t.strongbox.coins).Append('/').Append(t.units).Append('|');
        if (c != null) sb.Append(c.strongbox.coins).Append('/').Append(c.purse.coins).Append('/').Append(c.canoeDay).Append('/').Append(c.shipDay);
        return sb.ToString();
    }

    static (Economy e, Crew c) Play(int seed, int days, int cutOff = -1, System.Action<Economy, Crew> eachDay = null)
    {
        var e = World(seed);
        var c = new Crew();
        if (cutOff >= 0) e.CutOff(cutOff);
        long start = e.Coins(c.Hoards);
        void Check() => Assert.AreEqual(start, e.Coins(c.Hoards), $"day {e.day}");
        eachDay?.Invoke(e, c);
        for (int d = 0; d < days; d++)
        {
            e.Day();
            Check();
            c.Visit(e, Check);
            eachDay?.Invoke(e, c);
        }
        return (e, c);
    }

    [Test]
    public void EveryCoinIsCountedAtEveryStepOverFortyHoursOfTheComputerCrew()
    {
        int days = 40 * 60 / MinutesADay;
        var (e, c) = Play(Seed, days);
        long start = World(Seed).Coins();
        Assert.AreEqual(start, e.Coins(c.Hoards));
        Assert.Greater(c.earnedAsks, 0);
        Assert.Greater(e.lying.Count, 0);
        int trips = 0;
        foreach (var t in e.traders) trips += t.trips;
        Assert.Greater(trips, 0);
        TestContext.Out?.WriteLine($"{days} game days ({days * MinutesADay / 60} hours): {start} coins at the start and {e.Coins(c.Hoards)} at the end; the crew earned {c.earnedAsks} by asks ({c.shortPaid} short) and {c.earnedTrade} by trade, the canoe on day {c.canoeDay} ({c.canoeDay * MinutesADay / 60.0:0.0} h), the ship on day {c.shipDay} ({c.shipDay * MinutesADay / 60.0:0.0} h); trade ships {trips} trips");
    }

    [Test]
    public void TheSameSeedPlaysTheSame()
    {
        var a = Play(Seed, 60);
        var b = Play(Seed, 60);
        Assert.AreEqual(Fingerprint(a.e, a.c), Fingerprint(b.e, b.c));
        var other = Play(Seed + 1, 60);
        Assert.AreNotEqual(Fingerprint(a.e, a.c), Fingerprint(other.e, other.c));
    }

    [Test]
    public void BuyingAVillagesWholeStockCostsMoreForTheLastThanTheFirst()
    {
        var e = World(Seed);
        var home = e.At(Home);
        var crew = new Hoard(HoardKind.Strongbox) { coins = 100000 };
        foreach (var good in new[] { "coconut", "flax", "salted fish" })
        {
            int stock = home.Stock(good), expected = e.CostOf(Home, good, stock);
            var paid = new List<int>();
            while (home.Stock(good) > 0)
            {
                int before = crew.coins;
                Assert.AreEqual(1, e.Buy(crew, Home, good, 1));
                paid.Add(before - crew.coins);
            }
            for (int k = 1; k < paid.Count; k++) Assert.GreaterOrEqual(paid[k], paid[k - 1], good);
            Assert.Greater(paid[paid.Count - 1], paid[0], good);
            int sum = 0;
            foreach (var x in paid) sum += x;
            Assert.AreEqual(expected, sum, good);
            TestContext.Out?.WriteLine($"{stock} {good}: the first {paid[0]}, the last {paid[paid.Count - 1]}, the whole stock {expected}");
        }
    }

    [Test]
    public void APriceIsBetweenAQuarterAndFourTimesItsWorth()
    {
        var s = new Settlement(9, SettlementKind.Village, 40, new[] { "timber", "pearl" }, new[] { "tuna" });
        foreach (var good in new[] { "timber", "pearl", "tuna", "salt" })
        {
            int worth = Goods.Value(good);
            Assert.AreEqual(System.Math.Round(worth * 4.0), Market.PriceAt(s, good, 0), good);
            Assert.AreEqual(System.Math.Max(1, System.Math.Round(worth / 4.0, System.MidpointRounding.AwayFromZero)), Market.PriceAt(s, good, 100000), good);
            for (int stock = 1; stock < 400; stock++) Assert.LessOrEqual(Market.PriceAt(s, good, stock), Market.PriceAt(s, good, stock - 1), good);
        }
        int atAWeek = Market.PriceAt(s, "tuna", 40 * 7);
        Assert.AreEqual(Goods.Value("tuna"), atAWeek);
        Assert.Greater(Market.PriceAt(s, "tuna", 40 * 7 / 2), Goods.Value("tuna") * 2.5);
    }

    [Test]
    public void SellingBackWhatWasJustBoughtLoses()
    {
        var e = World(Seed);
        var crew = new Hoard(HoardKind.Strongbox) { coins = 1000 };
        foreach (var good in new[] { "coconut", "flax", "parrotfish", "salted fish", "timber" })
        {
            int before = crew.coins;
            Assert.AreEqual(5, e.Buy(crew, Home, good, 5));
            e.Sell(crew, Home, good, 5);
            if (good == "salted fish" || good == "timber") Assert.Less(crew.coins, before, good);
            else Assert.LessOrEqual(crew.coins, before, good);
        }
    }

    [Test]
    public void ABrokeVillagePaysWhatItCanAndTheAskIsPaid()
    {
        var e = World(Seed);
        var home = e.At(Home);
        var pile = new Hoard(HoardKind.Chest);
        home.chest.MoveCoins(pile, home.chest.coins - 12);
        var j = new Journal();
        var ask = new Ask { id = "a", giver = Home };
        ask.steps.Add(new AskStep { kind = DeedKind.Gave, what = "flax", where = Home, need = 1 });
        ask.reward.coins = 45;
        j.Take(ask, 0);
        j.Record(new Deed(DeedKind.Gave, "flax", Home, 1, 1));
        var box = new Hoard(HoardKind.Strongbox);
        Assert.AreEqual(-1, e.Claim(j, ask, Rik, box));
        Assert.AreEqual(12, e.Claim(j, ask, Home, box));
        Assert.AreEqual(12, box.coins);
        Assert.AreEqual(0, home.chest.coins);
        Assert.AreEqual(AskState.Paid, ask.state);
        Assert.AreEqual(-1, e.Claim(j, ask, Home, box));
    }

    [Test]
    public void AHirelingsWagesGoIntoThePortsChest()
    {
        var e = World(Seed);
        var crew = new Crewing();
        var box = new Hoard(HoardKind.Strongbox) { coins = 100 };
        var h = Crewing.ForHire(Seed, Rik, 0, 0);
        crew.Hire(h, 0);
        int chest = e.At(Rik).chest.coins;
        crew.PayDay(box, Stall.Day * 2, e.At(Rik).chest);
        Assert.AreEqual(100 - 2 * h.wage, box.coins);
        Assert.AreEqual(chest + 2 * h.wage, e.At(Rik).chest.coins);
    }

    [Test]
    public void TradeShipsBuyCheapSellDearAndSpendTheirProfitInPort()
    {
        var e = World(Seed);
        long start = e.Coins();
        for (int d = 0; d < 30; d++)
        {
            e.Day();
            Assert.AreEqual(start, e.Coins());
            foreach (var t in e.traders) Assert.LessOrEqual(t.strongbox.coins, Trader.Float);
        }
        int units = 0;
        foreach (var t in e.traders) units += t.units;
        Assert.Greater(units, 0);
    }

    [Test]
    public void JobsAddUpToThePeopleAndWeaversMakeSailcloth()
    {
        for (int n = 1; n < 2000; n += 7)
        {
            int sum = 0;
            foreach (var j in Settlement.JobsOf(n)) sum += j;
            Assert.AreEqual(n, sum, $"{n} people");
        }
        var s = new Settlement(7, SettlementKind.Village, 40, new[] { "flax" }, new[] { "cod" });
        var e = new Economy(Seed);
        e.Add(s);
        int sailcloth = s.Stock("sailcloth");
        e.Day();
        Assert.AreEqual(sailcloth + s.Of(Job.Weaver) - (s.people * Market.UsesMilli("sailcloth") + Market.Milli - 1) / Market.Milli, s.Stock("sailcloth"));
        Assert.Greater(s.Of(Job.Weaver), 0);
        var hermit = Settlement.Make(Seed, 8, SettlementKind.Hermit, new[] { "coconut" }, new string[0]);
        Assert.AreEqual(1, hermit.people);
    }

    static string Table(List<(int day, string snapshot)> rows, Economy e, List<Dictionary<string, (int stock, int price, int coins)>> snaps)
    {
        var sb = new StringBuilder();
        foreach (var s in e.settlements.Values)
        {
            var name = new[] { "home (village)", "Rik (city)", "the downs (city)", "the cove (small village)", "the harbour (city)" }[s.place];
            sb.AppendLine($"{name}, {s.people} people (fishers {s.Of(Job.Fisher)}, growers {s.Of(Job.Grower)}, gatherers {s.Of(Job.Gatherer)}, weavers {s.Of(Job.Weaver)}), hungry {s.hungryDays} days");
            var goods = new SortedSet<string>(System.StringComparer.Ordinal);
            foreach (var snap in snaps)
                foreach (var k in snap.Keys)
                    if (k.StartsWith(s.place + ":")) goods.Add(k.Substring(k.IndexOf(':') + 1));
            sb.Append("  ").Append("day".PadRight(14));
            foreach (var r in rows) sb.Append(r.day.ToString().PadLeft(9));
            sb.AppendLine();
            sb.Append("  ").Append("chest".PadRight(14));
            foreach (var snap in snaps) sb.Append((snap.TryGetValue(s.place + ":", out var v) ? v.coins.ToString() : "").PadLeft(9));
            sb.AppendLine();
            foreach (var g in goods)
            {
                if (g == "") continue;
                sb.Append("  ").Append(g.PadRight(14));
                foreach (var snap in snaps) sb.Append((snap.TryGetValue(s.place + ":" + g, out var v) ? $"{v.stock}@{v.price}" : "-").PadLeft(9));
                sb.AppendLine();
            }
        }
        return sb.ToString();
    }

    static Dictionary<string, (int, int, int)> Snap(Economy e)
    {
        var d = new Dictionary<string, (int, int, int)>();
        foreach (var s in e.settlements.Values)
        {
            d[s.place + ":"] = (0, 0, s.chest.coins);
            foreach (var g in s.chest.goods) d[s.place + ":" + g.Key] = (g.Value, Market.Price(s, g.Key), 0);
        }
        return d;
    }

    static string Breaks(int place, Economy e, Dictionary<string, int> firstEmpty, Dictionary<string, int> firstAtCap)
    {
        var s = e.At(place);
        var parts = new List<string>();
        var empties = new List<KeyValuePair<string, int>>(firstEmpty);
        empties.Sort((a, b) => a.Value != b.Value ? a.Value.CompareTo(b.Value) : string.CompareOrdinal(a.Key, b.Key));
        foreach (var kv in empties) parts.Add($"{kv.Key} ran out on day {kv.Value}");
        var caps = new List<KeyValuePair<string, int>>(firstAtCap);
        caps.Sort((a, b) => a.Value != b.Value ? a.Value.CompareTo(b.Value) : string.CompareOrdinal(a.Key, b.Key));
        foreach (var kv in caps) parts.Add($"{kv.Key} at four times its worth from day {kv.Value}");
        parts.Add(s.hungryDays > 0 ? $"hungry {s.hungryDays} days, the last day {s.lastHungryDay}" : "never hungry");
        return string.Join("; ", parts);
    }

    static (Dictionary<string, int> empty, Dictionary<string, int> cap) Watch(int place, int cutOff, int days, out Economy end, out Crew crew)
    {
        var empty = new Dictionary<string, int>();
        var cap = new Dictionary<string, int>();
        var (e, c) = Play(Seed, days, cutOff, (e, c) =>
        {
            var s = e.At(place);
            foreach (var g in s.chest.goods)
                if (!cap.ContainsKey(g.Key) && Market.Price(s, g.Key) >= Goods.Value(g.Key) * 4 && Goods.Value(g.Key) > 0) cap[g.Key] = e.day;
            foreach (var g in new[] { "timber", "resin", "salt", "sailcloth", "flax" })
                if (!empty.ContainsKey(g) && s.Stock(g) == 0 && e.day > 0) empty[g] = e.day;
        });
        end = e;
        crew = c;
        return (empty, cap);
    }

    [Test]
    public void AHundredDaysOfFiveSettlementsKeepEveryCoin()
    {
        var rows = new List<(int, string)>();
        var snaps = new List<Dictionary<string, (int stock, int price, int coins)>>();
        long start = 0;
        var (e, c) = Play(Seed, 100, -1, (e, c) =>
        {
            if (e.day == 0) start = e.Coins(c.Hoards);
            if (e.day % 10 != 0) return;
            rows.Add((e.day, ""));
            var snap = new Dictionary<string, (int stock, int price, int coins)>();
            foreach (var kv in Snap(e)) snap[kv.Key] = kv.Value;
            snaps.Add(snap);
        });
        long end = e.Coins(c.Hoards);
        Assert.AreEqual(start, end);
        var sb = new StringBuilder();
        sb.AppendLine($"A hundred game days of five settlements (seed {Seed}; stock@price in bronze, each tenth day):");
        sb.Append(Table(rows, e, snaps));
        long chests = 0;
        foreach (var s in e.settlements.Values) chests += s.chest.coins;
        long ships = 0;
        foreach (var t in e.traders) ships += t.strongbox.coins;
        long lying = 0;
        foreach (var h in e.lying) lying += h.coins;
        sb.AppendLine($"All the coins: {start} at the start, {end} at the end (chests {chests}, trade ships {ships}, the crew's strongbox {c.strongbox.coins} and purse {c.purse.coins}, lying where they fell {lying}).");
        sb.AppendLine($"The crew: {c.earnedAsks} by asks ({c.shortPaid} the givers could not pay) and {c.earnedTrade} by trade, the canoe paid for on day {c.canoeDay}, the ship on day {c.shipDay}.");
        foreach (var place in new[] { Home, Rik })
        {
            var open = Watch(place, -1, 100, out var e1, out _);
            var shut = Watch(place, place, 100, out var e2, out _);
            sb.AppendLine($"{(place == Home ? "Home" : "Rik")} open: {Breaks(place, e1, open.empty, open.cap)}; chest {e1.At(place).chest.coins}.");
            sb.AppendLine($"{(place == Home ? "Home" : "Rik")} cut off (no crew, no trade ships): {Breaks(place, e2, shut.empty, shut.cap)}; chest {e2.At(place).chest.coins}.");
        }
        TestContext.Out?.WriteLine(sb.ToString());
    }

    [Test]
    public void ACutOffSettlementKeepsItsCoinsAndRunsOutOfWhatItCannotMake()
    {
        var shut = Watch(Rik, Rik, 100, out var e, out _);
        var s = e.At(Rik);
        Assert.AreEqual(Settlement.CoinsEach * s.people, s.chest.coins);
        Assert.IsTrue(shut.empty.ContainsKey("timber"));
        Assert.AreEqual(0, s.hungryDays);
    }
}
