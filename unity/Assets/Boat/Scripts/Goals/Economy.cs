using System.Collections.Generic;

// The closed economy (K22, the user 2026-11-24: "I want a closed economy game"): every coin in the world is in a settlement's chest, a trade ship's strongbox, a hoard lying where it fell, or a crew's purse and strongbox, and is only ever moved. One step a game day in a fixed order: each settlement, by its place, lets its fish spoil, makes goods by its people's jobs (each job's day shared evenly over what the island gives of its kind), weaves (leaving a week of the flax its people use, K27: before, the weavers wove it all and the world had none by day 10), eats, uses what it needs and drops what it has no room for (more than four a person, or two weeks' need); then each trade ship sails its lane both ways. A crew sells to a settlement's chest, buys from its stock, is paid its asks from the giver's chest (a broke one pays what it can) and spends into the chest of the port it is in: its hands' wages (PayWages), its provisions, its repairs and its boats (Shipyard), its village's works (VillageWorks). Since K28 a settlement keeps a reserve and buys, and pays an ask's coins, only from what it holds above it (Spare); a fetch pays for the way and no more for the goods than the asker's own market would, and none is asked for what its stall sells (SellsItself, #1658); an ask is offered within its giver's means, the rest of its worth in the giver's goods (Offer); a chest richer than its start spends the rest on orders along its lanes (Orders); and the Ledger writes down who paid whom, for what.
public sealed class Economy
{
    public const int FisherMakes = 4, GrowerMakes = 4, GathererMakes = 2, FewPeople = 3, FewMakeHalves = 3, FlaxForACloth = 4, StockMost = 60, StockMostEach = 4, WeeksKept = 2, WeaversLeaveDays = 7, Milli = 1000, ReserveMilli = 750, AskShareMilli = 200, RichMilli = 1000, InKindGoods = 3;

    public readonly int worldSeed;
    public readonly SortedDictionary<int, Settlement> settlements = new();
    public readonly List<Trader> traders = new();
    public readonly List<Hoard> lying = new();
    public readonly List<(int buyer, int seller)> buyers = new();
    public readonly Ledger ledger = new();
    readonly HashSet<int> cutOff = new();
    public bool paysInKind = true, marketCapsPay = true;
    public System.Func<Settlement, string, int> onTheStall;
    public int richMilli = RichMilli;
    public int day, weaversLeaveDays = WeaversLeaveDays, reserveMilli = ReserveMilli, askShareMilli = AskShareMilli;

    public Economy(int worldSeed) => this.worldSeed = worldSeed;

    public Settlement Add(Settlement s)
    {
        settlements.Add(s.place, s);
        ledger.Name(s.chest, $"settlement {s.place}");
        return s;
    }

    public Settlement At(int place) => settlements.TryGetValue(place, out var s) ? s : null;

    public Trader Lane(int a, int b, int coins = Trader.Float)
    {
        var t = new Trader(a, b, coins);
        traders.Add(t);
        ledger.Name(t.strongbox, $"trade ship {a}-{b}");
        return t;
    }

    public void CutOff(int place) => cutOff.Add(place);

    public void Reopen(int place) => cutOff.Remove(place);

    public bool IsCutOff(int place) => cutOff.Contains(place);

    public void Lies(Hoard hoard)
    {
        if (hoard != null && !lying.Contains(hoard)) lying.Add(hoard);
    }

    public void Day()
    {
        day++;
        foreach (var s in settlements.Values) Live(s);
        foreach (var (buyer, seller) in buyers)
            if (!cutOff.Contains(buyer) && !cutOff.Contains(seller) && At(buyer) is { } from && At(seller) is { } of) Orders(from, of, true);
        foreach (var t in traders)
        {
            if (cutOff.Contains(t.a) || cutOff.Contains(t.b)) continue;
            var a = At(t.a);
            var b = At(t.b);
            if (a == null || b == null || a.barters || b.barters) continue;
            Orders(a, b);
            Orders(b, a);
            t.Sail(a, b, Reserve(b), day);
            t.Sail(b, a, Reserve(a), day);
        }
    }

    public int Rich(Settlement s) => richMilli <= 0 ? int.MaxValue : (int)((long)s.StartCoins * richMilli / Milli);

