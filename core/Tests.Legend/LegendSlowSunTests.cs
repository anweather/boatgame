// The creatures of legend under the slow sun (-slow-sun, K43 to K45): the tracks still begin an hour after it is truly dark, the shadow falls by the sun as it stands, and a long-neck walks at its own pace at dusk as at noon.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LegendSlowSunTests
{
    static PaceSettings Slow
    {
        get
        {
            var p = PaceSettings.Default;
            p[SunPace.Slow] = SlowSun.Asked;
            return p;
        }
    }

    [Test]
    public void TheTracksBeginAnHourAfterItIsDark([Values(false, true)] bool slowly)
    {
        var (placed, w) = LegendGrounds.WorldOf(1);
        var pace = slowly ? Slow : PaceSettings.Default;
        var p = LegendGrounds.Mossed(placed, w).First();
        var (shape, sites) = IslandsKeptInTheCore.Settled(1, p, w);
        var island = new UnicornIsland(1, p.key, p.centre, LegendGround.Of(shape, UnicornIsland.Cell, UnicornIsland.Steepest), sites.draw, pace, 0f, LegendSettings.Default);
        for (long night = 1; night < 12; night++)
        {
            double begins = island.BeginsAt(night);
            Assert.AreEqual(night, island.NightOf(begins));
            Assert.Less(island.SunUp(begins), LegendSettings.Default.darkSun, $"night {night}");
            Assert.AreEqual(1f, island.Shown(begins), 1e-4f, $"night {night}");
            double after = pace.DaysAt(begins, 0f, p.centre) - night;
            Assert.AreEqual((island.DarkHour + LegendSettings.Default.hoursAfterDark) / 24.0, after, 1e-6);
        }
    }

    [Test]
    public void ALongNecksDayGoesByTheEvenClock()
    {
        var (placed, w) = LegendGrounds.WorldOf(1);
        var p = placed.First(x => x.key == w.dinosaurKey);
        var (shape, _) = IslandsKeptInTheCore.Settled(1, p, w);
        var ground = LegendGround.Of(shape, DinosaurRange.LongNeckCell, LegendSettings.Default.longNeckSteepest);
        DinosaurRange By(PaceSettings pace) => new(1, p.key, p.centre, ground, null, new List<Vector2>(), null, pace, 0f, LegendSettings.Default);
        DinosaurRange even = By(PaceSettings.Default), slow = By(Slow);
        for (double t = 0.0; t < 2400.0; t += 37.0) Assert.AreEqual(even.DaysAt(t), slow.DaysAt(t), 1e-12);
    }
}
