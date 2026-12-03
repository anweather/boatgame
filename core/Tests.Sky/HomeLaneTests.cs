// The home lane and the storms' pace (K17, the user's ruling of 2026-11-25): the lane runs from home to the nearest great city found from the world's plan, the same each time; no storm comes overhead on its line and a storm drifting toward it turns along it, while 20 km off a storm comes about every 45 minutes of play with its first sign at least 15 minutes before; a raft or a canoe sailing the lane to the city meets none; with the lane as stormy as anywhere its storms come back.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class HomeLaneTests
{
    const int Seed = 1;

    static HomeLaneEnds Ends => HomeLane.Of(Seed);

    [Test]
    public void TheLaneRunsFromHomeToTheNearestGreatCity()
    {
        var ends = Ends;
        TestContext.Out?.WriteLine($"seed 1: home {ends.home}, city {ends.city}, {ends.Km:0.0} km");
        Assert.IsTrue(ends.any, "a city is found");
        Assert.AreEqual(ends.city, HomeLane.Of(Seed).city, "the same each time");
        Assert.That(ends.Km > 5f && ends.Km < 60f, $"the city {ends.Km:0.0} km from home");
        Assert.AreEqual(0f, ends.Off(ends.Middle), 1f);
        Assert.AreEqual(3000f, ends.Off(ends.Middle + ends.Across * 3000f), 1f);
        Assert.AreEqual(2000f, ends.Off(ends.home - ends.Way * 2000f), 1f);
        Assert.AreEqual(0f, Storms.Lane(ends.home, ends, PaceSettings.Default), "the home waters are home's, not the lane's");
        Assert.AreEqual(1f, Storms.Lane(ends.Middle, ends, PaceSettings.Default));
        Assert.AreEqual(0f, Storms.Lane(ends.Middle + ends.Across * 20000f, ends, PaceSettings.Default));
    }

    [Test]
    public void TheStormsComeEveryFortyFiveMinutesWithAQuarterHourOfSigns()
    {
        var pace = PaceSettings.Default;
        Assert.AreEqual(45 * 60.0, Storms.Period(pace), 1e-6);
        Assert.AreEqual(15 * 60f, Storms.Weather.Lead(pace));
        var off = Ends.Middle + Ends.Across * 20000f;
        double hours = 40.0;
        var storms = WeatherAhead.Storms(Seed, off, Storms.QuietSeconds(pace), hours * 3600.0, pace);
        double gap = hours * 60.0 / storms.Count;
        TestContext.Out?.WriteLine($"20 km off the lane: {storms.Count} storms in {hours} h, one every {gap:0.0} min");
        Assert.AreEqual(45.0, gap, 5.0, "a storm about every 45 minutes of play");
        foreach (var st in storms)
        {
            var signs = WeatherAhead.SignsBefore(Seed, off, st.arrives, pace);
            Assert.IsFalse(signs.Bare, $"the storm at {st.arrives:0} came bare");
            Assert.GreaterOrEqual((st.arrives - signs.First) / 60.0, 15.0, $"the storm at {st.arrives:0}: its first sign");
        }
    }

    static IEnumerable<Vector2> AlongTheLine(float everyKm)
    {
        var lane = Storms.LaneOf(Seed, PaceSettings.Default).ends;
        for (float d = 0f; d <= lane.Km; d += everyKm) yield return lane.home + lane.Way * (d * 1000f);
    }

    [Test]
    public void NoStormIsOverheadOnTheLanesLine()
    {
        var pace = PaceSettings.Default;
        int places = 0;
        foreach (var at in AlongTheLine(1.5f))
        {
            places++;
            Assert.AreEqual(0, WeatherAhead.Storms(Seed, at, 0.0, 12 * 3600.0, pace, 10.0).Count, $"a storm over the lane at {at}");
        }
        Assert.Greater(places, 6);
        var anywhere = pace;
        anywhere[Storms.LaneShare] = 1f;
        Assert.Greater(WeatherAhead.Storms(Seed, Ends.Middle, 0.0, 12 * 3600.0, anywhere, 10.0).Count, 3, "the lane as stormy as anywhere");
    }

    [Test]
    public void AStormTurnsAlongTheLaneRatherThanComeNearer()
    {
        var pace = PaceSettings.Default;
        var lane = Storms.LaneOf(Seed, pace);
        var found = new List<Storms.Raised>();
        int near = 0, checkedAt = 0;
        for (double weather = Storms.QuietSeconds(pace) + 3600.0; weather < 20 * 3600.0; weather += 3600.0)
        {
            Storms.Raising(Seed, weather, pace, lane.ends.Middle, 16000f, 1800.0, 1800.0, found);
            foreach (var r in found)
            {
                float d0 = lane.ends.Off(r.ground);
                if (d0 >= lane.guard) continue;
                near++;
                for (double t = r.overheadAt - 300.0; t <= r.overheadAt + r.over + 300.0; t += 30.0)
                {
                    var at = Storms.Along(r, t, out float fade);
                    checkedAt++;
                    Assert.GreaterOrEqual(lane.ends.Off(at), d0 - 1f, $"storm {r.key} came nearer the lane than its site");
                    Assert.LessOrEqual(fade, 1f);
                }
            }
        }
        TestContext.Out?.WriteLine($"{near} storms near the lane, {checkedAt} moments");
        Assert.Greater(near, 10);
    }

    [Test]
    public void ARaftOrACanoeSailingTheLaneToTheCityMeetsNoStorm()
    {
        var pace = PaceSettings.Default;
        var start = IslandPlan.Home(Seed).DockHead;
        var end = Ends.city - Ends.Way * WeatherTables.CrossingEndsShortOfTheCity;
        var s = new WeatherCells.Systems();
        foreach (float speed in new[] { 1.7f, 2.6f })
        {
            double takes = (end - start).magnitude / speed;
            for (double leaves = 0.0; leaves < 12 * 3600.0; leaves += 1200.0)
                for (double t = 0.0; t <= takes; t += 60.0)
                {
                    var at = Vector2.Lerp(start, end, (float)(t / takes));
                    Assert.Less(Storms.Weather.Here(Seed, at, leaves + t, pace, 0f, s), Storms.Weather.Over, $"at {speed} m/s, leaving at {leaves:0} s, a storm at {at} {t:0} s out");
                }
        }
    }
}