    public int Orders(Settlement buyer, Settlement seller, bool halfWay = false)
    {
        int spare = buyer.chest.coins - Rich(buyer), bought = 0;
        for (int n = 0; n < Trader.Cargo && spare > 0; n++)
        {
            string best = null;
            int gain = 0, price = 0;
            foreach (var g in seller.chest.goods)
            {
                if (g.Value <= Market.NeedAWeek(seller, g.Key) || g.Value <= Trader.LeavesStock) continue;
                int pays = Market.Pays(buyer, g.Key), asked = Market.AsksFor(seller, g.Key), ask = halfWay && pays > asked ? (asked + pays) / 2 : asked, d = pays - ask;
                if (d > gain && ask <= spare)
                {
                    gain = d;
                    best = g.Key;
                    price = ask;
                }
            }
            if (best == null) break;
            buyer.chest.MoveCoins(seller.chest, price, "an order carried by a trade ship");
            seller.chest.MoveGood(buyer.chest, best, 1);
            spare -= price;
            bought++;
        }
        return bought;
    }

    public int Reserve(Settlement s) => (int)((long)s.StartCoins * reserveMilli / Milli);

    public int Spare(Settlement s) => s == null ? 0 : System.Math.Max(0, s.chest.coins - Reserve(s));

    public bool SellsItself(Ask ask)
    {
        var s = At(ask.giver);
        if (s == null || ask.archetype != FetchAsk.Kind || ask.steps.Count == 0) return false;
        var given = ask.steps[ask.steps.Count - 1];
        return OnItsStall(s, given.what) >= given.need;
    }

    int OnItsStall(Settlement s, string good) => onTheStall != null ? onTheStall(s, good) : s.Stock(good) - Trader.LeavesStock;

    void PayNoMoreThanItsMarket(Settlement s, Ask ask)
    {
        if (ask.archetype != FetchAsk.Kind || ask.steps.Count == 0 || s.barters) return;
        var given = ask.steps[ask.steps.Count - 1];
        int over = FetchAsk.ForGoods(given.what, given.need) - given.need * Market.Price(s, given.what);
        if (over > 0) ask.reward.coins = System.Math.Max(0, ask.reward.coins - over);
    }

    public int Offer(Ask ask)
    {
        var s = At(ask.giver);
        if (s != null && marketCapsPay) PayNoMoreThanItsMarket(s, ask);
        if (s == null || askShareMilli <= 0 && !s.barters) return 0;
        int most = s.barters ? 0 : (int)((long)Spare(s) * askShareMilli / Milli);
        if (ask.reward.coins <= most) return 0;
        int rest = ask.reward.coins - most;
        ask.reward.coins = most;
        var given = new Dictionary<string, int>();
        for (int n = 0; paysInKind && n < InKindGoods && rest > 0; n++)
        {
            string good = InKind(s, given);
            if (good == null) break;
            int left = s.Stock(good) - Market.NeedAWeek(s, good) - (given.TryGetValue(good, out var g) ? g : 0);
            int count = System.Math.Min((rest + Goods.Value(good) - 1) / Goods.Value(good), left);
            if (count <= 0) break;
            given[good] = (given.TryGetValue(good, out var had) ? had : 0) + count;
            ask.reward.goods.Add(new KeyValuePair<string, int>(good, count));
            rest = System.Math.Max(0, rest - count * Goods.Value(good));
        }
        return rest;
    }

    static string InKind(Settlement s, Dictionary<string, int> given)
    {
        string best = null;
        int most = 0;
        foreach (var list in new[] { s.wares, s.crops, s.fish })
            foreach (var g in list)
            {
                if (Goods.Spoils(g) || Goods.Value(g) <= 0) continue;
                int over = s.Stock(g) - Market.NeedAWeek(s, g) - (given.TryGetValue(g, out var n) ? n : 0);
                if (over > 0 && over * Goods.Value(g) > most)
                {
                    most = over * Goods.Value(g);
                    best = g;
                }
            }
        return best;
    }

    void Live(Settlement s)
    {
        var c = s.chest;
        if (s.works != null && s.works.wornInDay) s.works.Wear();
        foreach (var g in new List<string>(c.goods.Keys))
            if (s.Spoils(g)) c.Take(g, c.Has(g) - Goods.LeftAfterADay(c.Has(g), s.KeepsMinutes(g)));
        int few = s.people <= FewPeople ? s.people * FewMakeHalves / 2 : 0;
        int growers = s.Of(Job.Grower) * GrowerMakes + few;
        int fishing = s.Of(Job.Fisher) * FisherMakes + (s.crops.Length == 0 ? growers : 0);
        Share(c, s.fish, fishing);
        Share(c, s.crops, growers);
        Share(c, s.wares, s.Of(Job.Gatherer) * GathererMakes);
        VillageWorks.Smoke(s);
        int spareFlax = System.Math.Max(0, c.Has("flax") - (int)(((long)Market.NeedADayMilli(s, "flax") * weaversLeaveDays + Market.Milli - 1) / Market.Milli));
        int cloth = System.Math.Min(s.Of(Job.Weaver) * (s.Has(VillageWork.LoomHouse) ? VillageWorks.LoomTimes : 1), spareFlax / FlaxForACloth);
        if (cloth > 0 && s.weaves)
        {
            c.Take("flax", cloth * FlaxForACloth);
            c.Add("sailcloth", cloth);
        }
        Eat(s);
        foreach (var g in new List<string>(c.goods.Keys))
        {
            int uses = Market.UsesMilli(g);
            if (uses > 0) c.Take(g, System.Math.Min(c.Has(g), (s.Counted * uses + Market.Milli - 1) / Market.Milli));
        }
        foreach (var g in new List<string>(c.goods.Keys))
        {
            int most = System.Math.Max(System.Math.Max(StockMost, s.Counted * StockMostEach), Market.NeedAWeek(s, g) * WeeksKept);
            if (c.Has(g) > most) c.Take(g, c.Has(g) - most);
        }
    }

