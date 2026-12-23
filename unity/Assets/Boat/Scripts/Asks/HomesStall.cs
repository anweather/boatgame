using System;
using System.Collections.Generic;

// The stall of an ordinary island's farmstead, hamlet or small village (HomesReason: what they make and what they lack), as home's is (HomeStall) and by the core's own rules: what they make for sale at its price while there is any to spare; and what a crew lays on its table answered with the coins they would pay for the lot, never more than their chest can spare. What they lack is the one thing they ask for, an ask like any other (Longs) that pays half as much again as it is worth when it is brought. Each place is one settlement of the crew's one economy (Settle), with as many people as live there. Not in play: home's half is not either (CrewAsks is called by nothing yet).
public sealed class HomesStall
{
    public const int LongsMilli = 1500, AsksFor = 6;

    public static readonly string[] Always = { "timber", "resin", "flax", "salt", "coconut", "salted fish", AskPlaces.FishGood };

    public readonly int place;
    public readonly string sells, lacks;
    readonly Economy economy;
    readonly Dictionary<string, int> trades = new(StringComparer.Ordinal);

    public HomesStall(Economy economy, int place, string sells, string lacks)
    {
        this.economy = economy;
        this.place = place;
        this.sells = sells;
        this.lacks = lacks;
    }

    public static Settlement Settle(Economy economy, int place, bool farmstead, int people, string sells) => economy.At(place) ?? economy.Add(new Settlement(place, farmstead ? SettlementKind.Farmstead : SettlementKind.SmallVillage, people, new[] { sells }, new[] { AskPlaces.FishGood }) { weaves = false });

    Settlement Here => economy.At(place);

    int Traded(string good) => trades.TryGetValue(good, out int n) ? n : 0;

    public List<StallOffer> ForSale()
    {
        var offers = new List<StallOffer>();
        if (Barter.Spare(Here, sells) > 0) offers.Add(new StallOffer(sells, 1, economy.CostOf(place, sells, 1), Traded(sells)));
        return offers;
    }

    public bool Buy(StallOffer seen, Hoard purse, Hoard into)
    {
        if (purse.coins < seen.coins || !ForSale().Exists(o => o.Same(seen))) return false;
        if (economy.Buy(purse, into, place, seen.good, seen.count) != seen.count) return false;
        trades[seen.good] = Traded(seen.good) + 1;
        return true;
    }

    public StallOffer? Answer(string good, int count)
    {
        if (count <= 0 || good != lacks && Array.IndexOf(Always, good) < 0) return null;
        int coins = economy.PaysFor(place, good, count);
        return coins > 0 && coins <= economy.Spare(Here) ? new StallOffer(good, count, coins, Traded(good)) : null;
    }

    public int Sell(StallOffer seen, Hoard hand, Hoard purse)
    {
        if (hand.Has(seen.good) < seen.count || Answer(seen.good, seen.count) is not { } now || !now.Same(seen)) return 0;
        int paid = economy.Sell(hand, purse, place, seen.good, seen.count);
        trades[seen.good] = Traded(seen.good) + 1;
        return paid;
    }

    public Ask Longs(string placeName, double now, double lasts)
    {
        int coins = Math.Min(economy.Spare(Here), Goods.Value(lacks) * AsksFor * LongsMilli / 1000);
        var ask = new Ask { id = $"home {place} {lacks}", archetype = "fetch", by = placeName, giver = place, offered = now, lasts = lasts, until = now + lasts, words = $"We have no {lacks}." };
        ask.steps.Add(new AskStep { kind = DeedKind.Gave, what = lacks, where = place, need = AsksFor });
        ask.reward.coins = coins;
        return ask;
    }
}
