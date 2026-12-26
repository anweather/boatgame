using System;
using System.Linq;
using NUnit.Framework;

// A storm along a stream (StormGround, BankKept, #1770), on the made dome of LongAgesTests: it cuts the soil and never past its bound, storm on storm; the sea fills the beach again and the bank stays cut; a kept bank holds where a forsaken one is lost; the same steps give the same ground.
public class StormGroundTests
{
    static readonly Lazy<(StreamBeds beds, int[] island, int which)> Land = new Lazy<(StreamBeds, int[], int)>(() =>
    {
        var beds = new StreamBeds(new LongAges(LongAgesTests.Dome()), 12000.0);
        int which = Enumerable.Range(0, beds.all.Count).Where(k => beds.all[k].into < 0).OrderByDescending(k => beds.all[k].many).First();
        return (beds, beds.Whole(), which);
    });

    static StormGround Of(int kept)
    {
        var (beds, island, which) = Land.Value;
        return new StormGround(beds, island, which, 170, StormGround.Town(beds.all[which], kept, 7));
    }

    static StormGround After(int kept, int storms = 1)
    {
        var s = Of(kept);
        for (int n = 0; n < storms; n++)
            for (int k = 0; k < 40; k++) s.Step(StormGround.Flood(k, 40));
        return s;
    }

    static double Lost(StormGround s) => Enumerable.Range(0, s.many).Where(i => Math.Abs(s.off[i]) > s.half[s.station[i]] && s.station[i] + s.first >= s.kept.from + 2 && s.station[i] + s.first <= s.kept.to - 2 && s.start[i] - s.ground[i] > WaterCuts.One / 4).Count() / 4.0;

    [Test]
    public void TheSameStepsGiveTheSameGround() => Assert.That(After(130).ground, Is.EqualTo(After(130).ground));

    [Test]
    public void TenStormsCutNoDeeperThanTheBound()
    {
        var s = After(0, 10);
        int past = Enumerable.Range(0, s.many).Count(i => s.ground[i] < s.least[i]);
        double deepest = Enumerable.Range(0, s.many).Max(i => s.start[i] - (double)s.ground[i]) / WaterCuts.One;
        TestContext.Out?.WriteLine($"ten storms: the deepest cut {deepest:0.00} m");
        Assert.That(past, Is.Zero);
        Assert.That(deepest, Is.InRange(0.3, 1.31));
    }

    [Test]
    public void AKeptBankHoldsAndAForsakenOneGoes()
    {
        double kept = Lost(After(256)), let = Lost(After(130)), forsaken = Lost(After(0));
        TestContext.Out?.WriteLine($"the town's bank loses {kept:0.0} m2 kept, {let:0.0} let go, {forsaken:0.0} forsaken");
        Assert.That(kept, Is.LessThan(1.0));
        Assert.That(let, Is.GreaterThanOrEqualTo(kept));
        Assert.That(forsaken, Is.GreaterThan(kept + 5.0).And.GreaterThan(let));
    }

    [Test]
    public void TheWeakestPieceGoesFirstAndNoneComesBack()
    {
        int last = int.MaxValue;
        foreach (int kept in new[] { 256, 200, 150, 100, 50, 0 })
        {
            var bank = new BankKept(10, 36, kept, 7);
            int stands = Enumerable.Range(10, 27).Sum(k => (bank.Stands(k, true, 0) ? 1 : 0) + (bank.Stands(k, false, 1) ? 1 : 0));
            Assert.That(stands, Is.LessThanOrEqualTo(last));
            last = stands;
        }
        Assert.That(last, Is.Zero);
    }

    [Test]
    public void TheSeaFillsTheBeachAgainAndTheBankStays()
    {
        var s = After(0);
        var after = (int[])s.ground.Clone();
        for (int d = 0; d < 6; d++) s.Day();
        bool Beach(int i) => s.station[i] > s.mouth - StormGround.BeachBack && s.station[i] <= s.mouth && s.start[i] < WaterCuts.One;
        double Cut(int[] g, Func<int, bool> of) => Enumerable.Range(0, s.many).Where(of).Sum(i => Math.Max(0.0, s.start[i] - (double)g[i]));
        Assert.That(Cut(s.ground, Beach), Is.LessThan(Cut(after, Beach) * 0.25));
        bool Bank(int i) => Math.Abs(s.off[i]) > s.half[s.station[i]] && s.station[i] < s.mouth - StormGround.BeachBack - 1;
        Assert.That(Cut(s.ground, Bank), Is.EqualTo(Cut(after, Bank)));
    }

    [Test]
    public void TheHoursOfAStormFollowFromTheClock()
    {
        var hill = new Catchment(150000f, new[] { 0.02f, 0.05f, 0.09f, 0.14f, 0.2f, 0.2f, 0.14f, 0.09f, 0.05f, 0.02f }, UnityEngine.Vector2.zero);
        Func<double, float> rain = t => t >= 36000.0 && t < 36000.0 + 38 * 60.0 ? 1f : 0f;
        long from = StormHours.SlotOf(36000.0);
        var ran = Enumerable.Range(-2, 144).Select(k => StormHours.Ran(hill, rain, from + k)).ToArray();
        TestContext.Out?.WriteLine($"38 minutes of full rain, a minute a step: {ran.Count(StormHours.Cuts)} steps cut, of {string.Join(" ", ran)}");
        Assert.That(ran.Take(2), Is.All.LessThan(StormHours.Digs));
        Assert.That(ran.Max(), Is.GreaterThanOrEqualTo(14));
        Assert.That(ran.Count(StormHours.Cuts), Is.InRange(36, 60));
        Assert.That(ran.Last(), Is.LessThan(StormHours.Digs));
    }

    [Test]
    public void NothingIsMadeOfNothing()
    {
        var s = After(130);
        double less = Enumerable.Range(0, s.many).Sum(i => s.start[i] - (double)s.ground[i]);
        Assert.That(s.cutAll, Is.GreaterThan(0.0));
        Assert.That(less, Is.GreaterThanOrEqualTo(0.0).And.LessThanOrEqualTo(s.cutAll));
    }
}
