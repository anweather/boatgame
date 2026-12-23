// The passage to a great city sailed in the core (C67, C65.1; C70): the speed made good off the wind, beating where a boat cannot point; a passage hurried by C70's rules runs at eight times on open sea through dawn and dusk, eases to four as land or a trader closes, is stopped only by real dangers (land ahead, a storm's first signs, a trader close) and tells an ordinary weather's signs and a change of wind, where C67's stopped for every weather's signs at four times; and on the game's own seed the way from the starting island to off Rik's quay's end, about 21 km at bearing 327, keeps clear of every island's ground shoaler than 3 m.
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

    static readonly System.Func<Vector2, double, Hurry.Why> NoSigns = (at, w) => Hurry.Why.None;

    [Test]
    public void OnOpenSeaAHurriedPassageRunsAtEightTimesThroughDawnAndDusk()
    {
        var pace = PaceSettings.Default;
        var p = Straight(10000f, _ => -1000f);
        var s = p.Sail("a boat", Even, (at, w) => (2f, Vector2.down), NoSigns, pace);
        Assert.IsTrue(s.arrived);
        Assert.AreEqual(5000.0, s.worldSeconds, Passage.Step);
        Assert.AreEqual(s.worldSeconds / 60.0, s.plainMinutes, 0.2);
        Assert.AreEqual(s.worldSeconds / 60.0 / Hurry.OpenSea, s.hurriedMinutes, 0.1);
        Assert.AreEqual(s.worldSeconds / 60.0 / Hurry.Top, s.hurriedC67Minutes, 0.1);
        Assert.AreEqual(s.plainMinutes, s.openSeaMinutes, 0.2);
        int turns = (int)(s.worldSeconds / (pace.DaySeconds / 2.0));
        Assert.That(s.lightPassed, Is.InRange(turns, turns + 1), "a dawn or a dusk every half day, told");
        Assert.AreEqual(0, s.Stops + s.StopsC67);
        Assert.That(s.hours.Count, Is.GreaterThan(80), "a row each game hour");
        Assert.AreEqual(7f, s.hours[0].hour, 0.01f, "a new world's hour");
    }

    [Test]
    public void AStormsSignsStopItAndAnOrdinaryWeathersAreToldAsC67StoppedForBoth()
    {
        var pace = PaceSettings.Default;
        var p = Straight(10000f, _ => -1000f);
        Hurry.Why Signs(Vector2 at, double w) => w >= 1000.0 && w < 1200.0 ? Hurry.Why.Sign : w >= 2000.0 && w < 2200.0 ? Hurry.Why.Storm : Hurry.Why.None;
        var s = p.Sail("a boat", Even, (at, w) => (2f, Vector2.down), Signs, pace);
        Assert.AreEqual(1, s.stormStops);
        Assert.AreEqual(1, s.signsTold);
        Assert.AreEqual(1, s.Stops);
        Assert.AreEqual(2, s.signStopsC67);
        Assert.AreEqual(200f / 60f, s.stoppedMinutes, 0.2f);
        float plainShare = 200f;
        Assert.AreEqual((s.worldSeconds - plainShare) / Hurry.OpenSea / 60.0 + plainShare / 60.0 + Passage.StopCosts / 60f, s.hurriedMinutes, 0.1);
    }

    [Test]
    public void AsLandClosesItEasesFromEightToFourAndLandAheadStopsIt()
    {
        var pace = PaceSettings.Default;
        var p = Straight(10000f, q => q.x > 10100f ? 5f : -1000f);
        var s = p.Sail("a boat", Even, (at, w) => (2f, Vector2.down), NoSigns, pace);
        Assert.IsTrue(s.arrived);
        Assert.AreEqual(1, s.landStops);
        Assert.AreEqual(1, s.landStopsC67);
        Assert.AreEqual(1, s.Stops);
        float stopped = Hurry.Ahead(2f) - 100f, near = Hurry.NearFrom(2f) - 100f - stopped, easing = Hurry.OpenFrom(2f) - Hurry.NearFrom(2f);
        Assert.AreEqual(stopped / 2f / 60f, s.stoppedMinutes, 1.2f);
        Assert.AreEqual(near / 2f / 60f, s.nearMinutes, 1.2f);
        Assert.AreEqual(easing / 2f / 60f, s.easingMinutes, 1.2f);
        Assert.That(s.hurriedMinutes, Is.LessThan(s.hurriedC67Minutes));
        Assert.That(s.hurriedMinutes, Is.GreaterThan(s.plainMinutes / Hurry.OpenSea));
    }

    [Test]
    public void ATraderUnderWayNearHoldsItToFourTimesAndCloseStopsIt()
    {
        var pace = PaceSettings.Default;
        var p = Straight(10000f, _ => -1000f);
        float Boat(Vector2 at, double w) => w >= 1000.0 && w < 1600.0 ? 500f : w >= 3000.0 && w < 3120.0 ? 100f : float.PositiveInfinity;
        var s = p.Sail("a boat", Even, (at, w) => (2f, Vector2.down), NoSigns, pace, 0.0, 0f, 3600.0 * 48.0, Boat);
        Assert.AreEqual(1, s.boatStops);
        Assert.AreEqual(1, s.Stops);
        Assert.AreEqual(0, s.StopsC67, "C67 did not look for boats");
        Assert.AreEqual(10f, s.nearMinutes, 0.2f);
        Assert.AreEqual(2f, s.stoppedMinutes, 0.2f);
    }

    [Test]
    public void AChangeOfWindIsToldAndDoesNotStopIt()
    {
        var pace = PaceSettings.Default;
        var p = Straight(10000f, _ => -1000f);
        var s = p.Sail("a boat", Even, (at, w) => (w < 1000.0 ? 2f : w < 2000.0 ? 2.5f : 3.2f, w < 3000.0 ? Vector2.down : Vector2.left), NoSigns, pace);
        Assert.AreEqual(2, s.windTold, "a level's rise, then a 90 degree turn; half a level is not told");
        Assert.AreEqual(0, s.Stops);
        Assert.AreEqual(s.worldSeconds / 60.0 / Hurry.OpenSea, s.hurriedMinutes, 0.1);
    }

    [Test]
    public void ABoatInACalmMakesNoWayAndIsCounted()
    {
        var p = Straight(1000f, _ => -1000f);
        var s = p.Sail("a boat", (l, o) => l < 0.5f ? 0f : 2f, (at, w) => (w < 600.0 ? 0f : 2f, Vector2.down), NoSigns, PaceSettings.Default);
        Assert.IsTrue(s.arrived);
        Assert.AreEqual(10f, s.stalledMinutes, 0.2f);
        Assert.AreEqual(0f, s.levelLeast);
        Assert.AreEqual(2f, s.levelMost);
    }

    [Test]
    public void AStormDueWithinItsLeadIsReadAsAStormsStop()
    {
        var pace = PaceSettings.Default;
        var at = new Vector2(30000f, 30000f);
        double comes = WeatherKinds.Next(Storms.Weather, 1, at, 0.0, 3600f, pace, 100.0 * pace.DaySeconds, 60.0);
        Assert.IsFalse(double.IsNaN(comes));
        Assert.AreEqual(Hurry.Why.Storm, Passage.SignsAt(1, at, comes - 300.0, pace));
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
