using NUnit.Framework;
using UnityEngine;

// The storms that reach the village (W20): with the home waters as the user chose (storm-free) none comes overhead or within 3 km of the village, on any seed; switched off (homeShare 1) the village meets storms overhead as often as three other islands at its latitude, out of the stormy seas, and storms pass within 10 km of it as often as within 10 km of them; the stormy seas switched off change neither.
public class StormPassTests
{
    static readonly int[] Seeds = { 1, 5, 9, 13 };

    static PaceSettings HomeWatersOff
    {
        get
        {
            var p = StormPasses.Switched(PaceSettings.Default, true, false);
            p[Storms.StormDays] = 1.5f;
            return p;
        }
    }

    static void TheVillageAgainstTheIslands(int seed, double days, PaceSettings pace, out int village, out double islands, out int villageNear, out double islandsNear)
    {
        var places = StormPasses.Places(seed, PaceSettings.Default);
        Assert.AreEqual(4, places.Count, $"three islands besides the village for seed {seed}");
        double span = days * pace.DaySeconds;
        village = WeatherAhead.Storms(seed, places[0].at, 0.0, span, pace).Count;
        villageNear = StormPasses.Passes(seed, places[0].at, 0.0, span, pace)[2];
        islands = islandsNear = 0.0;
        for (int k = 1; k < places.Count; k++)
        {
            islands += WeatherAhead.Storms(seed, places[k].at, 0.0, span, pace).Count / 3.0;
            islandsNear += StormPasses.Passes(seed, places[k].at, 0.0, span, pace)[2] / 3.0;
        }
        TestContext.Out?.WriteLine($"seed {seed}, {pace[Storms.HomeShare]:0.##} as stormy at home, {days} days: the village {village} overhead and {villageNear} within 10 km, the three islands {islands:0.0} and {islandsNear:0.0}");
    }

    [Test]
    public void NoneReachesTheVillageWithTheHomeWatersAsSet()
    {
        foreach (int seed in Seeds)
            foreach (bool seasOff in new[] { false, true })
            {
                var pace = StormPasses.Switched(PaceSettings.Default, false, seasOff);
                var village = IslandPlan.Home(seed).DockHead;
                var passes = StormPasses.Passes(seed, village, 0.0, 180 * pace.DaySeconds, pace);
                TestContext.Out?.WriteLine($"seed {seed}{(seasOff ? ", the stormy seas off" : "")}: within 1, 3 and 10 km of the village {passes[0]}, {passes[1]}, {passes[2]}");
                Assert.AreEqual(0, passes[0], $"a storm within 1 km of the village, seed {seed}");
                Assert.AreEqual(0, passes[1], $"a storm within 3 km of the village, seed {seed}");
            }
    }

    [Test]
    public void WithTheHomeWatersOffStormsPassTheVillageAsTheyPassTheIslands()
    {
        var pace = HomeWatersOff;
        double span = 180 * pace.DaySeconds;
        foreach (int seed in Seeds)
        {
            var places = StormPasses.Places(seed, PaceSettings.Default);
            var village = StormPasses.Passes(seed, places[0].at, 0.0, span, pace);
            double islands = 0.0;
            for (int k = 1; k < places.Count; k++) islands += StormPasses.Passes(seed, places[k].at, 0.0, span, pace)[2] / 3.0;
            TestContext.Out?.WriteLine($"seed {seed}, the home waters off: within 1, 3 and 10 km of the village {village[0]}, {village[1]}, {village[2]}; within 10 km of the three islands {islands:0.0}");
            Assert.Greater(village[1], 100, $"storms within 3 km of the village, seed {seed}");
            Assert.GreaterOrEqual(village[2], 0.6 * islands, $"storms within 10 km of the village against the islands, seed {seed}");
        }
        var quick = WeatherAhead.Storms(1, IslandPlan.Home(1).DockHead, 0.0, 20 * pace.DaySeconds, pace).Count;
        Assert.That(quick >= 10 && quick <= 16, $"{quick} storms over the village in 20 days, seed 1");
    }

    [Test]
    [Category("Long")]
    public void OnEverySeedOverHalfAYear()
    {
        foreach (int seed in Seeds)
        {
            TheVillageAgainstTheIslands(seed, 180, PaceSettings.Default, out int asSet, out double islandsAsSet, out _, out _);
            Assert.AreEqual(0, asSet, $"a storm over the village with the home waters as set, seed {seed}");
            double meant = 180.0 / PaceSettings.Default[Storms.StormDays];
            Assert.That(islandsAsSet >= 0.83 * meant && islandsAsSet <= 1.17 * meant, $"the islands met {islandsAsSet:0.0} with the home waters as set (a storm every {PaceSettings.Default[Storms.StormDays]} days: {meant:0} meant), seed {seed}");
            TheVillageAgainstTheIslands(seed, 180, HomeWatersOff, out int village, out double islands, out int near, out double islandsNear);
            Assert.That(Mathf.Abs(village - (float)islands) <= 0.1f * islands, $"the village {village} against the islands {islands:0.0}, seed {seed}");
            Assert.GreaterOrEqual(near, 0.6 * islandsNear, $"storms within 10 km of the village {near} against the islands {islandsNear:0.0}, seed {seed}");
        }
    }

    [Test]
    public void TheIslandsAreAtTheVillagesLatitudeAndOutOfTheStormySeas()
    {
        foreach (int seed in Seeds)
        {
            var home = IslandPlan.Home(seed).centre;
            var places = StormPasses.Places(seed, PaceSettings.Default);
            Assert.AreEqual("village", places[0].name);
            for (int k = 1; k < places.Count; k++)
            {
                Assert.GreaterOrEqual(World.Distance(places[k].at, home), StormPasses.FromHomeAtLeast, $"{places[k].name} too near home, seed {seed}");
                Assert.Less(Mathf.Abs(places[k].at.y - home.y), 12000f, $"{places[k].name} off the village's latitude, seed {seed}");
                Assert.AreEqual(0f, Storms.Seas(places[k].at, Storms.SeasMiddle(seed, PaceSettings.Default), PaceSettings.Default), $"{places[k].name} in the stormy seas, seed {seed}");
            }
        }
    }
}
