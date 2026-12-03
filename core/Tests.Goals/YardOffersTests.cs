using System.Linq;
using NUnit.Framework;

// What each great city's yard offers (C37): the seven shipbuilding cities order, mend and refit; the white grid mends and refits but builds no ship; the hulks mend, buy the crew's old boat for a quarter of her building coins less a tenth of that for each harm, never under an eighth, and sell the parts salvaged from her and the wrecks at half their worth; a refit renews sails and lines and clears the wear; every theme of the island maker has its offer and every theme that orders or mends has a yard in its plan; the table of the nine.
public class YardOffersTests
{
    const int City = 7;

    static (Economy e, Settlement s) Port(int coins = 2000)
    {
        var e = new Economy(1);
        var s = e.Add(new Settlement(City, SettlementKind.City, 900, new[] { "timber", "resin", "flax", "sailcloth" }, new[] { "cod" }));
        s.chest.coins = coins;
        for (int d = 0; d < 3; d++) e.Day();
        return (e, s);
    }

    [Test]
    public void SevenCitiesBuildShipsTheGridMendsAndRefitsAndTheHulksMendBuyAndSalvage()
    {
        Assert.AreEqual(7, YardOffers.Builders.Length);
        foreach (var c in YardOffers.Builders)
            CollectionAssert.AreEquivalent(new[] { YardWork.Order, YardWork.Mend, YardWork.Refit }, YardOffers.Of(c).works, c);
        CollectionAssert.AreEquivalent(new[] { YardWork.Mend, YardWork.Refit }, YardOffers.Of(YardOffers.Grid).works);
        CollectionAssert.AreEquivalent(new[] { YardWork.Mend, YardWork.Buy, YardWork.Salvage }, YardOffers.Of(YardOffers.Hulks).works);
        Assert.AreEqual(9, YardOffers.Cities().Distinct().Count());
        Assert.IsNull(YardOffers.Of("a village"));
        Assert.AreEqual(7, YardOffers.Cities().Count(c => YardOffers.Of(c).Offers(YardWork.Order)));
        Assert.IsTrue(YardOffers.Cities().All(c => YardOffers.Of(c).Offers(YardWork.Mend)), "every great city's yard mends");
    }

    [Test]
    public void EveryThemeHasItsOfferAndEveryYardThatOrdersOrMendsIsInItsPlan()
    {
        CollectionAssert.AreEquivalent(CityThemes.All.Select(t => t.id), YardOffers.Cities());
        foreach (var t in CityThemes.All)
        {
            var offer = YardOffers.Of(t.id);
            Assert.IsNotNull(offer, t.id);
            Assert.IsTrue(t.shipyard && t.Of(BuildingRole.Shipyard) != null, $"{t.id}: a yard in its plan");
            Assert.AreEqual(offer.Offers(YardWork.Order), t.buildsShips, $"{t.id}: the plan and the rules agree where ships are built");
        }
        Assert.AreEqual(CityThemes.Pontoon, CityThemes.All.First(t => t.id == CityThemes.Giant).Of(BuildingRole.Shipyard).name, "the giant's yard is its floating pontoon");
    }

    [Test]
    public void AShipIsOrderedOnlyWhereTheYardBuildsShips()
    {
        var (e, _) = Port();
        var journal = new Journal();
        for (int k = 0; k < 5; k++)
        {
            var a = new Ask { id = $"s{k}", giver = City };
            a.steps.Add(new AskStep { kind = DeedKind.Reached, where = City });
            a.reward.standing = 1;
            journal.Take(a, 0);
            journal.Record(new Deed(DeedKind.Reached, "", City, 1, 1));
            journal.Claim(a, City, new Hoard(HoardKind.Purse));
        }
        Hoard Box()
        {
            var b = new Hoard(HoardKind.Strongbox) { coins = 650 };
            b.Add(ShipPrice.Timber, 10);
            b.Add(ShipPrice.Resin, 6);
            b.Add(ShipPrice.WovenSail, 3);
            return b;
        }
        foreach (var c in YardOffers.Cities())
        {
            var yard = new Shipyard(City, null, null, YardOffers.Of(c));
            var box = Box();
            bool builds = YardOffers.Of(c).Offers(YardWork.Order);
            Assert.AreEqual(builds, yard.Order(City, journal, box, box, 0.0), c);
            Assert.AreEqual(builds ? 50 : 650, box.coins, c);
            if (!builds)
            {
                Assert.AreEqual(Shipyard.NoShipsBuilt, yard.Lacks(City, journal, Box(), Box()), c);
                Assert.AreEqual(-1, yard.CostOf(e, City, journal, Box()), c);
            }
        }
    }

