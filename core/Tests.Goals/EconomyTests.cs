// The closed economy (K22) and its holding steady (K28: a chest's reserve, asks within means, upkeep, orders, the ledger; a hundred and three hundred days against the targets, and each rule taken out alone): every coin is counted at every step of a computer crew's 40 hours; the same seed plays the same; buying a village out costs more for the last than the first; a broke village pays what it can; selling back loses; trade ships spend their profit in port; a hundred days of five settlements, and one cut off; and (K27) a crew that spends on provisions, repairs, wages, the village's works and a second ship, each paid into a settlement's chest, with the hundred days before and after.
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;

public class EconomyTests
{
    public const int CrewShareFloor = 9, OneSeedsShareFloor = 5, SeedsJudged = 9, CrewShareMost = 33, ShortPaidBeforeK27 = 18555, SecondShipDay = 89;
    const int Seed = 1, Home = 0, Rik = 1, Downs = 2, Cove = 3, Harbour = 4, Near = 5, MinutesADay = 20, HoldMost = 20, CanoeCoins = 30, ShipCoins = 500;
    const int Yard = Downs, Players = 2, HandsACanoe = 1, HandsAShip = 4, StoresDays = 4, FloatCoins = 60, FloatAHand = 20, KitDearest = 4, CatchADay = 2, LineEvery = 4, HoleEvery = 9, SailEvery = 15, MastEvery = 30, PoorDivides = 10;

    static readonly (int place, SettlementKind kind, string[] goods, string[] fish, float x, float z)[] Five =
    {
        (Home, SettlementKind.Village, new[] { "flax", "coconut", "salted fish" }, new[] { "parrotfish", "reef snapper" }, 0f, 0f),
        (Rik, SettlementKind.City, new[] { "coconut", "resin", "salt" }, new[] { "tuna" }, 22f, 0f),
        (Downs, SettlementKind.City, new[] { "grain", "flax", "wool", "cheese" }, new[] { "cod" }, 40f, 25f),
        (Cove, SettlementKind.SmallVillage, new[] { "timber", "resin", "honey" }, new[] { "reef snapper" }, 8f, 12f),
        (Harbour, SettlementKind.City, new[] { "timber", "pearl", "seal oil" }, new[] { "herring", "cod" }, -30f, 20f),
    };

    static readonly (int place, SettlementKind kind, string[] goods, string[] fish, float x, float z)[] Six =
        Five.Append((Near, SettlementKind.SmallVillage, Settlement.NearVillageGoods, Settlement.NearVillageFish, -3.1f, 6.7f)).ToArray();

    enum NearVillage { No, Stands, Called }

    static NearVillage near = NearVillage.No;

    static (int place, SettlementKind kind, string[] goods, string[] fish, float x, float z)[] Places => near == NearVillage.No ? Five : Six;

    static readonly int[] RouteOfFive = { Home, Cove, Rik, Downs, Harbour }, RouteOfSix = { Home, Near, Cove, Rik, Downs, Harbour };

    static int[] Route => near == NearVillage.Called ? RouteOfSix : RouteOfFive;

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

    static readonly AskTerms CityToCity = new() { boat = AskBoat.Ship };

    static Economy World(int seed)
    {
        var e = new Economy(seed);
        foreach (var p in Places) e.Add(p.place == Home ? Settlement.Home(seed, p.place, p.goods, p.fish) : p.place == Near ? Settlement.Near(seed, p.place) : Settlement.Make(seed, p.place, p.kind, p.goods, p.fish));
        e.At(Home).works = new VillageWorks(Home, Downs);
        if (rules == Rules.K22) e.weaversLeaveDays = 0;
        if (rules < Rules.K28)
        {
            e.reserveMilli = 0;
            e.askShareMilli = 0;
            e.richMilli = 0;
            e.At(Home).works.upkeepMilli = 0;
        }
        if (without == "all but the reserve and asks within means")
        {
            e.richMilli = 0;
            e.At(Home).works.upkeepMilli = 0;
        }
        if (without == "a chest's reserve") e.reserveMilli = 0;
        if (without == "asks within means") e.askShareMilli = 0;
        if (without == "orders") e.richMilli = 0;
        if (without == "upkeep of the works") e.At(Home).works.upkeepMilli = 0;
        e.Lane(Rik, Downs);
        e.Lane(Rik, Harbour);
        e.Lane(Downs, Harbour);
        return e;
    }

    sealed class Crew
    {
        public readonly Hoard purse = new(HoardKind.Purse), strongbox = new(HoardKind.Strongbox), kit = new(HoardKind.Strongbox), spares = new(HoardKind.Strongbox);
        public readonly Journal journal = new();
        public readonly Crewing hands = new();
        public readonly Provisions provisions = new();
        public readonly List<Harm> harm = new();
        public readonly Shipyard yard = new(Yard);
        public readonly SortedDictionary<string, int> spent = new(System.StringComparer.Ordinal);
        public readonly List<string> bought = new();
        public readonly List<Wear> wear = new();
        public readonly Dictionary<string, int> owed = new();
        public readonly bool spends;
        public int earnedInKind, unbacked, worth, owedClaimed, shipOrderDay = -1;
        public int at = Home, stop, canoeDay = -1, shipDay = -1, secondDay = -1, canoeAffordDay = -1, shipAffordDay = -1, earnedAsks, earnedTrade, shortPaid, hired, walkedOff, slot;
        readonly Sea sea = new();

        public Crew(bool spends = false) => this.spends = spends;

        public Hoard[] Hoards => new[] { purse, strongbox, kit, spares, provisions.stores };

        public int Mouths => Players + hands.hands.Count;

        public int Size => shipDay >= 0 ? Shipyard.ShipSize : canoeDay >= 0 ? Shipyard.CanoeSize : Shipyard.RaftSize;

        public int Float => FloatCoins + FloatAHand * hands.hands.Count;

        int HandsWanted => secondDay >= 0 ? HandsAShip * 2 : shipDay >= 0 ? HandsAShip : canoeDay >= 0 ? HandsACanoe : 0;

        void Spent(string kind, int coins)
        {
            if (coins > 0) spent[kind] = (spent.TryGetValue(kind, out var n) ? n : 0) + coins;
        }

