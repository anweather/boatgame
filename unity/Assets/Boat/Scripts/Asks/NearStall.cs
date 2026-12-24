using System;
using System.Collections.Generic;

// The near village's stall (#1571, D61), as home's is (HomeStall) and by the core's own rules for this village (Settlement.Near): salt and flax for sale while there is any to spare, each with its price in coins; and what a crew lays there answered with the coins the village would pay for the lot, the things it has none of and what every place wants, never more than its chest can spare beside what its asks are promised. Its village is one settlement of the crew's one economy (Settle), so what is sold here is dearer at home. NearCounter is this stall as play works it (IStall): with its own mat, the purses of the crew, and only what is a thing in a hand for sale (salt is not one yet).
public sealed class NearStall
{
    public const int Place = AskPlaces.Near;

    public static readonly string[] Sells = Settlement.NearVillageGoods;
    public static readonly string[] Takes = { AskPlaces.CoconutGood, "salted fish", AskPlaces.FishGood, AskPlaces.ResinGood, "timber" };

    readonly Economy economy;
    public readonly SortedDictionary<string, int> trades = new(StringComparer.Ordinal);

    readonly Func<int> spare;

    public NearStall(Economy economy, Func<int> spare = null)
    {
        this.economy = economy;
        this.spare = spare ?? (() => economy.Spare(Village));
    }

    public static Settlement Settle(Economy economy, int worldSeed) => economy.At(Place) ?? economy.Add(Settlement.Near(worldSeed, Place));

    Settlement Village => economy.At(Place);

    int Traded(string good) => trades.TryGetValue(good, out int n) ? n : 0;

    public List<StallOffer> ForSale()
    {
        var offers = new List<StallOffer>();
        foreach (string good in Sells)
            if (Barter.Spare(Village, good) > 0) offers.Add(new StallOffer(good, 1, economy.CostOf(Place, good, 1), Traded(good)));
        return offers;
    }

    public bool Buy(StallOffer seen, Hoard purse, Hoard into)
    {
        if (purse.coins < seen.coins || !ForSale().Exists(o => o.Same(seen))) return false;
        if (economy.Buy(purse, into, Place, seen.good, seen.count) != seen.count) return false;
        trades[seen.good] = Traded(seen.good) + 1;
        return true;
    }

    public StallOffer? Answer(string good, int count)
    {
        if (count <= 0 || Array.IndexOf(Takes, good) < 0) return null;
        int coins = economy.PaysFor(Place, good, count);
        return coins > 0 && coins <= spare() ? new StallOffer(good, count, coins, Traded(good)) : null;
    }

    public int Sell(StallOffer seen, Hoard hand, Hoard purse)
    {
        if (hand.Has(seen.good) < seen.count || Answer(seen.good, seen.count) is not { } now || !now.Same(seen)) return 0;
        int paid = economy.Sell(hand, purse, Place, seen.good, seen.count);
        trades[seen.good] = Traded(seen.good) + 1;
        return paid;
    }
}

public sealed class NearCounter : IStall
{
    public static readonly string[] InAHand = { AskPlaces.FlaxGood };

    public readonly NearStall stall;
    readonly CrewAsks asks;

    public NearCounter(CrewAsks asks)
    {
        this.asks = asks;
        NearStall.Settle(asks.economy, asks.worldSeed);
        stall = new NearStall(asks.economy, () => asks.AsksOf(Place).Unpromised);
    }

    public int Place => NearStall.Place;

    public StallMat Mat { get; } = new();

    public bool TookCoconuts => stall.trades.ContainsKey(AskPlaces.CoconutGood);

    public List<StallOffer> ForSale() => stall.ForSale().FindAll(o => Array.IndexOf(InAHand, o.good) >= 0);

    public bool Buy(StallOffer seen, string player)
    {
        asks.economy.ledger.why = $"bought at the near stall: {seen.good}";
        return stall.Buy(seen, asks.Purse(player), new Hoard(HoardKind.Purse));
    }

    public List<StallOffer> Answers(double now)
    {
        var answers = new List<StallOffer>();
        foreach (string good in NearStall.Takes)
            if (stall.Answer(good, Mat.Lying(good, now).Count) is { } answer) answers.Add(answer);
        return answers;
    }

    public List<int> Sell(StallOffer seen, string player, double now)
    {
        var lying = Mat.Lying(seen.good, now);
        if (lying.Count != seen.count) return new List<int>();
        var hand = new Hoard(HoardKind.Purse);
        hand.Add(seen.good, seen.count);
        asks.economy.ledger.why = $"sold at the near stall: {seen.good}";
        return stall.Sell(seen, hand, asks.Purse(player)) > 0 ? Mat.Take(seen.good, seen.count, now) : new List<int>();
    }
}
