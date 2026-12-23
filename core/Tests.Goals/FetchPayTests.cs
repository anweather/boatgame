using System.Linq;
using NUnit.Framework;

// What a fetch pays for its goods (#1658): the way there, and for the goods no more than the asker's own market charges, so cider the city sells for a few bronze is never paid for as if it were rare; a good the place is short of pays as before; none is asked for what the place's own stall sells, the game saying what lies on it; the other kinds of ask are left alone, and without the rule a fetch pays as it did.
public class FetchPayTests
{
    const int Place = 7, Trip = 60;

    static Economy City(int cider)
    {
        var e = new Economy(1) { askShareMilli = 1000 };
        var s = e.Add(new Settlement(Place, SettlementKind.City, 300, new[] { "grain" }, new[] { "cod" }));
        s.chest.coins = 100000;
        s.chest.Add("spiced cider", cider);
        return e;
    }

    static Ask Fetch(string good, int count, string kind = FetchAsk.Kind)
    {
        var a = new Ask { id = "a", archetype = kind, giver = Place };
        a.steps.Add(new AskStep { kind = DeedKind.Gave, what = good, where = Place, need = count });
        a.reward.coins = Trip + FetchAsk.ForGoods(good, count);
        return a;
    }

    [Test]
    public void TheGoodsPayNoMoreThanTheAskersOwnMarketCharges()
    {
        foreach (int stock in new[] { 0, 5, 20, 40, 80 })
        {
            var e = City(stock);
            var a = Fetch("spiced cider", 10);
            int charges = Market.Price(e.At(Place), "spiced cider");
            e.Offer(a);
            Assert.AreEqual(Trip + System.Math.Min(FetchAsk.ForGoods("spiced cider", 10), 10 * charges), a.reward.coins, $"{stock} in stock at {charges} each");
            TestContext.Out?.WriteLine($"{stock} cider in stock, sold at {charges}: ten fetched pay {a.reward.coins}, {Trip} of it for the way");
        }
        var plenty = City(80);
        var paid = Fetch("spiced cider", 10);
        plenty.Offer(paid);
        Assert.Less(paid.reward.coins, Trip + 100);
    }

    [Test]
    public void NoneIsAskedForWhatThePlacesOwnStallSells()
    {
        var e = City(20);
        Assert.IsTrue(e.SellsItself(Fetch("spiced cider", 10)));
        Assert.IsFalse(e.SellsItself(Fetch("spiced cider", 19)), "its stall holds eighteen to sell");
        Assert.IsFalse(e.SellsItself(Fetch("pearl", 1)));
        Assert.IsFalse(e.SellsItself(Fetch("spiced cider", 10, "gather")), "a gathering is paid for its work");
        e.onTheStall = (_, _) => 0;
        Assert.IsFalse(e.SellsItself(Fetch("spiced cider", 10)), "what is not laid out is not sold");
    }

    [Test]
    public void OnlyAFetchIsCappedAndOnlyByTheRule()
    {
        var e = City(80);
        var gather = Fetch("spiced cider", 10, "gather");
        int before = gather.reward.coins;
        e.Offer(gather);
        Assert.AreEqual(before, gather.reward.coins);
        e.marketCapsPay = false;
        var fetch = Fetch("spiced cider", 10);
        e.Offer(fetch);
        Assert.AreEqual(before, fetch.reward.coins);
    }
}
