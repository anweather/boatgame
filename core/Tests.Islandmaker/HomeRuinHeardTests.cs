// The village's roofs heard in the great storm (HomeRuinHeard), on the home of seed 1: every house that goes is heard once each time it goes, at its own second and place, no two in one voice, and those that go together one after another; none that stays; and on the morning after only what still has eaves drips, slower and slower.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomeRuinHeardTests
{
    static HomeVillageRuin ruin;

    [OneTimeSetUp]
    public void Made()
    {
        var p = new IslandWorld(new IslandOptions(homeGrown: true)).Home(1);
        var plan = HomeVillage.Lay(HomeVillageSite.Of(1, p.village, p.villageWay, p.villageLevel, p.villageRound, p.dockFrom, p.dockLength, (x, z) => p.Height(new Vector2(x, z))));
        ruin = HomeVillageRuin.Of(plan, new HomeRuinStorm { way = RuiningStorm.Way(1), wind = RuiningStorm.WindSpeed });
    }

    static List<(float at, HeardThing heard)> Between(float from, float to, float step)
    {
        var all = new List<(float, HeardThing)>();
        var heard = new List<HeardThing>();
        for (float t = from; t < to; t += step)
        {
            HomeRuinHeard.Between(ruin, t, t + step, heard);
            all.AddRange(heard.Select(h => (t + h.late, h)));
            heard.Clear();
        }
        return all;
    }

    [Test]
    public void EachHouseIsHeardAsItGoes()
    {
        var heard = Between(-10f, ruin.storm.Over - 1f, 0.05f);
        int expected = 0;
        foreach (var b in ruin.buildings)
        {
            var goes = heard.Where(h => Mathf.Abs(h.heard.at.x - b.hut.at.x) < 0.01f && Mathf.Abs(h.heard.at.z - b.hut.at.y) < 0.01f).ToList();
            int should = (float.IsInfinity(b.goesAt) ? 0 : HomeRuinHeard.Goes(HomeLeft.Whole, b.first, b.hut.walls == HomeWalls.Open).Length) + (float.IsInfinity(b.worseAt) ? 0 : HomeRuinHeard.Goes(b.first, b.left, b.hut.walls == HomeWalls.Open).Length);
            Assert.AreEqual(should, goes.Count, b.hut.name);
            Assert.AreEqual(b.left == HomeLeft.Down, goes.Any(g => g.heard.name == HeardHere.HouseFalls), b.hut.name);
            expected += should;
        }
        Assert.AreEqual(expected, heard.Count);
        Assert.Greater(expected, 3);
        Assert.AreEqual(ruin.buildings.Count, ruin.buildings.Select(b => HomeRuinHeard.Pitch(b.hut, ruin.plan.site.seed)).Distinct().Count(), "each its own voice");
    }

    [Test]
    public void ThoseThatGoTogetherAreHeardOneAfterAnother()
    {
        var firsts = Between(-10f, ruin.storm.Over - 1f, 0.05f).GroupBy(h => (h.heard.at.x, h.heard.at.z, second: h.at > ruin.storm.shape.EyeTo)).Select(g => g.Min(h => h.at)).OrderBy(t => t).ToList();
        for (int k = 1; k < firsts.Count; k++) Assert.Greater(firsts[k] - firsts[k - 1], 1f);
    }

    [Test]
    public void TheMorningDripsFromWhatIsLeftAndSlower()
    {
        float over = ruin.storm.Over;
        var early = Between(over + 1f, over + 101f, 0.05f).Where(h => h.heard.name == HeardHere.Drips).ToList();
        int late = Between(over + 560f, over + 660f, 0.05f).Count(h => h.heard.name == HeardHere.Drips);
        Assert.Greater(early.Count, 2 * late);
        Assert.Greater(late, 5);
        Assert.IsEmpty(Between(over + HomeRuinHeard.DripsFor + 1f, over + HomeRuinHeard.DripsFor + 100f, 0.05f).Where(h => h.heard.name == HeardHere.Drips));
        foreach (var d in early) Assert.IsTrue(ruin.buildings.Any(b => b.left <= HomeLeft.Torn && (b.hut.at - new Vector2(d.heard.at.x, d.heard.at.z)).magnitude < b.hut.wide + b.hut.deep));
    }

    [Test]
    public void TheAirIsDeadOnlyWhenItIs()
    {
        Assert.AreEqual(0f, HomeRuinHeard.Still(-1f, 0f));
        Assert.AreEqual(1f, HomeRuinHeard.Still(200f, 0.1f));
        Assert.AreEqual(0f, HomeRuinHeard.Still(200f, 6f));
        Assert.AreEqual(0f, HomeRuinHeard.Still(HomeRuinHeard.StillFor + 1f, 0f));
    }
}
