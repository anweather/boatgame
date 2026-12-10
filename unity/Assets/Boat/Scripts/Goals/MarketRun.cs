using System.Collections.Generic;

// Home's market run (K23, the user 2026-11-24: "home's export is sailcloth"): an ask on home's board for a crew in the ship only, to take up to ten of each of home's spare goods (those that keep, beyond a week of its need: its sailcloth, its flax, its salted fish) to the settlement within 40 km that can pay most for them from what its chest holds above its reserve (K28: a settlement buys from a crew only with its spare), and sell them there; home keeps three quarters of what they fetch and the crew is paid the quarter from it. The goods leave home's chest when the crew loads them and go into the market's as each is bought; what the market cannot pay for goes back to home's chest. Every coin moves from the market's chest to home's and a quarter on to the crew, so the world stays closed.
public sealed class MarketTerms
{
    public int mostEach = 10, crewShareMilli = 250;
    public float reachKm = 40f;

    public static readonly MarketTerms Default = new();
}

public sealed class MarketRun
{
    public const string Kind = "market", Load = "home's goods";
    const int Milli = 1000;

    public readonly Ask ask;
    public readonly int home, market;
    public readonly MarketTerms terms;
    public readonly List<KeyValuePair<string, int>> goods;
    public readonly Hoard load = new(HoardKind.Strongbox);
    public int fetched, homeKept, crewPaid;
    public bool loaded, sold;

    MarketRun(Ask ask, int home, int market, List<KeyValuePair<string, int>> goods, MarketTerms terms)
    {
        this.ask = ask;
        this.home = home;
        this.market = market;
        this.goods = goods;
        this.terms = terms;
    }

    public static MarketRun Offer(Economy economy, int home, int day, IAskWorld world, AskBoat boat, AskPace pace = null, MarketTerms terms = null)
    {
        terms ??= MarketTerms.Default;
        pace ??= AskPace.Default;
        var h = economy.At(home);
        if (boat != AskBoat.Ship || h == null || economy.IsCutOff(home)) return null;
        var goods = SpareGoods(h, terms.mostEach);
        if (goods.Count == 0) return null;
        int best = -1, bestWorth = 0;
        foreach (var s in economy.settlements.Values)
        {
            if (s.place == home || economy.IsCutOff(s.place) || world.KmBetween(home, s.place) > terms.reachKm) continue;
            int worth = WorthAt(economy, s, goods);
            if (worth > bestWorth)
            {
                bestWorth = worth;
                best = s.place;
            }
        }
        if (best < 0) return null;
        var ask = new Ask
        {
            id = $"{home}:{day}:{Kind}",
            archetype = Kind,
            giver = home,
            onDelivery = true,
            offered = day * pace.DaySeconds,
            words = $"Take the village's {string.Join(", ", goods.ConvertAll(g => $"{g.Value} {g.Key}"))} to market at {best} and sell it for us; a quarter of what it fetches is yours.",
        };
        ask.steps.Add(new AskStep { kind = DeedKind.Got, what = Load, where = home, need = 1 });
        ask.steps.Add(new AskStep { kind = DeedKind.Gave, what = Load, where = best, need = 1 });
        ask.reward.coins = (int)((long)bestWorth * terms.crewShareMilli / Milli);
        ask.reward.standing = 1;
        return new MarketRun(ask, home, best, goods, terms);
    }

    public static List<KeyValuePair<string, int>> SpareGoods(Settlement s, int mostEach)
    {
        var list = new List<KeyValuePair<string, int>>();
        foreach (var g in s.chest.goods)
        {
            if (Goods.Spoils(g.Key) || s.Spoils(g.Key) || Goods.Value(g.Key) <= 0) continue;
            int n = System.Math.Min(mostEach, g.Value - Market.NeedAWeek(s, g.Key));
            if (n > 0) list.Add(new KeyValuePair<string, int>(g.Key, n));
        }
        return list;
    }

    public static int WorthAt(Economy economy, Settlement market, List<KeyValuePair<string, int>> goods)
    {
        long sum = 0;
        foreach (var g in goods)
            for (int k = 0; k < g.Value; k++) sum += Market.PriceAt(market, g.Key, market.Stock(g.Key) + 1 + k);
        return (int)System.Math.Min(sum, economy.Spare(market));
    }

    public int Take(Economy economy)
    {
        var h = economy.At(home);
        if (loaded || h == null) return 0;
        loaded = true;
        int n = 0;
        foreach (var g in goods)
        {
            int count = System.Math.Min(g.Value, h.Stock(g.Key));
            if (h.chest.MoveGood(load, g.Key, count)) n += count;
        }
        return n;
    }

    public void GiveBack(Economy economy)
    {
        var h = economy.At(home);
        if (h == null) return;
        foreach (var g in new List<string>(load.goods.Keys)) load.MoveGood(h.chest, g, load.Has(g));
    }

    public int Sell(Economy economy, Journal journal, int at, Hoard into)
    {
        var m = economy.At(market);
        var h = economy.At(home);
        if (sold || ask.state != AskState.Done || at != ask.PaysAt || m == null || h == null) return -1;
        sold = true;
        foreach (var g in new List<string>(load.goods.Keys))
            while (load.Has(g) > 0)
            {
                int price = Market.Pays(m, g);
                if (price <= 0 || economy.Spare(m) < price) break;
                load.MoveGood(m.chest, g, 1);
                m.chest.MoveCoins(h.chest, price, "home's goods sold at market");
                fetched += price;
            }
        GiveBack(economy);
        ask.reward.coins = (int)((long)fetched * terms.crewShareMilli / Milli);
        economy.ledger.why = "the crew's quarter of a market run";
        crewPaid = journal.Claim(ask, at, into, h.chest);
        homeKept = fetched - crewPaid;
        return crewPaid;
    }
}