    static void Share(Hoard c, string[] goods, int made)
    {
        for (int k = 0; k < goods.Length; k++) c.Add(goods[k], made / goods.Length + (k < made % goods.Length ? 1 : 0));
    }

    void Eat(Settlement s)
    {
        var foods = new List<string>();
        foreach (var g in s.chest.goods.Keys)
            if (s.Eats(g)) foods.Add(g);
        foods.Sort((x, y) => s.Stock(x) != s.Stock(y) ? s.Stock(y).CompareTo(s.Stock(x)) : string.CompareOrdinal(x, y));
        int hungry = s.Counted * Market.EatsMilli / Market.Milli;
        foreach (var g in foods)
        {
            int ate = System.Math.Min(hungry, s.Stock(g));
            s.chest.Take(g, ate);
            hungry -= ate;
        }
        if (hungry <= 0) return;
        s.hungryDays++;
        s.lastHungryDay = day;
    }

    public int PaysFor(int place, string good, int count)
    {
        var s = At(place);
        return s == null || s.barters || count <= 0 ? 0 : Barter.WorthOf(s, good, count);
    }

    public int Sell(Hoard from, int place, string good, int count) => Sell(from, from, place, good, count);

    public int Sell(Hoard from, Hoard into, int place, string good, int count)
    {
        var s = At(place);
        if (s == null || s.barters) return 0;
        int paid = 0;
        for (int k = 0; k < count && from.Has(good) > 0; k++)
        {
            int price = Market.Pays(s, good);
            if (price <= 0 || Spare(s) < price) break;
            from.MoveGood(s.chest, good, 1);
            s.chest.MoveCoins(into, price);
            paid += price;
        }
        return paid;
    }

    public int Buy(Hoard into, int place, string good, int count) => Buy(into, into, place, good, count);

    public int Buy(Hoard payer, Hoard into, int place, string good, int count)
    {
        var s = At(place);
        if (s == null || s.barters) return 0;
        int got = 0;
        for (; got < count && s.Stock(good) > 0; got++)
        {
            int price = Market.AsksFor(s, good);
            if (payer.coins < price) break;
            payer.MoveCoins(s.chest, price);
            s.chest.MoveGood(into, good, 1);
        }
        return got;
    }

    public int CostOf(int place, string good, int count)
    {
        var s = At(place);
        if (s == null || count > s.Stock(good)) return -1;
        int sum = 0;
        for (int k = 0; k < count; k++) sum += Market.PriceAt(s, good, s.Stock(good) - 1 - k);
        return sum;
    }

    public AskTerms BoardTerms(int place, AskBoat boat) => new() { boat = boat, stock = good => At(place)?.Stock(good) ?? 0 };

    public int Claim(Journal journal, Ask ask, int at, Hoard into)
    {
        var s = At(ask.giver);
        if (s == null) return -1;
        ledger.why = "ask";
        return journal.Claim(ask, at, into, s.chest);
    }

    public bool Spend(Hoard from, int place, int coins)
    {
        var s = At(place);
        return s != null && !s.barters && from.MoveCoins(s.chest, coins);
    }

    public (int paid, List<Hireling> left) PayWages(Crewing hands, Hoard strongbox, int place, double now)
    {
        var s = At(place);
        if (s == null || s.barters) return (0, new List<Hireling>());
        int before = strongbox.coins;
        ledger.why = "wages";
        var left = hands.PayDay(strongbox, now, s.chest);
        return (before - strongbox.coins, left);
    }

    public long Coins(params Hoard[] carried)
    {
        long sum = 0;
        foreach (var s in settlements.Values) sum += s.chest.coins;
        foreach (var t in traders) sum += t.strongbox.coins;
        foreach (var h in lying) sum += h.coins;
        if (carried != null)
            foreach (var h in carried)
                if (h != null) sum += h.coins;
        return sum;
    }
}
