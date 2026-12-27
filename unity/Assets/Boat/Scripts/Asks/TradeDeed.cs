using System;
using System.Collections.Generic;
using System.Globalization;

// What a hand closed on at a board, a stall or a heap of fallen coins, as one short text from a player's machine to the host (#1560, #1564), with what the hand saw (StallOffer), and what the host does with it (TradeRound): a token taken, given back or paid, at the board it hangs on and no other (a parcel's puts the parcel in the hand; closed on again with the parcel there, in whoever's hand, it goes back, with none by it is owned up to as lost); a thing for sale bought, which the hand then holds; an answer's coins taken and the things sold; a heap of coins picked up; a chest's lid lifted, a handful taken out of it, an open purse poured into it, a handful taken out of a friend's open palm, a price paid out of one's own and a handful given to a villager (#1563); a villager's token taken or given back and their pay taken from their hand (#1567). Whatever cannot be done does nothing, so a hand that closed too late closes on nothing.
public enum TradeAct { Token = 1, Buy = 2, Sell = 3, Coins = 4, Lid = 5, Fill = 6, Pour = 7, FromPalm = 8, BuyFromPalm = 9, Gift = 10, Hand = 11, Bench = 12, BenchFromPalm = 13 }

public readonly struct TradeDeed
{
    public readonly TradeAct act;
    public readonly int place, count, coins, trade, hand;
    public readonly string what;

    public TradeDeed(TradeAct act, int place, string what, int count, int coins, int trade, int hand)
    {
        this.act = act;
        this.place = place;
        this.what = what ?? "";
        this.count = count;
        this.coins = coins;
        this.trade = trade;
        this.hand = hand;
    }

    public bool NeedsItsStall => act is TradeAct.Token or TradeAct.Buy or TradeAct.Sell or TradeAct.BuyFromPalm;

    public static TradeDeed Of(TradeAct act, int place, StallOffer seen, int hand) => new(act, place, seen.good, seen.count, seen.coins, seen.trade, hand);

    public string Pack() => string.Join(" ", (int)act, place, count, coins, trade, hand, Uri.EscapeDataString(what));

    public static bool Open(string text, out TradeDeed deed)
    {
        deed = default;
        var w = (text ?? "").Split(' ');
        if (w.Length != 7) return false;
        var n = new int[6];
        for (int k = 0; k < n.Length; k++)
            if (!int.TryParse(w[k], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out n[k])) return false;
        if (n[0] < (int)TradeAct.Token || n[0] > (int)TradeAct.BenchFromPalm || n[5] is < 0 or > 1) return false;
        deed = new TradeDeed((TradeAct)n[0], n[1], Uri.UnescapeDataString(w[6]), n[2], n[3], n[4], n[5]);
        return true;
    }
}

public sealed class TradeDone
{
    public bool done;
    public int coins, person = -1;
    public string bought, handed, inHand, said;
    public bool tookBack;
    public Ask ask;
    public readonly List<int> gone = new();
}

