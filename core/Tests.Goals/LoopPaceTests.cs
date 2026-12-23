// The loop's pace (K17, the user's ruling of 2026-11-25): the asks' deadlines and the fish's keeping in minutes of play (fresh fish about 90), a job paid a bronze a minute of the slowest boat that can do it and four times that past the canoe's reach, and the ship ordered only at the nearest great city's shipyard.
using System.Collections.Generic;
using NUnit.Framework;

public class LoopPaceTests
{
    sealed class Sea : IAskWorld
    {
        public float km = 6f;
        public bool sighted = true;
        public string fish = "tuna";
        public IReadOnlyList<int> Near(int place, int most) => new[] { 1, 2 };
        public bool Charted(int place) => true;
        public bool Sighted(int place) => sighted;
        public bool Peopled(int place) => true;
        public string[] GoodsOf(int place) => new[] { "timber" };
        public string[] FishOf(int place) => new[] { fish };
        public string[] BeastsOf(int place) => new string[0];
        public string[] WrecksOf(int place) => new string[0];
        public float KmBetween(int a, int b) => a == b ? 0f : km;
    }

    static Ask Made(Archetype kind, Sea sea, int day = 3) => kind.Make(new AskSeed(1, 1, day, 0), sea);

    [Test]
    public void ABoardsDayIsTheGamesDayOfPlay()
    {
        Assert.AreEqual(1200.0, AskPace.Default.DaySeconds);
        Assert.AreEqual(3 * 1200.0, Made(new CarryAsk(), new Sea()).offered);
    }

    [Test]
    public void FreshFishKeepNinetyMinutesOfPlay()
    {
        Assert.IsFalse(Goods.Spoiled("tuna", 100.0, 100.0 + 89 * 60.0));
        Assert.IsTrue(Goods.Spoiled("tuna", 100.0, 100.0 + 91 * 60.0));
        Assert.IsFalse(Goods.Spoiled("salted fish", 0.0, 1e7));
        Assert.IsFalse(Goods.Spoiled("glow moss", 0.0, 269 * 60.0));
        Assert.IsTrue(Goods.Spoiled("glow moss", 0.0, 271 * 60.0));
    }

    [Test]
    public void AFeastWaitsAsLongAsItsFishKeep()
    {
        var a = Made(new CatchAsk(), new Sea());
        Assert.AreEqual(Goods.FreshFishMinutes, (a.until - a.offered) / 60.0, 1e-6);
        StringAssert.Contains("tonight", a.words);
        var unlisted = Made(new CatchAsk(), new Sea { fish = "grouper" });
        Assert.AreEqual(Goods.FreshFishMinutes, (unlisted.until - unlisted.offered) / 60.0, 1e-6, "a fish the goods do not list keeps as a fresh fish");
    }

    [Test]
    public void AJobPaysABronzeAMinuteOfTheSlowestBoatThatCanDoIt()
    {
        var p = AskPace.Default;
        Assert.AreEqual(AskBoat.Raft, p.SlowestThatCan(6f));
        Assert.AreEqual(AskBoat.Canoe, p.SlowestThatCan(20f));
        Assert.AreEqual(AskBoat.Ship, p.SlowestThatCan(30f));
        Assert.AreEqual((int)(6000.0 / 1.7 / 60.0), p.Pays(6f));
        Assert.AreEqual((int)(20000.0 / 2.6 / 60.0), p.Pays(20f));
        Assert.AreEqual(p.Pays(6f) + 10, Made(new CarryAsk(), new Sea()).reward.coins);
        Assert.AreEqual(p.Pays(6f) * 2, Made(new FindAsk(), new Sea { sighted = false }).reward.coins);
    }

    [Test]
    public void FarWorkOnlyTheShipCanDoPaysFourTimesTheRate()
    {
        var p = AskPace.Default;
        Assert.AreEqual(1f, p.Rate(25f));
        Assert.AreEqual(4f, p.Rate(25.1f));
        Assert.AreEqual((int)(30000.0 / 4.8 / 60.0 * 4.0), p.Pays(30f));
        Assert.Greater(p.Pays(30f), 2 * p.Pays(24f), "a far job pays more than the longest canoe job");
        Assert.AreEqual(p.Pays(30f) + 10, Made(new CarryAsk(), new Sea { km = 30f }).reward.coins);
    }