    [Test]
    public void ARefitRenewsTheSailsAndLinesAndClearsTheWear()
    {
        var (e, s) = Port();
        var kit = new Hoard(HoardKind.Strongbox);
        foreach (var (good, count) in YardOffers.RefitGoods(Shipyard.ShipSize)) kit.Add(good, count);
        var grid = new Shipyard(City, null, null, YardOffers.Of(YardOffers.Grid));
        int cost = grid.RefitCost(e, kit, Shipyard.ShipSize);
        Assert.AreEqual(YardOffers.RefitHours(Shipyard.ShipSize) * Shipyard.AnHour, cost, "her own cloth and flax: the hours alone");
        var wear = new Wear(Shipyard.ShipSize) { days = 5 };
        var payer = new Hoard(HoardKind.Strongbox) { coins = 100 };
        int chest = s.chest.coins;
        Assert.AreEqual(cost, grid.Refit(e, City, payer, kit, Shipyard.ShipSize, wear));
        Assert.AreEqual(0, wear.days);
        Assert.AreEqual(100 - cost, payer.coins);
        Assert.AreEqual(chest + cost, s.chest.coins);
        Assert.AreEqual(0, kit.Has(ShipPrice.Sailcloth) + kit.Has(YardOffers.Flax));
        Assert.AreEqual(-1, grid.Refit(e, City + 1, payer, kit, Shipyard.ShipSize), "only at the yard");
        var hulks = new Shipyard(City, null, null, YardOffers.Of(YardOffers.Hulks));
        Assert.AreEqual(-1, hulks.RefitCost(e, kit, Shipyard.ShipSize), "the hulks do not refit");
        Assert.Greater(hulks.MendCost(e, kit, Harm.Holed, Shipyard.ShipSize), 0, "the hulks mend");
        Assert.AreEqual(Shipyard.CostOf(e, kit, City, Harm.Holed, Shipyard.ShipSize), grid.MendCost(e, kit, Harm.Holed, Shipyard.ShipSize), "a yard mends at the one price");
    }

    [Test]
    public void TheHulksBuyAnOldBoatForAQuarterLessATenthAHarmAndSellHerParts()
    {
        Assert.AreEqual(Coins.Of(1, 5, 0), YardOffers.BuyPrice(Build.Ship, 0));
        Assert.AreEqual(Coins.Of(1, 3, 5), YardOffers.BuyPrice(Build.Ship, 1));
        Assert.AreEqual(Coins.Of(1, 2, 0), YardOffers.BuyPrice(Build.Ship, 2));
        Assert.AreEqual(Coins.Of(0, 7, 5), YardOffers.BuyPrice(Build.Ship, 9), "never under an eighth");
        Assert.AreEqual(7, YardOffers.BuyPrice(Build.Canoe, 0));
        var (e, s) = Port();
        var hulks = new Shipyard(City, null, null, YardOffers.Of(YardOffers.Hulks));
        CollectionAssert.AreEquivalent(YardOffers.HulksStock.Select(x => (x.good, hulks.salvage.Has(x.good))), YardOffers.HulksStock, "the wrecks warped in");
        var crew = new Hoard(HoardKind.Strongbox);
        int chest = s.chest.coins;
        Assert.AreEqual(Coins.Of(1, 3, 5), hulks.BuyOld(e, City, Build.Ship, 1, crew));
        Assert.AreEqual(Coins.Of(1, 3, 5), crew.coins);
        Assert.AreEqual(chest - Coins.Of(1, 3, 5), s.chest.coins);
        Assert.AreEqual(8 + 6, hulks.salvage.Has(ShipPrice.Timber), "her timber broken out");
        Assert.AreEqual(3, hulks.salvage.Has(YardOffers.OldAnchor));
        Assert.AreEqual(Goods.Value(ShipPrice.Timber) / 2, YardOffers.SalvagePrice(ShipPrice.Timber));
        int cost = hulks.SalvageCost(ShipPrice.Timber, 4);
        Assert.AreEqual(4 * YardOffers.SalvagePrice(ShipPrice.Timber), cost);
        var into = new Hoard(HoardKind.Strongbox);
        Assert.AreEqual(cost, hulks.BuySalvage(e, City, crew, into, ShipPrice.Timber, 4));
        Assert.AreEqual(4, into.Has(ShipPrice.Timber));
        Assert.AreEqual(10, hulks.salvage.Has(ShipPrice.Timber));
        Assert.AreEqual(-1, hulks.SalvageCost(YardOffers.OldAnchor, 4), "no more than the yard has broken");
        var poor = Port(10).e;
        Assert.AreEqual(-1, hulks.BuyOld(poor, City, Build.Ship, 0, crew), "a chest that cannot pay buys nothing");
        foreach (var c in YardOffers.Builders.Append(YardOffers.Grid))
        {
            var yard = new Shipyard(City, null, null, YardOffers.Of(c));
            Assert.AreEqual(-1, yard.BuyOld(e, City, Build.Ship, 0, crew), c);
            Assert.AreEqual(-1, yard.SalvageCost(ShipPrice.Timber, 1), c);
            Assert.AreEqual(0, yard.salvage.Has(ShipPrice.Timber), c);
        }
    }

    [Test]
    public void TheNineYardsTable()
    {
        var (e, _) = Port();
        var none = new Hoard(HoardKind.Strongbox);
        TestContext.Out?.WriteLine("| city | order | mend (holed, the ship) | refit (the ship) | buy (the ship, sound) | salvage (timber) |");
        foreach (var c in YardOffers.Cities())
        {
            var y = new Shipyard(City, null, null, YardOffers.Of(c));
            string Say(int n) => n < 0 ? "no" : Coins.Say(n);
            TestContext.Out?.WriteLine($"| {c} | {(y.Offers(YardWork.Order) ? Coins.Say(ShipPrice.Default.coins) + " and her goods" : "no")} | {Say(y.MendCost(e, none, Harm.Holed, Shipyard.ShipSize))} | {Say(y.RefitCost(e, none, Shipyard.ShipSize))} | {Say(y.BuyPrice(Build.Ship, 0))} | {Say(y.SalvageCost(ShipPrice.Timber, 1))} |");
            Assert.AreEqual(y.Offers(YardWork.Refit), y.RefitCost(e, none, Shipyard.ShipSize) > 0, c);
        }
    }
}
