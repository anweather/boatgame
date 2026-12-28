// Tonos's one main street (C123, from C121's eye-height read): the way from the quay through the harbour square to the market and on to the wool hall is the plan's main street, wider than any other street, its floor flint set in chalk where the other streets are packed chalk and the lanes a chalk track (the street order as data, CityPlanRules), and fronted by shops and works more than by homes; a kind with no street order (bone) keeps its streets as they were.
using System.Linq;
using NUnit.Framework;

[Category("Long")]
public class CityMainStreetTests
{
    [Test]
    public void TonosHasOneMainStreetFromTheQuayToTheWoolHallWiderThanAnyOtherAndShopFronted()
    {
        CityPlanTests.OnlyInPlay(6, "chalk");
        var plan = CityPlanTests.Settle(6, "chalk").sites.city;
        var read = CityMainStreet.Measure(plan);
        TestContext.Out?.WriteLine($"{plan.name}: {read.length:0} m walked, {read.MainShare * 100f:0}% on the main street; narrowest {read.narrowest:0.#} m, widest other {read.widestOther:0.#} m; fronted {read.FrontedShare * 100f:0}% of {read.measured:0} m, shops and works {read.ShopShare * 100f:0}% of that");
        foreach (var (s, m) in read.pieces) TestContext.Out?.WriteLine($"  {s.name} ({s.rank}{(s.main ? ", main" : "")}, {s.way.halfWidth * 2f:0.#} m): {m:0} m");
        Assert.IsTrue(plan.Rules.Ordered);
        Assert.Greater(read.MainShare, 0.9f, "the walk from the quay to the wool hall is on the main street");
        foreach (var s in plan.streets.Where(s => s.main && !s.island)) Assert.AreEqual(plan.Rules.MainHalf, s.way.halfWidth, 1e-3f, $"{s.name}, the main street, is laid at its width");
        Assert.Less(read.widestOther, plan.Rules.MainHalf * 2f, "no other street is as wide as the main street");
        foreach (var s in plan.streets.Where(s => s.kind != CityStreetKind.Bridge && s.kind != CityStreetKind.Stair))
            Assert.AreEqual(plan.Rules.OrderOf(s).floor, s.floor, $"{s.name} ({s.rank}) has its order's floor");
        Assert.IsTrue(plan.streets.Where(s => s.main).All(s => s.floor == StreetFloor.Set));
        Assert.Greater(read.FrontedShare, 0.29f);
        Assert.Greater(read.ShopShare, 0.5f, "the main street is fronted by shops and works more than by homes");
    }

    [Test]
    public void AKindWithNoStreetOrderKeepsItsStreetsAsTheyWere()
    {
        CityPlanTests.OnlyInPlay(13, "bone");
        var plan = CityPlanTests.Settle(13, "bone").sites.city;
        Assert.IsFalse(plan.Rules.Ordered);
        Assert.IsFalse(plan.streets.Any(s => s.main));
        Assert.IsTrue(plan.streets.All(s => s.floor == StreetFloor.ByRank));
    }
}
