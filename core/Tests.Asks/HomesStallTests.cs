// The ordinary islands' stall (HomesStall): what they make for sale at its price while there is any to spare, what they lack bought and asked for, no coin made or lost.
using NUnit.Framework;

public class HomesStallTests
{
    static (Economy economy, HomesStall stall) Made(string sells = "cheese", string lacks = "flax")
    {
        var economy = new Economy(1);
        HomesStall.Settle(economy, 77, false, 17, sells);
        return (economy, new HomesStall(economy, 77, sells, lacks));
    }

    [Test]
    public void ItSellsWhatThePlaceMakesAndNothingElse()
    {
        var (economy, stall) = Made("baleen combs", "salt");
        var purse = new Hoard(HoardKind.Purse) { coins = 200 };
        var into = new Hoard(HoardKind.Purse);
        var offer = stall.ForSale()[0];
        Assert.AreEqual("baleen combs", offer.good);
        Assert.Greater(offer.coins, 0);
        int before = purse.coins + economy.At(77).chest.coins;
        Assert.IsTrue(stall.Buy(offer, purse, into));
        Assert.AreEqual(1, into.Has("baleen combs"));
        Assert.AreEqual(before, purse.coins + economy.At(77).chest.coins);
        Assert.IsFalse(stall.Buy(offer, purse, into), "an offer is good once");
    }

    [Test]
    public void WhatItLacksIsBoughtAndAskedFor()
    {
        var (economy, stall) = Made();
        Assert.IsNull(stall.Answer("pearl", 1));
        var answer = stall.Answer("flax", 2);
        Assert.IsNotNull(answer);
        var hand = new Hoard(HoardKind.Purse);
        hand.Add("flax", 2);
        var purse = new Hoard(HoardKind.Purse);
        Assert.AreEqual(answer.Value.coins, stall.Sell(answer.Value, hand, purse));
        var ask = stall.Longs("Rath", 0.0, 1000.0);
        Assert.AreEqual("flax", ask.steps[0].what);
        Assert.Greater(ask.reward.coins, Goods.Value("flax") * HomesStall.AsksFor);
        Assert.LessOrEqual(ask.reward.coins, economy.Spare(economy.At(77)));
        ask.state = AskState.Taken;
        Assert.IsTrue(ask.Take(new Deed(DeedKind.Gave, "flax", 77, HomesStall.AsksFor, 1.0)));
        Assert.AreEqual(AskState.Done, ask.state);
    }
}
