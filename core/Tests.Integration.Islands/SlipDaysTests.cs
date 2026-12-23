using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The ship on the city's slip by the world's clock (SlipDays, #1655): with her story alone she stands as the yard's own rules say (Shipyard.Standing, Rising), a second machine and a loaded save the same in the middle of a stage; a crew that never pays the third piece finds her greyer and the wright silent; she is launched only whole and by day; the wright never praises her before; and a city's own yard, cleared for her, still says where a ship lies.
public class SlipDaysTests
{
    static ShipStory Paid(params double[] at)
    {
        var s = new ShipStory();
        foreach (double t in at) s.PayAPiece("chalk", t);
        return s;
    }

    [Test]
    public void SheStandsAsTheYardsRulesSay()
    {
        var yard = new Shipyard(7);
        yard.paidAt.AddRange(new[] { 100.0, 150.0, 2000.0 });
        var story = Paid(100.0, 150.0, 2000.0);
        for (double now = 0.0; now < 3000.0; now += 13.0)
        {
            var d = new SlipDays(story.PaidAt, now);
            if (now >= 100.0) Assert.AreEqual(yard.Standing(now), d.standing, $"{now}");
            Assert.AreEqual(d.standing == 0, d.Unlaid);
            if (now > 2000.0) Assert.AreEqual(yard.Rising(now), d.rising, $"{now}");
            var loaded = new SlipDays(ShipStory.Parse(story.Text).PaidAt, now);
            Assert.AreEqual((d.standing, d.rising, d.building, d.lastWork), (loaded.standing, loaded.rising, loaded.building, loaded.lastWork), $"{now}: saved in the middle of a stage");
        }
    }

    [Test]
    public void NeverPaidAgainSheGreysAndTheWrightIsSilent()
    {
        var story = Paid(10.0, 20.0);
        int last = 0;
        for (double now = 1000.0; now < 5e4; now += 500.0)
        {
            var d = new SlipDays(story.PaidAt, now);
            Assert.AreEqual(2, d.standing);
            int greyed = SlipGrowth.Greyed(now - d.lastWork, d.Whole);
            Assert.GreaterOrEqual(greyed, last);
            last = greyed;
        }
        Assert.AreEqual(SlipGrowth.GreySteps, last);
        Assert.IsNotNull(SlipWords.Said(SlipMoment.Sticks, 2));
        Assert.IsNull(SlipWords.Said(SlipMoment.Sticks, 2, 1));
        story.PayAPiece("chalk", 6e4);
        Assert.IsTrue(new SlipDays(story.PaidAt, 6.001e4).building, "paid again, she is worked on again");
        Assert.AreEqual(0, SlipGrowth.Greyed(9e6, new SlipDays(Paid(1, 2, 3, 4, 5).PaidAt, 9e6).Whole), "whole, she only waits");
    }

    static bool May(ShipStory story, double now, float hour) => SlipGrowth.MayLaunch(story, new SlipDays(story.PaidAt, now).Whole, hour);

    [Test]
    public void SheIsLaunchedWholeByDayAndOnce()
    {
        var story = Paid(1, 2, 3, 4, 5);
        Assert.IsFalse(May(story, 100.0, 12f));
        Assert.IsFalse(May(story, 9000.0, 23f));
        Assert.IsTrue(May(story, 9000.0, 12f));
        story.Launch(9000.0, Vector3.one, 90f);
        Assert.IsFalse(May(story, 9100.0, 12f));
    }

    [Test]
    public void TheWrightHasAWordForEachMomentAndNoPraiseBeforeTheLaunch()
    {
        foreach (SlipMoment m in System.Enum.GetValues(typeof(SlipMoment)))
        {
            string said = SlipWords.Said(m);
            Assert.IsNotNull(said, m.ToString());
            Assert.IsFalse(said.Any(char.IsDigit) || said.Contains("!"), said);
            if (m != SlipMoment.Afloat) Assert.IsFalse(said.Contains("do.") || said.Contains("fine") || said.Contains("beautiful"), said);
        }
        Assert.AreEqual("She'll do.", SlipWords.Said(SlipMoment.Afloat));
        Assert.AreEqual(5, Enumerable.Range(0, 5).Select(k => SlipWords.Said(SlipMoment.Paid, k)).Distinct().Count());
    }

    [Test]
    public void ACitysYardIsClearedForHerAndStillHoldsAShip()
    {
        foreach (var c in KitBuildings.All)
            foreach (var t in c.types.Where(t => t.role == BuildingRole.Shipyard && !t.floating))
            {
                var r = KitBuildings.Make(c.id, t.name, t.frontage, t.depth, 1);
                var bare = KitBuildings.Cleared(r, t.role);
                Assert.AreEqual((r.HoldsShip, r.shipLo, r.shipHi, r.frontage, r.depth), (bare.HoldsShip, bare.shipLo, bare.shipHi, bare.frontage, bare.depth), c.id);
                Assert.AreEqual(0, KitMesh.Of(bare).skins.Sum(k => k.Triangles), $"{c.id}: something stands where she goes");
                Assert.GreaterOrEqual(t.frontage, SlipYard.Half * 2f, c.id);
                Assert.AreEqual(CityThemes.YardDeep, 40f);
            }
        Assert.IsFalse(KitBuildings.YardCleared, "cleared with the switch off");
    }
}