    [Test]
    public void AFerryAndARaceRunOnTheBoatsMinutes()
    {
        var p = AskPace.Default;
        var ferry = Made(new FerryAsk(), new Sea());
        Assert.AreEqual(2.0 * 6000.0 / 1.7 + 600.0, ferry.until - ferry.offered, 0.01);
        var race = Made(new RaceAsk(), new Sea());
        Assert.IsTrue(double.IsPositiveInfinity(race.until), "a race nobody has taken runs on no clock");
        double taken = race.offered + 900.0;
        Assert.IsTrue(new Journal().Take(race, taken));
        Assert.AreEqual(2.0 * 6000.0 / 1.7 * 2.0, race.until - taken, 0.01, "twice the fair time there and back, from when it is taken");
        Assert.AreEqual(p.Pays(6f) * 2, race.reward.coins);
        Assert.Less((ferry.until - ferry.offered) / 60.0, 150.0, "a ferry's deadline is in minutes of play, not hours");
    }

    [Test]
    public void EveryDeadlineIsMinutesOfPlay()
    {
        var sea = new Sea();
        foreach (var kind in Archetype.All)
            for (int day = 0; day < 10; day++)
            {
                var a = kind.Make(new AskSeed(1, 1, day, 0), sea);
                if (a == null || double.IsInfinity(a.DueBy(a.offered))) continue;
                double minutes = (a.DueBy(a.offered) - a.offered) / 60.0;
                Assert.Less(minutes, 4 * 60.0, $"{a.archetype}: {minutes:0} min");
            }
    }

    [Test]
    public void ThePaceIsASetting()
    {
        var slow = new AskPace { bronzeAMinute = 2f, dayMinutes = 30f };
        var a = new CarryAsk().Make(new AskSeed(1, 1, 2, 0, slow), new Sea());
        Assert.AreEqual(2 * 1800.0, a.offered);
        Assert.AreEqual(slow.Pays(6f) + 10, a.reward.coins);
        Assert.AreEqual(2 * AskPace.Default.Pays(6f), slow.Pays(6f), 1);
    }

    static (Journal journal, Hoard purse) Ready(int city, int standing)
    {
        var journal = new Journal();
        for (int k = 0; k < standing; k++)
        {
            var a = new Ask { id = $"s{k}", giver = city };
            a.steps.Add(new AskStep { kind = DeedKind.Reached, where = city });
            a.reward.standing = 1;
            journal.Take(a, 0);
            journal.Record(new Deed(DeedKind.Reached, "", city, 1, 1));
            journal.Claim(a, city, new Hoard(HoardKind.Purse));
        }
        var purse = new Hoard(HoardKind.Strongbox) { coins = 650 };
        purse.Add(ShipPrice.Timber, 10);
        purse.Add(ShipPrice.Resin, 6);
        purse.Add(ShipPrice.WovenSail, 3);
        return (journal, purse);
    }

    [Test]
    public void TheShipIsOrderedOnlyAtTheCitysShipyard()
    {
        const int city = 7, home = 0;
        var yard = new Shipyard(city);
        var (journal, box) = Ready(city, 5);
        Assert.IsFalse(yard.Order(home, journal, box, box, 0.0), "not at home");
        Assert.AreEqual(650, box.coins, "nothing paid at home");
        Assert.IsTrue(yard.Order(city, journal, box, box, 100.0));
        Assert.AreEqual(50, box.coins);
        Assert.AreEqual(0, box.Has(ShipPrice.Timber) + box.Has(ShipPrice.Resin) + box.Has(ShipPrice.WovenSail));
        Assert.IsFalse(yard.Order(city, journal, box, box, 200.0), "one ship a yard");
        Assert.IsFalse(yard.Launch(city, 100.0 + 19 * 60.0), "still building");
        Assert.IsFalse(yard.Launch(home, 100.0 + 21 * 60.0), "launched at the city's quay");
        Assert.IsTrue(yard.Launch(city, 100.0 + 21 * 60.0));
        Assert.AreEqual(ShipOrderState.Launched, yard.state);
    }

    [Test]
    public void TheShipNeedsTheCitysStandingAndThePriceWhole()
    {
        const int city = 7;
        var yard = new Shipyard(city);
        var (journal, box) = Ready(city, 4);
        StringAssert.Contains("standing 5", yard.Lacks(city, journal, box, box));
        Assert.IsFalse(yard.Order(city, journal, box, box, 0.0));
        (journal, box) = Ready(city, 5);
        box.Take(ShipPrice.WovenSail, 1);
        StringAssert.Contains("woven sail", yard.Lacks(city, journal, box, box));
        Assert.IsFalse(yard.Order(city, journal, box, box, 0.0));
        Assert.AreEqual(650, box.coins, "nothing taken when one thing lacks");
        Assert.AreEqual(10, box.Has(ShipPrice.Timber));
    }
}
