using System;
using System.Collections.Generic;

// Home's stall (#1562, D25), the same for every player: what lies for sale, each with its price in coins before it, and the trading mat, where a thing laid is answered with the coins home would pay for all of that kind lying there. A hand closed on a thing for sale buys it, one closed on the answer sells what it answers, and nothing else is a trade. For sale is only what home makes itself and holds beyond a week of its need, never timber, resin or flax, which are the voyages' to bring; and one woven sail, made before the crew came, at three sailcloth's worth: another only once home's weavers have three sailcloth beyond its need. After the crew's first jobs for the village it sells two things for the raft, once each (RaftThings, #1656): the cargo rack, and the shelter, whose flax must lie on the mat and goes into it. Home pays from what it can spare beside all it has promised for its asks, and answers nothing when that is too little for all that lies there. A trade is told what the hand saw: when another hand has traded in that kind since, or its coins have moved, this one closes on nothing. The sail is not bought back.
public readonly struct StallOffer
{
    public readonly string good;
    public readonly int count, coins, trade, flax;

    public StallOffer(string good, int count, int coins, int trade, int flax = 0)
    {
        this.flax = flax;
        this.good = good;
        this.count = count;
        this.coins = coins;
        this.trade = trade;
    }

    public bool Same(StallOffer other) => good == other.good && count == other.count && coins == other.coins && trade == other.trade && flax == other.flax;

    public override string ToString() => $"{count} {good} for {Coins.Say(coins)}{(flax > 0 ? $" and {flax} flax" : "")}";
}

public sealed class HomeStall
{
    public const string Sail = "woven sail", Cloth = "sailcloth";
    public const int SailCloths = 3, Places = 6;

    public static readonly string[] Sells = { AskPlaces.CoconutGood, AskPlaces.FishGood };
    public static readonly string[] Takes = { AskPlaces.CoconutGood, AskPlaces.FishGood, AskPlaces.FlaxGood, AskPlaces.ResinGood, "timber" };

    public int sails = 1;

    readonly CrewAsks asks;
    readonly SortedDictionary<int, (string good, double gotAt)> mat = new();
    readonly Dictionary<string, int> trades = new(StringComparer.Ordinal);

    public HomeStall(CrewAsks asks) => this.asks = asks;

    public static int SailPrice => Goods.Value(Cloth) * SailCloths;

    Settlement Home => asks.Home;

    int Traded(string good) => trades.TryGetValue(good, out int n) ? n : 0;

    public void Day()
    {
        if (sails > 0 || Barter.Spare(Home, Cloth) < SailCloths || !Home.chest.Take(Cloth, SailCloths)) return;
        sails++;
    }

    public int Spare(string good) => Array.IndexOf(Sells, good) >= 0 ? Barter.Spare(Home, good) : 0;

    public List<StallOffer> ForSale()
    {
        var offers = new List<StallOffer>();
        if (sails > 0) offers.Add(new StallOffer(Sail, 1, SailPrice, Traded(Sail)));
        foreach (var thing in RaftThings.All)
            if (asks.raft.Offered(thing, asks.journal.Standing(HomeSea.Home))) offers.Add(new StallOffer(thing.name, 1, thing.coins, Traded(thing.name), thing.flax));
        foreach (string good in Sells)
            if (offers.Count < Places && Spare(good) > 0) offers.Add(new StallOffer(good, 1, asks.economy.CostOf(HomeSea.Home, good, 1), Traded(good)));
        return offers;
    }

    public bool Buy(StallOffer seen, string player) => Buy(seen, player, out _);

    public bool Buy(StallOffer seen, string player, out List<int> used)
    {
        used = new List<int>();
        var purse = asks.Purse(player);
        if (purse.coins < seen.coins || !ForSale().Exists(o => o.Same(seen))) return false;
        var flax = Lying(AskPlaces.FlaxGood, 0.0);
        if (flax.Count < seen.flax) return false;
        asks.economy.ledger.why = $"bought at the stall: {seen.good}";
        if (RaftThings.Find(seen.good) is { } thing)
        {
            if (!asks.economy.Spend(purse, HomeSea.Home, seen.coins)) return false;
            used = flax.GetRange(0, seen.flax);
            foreach (int bundle in used) mat.Remove(bundle);
            if (seen.flax > 0) trades[AskPlaces.FlaxGood] = Traded(AskPlaces.FlaxGood) + 1;
            return asks.raft.Add(thing);
        }
        if (seen.good == Sail)
        {
            if (!asks.economy.Spend(purse, HomeSea.Home, seen.coins)) return false;
            sails--;
        }
        else if (asks.economy.Buy(purse, new Hoard(HoardKind.Purse), HomeSea.Home, seen.good, 1) != 1) return false;
        trades[seen.good] = Traded(seen.good) + 1;
        return true;
    }

    public void Lay(int thing, string good, double gotAt) => mat[thing] = (good, gotAt);

    public bool TakeBack(int thing) => mat.Remove(thing);

    public List<StallOffer> Answers(double now)
    {
        var answers = new List<StallOffer>();
        foreach (string good in Takes)
        {
            int count = Lying(good, now).Count, coins = asks.economy.PaysFor(HomeSea.Home, good, count);
            if (coins > 0 && coins <= asks.Unpromised) answers.Add(new StallOffer(good, count, coins, Traded(good)));
        }
        return answers;
    }

    List<int> Lying(string good, double now)
    {
        var things = new List<int>();
        foreach (var laid in mat)
            if (laid.Value.good == good && !Goods.Spoiled(good, laid.Value.gotAt, now)) things.Add(laid.Key);
        return things;
    }

    public List<int> Sell(StallOffer seen, string player, double now)
    {
        if (!Answers(now).Exists(a => a.Same(seen))) return new List<int>();
        var sold = Lying(seen.good, now);
        var hand = new Hoard(HoardKind.Purse);
        hand.Add(seen.good, seen.count);
        asks.economy.ledger.why = $"sold at the stall: {seen.good}";
        asks.economy.Sell(hand, asks.Purse(player), HomeSea.Home, seen.good, seen.count);
        foreach (int thing in sold) mat.Remove(thing);
        trades[seen.good] = Traded(seen.good) + 1;
        return sold;
    }
}
