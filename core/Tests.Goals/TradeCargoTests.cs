// What a trade ship at sea carries (#1558): what the closed economy's ship last bought at the port she left, by the day she sailed, the two ways apart, the same however many days have gone by since; and with no economy, or none bought yet, one of the port's own goods by the seed, the same asked twice, not the same every passage, never more than a cargo.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class TradeCargoTests
{
    const int Seed = 1, Rik = 101, Downs = 202;
    static readonly string[] RiksGoods = { "salt", "goat hide", "aloe" }, DownsGoods = { "wool", "grain", "cheese" };

    static Economy TwoCities()
    {
        var e = new Economy(Seed);
        e.Add(new Settlement(Rik, SettlementKind.City, 300, RiksGoods, new[] { "tuna" }));
        e.Add(new Settlement(Downs, SettlementKind.City, 300, DownsGoods, new[] { "cod" }));
        e.Lane(Rik, Downs);
        return e;
    }

    [Test]
    public void WithNoEconomyItIsOneOfThePortsOwnGoods()
    {
        var goods = new HashSet<string>();
        for (int day = -20; day < 60; day++)
        {
            var c = TradeCargo.Of(Seed, null, Rik, Downs, day, RiksGoods);
            Assert.AreEqual(c, TradeCargo.Of(Seed, null, Rik, Downs, day, RiksGoods));
            CollectionAssert.Contains(RiksGoods, c.good);
            Assert.That(c.count, Is.InRange(Trader.LeastStock, Trader.Cargo));
            goods.Add(c.good);
        }
        Assert.AreEqual(RiksGoods.Length, goods.Count, "every good is met on some passage");
    }

    [Test]
    public void WithTheEconomyItIsWhatTheShipLastBoughtThereByTheDaySheSailed()
    {
        var e = TwoCities();
        Assert.AreEqual(TradeCargo.Of(Seed, null, Rik, Downs, 0, RiksGoods), TradeCargo.Of(Seed, e, Rik, Downs, 0, RiksGoods), "nothing bought yet");
        var out_ = new List<TradeCargo>();
        var back = new List<TradeCargo>();
        for (int day = 1; day <= 12; day++)
        {
            e.Day();
            Assert.AreEqual(day, e.day);
            out_.Add(TradeCargo.Of(Seed, e, Rik, Downs, day, RiksGoods));
            back.Add(TradeCargo.Of(Seed, e, Downs, Rik, day, DownsGoods));
        }
        var ship = e.traders.Single();
        Assert.IsTrue(ship.Bought(Rik, 12, out var last));
        Assert.AreEqual(last, out_.Last());
        Assert.IsTrue(ship.Bought(Downs, 12, out var lastBack));
        Assert.AreEqual(lastBack, back.Last());
        Assert.AreNotEqual(out_.Last().good, back.Last().good, "she carries one good out and another home");
        for (int day = 1; day <= 12; day++) Assert.AreEqual(out_[day - 1], TradeCargo.Of(Seed, e, Rik, Downs, day, RiksGoods), "a ship at sea keeps the cargo she sailed with");
    }
}
