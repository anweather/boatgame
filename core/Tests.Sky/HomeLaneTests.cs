// The home lane and the storms' pace (K17, the user's ruling of 2026-11-25): the lane runs from home to the nearest great city found from the world's plan, the same each time; no storm comes overhead on its line and a storm drifting toward it turns along it, while 20 km off a storm comes about every 45 minutes of play with its first sign at least 15 minutes before; a raft or a canoe sailing the lane to the city meets none; with the lane as stormy as anywhere its storms come back. The sky's tests weigh the weather the game makes, so the lane's city is handed to the islands' plan before any of them runs, as the game hands it when it loads (HomeLaneFilled, R35): without it StormTests counts 303 storms where the game makes 255.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[SetUpFixture]
public class HomeLaneHanded
{
    [OneTimeSetUp]
    public void HandTheNearestCity() => HomeLaneFilled.Fill();
}

public class HomeLaneTests
{
    const int Seed = 1;

    static HomeLaneEnds Ends => HomeLane.Of(Seed);

    static LaneEnds Lane => SkyFaces.Plan.Lane(Seed);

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
        Assert.AreEqual(0f, Storms.Lane(ends.home, Lane, PaceSettings.Default), "the home waters are home's, not the lane's");
        Assert.AreEqual(1f, Storms.Lane(ends.Middle, Lane, PaceSettings.Default));
        Assert.AreEqual(0f, Storms.Lane(ends.Middle + ends.Across * 20000f, Lane, PaceSettings.Default));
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
        Assert.Greater(WeatherAhead.Storms(Seed, Ends.Middle, 0.0, 12 * 3600.0, anywhere, 10.0).Count, 0, "the lane as stormy as anywhere (downwind of the storm-free home waters, so fewer drift over it)");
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

    static readonly float[,] CityOnSeedsOneToTwenty =
    {
        { 1, -11471f, 18858.074f },
        { 2, 6665.562f, 23052.986f },
        { 3, 18956.625f, -6740.866f },
        { 4, 405.82538f, 6447.585f },
        { 5, -179.42226f, -23094.41f },
        { 6, -18194.668f, 5511.906f },
        { 7, -12688.591f, -17639.643f },
        { 8, 10416.45f, 8170.587f },
        { 9, 5283.5024f, 5053.0127f },
        { 10, 17000.309f, 5725.8955f },
        { 11, 5984.6074f, 17775.725f },
        { 12, 17884.525f, 4712.667f },
        { 13, 12922.318f, 18824.441f },
        { 14, -11922.44f, 12689.94f },
        { 15, -12444.365f, 18164.066f },
        { 16, 12189.628f, 17601.611f },
        { 17, 18322.566f, 12016.511f },
        { 18, -12277.586f, -18272.854f },
        { 19, -17269.26f, 6523.561f },
        { 20, -236.81056f, 23914.225f },
    };

    [Test]
    public void EachOfSeedsOneToTwentyHasItsLaneToTheSameCity()
    {
        for (int i = 0; i < CityOnSeedsOneToTwenty.GetLength(0); i++)
        {
            int seed = (int)CityOnSeedsOneToTwenty[i, 0];
            var ends = HomeLane.Of(seed);
            Assert.IsTrue(ends.any, $"seed {seed} has its lane");
            Assert.AreEqual(World.HomeCentre, ends.home, $"seed {seed}'s lane begins at home");
            Assert.AreEqual(new Vector2(CityOnSeedsOneToTwenty[i, 1], CityOnSeedsOneToTwenty[i, 2]), ends.city, $"seed {seed}'s city");
        }
    }
}
