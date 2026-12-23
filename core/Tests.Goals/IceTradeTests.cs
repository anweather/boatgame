// Ice at a market (W24, D57): nothing where it is cold, its worth at home, twice that on the sand coast; each unit sold makes the next worth less; no coin is made and no ice sold twice; a place whose warmth nobody set buys none; and food on ice in the boat's stores keeps longer.
using NUnit.Framework;
using UnityEngine;

public class IceTradeTests
{
    const int Place = 3;

    static Vector2 FromWall(float km) => new Vector2(0f, Warmth.WallLine - km * 1000f);

    static Economy With(Vector2 at, SettlementKind kind, out Settlement s)
    {
        var e = new Economy(1);
        s = e.Add(Settlement.Make(1, Place, kind, new[] { "coconut" }, new[] { "tuna" }));
        s.iceHeatMilli = IceTrade.HeatMilli(at);
        return e;
    }

    static IceStack Stack(float kg)
    {
        var s = new IceStack(new IceBay("bay", Vector3.zero, new Vector3(4f, 2f, 4f), true, true));
        s.Add(IceLump.OfMass(kg));
        return s;
    }

    static (int units, int paid) Sold(Vector2 at, float kg, SettlementKind kind = SettlementKind.City) => IceTrade.Sell(With(at, kind, out _), Place, Stack(kg), new Hoard(HoardKind.Purse));

    [Test]
    public void ThePriceRisesWithTheWarmth()
    {
        Assert.That(IceTrade.Heat(FromWall(0f)), Is.Zero);
        Assert.That(IceTrade.Heat(FromWall(30f)), Is.Zero);
        Assert.That(IceTrade.Heat(World.HomeCentre), Is.EqualTo(1f).Within(1e-4f));
        Assert.That(IceTrade.Heat(FromWall(120f)), Is.EqualTo(2f).Within(1e-4f));
        float before = 0f;
        for (float km = 0f; km <= 120f; km += 2f)
        {
            float heat = IceTrade.Heat(FromWall(km));
            Assert.That(heat, Is.GreaterThanOrEqualTo(before));
            before = heat;
        }
    }

    [Test]
    public void ALoadFetchesTwiceAsMuchOnTheCoastAsAtHomeAndNothingInTheCold()
    {
        Assert.That(Sold(FromWall(20f), 1000f), Is.EqualTo((0, 0)));
        foreach (float kg in new[] { 175f, 1000f, 2000f, 4000f, 8000f })
            TestContext.Out?.WriteLine($"{kg:0} kg: a city at home {Sold(World.HomeCentre, kg).paid}, on the sand coast {Sold(FromWall(120f), kg).paid}; a village at home {Sold(World.HomeCentre, kg, SettlementKind.Village).paid} bronze");
        int home = Sold(World.HomeCentre, 2000f).paid, coast = Sold(FromWall(120f), 2000f).paid;
        Assert.That(home, Is.GreaterThan(100));
        Assert.That(coast, Is.EqualTo(2 * home).Within(0.1 * home));
    }

    [Test]
    public void EachUnitMakesTheNextWorthLess()
    {
        int one = Sold(World.HomeCentre, 200f, SettlementKind.Village).paid, two = Sold(World.HomeCentre, 400f, SettlementKind.Village).paid;
        Assert.That(two, Is.GreaterThan(one));
        Assert.That(two - one, Is.LessThan(one / 2));
    }

    [Test]
    public void TheIceSoldLeavesTheStackAndEveryCoinComesFromTheChest()
    {
        var e = With(World.HomeCentre, SettlementKind.City, out var s);
        var stack = Stack(1010f);
        var purse = new Hoard(HoardKind.Purse) { coins = 7 };
        purse.Add("ice", 2);
        long coins = e.Coins(purse);
        var (units, paid) = IceTrade.Sell(e, Place, stack, purse);
        Assert.That(units, Is.EqualTo(50));
        Assert.That(purse.coins, Is.EqualTo(7 + paid));
        Assert.That(purse.Has("ice"), Is.EqualTo(2));
        Assert.That(s.Stock("ice"), Is.EqualTo(50));
        Assert.That(stack.IceMass, Is.EqualTo(10f).Within(0.1f));
        Assert.That(e.Coins(purse), Is.EqualTo(coins));
        for (int day = 0; day < 20; day++) e.Day();
        Assert.That(s.Stock("ice"), Is.Zero, "it is used and it melts");
    }

