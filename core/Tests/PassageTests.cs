// The passage to a great city sailed in the core (C67, C65.1): the speed made good off the wind, beating where a boat cannot point; a passage hurried runs through dawn and dusk and still stops for land ahead and a weather's first signs, at four times where nothing stops it; and on the game's own seed the way from the starting island to off Rik's quay's end, about 21 km at bearing 327, keeps clear of every island's ground shoaler than 3 m.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PassageTests
{
    static Passage Straight(float metres, System.Func<Vector2, float> ground) => Straight(metres, ground, out _);

    static Passage Straight(float metres, System.Func<Vector2, float> ground, out Passage p)
    {
        p = new Passage { ground = ground };
        p.way.Add(Vector2.zero);
        p.way.Add(new Vector2(metres, 0f));
        return p;
    }

    static float Even(float level, float off) => 2f;

    [Test]
    public void ABoatThatCannotPointBeatsAndMakesGoodTheBestItCan()
    {
        float Polar(float off) => off < 40f ? 0f : 1f;
        Assert.AreEqual(Mathf.Cos(40f * Mathf.Deg2Rad), Passage.MadeGood(Polar, 0f), 1e-3f);
        Assert.AreEqual(Mathf.Cos(10f * Mathf.Deg2Rad), Passage.MadeGood(Polar, 30f), 1e-3f);
        Assert.AreEqual(1f, Passage.MadeGood(Polar, 90f), 1e-3f);
        Assert.AreEqual(1f, Passage.MadeGood(Polar, -170f), 1e-3f);
        var offs = new[] { 40f, 90f, 180f };
        var speeds = new[] { 1f, 3f, 2f };
        Assert.AreEqual(0f, Passage.Between(offs, speeds, 30f));
        Assert.AreEqual(2f, Passage.Between(offs, speeds, 65f), 1e-4f);
        Assert.AreEqual(2.5f, Passage.Between(offs, speeds, 135f), 1e-4f);
    }

    [Test]
    public void AHurriedPassageRunsThroughDawnAndDuskAtFourTimes()
    {
        var pace = PaceSettings.Default;
        var p = Straight(10000f, _ => -1000f);
        var s = p.Sail("a boat", Even, (at, w) => (2f, Vector2.down), (at, w) => false, pace);
        Assert.IsTrue(s.arrived);
        Assert.AreEqual(5000.0, s.worldSeconds, Passage.Step);
        Assert.AreEqual(s.worldSeconds / 60.0, s.plainMinutes, 0.2);
        Assert.AreEqual(s.worldSeconds / 60.0 / Hurry.Top, s.hurriedMinutes, 0.1);
        int turns = (int)(s.worldSeconds / (pace.DaySeconds / 2.0));
        Assert.That(s.lightPassed, Is.InRange(turns, turns + 1), "a dawn or a dusk every half day");
        Assert.AreEqual(s.lightPassed, s.lightStopsBefore, "before C67 each was a stop");
        Assert.AreEqual(0, s.landStops + s.weatherStops);
        Assert.That(s.hurriedBeforeMinutes, Is.GreaterThan(s.hurriedMinutes + s.lightPassed * Passage.StopCosts / 60f - 0.01f));
        Assert.That(s.hours.Count, Is.GreaterThan(80), "a row each game hour");
        Assert.AreEqual(7f, s.hours[0].hour, 0.01f, "a new world's hour");
    }

    [Test]
    public void ItStillStopsForLandAheadAndAWeathersFirstSigns()
    {
        var pace = PaceSettings.Default;
        var p = Straight(10000f, q => q.x > 10100f ? 5f : -1000f);
        var s = p.Sail("a boat", Even, (at, w) => (2f, Vector2.down), (at, w) => w >= 1000.0 && w < 1200.0, pace);
        Assert.IsTrue(s.arrived);
        Assert.AreEqual(1, s.landStops, "land ahead near the end");
        Assert.AreEqual(1, s.weatherStops, "the signs between 1000 and 1200 s");
        float plainShare = (Hurry.Ahead(2f) - 100f) / 2f + 200f;
        Assert.AreEqual((s.worldSeconds - plainShare) / Hurry.Top / 60.0 + plainShare / 60.0 + 2f * Passage.StopCosts / 60f, s.hurriedMinutes, 0.3);
    }

    [Test]
    public void ABoatInACalmMakesNoWayAndIsCounted()
    {
        var p = Straight(1000f, _ => -1000f);
        var s = p.Sail("a boat", (l, o) => l < 0.5f ? 0f : 2f, (at, w) => (w < 600.0 ? 0f : 2f, Vector2.down), (at, w) => false, PaceSettings.Default);
        Assert.IsTrue(s.arrived);
        Assert.AreEqual(10f, s.stalledMinutes, 0.2f);
        Assert.AreEqual(0f, s.levelLeast);
        Assert.AreEqual(2f, s.levelMost);
    }

    [Test, Category("Long")]
    public void OnTheGamesSeedTheWayToRiksQuayKeepsClearOfEveryIslandsShoalGround()
    {
        var p = Passage.To(WorldSites.GameSeed, WorldSites.GameSeedsNearestCity);
        Assert.AreEqual("Rik", p.city);
        Assert.AreEqual(20.9f, p.straightFromIsland / 1000f, 0.1f);
        Assert.AreEqual(327f, Passage.BearingOf(p.goal - p.startingIsland), 1f);
        Assert.AreEqual(p.goal, p.way[p.way.Count - 1]);
        Assert.AreEqual(p.goal, p.wayFromDock[p.wayFromDock.Count - 1]);
        Assert.That(p.Length, Is.InRange(p.straightFromIsland - 1000f, p.straightFromIsland * 1.1f));
        Assert.That(p.LengthFromDock, Is.InRange(p.straightFromDock - 1000f, p.straightFromDock * 1.1f));
        foreach (var way in new[] { p.way, p.wayFromDock })
            foreach (var q in Passage.Along(way, 10f))
            {
                bool harbour = (q - p.goal).magnitude <= Passage.HarbourCells * Passage.Cell * 1.5f;
                Assert.That(p.ground(q), Is.LessThanOrEqualTo(harbour ? Passage.HarbourDeeper : Passage.Shoaler), $"{q}: ground {p.ground(q):0.0} m");
            }
        Assert.IsTrue(p.passed.All(n => n == "home" || n == "the starting island"), string.Join(", ", p.passed));
    }
}