        public void Visit(Economy e, System.Action check)
        {
            if (spends)
            {
                Spending(e, check);
                return;
            }
            double now = e.day * (double)Stall.Day;
            foreach (var ask in journal.asks)
            {
                if (ask.giver != at || ask.state != AskState.Taken) continue;
                foreach (var s in ask.steps) journal.Record(new Deed(s.kind, s.what == AskStep.AnyThing ? "x" : s.what, s.where, s.need, ask.offered + 1));
                if (ask.state != AskState.Done) continue;
                int paid = e.Claim(journal, ask, ask.PaysAt, strongbox);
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
            var board = AskBoard.For(e.worldSeed, at, e.day, sea, AskBoard.Slots, null, CityToCity);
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

        void Spending(Economy e, System.Action check)
        {
            double now = e.day * (double)Stall.Day;
            foreach (var ask in journal.asks)
            {
                if (ask.giver != at || ask.state != AskState.Taken) continue;
                foreach (var s in ask.steps) journal.Record(new Deed(s.kind, s.what == AskStep.AnyThing ? "x" : s.what, s.where, s.need, ask.offered + 1));
                if (ask.state != AskState.Done) continue;
                var had = new List<int>();
                foreach (var g in ask.reward.goods) had.Add(strongbox.Has(g.Key));
                int paid = e.Claim(journal, ask, ask.PaysAt, strongbox);
                int kind = 0;
                for (int k = 0; k < ask.reward.goods.Count; k++) kind += (strongbox.Has(ask.reward.goods[k].Key) - had[k]) * Goods.Value(ask.reward.goods[k].Key);
                earnedAsks += paid;
                earnedInKind += kind;
                int due = owed.TryGetValue(ask.id, out var o) ? o : ask.reward.coins;
                owedClaimed += due;
                shortPaid += due - paid - kind;
                check();
            }
            e.ledger.why = "upkeep";
            foreach (var w in wear) Spent("upkeep", System.Math.Max(0, w.Mend(e, strongbox, at)));
            if (at == Home) Spent("upkeep", e.At(Home).works.KeepUp(strongbox, e.At(Home)));
            check();
            Spent("wages", e.PayWages(hands, strongbox, at, now).paid);
            walkedOff += provisions.LeaveIfHungry(hands).Count;
            check();
            e.ledger.why = "the crew sells its cargo";
            foreach (var g in new List<string>(strongbox.goods.Keys)) earnedTrade += e.Sell(strongbox, at, g, strongbox.Has(g));
            check();
            e.ledger.why = "repairs";
            for (int k = harm.Count - 1; k >= 0; k--)
            {
                int paid = Shipyard.Mend(e, strongbox, spares, at, harm[k], Size);
                if (paid < 0)
                {
                    BuyInto(e, spares, Shipyard.GoodsFor(harm[k], Size), "repairs", 0);
                    continue;
                }
                Spent("repairs", paid);
                harm.RemoveAt(k);
            }
            check();
            e.ledger.why = "provisions";
            Spent("provisions", provisions.Stock(e, strongbox, at, Mouths, StoresDays));
            check();
            int next = Route[(stop + 1) % Route.Length];
            if (!e.IsCutOff(next)) BuyFor(e, next);
            check();
            var board = AskBoard.For(e.worldSeed, at, e.day, sea, AskBoard.Slots, null, CityToCity);
            if (board.Count > 0)
            {
                var ask = board[0];
                worth += ask.reward.coins;
                unbacked += e.Offer(ask);
                int offered = ask.reward.coins;
                foreach (var g in ask.reward.goods) offered += g.Value * Goods.Value(g.Key);
                owed[ask.id] = offered;
                journal.Take(ask, now);
            }
            for (int n = 0; n < HandsAShip * 2 && hands.hands.Count < HandsWanted; n++)
            {
                hands.Hire(Crewing.ForHire(e.worldSeed, at, e.day, slot++ % 16), now);
                hired++;
            }
            if (strongbox.coins > 50) strongbox.MoveCoins(purse, 10);
            if (e.day == 33) e.Lies(purse.WashedUp());
            check();
            Goal(e, now);
            check();
            Sail(e);
            check();
            do
            {
                stop = (stop + 1) % Route.Length;
                at = Route[stop];
            } while (e.IsCutOff(at));
        }

        void Goal(Economy e, double now)
        {
            var home = e.At(Home);
            if (canoeDay < 0)
            {
                if (canoeAffordDay < 0 && strongbox.coins >= Shipyard.CoinsFor(Build.Canoe)) canoeAffordDay = e.day;
                if (at != Home) BuyKit(e, Shipyard.GoodsFor(Build.Canoe), "boats");
                else BuildCanoe(e);
                return;
            }
            if (shipDay < 0)
            {
                if (shipAffordDay < 0 && strongbox.coins >= Shipyard.CoinsFor(Build.Ship)) shipAffordDay = e.day;
                if (at != Yard) { if (yard.state != ShipOrderState.Building) BuyKit(e, Shipyard.GoodsFor(Build.Ship), "boats"); }
                else OrderShip(e, now, d => shipDay = d);
                return;
            }
            int k = home.works.Next;
            if (k >= 0)
            {
                var plan = VillageWorks.Ladder[k];
                if (at != Home)
                {
                    var want = new List<(string, int)>();
                    foreach (var g in plan.goods) want.Add((g.good, home.works.GoodsWanted(k, g.good)));
                    BuyKit(e, want.ToArray(), "works");
                    return;
                }
                foreach (var g in plan.goods) home.works.GiveIn(kit, g.good, kit.Has(g.good));
                e.ledger.why = "works";
                Spent("works", home.works.PayIn(strongbox, home, strongbox.coins - Float));
                var raised = home.works.Raise(e, home);
                if (raised != null) bought.Add($"{raised} day {e.day}");
                return;
            }
            if (secondDay >= 0) return;
            if (at != Yard) { if (yard.state != ShipOrderState.Building) BuyKit(e, Shipyard.GoodsFor(Build.SecondShip), "boats"); }
            else OrderShip(e, now, d => secondDay = d);
        }

        void BuildCanoe(Economy e)
        {
            e.ledger.why = "boats";
            int cost = Shipyard.CostOfCanoe(e, kit, at);
            if (cost < 0 || strongbox.coins - cost < Float) return;
            int paid = Shipyard.BuildCanoe(e, strongbox, kit, at);
            if (paid < 0) return;
            Spent("boats", paid);
            canoeDay = e.day;
            if (rules == Rules.K28 && without != "wear" && without != "all but the reserve and asks within means") wear.Add(new Wear(Shipyard.CanoeSize));
            bought.Add($"{Build.Canoe} day {e.day}");
        }

        void OrderShip(Economy e, double now, System.Action<int> launched)
        {
            if (yard.Launch(at, now))
            {
                launched(e.day);
                if (rules == Rules.K28 && without != "wear" && without != "all but the reserve and asks within means") wear.Add(new Wear(Shipyard.ShipSize));
                bought.Add($"ship {yard.launched} launched day {e.day}");
                return;
            }
            if (yard.state == ShipOrderState.Building) return;
            e.ledger.why = "boats";
            int cost = yard.CostOf(e, at, journal, kit);
            if (cost < 0 || strongbox.coins - cost < Float) return;
            int paid = yard.Order(e, at, journal, strongbox, kit, now);
            if (paid < 0) return;
            Spent("boats", paid);
            if (shipOrderDay < 0) shipOrderDay = e.day;
            bought.Add($"ship {yard.launched + 1} ordered day {e.day}");
        }

        void BuyKit(Economy e, (string good, int count)[] goods, string kind) => BuyInto(e, kit, goods, kind, Float);

        void BuyInto(Economy e, Hoard into, (string good, int count)[] goods, string kind, int keep)
        {
            var here = e.At(at);
            e.ledger.why = kind;
            foreach (var g in goods)
                for (int n = 0; n < g.count && into.Has(g.good) < g.count; n++)
                {
                    int price = Market.AsksFor(here, g.good);
                    if (price <= 0 || price > Goods.Value(g.good) * KitDearest || strongbox.coins - price < keep) break;
                    int before = strongbox.coins;
                    if (e.Buy(strongbox, into, at, g.good, 1) == 0) break;
                    Spent(kind, before - strongbox.coins);
                }
        }

        void Sail(Economy e)
        {
            foreach (var w in wear)
                if (w.Day()) harm.Add(Harm.Holed);
            if (e.day % LineEvery == 0) harm.Add(Harm.PartedLine);
            if (e.day % HoleEvery == 0) harm.Add(Harm.Holed);
            if (e.day % SailEvery == 0) harm.Add(Harm.BurntSail);
            if (e.day % MastEvery == 0) harm.Add(Harm.BrokenMast);
            int fishers = hands.Can(Knack.Fishes);
            var fish = e.At(at).fish;
            if (fishers > 0 && fish.Length > 0) provisions.Stow(fish[0], fishers * CatchADay);
            provisions.Eat(Mouths);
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
            e.ledger.why = "the crew buys cargo";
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

    static (Economy e, Crew c) Play(int seed, int days, int cutOff = -1, System.Action<Economy, Crew> eachDay = null, bool spends = false)
    {
        var e = World(seed);
        var c = new Crew(spends);
        foreach (var h in c.Hoards) e.ledger.Name(h, "the crew");
        foreach (var p in Places) e.ledger.Name(e.At(p.place).chest, Names[p.place]);
        foreach (var t in e.traders) e.ledger.Name(t.strongbox, $"ship {Names[t.a]}-{Names[t.b]}");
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
        var s = new Settlement(9, SettlementKind.Village, 10, new[] { "timber", "pearl" }, new[] { "tuna" });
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
    public void AHundredPearlsSoldFromCityToCityMintNoCoinAndTheLastIsCheaperThanTheFirst()
    {
        var e = World(Seed);
        var crew = new Hoard(HoardKind.Strongbox);
        crew.Add("pearl", 100);
        long coins = e.Coins(crew);
        var prices = new List<int>();
        foreach (int place in new[] { Rik, Downs, Harbour })
        {
            var buyer = e.At(place);
            int chest = buyer.chest.coins, had = buyer.Stock("pearl"), paid = 0, sold = 0, last = int.MaxValue;
            while (crew.Has("pearl") > 0)
            {
                int asked = Market.Pays(buyer, "pearl"), got = e.Sell(crew, place, "pearl", 1);
                Assert.AreEqual(coins, e.Coins(crew), $"the world's coins after pearl {prices.Count + 1}");
                if (got == 0)
                {
                    Assert.Less(e.Spare(buyer), asked, "it buys until its chest has no more to spare");
                    break;
                }
                Assert.AreEqual(asked, got);
                Assert.LessOrEqual(got, last, "each pearl brings no more than the one before it");
                last = got;
                paid += got;
                sold++;
                prices.Add(got);
            }
            Assert.AreEqual(chest - paid, buyer.chest.coins);
            Assert.AreEqual(had + sold, buyer.Stock("pearl"));
            TestContext.Out?.WriteLine($"{sold} sold at {place}, {paid} coins out of a chest of {chest}");
        }
        Assert.AreEqual(100, prices.Count, "all sold");
        Assert.AreEqual(prices.Sum(), crew.coins);
        Assert.Less(prices[99], prices[0]);
        TestContext.Out?.WriteLine($"the first {prices[0]}, the last {prices[99]}");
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
        var s = new Settlement(7, SettlementKind.Village, 10, new[] { "flax" }, new[] { "cod" });
        var e = new Economy(Seed);
        e.Add(s);
        int sailcloth = s.Stock("sailcloth");
        e.Day();
        Assert.AreEqual(sailcloth + s.Of(Job.Weaver) - (s.Counted * Market.UsesMilli("sailcloth") + Market.Milli - 1) / Market.Milli, s.Stock("sailcloth"));
        Assert.Greater(s.Of(Job.Weaver), 0);
        var hermit = Settlement.Make(Seed, 8, SettlementKind.Hermit, new[] { "coconut" }, new string[0]);
        Assert.AreEqual(1, hermit.people);
    }

    [Test]
    public void TheHomeVillageHoldsItsPlansPeopleAndIsCountedAsBefore()
    {
        var goods = new[] { "flax", "coconut", "salted fish" };
        var fish = new[] { "parrotfish", "reef snapper" };
        for (int seed = 1; seed <= 5; seed++)
        {
            var before = Settlement.Make(seed, Home, SettlementKind.Village, goods, fish);
            var home = Settlement.Home(seed, Home, goods, fish);
            Assert.AreEqual(Settlement.HomeVillagePeople, home.people);
            Assert.AreEqual(before.Counted, home.Counted);
            Assert.AreEqual(before.StartCoins, home.StartCoins);
            CollectionAssert.AreEqual(before.jobs, home.jobs);
        }
    }

    static string Table(List<(int day, string snapshot)> rows, Economy e, List<Dictionary<string, (int stock, int price, int coins)>> snaps)
    {
        var sb = new StringBuilder();
        foreach (var s in e.settlements.Values)
        {
            var name = new[] { "home (village)", "Rik (city)", "the downs (city)", "the cove (small village)", "the harbour (city)" }[s.place];
            sb.AppendLine($"{name}, {s.people} people{(s.CountsFor > 1 ? $", counted for {s.Counted}" : "")} (fishers {s.Of(Job.Fisher)}, growers {s.Of(Job.Grower)}, gatherers {s.Of(Job.Gatherer)}, weavers {s.Of(Job.Weaver)}), hungry {s.hungryDays} days");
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
        Assert.AreEqual(s.StartCoins, s.chest.coins);
        Assert.IsTrue(shut.empty.ContainsKey("timber"));
        Assert.AreEqual(0, s.hungryDays);
    }

    enum Rules
    {
        K22,
        K27,
        K28,
    }

    static Rules rules = Rules.K28;

    static string without;

    static T WithRules<T>(Rules r, System.Func<T> run)
    {
        var kept = Market.Wants;
        var was = rules;
        Market.Wants = Market.UsesWith(r == Rules.K22 ? Market.TimberUsedBeforeK27Milli : Market.TimberUsedMilli);
        rules = r;
        try
        {
            return run();
        }
        finally
        {
            Market.Wants = kept;
            rules = was;
        }
    }

    sealed class Run
    {
        public readonly List<int> days = new();
        public readonly List<long> crew = new(), all = new(), crewDaily = new();
        public readonly List<int[]> chests = new(), timber = new(), flax = new();
        public readonly int[] longestPoor = new int[Places.Length], poorNow = new int[Places.Length], richest = new int[Places.Length];
        public Economy e;
        public Crew c;
    }

    static Run Hundred(bool spends, Rules r, int days = 100, int seed = Seed) => WithRules(r, () =>
    {
        var run = new Run();
        var (e, c) = Play(seed, days, -1, (e, c) =>
        {
            if (days > 100 && e.day == days - 100) e.ledger.Clear();
            long held = 0;
            foreach (var h in c.Hoards) held += h.coins;
            run.crewDaily.Add(held);
            foreach (var s in e.settlements.Values)
            {
                bool poor = s.chest.coins * PoorDivides < s.StartCoins;
                run.poorNow[s.place] = poor ? run.poorNow[s.place] + 1 : 0;
                run.longestPoor[s.place] = System.Math.Max(run.longestPoor[s.place], run.poorNow[s.place]);
                run.richest[s.place] = System.Math.Max(run.richest[s.place], s.chest.coins);
            }
            if (e.day % 10 != 0) return;
            run.days.Add(e.day);
            run.crew.Add(held);
            run.all.Add(e.Coins(c.Hoards));
            var ch = new int[Places.Length];
            var tb = new int[Places.Length];
            var fx = new int[Places.Length];
            foreach (var s in e.settlements.Values)
            {
                ch[s.place] = s.chest.coins;
                tb[s.place] = s.Stock("timber");
                fx[s.place] = s.Stock("flax");
            }
            run.chests.Add(ch);
            run.timber.Add(tb);
            run.flax.Add(fx);
        }, spends);
        run.e = e;
        run.c = c;
        return run;
    });

    static readonly string[] Names = { "home", "Rik", "the downs", "the cove", "the harbour", "the near village" };

    static string Row(string name, IEnumerable<string> cells)
    {
        var sb = new StringBuilder("  " + name.PadRight(22));
        foreach (var x in cells) sb.Append(x.PadLeft(7));
        return sb.ToString();
    }

    static IEnumerable<string> Each<T>(List<T> list, System.Func<T, string> say)
    {
        foreach (var x in list) yield return say(x);
    }

    static string FlowTable(Economy e)
    {
        foreach (var t in e.traders) e.ledger.Name(t.strongbox, $"ship {Names[t.a]}-{Names[t.b]}");
        var sb = new StringBuilder();
        var net = new SortedDictionary<string, long>(System.StringComparer.Ordinal);
        foreach (var f in e.ledger.Flows())
        {
            if (f.from == f.to) continue;
            sb.AppendLine($"  {f.from,-22} -> {f.to,-22} {f.why,-32} {f.coins,8}");
            net[f.from] = (net.TryGetValue(f.from, out var a) ? a : 0) - f.coins;
            net[f.to] = (net.TryGetValue(f.to, out var b) ? b : 0) + f.coins;
        }
        sb.AppendLine("  each one's net: " + string.Join(", ", Each(new List<KeyValuePair<string, long>>(net), kv => $"{kv.Key} {kv.Value:+0;-0;0}")));
        return sb.ToString();
    }

    static string Hours(int day) => day < 0 ? "not bought" : $"day {day} ({day * MinutesADay / 60.0:0.0} h)";

    [Test]
    public void TheCrewSpendsAndTheWorldKeepsItsCoins()
    {
        var before = Hundred(false, Rules.K22);
        var timberOnly = Hundred(false, Rules.K27);
        var after = Hundred(true, Rules.K27);
        foreach (var r in new[] { before, timberOnly, after })
            foreach (var n in r.all) Assert.AreEqual(r.all[0], n);
        Assert.AreEqual(ShortPaidBeforeK27, before.c.shortPaid);
        Assert.Less(after.c.shortPaid, timberOnly.c.shortPaid, "the crew that spends leaves the givers more to pay with than the same world's crew that does not");
        Assert.Less(after.crew[after.crew.Count - 1], before.crew[before.crew.Count - 1]);
        Assert.GreaterOrEqual(after.c.canoeDay, 0);
        Assert.GreaterOrEqual(after.c.shipDay, 0);
        foreach (var kind in new[] { "provisions", "repairs", "wages", "works", "boats" }) Assert.IsTrue(after.c.spent.ContainsKey(kind), kind);
        var sb = new StringBuilder();
        sb.AppendLine($"A hundred game days, seed {Seed}, {before.all[0]} coins in the world. Before: K22's crew and rules (timber used {Market.TimberUsedBeforeK27Milli} milli a person a day, weavers weave all the flax). Mended only: K22's crew, timber {Market.TimberUsedMilli}, weavers leave {Economy.WeaversLeaveDays} days of flax. After: mended and the crew that spends.");
        sb.AppendLine(Row("day", Each(before.days, d => d.ToString())));
        sb.AppendLine("The crew's share of the world's coins, in hundredths:");
        sb.AppendLine(Row("before", Each(before.crew, x => (x * 100 / before.all[0]).ToString())));
        sb.AppendLine(Row("mended only", Each(timberOnly.crew, x => (x * 100 / before.all[0]).ToString())));
        sb.AppendLine(Row("after", Each(after.crew, x => (x * 100 / before.all[0]).ToString())));
        sb.AppendLine("Each settlement's chest:");
        foreach (var p in Places)
        {
            sb.AppendLine(Row(Names[p.place] + " before", Each(before.chests, x => x[p.place].ToString())));
            sb.AppendLine(Row(Names[p.place] + " after", Each(after.chests, x => x[p.place].ToString())));
        }
        sb.AppendLine("Timber in each settlement's stock:");
        foreach (var p in Places)
        {
            sb.AppendLine(Row(Names[p.place] + " before", Each(before.timber, x => x[p.place].ToString())));
            sb.AppendLine(Row(Names[p.place] + " mended", Each(timberOnly.timber, x => x[p.place].ToString())));
            sb.AppendLine(Row(Names[p.place] + " after", Each(after.timber, x => x[p.place].ToString())));
        }
        sb.AppendLine("Flax in each settlement's stock:");
        foreach (var p in Places)
        {
            sb.AppendLine(Row(Names[p.place] + " before", Each(before.flax, x => x[p.place].ToString())));
            sb.AppendLine(Row(Names[p.place] + " mended", Each(timberOnly.flax, x => x[p.place].ToString())));
            sb.AppendLine(Row(Names[p.place] + " after", Each(after.flax, x => x[p.place].ToString())));
        }
        foreach (var (name, r) in new[] { ("before", before), ("mended only", timberOnly), ("after", after) })
        {
            var c = r.c;
            sb.AppendLine($"{name}: by asks {c.earnedAsks}, owed but paid short {c.shortPaid}, by trade {c.earnedTrade}; the canoe {Hours(c.canoeDay)}, the ship {Hours(c.shipDay)}.");
        }
        sb.AppendLine("Who paid whom, for what, over the hundred days (after):");
        sb.Append(FlowTable(after.e));
        var a = after.c;
        int total = 0;
        foreach (var kv in a.spent) total += kv.Value;
        sb.AppendLine($"After, spent {total}: " + string.Join(", ", new List<string>(Each(new List<KeyValuePair<string, int>>(a.spent), kv => $"{kv.Key} {kv.Value}"))) + ".");
        sb.AppendLine($"After: could pay the canoe's coins {Hours(a.canoeAffordDay)}, the ship's {Hours(a.shipAffordDay)}; bought: {string.Join(", ", a.bought)}; the second ship {Hours(a.secondDay)}.");
        var w = after.e.At(Home).works;
        sb.AppendLine($"After: home's works: next {w.Next}" + (w.Next >= 0 ? $", coins in {w.coinsIn[w.Next]} of {VillageWorks.Ladder[w.Next].coins}, " + string.Join(", ", new List<string>(Each(new List<(string good, int count)>(VillageWorks.Ladder[w.Next].goods), g => $"{g.good} wanted {w.GoodsWanted(w.Next, g.good)}"))) : "") + $"; the crew's coins {after.crew[after.crew.Count - 1]}, harm waiting: {string.Join(", ", after.c.harm)}.");
        sb.AppendLine($"After: hands hired {a.hired}, walked off hungry {a.walkedOff}, days the crew went short {a.provisions.daysHungry} ({a.provisions.unitsShort} meals), harm left unmended {a.harm.Count}; home's people {after.e.At(Home).people}, trade ships {after.e.traders.Count}.");
        TestContext.Out?.WriteLine(sb.ToString());
    }

    [Test]
    public void TheCrewThatSpendsPlaysTheSameForTheSameSeed()
    {
        var a = Play(Seed, 60, spends: true);
        var b = Play(Seed, 60, spends: true);
        Assert.AreEqual(Fingerprint(a.e, a.c), Fingerprint(b.e, b.c));
        Assert.AreEqual(a.c.spent, b.c.spent);
    }

    [Test]
    public void ProvisionsAreEatenAndGoingShortWeakensButNeverKills()
    {
        var p = new Provisions();
        p.Stow("coconut", 4);
        p.Stow("parrotfish", 5);
        Assert.AreEqual(3, p.DaysLeft(3));
        Assert.IsFalse(p.Low(3));
        Assert.AreEqual(0, p.Eat(3));
        Assert.AreEqual(1, p.stores.Has("parrotfish"));
        Assert.AreEqual(4, p.stores.Has("coconut"));
        Assert.AreEqual(Provisions.Whole, p.strengthMilli);
        Assert.IsTrue(p.Low(3));
        Assert.AreEqual(0, p.Eat(3));
        Assert.AreEqual(1, p.Eat(3));
        Assert.IsTrue(p.Hungry);
        for (int d = 0; d < 20; d++) p.Eat(3);
        Assert.AreEqual(Provisions.WeakestMilli, p.strengthMilli);
        var hands = new Crewing();
        hands.Hire(Crewing.ForHire(Seed, Home, 0, 0), 0);
        Assert.AreEqual(1, p.LeaveIfHungry(hands).Count);
        Assert.AreEqual(0, hands.hands.Count);
        p.Stow("salted fish", 3);
        p.Eat(3);
        Assert.IsFalse(p.Hungry);
        Assert.AreEqual(Provisions.WeakestMilli + Provisions.RecoversADayMilli, p.strengthMilli);
    }

    [Test]
    public void ProvisionsBoughtInPortPayItsChest()
    {
        var e = World(Seed);
        var p = new Provisions();
        var box = new Hoard(HoardKind.Strongbox) { coins = 200 };
        long start = e.Coins(box);
        int chest = e.At(Rik).chest.coins;
        int paid = p.Stock(e, box, Rik, 3, 4);
        Assert.Greater(paid, 0);
        Assert.GreaterOrEqual(p.DaysLeft(3), 4);
        Assert.AreEqual(chest + paid, e.At(Rik).chest.coins);
        Assert.AreEqual(start, e.Coins(box));
        Assert.AreEqual(0, p.stores.Has("tuna"));
    }

    [Test]
    public void ARepairIsPaidInGoodsAndAShipwrightsHoursIntoThePortsChest()
    {
        var e = World(Seed);
        var box = new Hoard(HoardKind.Strongbox) { coins = 500 };
        var kit = new Hoard(HoardKind.Strongbox);
        long start = e.Coins(box);
        int chest = e.At(Rik).chest.coins, resin = e.At(Rik).Stock("resin");
        int cost = Shipyard.CostOf(e, kit, Rik, Harm.Holed, Shipyard.ShipSize);
        Assert.AreEqual(cost, Shipyard.Mend(e, box, kit, Rik, Harm.Holed, Shipyard.ShipSize));
        Assert.AreEqual(chest + cost, e.At(Rik).chest.coins);
        Assert.AreEqual(resin - 2 * Shipyard.ShipSize, e.At(Rik).Stock("resin"));
        Assert.AreEqual(start, e.Coins(box));
        kit.Add("flax", 3);
        int labour = Shipyard.HoursFor(e.At(Rik), Harm.PartedLine, 1) * Shipyard.AnHour;
        Assert.AreEqual(labour, Shipyard.Mend(e, box, kit, Rik, Harm.PartedLine, 1));
        Assert.AreEqual(0, kit.Has("flax"));
        var poor = new Hoard(HoardKind.Strongbox) { coins = 1 };
        Assert.AreEqual(-1, Shipyard.Mend(e, poor, kit, Rik, Harm.BrokenMast, 1));
        Assert.AreEqual(1, poor.coins);
        var hermit = new Settlement(9, SettlementKind.Hermit, 1, new[] { "timber", "resin" }, new string[0]);
        e.Add(hermit);
        Assert.AreEqual(-1, Shipyard.Mend(e, box, kit, 9, Harm.Holed, 1));
        Assert.IsFalse(Shipyard.CanBuild(e.At(Home), Build.Ship));
        Assert.IsTrue(Shipyard.CanBuild(e.At(Downs), Build.Ship));
        Assert.IsTrue(Shipyard.CanBuild(e.At(Home), Build.Canoe));
    }

    [Test]
    public void TheVillagesWorksAreBuiltInOrderAndEachGivesItsUse()
    {
        var e = World(Seed);
        var home = e.At(Home);
        var w = home.works;
        var box = new Hoard(HoardKind.Strongbox) { coins = 10000 };
        var kit = new Hoard(HoardKind.Strongbox);
        long start = e.Coins(box);
        Assert.AreEqual(0, w.Next);
        Assert.IsNull(w.Raise(e, home));
        int chest = home.chest.coins;
        Assert.AreEqual(100, w.PayIn(box, home, 5000));
        Assert.AreEqual(chest + 100, home.chest.coins);
        Assert.IsNull(w.Raise(e, home));
        kit.Add("timber", 2);
        kit.Add("salt", 4);
        Assert.AreEqual(2, w.GiveIn(kit, "timber", 9));
        Assert.AreEqual(4, w.GiveIn(kit, "salt", 4));
        Assert.AreEqual(VillageWork.Smokehouse, w.Raise(e, home));
        Assert.IsTrue(home.Has(VillageWork.Smokehouse));
        Assert.IsFalse(home.Has(VillageWork.LoomHouse));
        int salted = home.Stock("salted fish"), fish = home.Stock("parrotfish") + home.Stock("reef snapper");
        VillageWorks.Smoke(home);
        Assert.AreEqual(salted + VillageWorks.SmokesADay, home.Stock("salted fish"));
        Assert.AreEqual(fish - VillageWorks.SmokesADay, home.Stock("parrotfish") + home.Stock("reef snapper"));
        Assert.IsFalse(e.At(Rik).Has(VillageWork.Smokehouse));
        int people = home.people, lanes = e.traders.Count;
        for (int k = 1; k < VillageWorks.Ladder.Length; k++)
        {
            Assert.AreEqual(k, w.Next);
            w.PayIn(box, home, 100000);
            foreach (var g in VillageWorks.Ladder[k].goods)
            {
                kit.Add(g.good, g.count);
                w.GiveIn(kit, g.good, g.count);
            }
            Assert.AreEqual(VillageWorks.Ladder[k].work, w.Raise(e, home));
        }
        Assert.AreEqual(-1, w.Next);
        Assert.AreEqual(people + VillageWorks.LonghouseRoom, home.people);
        Assert.AreEqual(lanes + 1, e.traders.Count);
        Assert.IsTrue(e.traders[e.traders.Count - 1].Touches(Downs));
        Assert.AreEqual(Shipyard.HoursFor(null, Harm.Holed, 1) / VillageWorks.ShedDivides, Shipyard.HoursFor(home, Harm.Holed, 1));
        Assert.AreEqual(start, e.Coins(box));
        e.Day();
        Assert.AreEqual(start, e.Coins(box));
    }

    [Test]
    public void TheQuaysTradeShipIsFittedOutFromHomesSpareOnly()
    {
        var e = World(Seed);
        var home = e.At(Home);
        var w = home.works;
        var box = new Hoard(HoardKind.Strongbox) { coins = 100000 };
        var kit = new Hoard(HoardKind.Strongbox);
        long start = e.Coins(box);
        for (int k = 0; k < VillageWorks.Ladder.Length; k++)
        {
            w.PayIn(box, home, 100000);
            foreach (var g in VillageWorks.Ladder[k].goods)
            {
                kit.Add(g.good, g.count);
                w.GiveIn(kit, g.good, g.count);
            }
            if (VillageWorks.Ladder[k].work == VillageWork.DredgedQuay) home.chest.MoveCoins(box, home.chest.coins - e.Reserve(home) - 300);
            Assert.AreEqual(VillageWorks.Ladder[k].work, w.Raise(e, home));
        }
        var ship = e.traders[e.traders.Count - 1];
        Assert.IsTrue(ship.Touches(Downs));
        Assert.AreEqual(300, ship.strongbox.coins, "the quay's trade ship fitted out from home's spare");
        Assert.AreEqual(e.Reserve(home), home.chest.coins, "home keeps its reserve");
        Assert.AreEqual(start, e.Coins(box));
    }

    static string Steady(Run r, int days)
    {
        var sb = new StringBuilder();
        long world = r.all[0];
        sb.AppendLine(Row("day", Each(r.days, d => d.ToString())));
        sb.AppendLine(Row("the crew's share %", Each(r.crew, x => (x * 100 / world).ToString())));
        foreach (var p in Places) sb.AppendLine(Row(Names[p.place] + "'s chest", Each(r.chests, x => x[p.place].ToString())));
        long ships = 0;
        foreach (var t in r.e.traders) ships += t.strongbox.coins;
        var c = r.c;
        var poor = new List<string>();
        var rich = new List<string>();
        foreach (var p in Places)
        {
            poor.Add($"{Names[p.place]} {r.longestPoor[p.place]}");
            rich.Add($"{Names[p.place]} {r.richest[p.place]} ({r.richest[p.place] * 100 / world}%)");
        }
        sb.AppendLine($"  the trade ships hold {ships} at the end; the longest run of days each chest was under a tenth of its start: {string.Join(", ", poor)}; the most each held: {string.Join(", ", rich)}");
        sb.AppendLine($"  asks taken worth {c.worth} by their minutes, offered {c.worth - c.unbacked} (the givers could not afford {c.unbacked}, {(c.worth > 0 ? c.unbacked * 100.0 / c.worth : 0):0.0}%)");
        sb.AppendLine($"  asks claimed: owed {c.owedClaimed}, paid {c.earnedAsks} in coins and {c.earnedInKind} in goods at their worth, short {c.shortPaid} ({(c.owedClaimed > 0 ? c.shortPaid * 100.0 / c.owedClaimed : 0):0.0}%); by trade {c.earnedTrade}");
        int total = 0;
        foreach (var kv in c.spent) total += kv.Value;
        sb.AppendLine($"  spent {total}: " + string.Join(", ", Each(new List<KeyValuePair<string, int>>(c.spent), kv => $"{kv.Key} {kv.Value}")));
        sb.AppendLine($"  the canoe {Hours(c.canoeDay)}, the ship ordered {Hours(c.shipOrderDay)}, launched {Hours(c.shipDay)}, the second ship {Hours(c.secondDay)}; bought: {string.Join(", ", c.bought)}");
        sb.AppendLine($"  hands {c.hands.hands.Count}, walked off {c.walkedOff}, days short {c.provisions.daysHungry}, harm waiting {c.harm.Count}; home's works idle {r.e.At(Home).works.Idle}; goods left unsold in the hold, at their worth: {HoldWorth(c.strongbox)}");
        return sb.ToString();
    }

    static int HoldWorth(Hoard hold)
    {
        int sum = 0;
        foreach (var g in hold.goods) sum += g.Value * Goods.Value(g.Key);
        return sum;
    }

    [Test]
    public void TheEconomyHoldsSteady()
    {
        var sb = new StringBuilder();
        foreach (int days in new[] { 100, 300 })
        {
            var r = Hundred(true, Rules.K28, days);
            foreach (var n in r.all) Assert.AreEqual(r.all[0], n);
            sb.AppendLine($"{days} days, seed {Seed}, K28's rules:");
            sb.Append(Steady(r, days));
            sb.AppendLine(days == 100 ? "Who paid whom, for what:" : "Who paid whom, for what, over the last hundred days:");
            sb.Append(FlowTable(r.e));
            var j = Judge(r);
            Assert.That(MiddleShare(days), Is.InRange(CrewShareFloor, CrewShareMost), $"{days} days: the crew's share");
            Assert.Less(j.climb, 2, $"{days} days: the crew's share still climbing");
            Assert.LessOrEqual(j.poorest, 10, $"{days} days: a chest under a tenth of its start");
            Assert.LessOrEqual(j.richest, 50, $"{days} days: a chest with over half the world's coins");
            Assert.Less(j.shortOfOffer, 10.0, $"{days} days: asks paid short");
            Assert.That(j.canoe, Is.InRange(6, 12), "the canoe within 2 to 4 hours of play");
            Assert.That(j.ship, Is.InRange(18, 30), "the ship ordered within 6 to 10 hours of play");
            Assert.AreEqual(SecondShipDay, r.c.secondDay, $"{days} days: the second ship's day");
        }
        TestContext.Out?.WriteLine(sb.ToString());
    }

    [Test]
    public void AChestBuysOnlyWithWhatItCanSpareAboveItsReserve()
    {
        var e = World(Seed);
        var home = e.At(Home);
        Assert.AreEqual(home.StartCoins * Economy.ReserveMilli / 1000, e.Reserve(home));
        var pile = new Hoard(HoardKind.Chest);
        home.chest.MoveCoins(pile, home.chest.coins - e.Reserve(home) - 10);
        var crew = new Hoard(HoardKind.Strongbox);
        crew.Add("timber", 20);
        long start = e.Coins(crew, pile);
        int paid = e.Sell(crew, Home, "timber", 20);
        Assert.LessOrEqual(paid, 10);
        Assert.GreaterOrEqual(home.chest.coins, e.Reserve(home));
        Assert.Greater(crew.Has("timber"), 0, "what the chest could not spare for stays in the hold");
        Assert.AreEqual(start, e.Coins(crew, pile));
        var t = new Trader(Rik, Home);
        e.At(Rik).chest.Add("tuna", 200);
        t.Sail(e.At(Rik), home, e.Reserve(home));
        Assert.GreaterOrEqual(home.chest.coins, e.Reserve(home), "a trade ship sells only to what the chest can spare");
    }

    [Test]
    public void AnAskIsOfferedWithinItsGiversMeansTheRestInGoods()
    {
        var e = World(Seed);
        var home = e.At(Home);
        var ask = new Ask { id = "a", giver = Home };
        ask.steps.Add(new AskStep { kind = DeedKind.Reached, where = Rik });
        ask.reward.coins = 500;
        int spare = e.Spare(home), unbacked = e.Offer(ask);
        Assert.AreEqual(spare * Economy.AskShareMilli / 1000, ask.reward.coins);
        int inKind = 0;
        foreach (var g in ask.reward.goods)
        {
            Assert.IsFalse(Goods.Spoils(g.Key), g.Key);
            Assert.LessOrEqual(g.Value, home.Stock(g.Key) - Market.NeedAWeek(home, g.Key), g.Key);
            inKind += g.Value * Goods.Value(g.Key);
        }
        Assert.Greater(inKind, 0);
        Assert.AreEqual(System.Math.Max(0, 500 - ask.reward.coins - inKind), unbacked);
        var j = new Journal();
        j.Take(ask, 0);
        j.Record(new Deed(DeedKind.Reached, "", Rik, 1, 1));
        var box = new Hoard(HoardKind.Strongbox);
        long start = e.Coins(box);
        Assert.AreEqual(ask.reward.coins, e.Claim(j, ask, Home, box));
        foreach (var g in ask.reward.goods) Assert.AreEqual(g.Value, box.Has(g.Key), g.Key);
        Assert.AreEqual(start, e.Coins(box));
        var rich = new Ask { id = "b", giver = Rik };
        rich.reward.coins = 50;
        Assert.AreEqual(0, e.Offer(rich));
        Assert.AreEqual(50, rich.reward.coins);
        Assert.AreEqual(0, rich.reward.goods.Count);
    }

    [Test]
    public void TheWorksAreKeptUpOrStandIdle()
    {
        var e = World(Seed);
        var home = e.At(Home);
        var w = home.works;
        var box = new Hoard(HoardKind.Strongbox) { coins = 10000 };
        w.PayIn(box, home, 100);
        foreach (var g in VillageWorks.Ladder[0].goods)
        {
            box.Add(g.good, g.count);
            w.GiveIn(box, g.good, g.count);
        }
        Assert.AreEqual(VillageWork.Smokehouse, w.Raise(e, home));
        Assert.AreEqual(VillageWorks.Ladder[0].coins * VillageWorks.UpkeepMilli, w.UpkeepADayMilli);
        for (int d = 0; d < VillageWorks.IdleAfterDays; d++) w.Wear();
        Assert.AreEqual(VillageWorks.IdleAfterDays * VillageWorks.Ladder[0].coins * VillageWorks.UpkeepMilli / 1000, w.owed);
        Assert.IsTrue(home.Has(VillageWork.Smokehouse));
        w.Wear();
        Assert.IsTrue(w.Idle);
        Assert.IsFalse(home.Has(VillageWork.Smokehouse), "an unkept smokehouse stands cold");
        Assert.IsTrue(w.Built(VillageWork.Smokehouse), "and is never lost");
        int salted = home.Stock("salted fish");
        VillageWorks.Smoke(home);
        Assert.AreEqual(salted, home.Stock("salted fish"));
        long start = e.Coins(box);
        int chest = home.chest.coins, owed = w.owed;
        Assert.AreEqual(owed, w.KeepUp(box, home));
        Assert.AreEqual(chest + owed, home.chest.coins);
        Assert.AreEqual(start, e.Coins(box));
        Assert.IsTrue(home.Has(VillageWork.Smokehouse));
    }

    [Test]
    public void ABoatWearsAndIsKeptUpAtAPortWithBoatwrights()
    {
        var e = World(Seed);
        var ship = new Wear(Shipyard.ShipSize);
        bool holed = false;
        for (int d = 0; d < Wear.HoleAfterDays; d++) holed |= ship.Day();
        Assert.IsTrue(holed, "wear left unkept opens a hole");
        Assert.AreEqual(Wear.HoleAfterDays * Shipyard.ShipSize * Wear.HoursADay * Shipyard.AnHour, ship.Owed(e.At(Rik)));
        var box = new Hoard(HoardKind.Strongbox) { coins = 1000 };
        long start = e.Coins(box);
        int chest = e.At(Rik).chest.coins, owed = ship.Owed(e.At(Rik));
        Assert.AreEqual(owed, ship.Mend(e, box, Rik));
        Assert.AreEqual(chest + owed, e.At(Rik).chest.coins);
        Assert.AreEqual(0, ship.days);
        Assert.AreEqual(start, e.Coins(box));
        var canoe = new Wear(Shipyard.CanoeSize);
        canoe.Day();
        canoe.Day();
        var poor = new Hoard(HoardKind.Strongbox);
        Assert.AreEqual(-1, canoe.Mend(e, poor, Rik));
        Assert.AreEqual(2, canoe.days);
    }

    [Test]
    public void ARichChestOrdersWhatItLacksFromItsNeighbourAtTheirPrice()
    {
        var e = World(Seed);
        var rik = e.At(Rik);
        var downs = e.At(Downs);
        var pile = new Hoard(HoardKind.Chest) { coins = 5000 };
        pile.MoveCoins(rik.chest, 5000);
        long start = e.Coins(pile);
        int rikCoins = rik.chest.coins, downsCoins = downs.chest.coins;
        int bought = e.Orders(rik, downs);
        Assert.Greater(bought, 0);
        Assert.LessOrEqual(bought, Trader.Cargo);
        Assert.Less(rik.chest.coins, rikCoins);
        Assert.AreEqual(rikCoins - rik.chest.coins, downs.chest.coins - downsCoins);
        Assert.GreaterOrEqual(rik.chest.coins, e.Rich(rik));
        Assert.AreEqual(start, e.Coins(pile));
        Assert.AreEqual(0, e.Orders(e.At(Cove), rik), "a chest at or under its start orders nothing");
    }

    [Test]
    public void TheLedgerCountsEveryCoinMovedByWhoAndWhatFor()
    {
        var e = World(Seed);
        var box = new Hoard(HoardKind.Strongbox) { coins = 100 };
        e.ledger.Name(box, "the crew");
        e.ledger.why = "provisions";
        Assert.IsTrue(e.Spend(box, Home, 30));
        e.At(Home).chest.MoveCoins(box, 5, "ask");
        Assert.AreEqual(30, e.ledger.Between("the crew", "settlement 0", "provisions"));
        Assert.AreEqual(5, e.ledger.Between("settlement 0", "the crew", "ask"));
        var purse = new Hoard(HoardKind.Purse) { coins = 9 };
        e.ledger.Name(purse, "a purse");
        var lost = purse.WashedUp();
        Assert.AreEqual(lost.coins, e.ledger.Between("a purse", Ledger.Unnamed, "washed up"));
    }

    static readonly string[] K28Rules = { "a chest's reserve", "asks within means", "orders", "upkeep of the works", "wear" };

    sealed class Judged
    {
        public int shareEnd, climb, poorest, richest;
        public double shortOfOffer, unaffordable;
        public int canoe, ship;

        public bool Steady => shareEnd >= OneSeedsShareFloor && shareEnd <= CrewShareMost && climb < 2 && poorest <= 10 && richest <= 50 && shortOfOffer < 10 && canoe >= 6 && canoe <= 12 && ship >= 18 && ship <= 30;

        public override string ToString() => $"{shareEnd,5}% {climb,5} {poorest,6} {richest,6}% {shortOfOffer,6:0.0}% {unaffordable,6:0.0}% {Hours(canoe),18} {Hours(ship),18}  {(Steady ? "steady" : "not")}";
    }

    static Judged Judge(Run r)
    {
        long world = r.all[0];
        int n = r.crewDaily.Count;
        var j = new Judged
        {
            shareEnd = (int)(r.crewDaily[n - 1] * 100 / world),
            climb = (int)((r.crewDaily[n - 1] - r.crewDaily[System.Math.Max(0, n - 31)]) * 100 / world),
            canoe = r.c.canoeDay,
            ship = r.c.shipOrderDay,
            shortOfOffer = r.c.owedClaimed > 0 ? r.c.shortPaid * 100.0 / r.c.owedClaimed : 0,
            unaffordable = r.c.worth > 0 ? r.c.unbacked * 100.0 / r.c.worth : 0,
        };
        foreach (var p in Places)
        {
            j.poorest = System.Math.Max(j.poorest, r.longestPoor[p.place]);
            j.richest = System.Math.Max(j.richest, (int)(r.richest[p.place] * 100 / world));
        }
        return j;
    }

    [Test]
    public void TheEconomyHoldsSteadyWithTheNearVillageInIt()
    {
        var sb = new StringBuilder();
        try
        {
            foreach (var with in new[] { NearVillage.No, NearVillage.Stands, NearVillage.Called })
                foreach (int days in new[] { 100, 300 })
                {
                    near = with;
                    var r = Hundred(true, Rules.K28, days);
                    foreach (var n in r.all) Assert.AreEqual(r.all[0], n, $"{with}, {days} days: every coin kept");
                    var j = Judge(r);
                    sb.AppendLine($"{with,-7} {days} days: {j}; its chest at the end {(with == NearVillage.No ? 0 : r.e.At(Near).chest.coins)}, hungry {(with == NearVillage.No ? 0 : r.e.At(Near).hungryDays)} days");
                    Assert.That(MiddleShare(days), Is.InRange(CrewShareFloor, CrewShareMost), $"{with}, {days} days: the crew's share");
                    if (with != NearVillage.Called) Assert.IsTrue(j.Steady, $"{with}, {days} days: {j}");
                    Assert.Less(j.climb, 2, $"{with}, {days} days: the crew's share still climbing");
                    Assert.LessOrEqual(j.poorest, 10, $"{with}, {days} days: a chest under a tenth of its start");
                    Assert.LessOrEqual(j.richest, 50, $"{with}, {days} days: a chest with over half the world's coins");
                    Assert.Less(j.shortOfOffer, 10.0, $"{with}, {days} days: asks paid short");
                }
        }
        finally
        {
            near = NearVillage.No;
            TestContext.Out?.WriteLine(sb.ToString());
        }
    }

    static Judged Without(string rule, int days)
    {
        var was = without;
        without = rule;
        try
        {
            return Judge(Hundred(true, rule == "K27" ? Rules.K27 : Rules.K28, days));
        }
        finally
        {
            without = was;
        }
    }

    [Test]
    public void EachRuleOfK28AndWhatTheWorldIsWithoutIt()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Each rule taken out alone (seed 1; the crew's share at the end, its climb over the last 30 days in points, the longest run of days a chest was under a tenth of its start, the most any chest held, asks paid short of what was offered, the jobs' worth the givers could not afford, the canoe, the ship ordered):");
        foreach (int days in new[] { 100, 300 })
        {
            sb.AppendLine($"  {days} days:");
            sb.AppendLine($"    {"all of K28",-30} {Without(null, days)}");
            foreach (var rule in K28Rules) sb.AppendLine($"    {"without " + rule,-30} {Without(rule, days)}");
            sb.AppendLine($"    {"the reserve and means only",-30} {Without("all but the reserve and asks within means", days)}");
            sb.AppendLine($"    {"K27's rules",-30} {Without("K27", days)}");
        }
        TestContext.Out?.WriteLine(sb.ToString());
        Assert.IsTrue(Without(null, 100).Steady);
        Assert.IsTrue(Without(null, 300).Steady);
    }

    static int MiddleShare(int days)
    {
        var shares = Enumerable.Range(1, SeedsJudged).Select(seed => Judge(Hundred(true, Rules.K28, days, seed)).shareEnd).OrderBy(x => x).ToList();
        TestContext.Out?.WriteLine($"the crew's share after {days} days on seeds 1 to {SeedsJudged}, in hundredths: {string.Join(" ", shares)}");
        return shares[SeedsJudged / 2];
    }
}