    [Test]
    public void AChestPaysOnlyWhatItCanSpareAndTheRestStaysAboard()
    {
        var e = With(World.HomeCentre, SettlementKind.Village, out var s);
        s.chest.coins = e.Reserve(s) + 20;
        var stack = Stack(2000f);
        var (units, paid) = IceTrade.Sell(e, Place, stack, new Hoard(HoardKind.Purse));
        Assert.That(paid, Is.InRange(1, 20));
        Assert.That(stack.IceMass, Is.EqualTo(2000f - units * 20f).Within(0.5f));
    }

    [Test]
    public void APlaceWithNoWarmthSetBuysNoneAndStartsWithNone()
    {
        var s = Settlement.Make(1, Place, SettlementKind.City, new[] { "coconut" }, new[] { "tuna" });
        Assert.That(s.Stock("ice"), Is.Zero);
        Assert.That(Market.Pays(s, "ice"), Is.Zero);
    }

    [Test]
    public void FishOnIceInTheStoresKeepsLonger()
    {
        int Left(float iceKg)
        {
            var p = new Provisions();
            p.Stow("reef snapper", 90);
            for (int day = 0; day < 3; day++) p.Eat(0, iceKg);
            return p.stores.Has("reef snapper");
        }
        int warm = Left(0f), some = Left(60f), iced = Left(90f * 3f * IceKeeps.IcePerKg);
        Assert.That(warm, Is.LessThan(some));
        Assert.That(some, Is.LessThan(iced));
        Assert.That(iced, Is.GreaterThan(70));
    }

    static (int blocks, float kg, int paid) Run(IceStack.Wrap wrap, int most, float toKm)
    {
        var stack = new IceStack(new IceBay("the ship's lower deck", Vector3.zero, new Vector3(3.2f, 1.6f, 1.5f), true, true));
        int blocks = 0;
        while (blocks < most && stack.Bay.Volume - (blocks + 1) * IceLump.HandMass / IceMelt.Density * (1f + IceStack.ShareOf(wrap)) > 0.1f && stack.Add(new IceLump(IceBody.Block(IceLump.HandSide)))) blocks++;
        if (wrap != IceStack.Wrap.None)
        {
            stack.Pack(wrap, IceStack.Needs(wrap, stack.IceMass));
            Assert.That(stack.Packed);
        }
        const double Step = 30.0;
        double played = 0.0;
        for (float km = 0f; km < toKm; km += 20f / 3600f * (float)Step)
        {
            stack.Step(new IceWeather(FromWall(km), Mathf.Repeat((float)(24.0 * GameDay.Of(played)), 24f)), Step);
            played += Step;
        }
        float landed = stack.IceMass;
        return (blocks, landed, IceTrade.Sell(With(FromWall(toKm), SettlementKind.City, out _), Place, stack, new Hoard(HoardKind.Purse)).paid);
    }

    [Test]
    public void AWholeRunInTheShipPacksForTheFarPort()
    {
        foreach (int most in new[] { 80, 1000 })
            foreach (float km in new[] { Warmth.HomeFromWall, Warmth.CoastFromWall })
            {
                var bare = Run(IceStack.Wrap.None, most, km);
                var straw = Run(IceStack.Wrap.Straw, most, km);
                var dust = Run(IceStack.Wrap.Sawdust, most, km);
                TestContext.Out?.WriteLine($"RUN {km:0} km, blocks, kg landed, bronze: bare {bare}, straw {straw}, sawdust {dust}");
                if (km > 100f || most == 80) Assert.That(straw.paid, Is.GreaterThan(bare.paid));
                Assert.That(straw.kg, Is.GreaterThan(0f));
            }
    }
}