public static class TradeRound
{
    public static TradeDone Do(CrewAsks asks, TradeDeed deed, string player, double now, bool parcelBy = false)
    {
        var did = new TradeDone();
        switch (deed.act)
        {
            case TradeAct.Token:
                Token(asks, asks.Find(deed.what), deed.place, player, now, parcelBy, did);
                break;
            case TradeAct.Buy:
            case TradeAct.BuyFromPalm:
                if (!asks.stalls.TryGetValue(deed.place, out var shop)) break;
                var offer = shop.ForSale().Find(o => o.good == deed.what);
                if (offer.good == null || offer.coins != deed.coins || offer.trade != deed.trade || !shop.Buy(offer, player)) break;
                if (shop is HomeStall home) did.gone.AddRange(home.gone);
                did.done = true;
                did.coins = -offer.coins;
                did.bought = offer.good;
                did.said = $"bought {offer}";
                break;
            case TradeAct.Sell:
                if (!asks.stalls.TryGetValue(deed.place, out var stall)) break;
                did.gone.AddRange(stall.Sell(new StallOffer(deed.what, deed.count, deed.coins, deed.trade), player, now));
                if (did.gone.Count == 0) break;
                did.done = true;
                did.coins = deed.coins;
                did.said = $"sold {deed.count} {deed.what} for {Coins.Say(deed.coins)}";
                break;
            case TradeAct.Coins:
                did.coins = asks.hoards.PickUp(asks.hoards.Pile(deed.count), player);
                did.done = did.coins > 0;
                did.said = $"picked up {Coins.Say(did.coins)}";
                break;
            case TradeAct.Lid:
                did.done = asks.hoards.Lid(deed.place, true);
                did.said = $"lifted the lid of box {deed.place}";
                break;
            case TradeAct.Fill:
                Moved(did, asks.hoards.FromBox(deed.place, player), $"took out of box {deed.place}");
                break;
            case TradeAct.Pour:
                Moved(did, asks.hoards.IntoBox(deed.place, player), $"poured into box {deed.place}");
                break;
            case TradeAct.FromPalm:
                Moved(did, asks.hoards.FromPalm(deed.what, player), $"took out of {deed.what}'s palm");
                break;
            case TradeAct.Gift:
                Moved(did, asks.hands.Gift(deed.count, player), $"gave villager {deed.count}");
                break;
            case TradeAct.Bench:
            case TradeAct.BenchFromPalm:
                Bench(asks, deed.act == TradeAct.BenchFromPalm, player, now, did);
                break;
            case TradeAct.Hand:
                Hand(asks, asks.hands.Find(deed.what), player, now, did);
                break;
        }
        return did;
    }

    static void Moved(TradeDone did, int coins, string said)
    {
        did.coins = coins;
        did.done = coins > 0;
        did.said = $"{said}: {Coins.Say(coins)}";
    }

    static void Bench(CrewAsks asks, bool fromAPalm, string player, double now, TradeDone did)
    {
        var bench = asks.bench;
        int had = asks.Purse(player).coins;
        var answer = fromAPalm ? bench.Pour(player, now) : bench.Hand(player, now);
        did.coins = asks.Purse(player).coins - had;
        did.done = did.coins != 0 || answer == SlipPay.Answer.OnYourWord;
        did.said = $"at the wright's bench: {answer}, {Coins.Say(bench.Laid)} lying there";
    }

    static void Hand(CrewAsks asks, Ask job, string player, double now, TradeDone did)
    {
        if (job == null) return;
        did.person = HandAsks.PersonOf(job);
        switch (job.state)
        {
            case AskState.Offered:
                did.done = asks.hands.Take(job, player, now);
                did.said = $"took from villager {did.person}'s hand {job}";
                break;
            case AskState.Taken:
                did.done = asks.hands.GiveUp(job);
                did.said = $"gave back to villager {did.person} {job}";
                break;
            case AskState.Done:
                Moved(did, asks.hands.Pay(job, player), $"was paid by villager {did.person}");
                break;
        }
    }

    static void Token(CrewAsks asks, Ask ask, int place, string player, double now, bool parcelBy, TradeDone did)
    {
        if (ask == null || (ask.state == AskState.Done ? ask.PaysAt : ask.giver) != place) return;
        did.ask = ask;
        switch (ask.state)
        {
            case AskState.Offered:
                did.done = asks.Take(ask, player, now);
                did.said = $"took the ask {ask}";
                if (did.done && Parcels.Is(ask)) did.inHand = Parcels.Good;
                break;
            case AskState.Taken when Parcels.Is(ask) && !parcelBy:
                did.done = asks.OwnUp(ask);
                did.said = $"owned up to a lost parcel, {ask}";
                break;
            case AskState.Taken:
                did.done = asks.GiveUp(ask);
                did.said = $"gave back the ask {ask}";
                did.tookBack = did.done && Parcels.Is(ask);
                break;
            case AskState.Done:
                did.coins = asks.Collect(ask, player, place);
                did.done = did.coins >= 0;
                did.said = $"was paid {Coins.Say(ask.reward.coins)}";
                if (did.done && asks.givesTheRaft && asks.raft.HandOver(RaftEarned.Mat)) did.handed = RaftEarned.MatGood;
                break;
        }
    }
}
