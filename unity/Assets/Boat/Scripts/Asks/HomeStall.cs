using System;
using System.Collections.Generic;

// Home's stall (#1562, D25), the same for every player: what lies for sale, each with its price in coins before it, and the trading mat, where a thing laid is answered with the coins home would pay for all of that kind lying there. A hand closed on a thing for sale buys it, one closed on the answer sells what it answers, and nothing else is a trade. For sale is only what home makes itself and holds beyond a week of its need, never timber, resin or flax, which are the voyages' to bring; and one woven sail, made before the crew came, at three sailcloth's worth: another only once home's weavers have three sailcloth beyond its need. Home pays from what it can spare beside all it has promised for its asks, and answers nothing when that is too little for all that lies there. A trade is told what the hand saw: when another hand has traded in that kind since, or its coins have moved, this one closes on nothing. The sail is not bought back. After two jobs, where the crew earns its raft (CrewAsks.givesTheRaft), the raft's rack and shelter lie here too, each once, the shelter for coins and six flax lying on the mat.
public readonly struct StallOffer
{
    public readonly string good, with;
    public readonly int count, coins, trade, withCount;

    public StallOffer(string good, int count, int coins, int trade, string with = null, int withCount = 0)
    {
        this.with = with;
        this.withCount = withCount;
        this.good = good;
        this.count = count;
        this.coins = coins;
        this.trade = trade;
    }

    public bool Same(StallOffer other) => good == other.good && count == other.count && coins == other.coins && trade == other.trade;

    public override string ToString() => $"{count} {good} for {Coins.Say(coins)}{(with != null ? $" and {withCount} {with}" : "")}";
}

public sealed class HomeStall : IStall
{
    public const string Sail = "woven sail", Cloth = "sailcloth";
    public const int SailCloths = 3, Places = 6;

    public static readonly string[] Sells = { AskPlaces.CoconutGood, AskPlaces.FishGood };
    public static readonly string[] Takes = { AskPlaces.CoconutGood, AskPlaces.FishGood, AskPlaces.FlaxGood, AskPlaces.ResinGood, "timber" };

    public int sails = 1;

    readonly CrewAsks asks;
    public readonly SortedDictionary<string, int> trades = new(StringComparer.Ordinal);
    public readonly List<int> gone = new();

    public int Place => HomeSea.Home;

    public StallMat Mat { get; } = new();

    public HomeStall(CrewAsks asks) => this.asks = asks;

    public static int SailPrice => Goods.Value(Cloth) * SailCloths;

    Settlement Home => asks.Home;

    public static string Sold(string good) => "sold " + good;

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
        if (asks.givesTheRaft && asks.jobs >= RaftEarned.SoldAfterJobs)
        {
            if (asks.raft.steps[RaftEarned.Rack] == RaftHeld.No) offers.Add(new StallOffer(RaftEarned.RackGood, 1, RaftEarned.RackPrice, Traded(RaftEarned.RackGood)));
            if (asks.raft.steps[RaftEarned.Shelter] == RaftHeld.No) offers.Add(new StallOffer(RaftEarned.ShelterGood, 1, RaftEarned.ShelterPrice, Traded(RaftEarned.ShelterGood), AskPlaces.FlaxGood, RaftEarned.ShelterFlax));
        }
        foreach (string good in Sells)
            if (offers.Count < Places && Spare(good) > 0) offers.Add(new StallOffer(good, 1, asks.economy.CostOf(HomeSea.Home, good, 1), Traded(good)));
        return offers;
    }

    public bool Buy(StallOffer seen, string player)
    {
        gone.Clear();
        var purse = asks.Purse(player);
        if (purse.coins < seen.coins || !ForSale().Exists(o => o.Same(seen))) return false;
        asks.economy.ledger.why = $"bought at the stall: {seen.good}";
        if (seen.good == Sail)
        {
            if (!asks.economy.Spend(purse, HomeSea.Home, seen.coins)) return false;
            sails--;
        }
        else if (RaftEarned.StepOf(seen.good) is >= 0 and var step)
        {
            var cut = seen.with == null ? null : new List<int>();
            foreach (var laid in Mat.Things)
                if (cut != null && laid.Value.good == seen.with && cut.Count < seen.withCount) cut.Add(laid.Key);
            if (cut != null && cut.Count < seen.withCount || !asks.economy.Spend(purse, HomeSea.Home, seen.coins)) return false;
            foreach (int thing in cut ?? gone) Mat.TakeBack(thing);
            if (cut != null)
            {
                gone.AddRange(cut);
                Home.chest.Add(seen.with, cut.Count);
            }
            asks.raft.HandOver(step);
        }
        else if (asks.economy.Buy(purse, new Hoard(HoardKind.Purse), HomeSea.Home, seen.good, 1) != 1) return false;
        trades[seen.good] = Traded(seen.good) + 1;
        return true;
    }

    public void Lay(int thing, string good, double gotAt) => Mat.Lay(thing, good, gotAt);

    public bool TakeBack(int thing) => Mat.TakeBack(thing);

    public List<StallOffer> Answers(double now)
    {
        var answers = new List<StallOffer>();
        foreach (string good in Takes)
        {
            int count = Mat.Lying(good, now).Count, coins = asks.economy.PaysFor(HomeSea.Home, good, count);
            if (coins > 0 && coins <= asks.HomesAsks.Unpromised) answers.Add(new StallOffer(good, count, coins, Traded(good)));
        }
        return answers;
    }

    public List<int> Sell(StallOffer seen, string player, double now)
    {
        if (!Answers(now).Exists(a => a.Same(seen))) return new List<int>();
        var sold = Mat.Lying(seen.good, now);
        var hand = new Hoard(HoardKind.Purse);
        hand.Add(seen.good, seen.count);
        asks.economy.ledger.why = $"sold at the stall: {seen.good}";
        asks.economy.Sell(hand, asks.Purse(player), HomeSea.Home, seen.good, seen.count);
        foreach (int thing in sold) Mat.TakeBack(thing);
        trades[Sold(seen.good)] = Traded(Sold(seen.good)) + 1;
        trades[seen.good] = Traded(seen.good) + 1;
        return sold;
    }
}
