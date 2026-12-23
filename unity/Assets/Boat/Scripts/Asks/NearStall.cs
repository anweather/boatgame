using System;
using System.Collections.Generic;

// The near village's stall (#1571, D61), as home's is (HomeStall) and by the core's own rules for this village (Settlement.Near): salt and flax for sale while there is any to spare, each with its price in coins; and what a crew lays on its table answered with the coins the village would pay for the lot, the things it has none of and what every place wants, never more than its chest can spare. Its village is one settlement of the crew's one economy (Settle), so what is sold here is dearer at home. Not in play: home's half is not either (CrewAsks is called by nothing yet); the table and the board stand in the village at their places (HomePieceKind.Stall, AskBoard) for the hands to come to.
public sealed class NearStall
{
    public const int Place = AskPlaces.Near;

    public static readonly string[] Sells = Settlement.NearVillageGoods;
    public static readonly string[] Takes = { AskPlaces.CoconutGood, "salted fish", AskPlaces.FishGood, AskPlaces.ResinGood, "timber" };

    readonly Economy economy;
    readonly Dictionary<string, int> trades = new(StringComparer.Ordinal);

    public NearStall(Economy economy) => this.economy = economy;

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
        return coins > 0 && coins <= economy.Spare(Village) ? new StallOffer(good, count, coins, Traded(good)) : null;
    }

    public int Sell(StallOffer seen, Hoard hand, Hoard purse)
    {
        if (hand.Has(seen.good) < seen.count || Answer(seen.good, seen.count) is not { } now || !now.Same(seen)) return 0;
        int paid = economy.Sell(hand, purse, Place, seen.good, seen.count);
        trades[seen.good] = Traded(seen.good) + 1;
        return paid;
    }
}
