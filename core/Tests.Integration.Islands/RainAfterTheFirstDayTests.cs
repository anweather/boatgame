// The villages' rain once the hour has been moved (#595): the first day waits (FirstDayWaits) and so every later day begins later by the world's clock, and the weather's own plans, kept by the hour's shift, move with it. A village that looks a day ahead (VillageSky) goes in for the rain that then falls, to within a step or two, and its people read the sky's signs by the same shift; with no wait nothing is changed.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the world's sun in place, which everything that asks the hour with no pace in hand reads")]
public class RainAfterTheFirstDayTests
{
    SlowSun was;

    [SetUp]
    public void Kept() => was = SlowSun.Now;

    [TearDown]
    public void AsItWas() => SlowSun.Use(was);

    static readonly PaceSettings pace = PaceSettings.Default;
    static readonly TalkSettings talk = TalkSettings.Default;

    static float Waited(double sails) => FirstDayWaits.Laid(FirstDayWaits.Waits(sails, pace.startHour, pace.DaySeconds));

    static void Use(float shift) => SlowSun.Use(new SlowSun(pace[SunPace.Slow], shift / 24.0, pace[SunPace.NightPace]));

    static float Falls(Vector2 at, double world, float shift, WeatherCells.Systems systems)
    {
        var l = WeatherAhead.At(1, at, world, pace, shift, Sky.DefaultLatitude, systems).local;
        return Mathf.Max(l.Rain, l.rainSheet);
    }

    [TestCase(905.0), TestCase(1420.0), TestCase(3600.0)]
    public void TheVillageGoesInForTheRainThatFalls(double sails)
    {
        float shift = Waited(sails);
        Use(shift);
        var at = World.Of(IslandPlan.Home(1).village);
        var systems = new WeatherCells.Systems();
        int wet = 0, met = 0, spells = 0;
        foreach (int day in Enumerable.Range(2, 9))
        {
            var sky = VillageSky.Of(1, at, day, talk, pace, SlowSun.Now.behind, shift);
            for (float t = 5f; t < talk.daySeconds; t += 5f)
            {
                double world = VillageSky.Begins(at, day, talk, SlowSun.Now.behind) + t;
                Assert.AreEqual(day, talk.Day(world, at));
                if (Falls(at, world, shift, systems) < VillageSky.RainsFrom) continue;
                wet++;
                if (sky.rain.Exists(r => t > r.drops - 20f && t < r.to + 20f)) met++;
            }
            foreach (var r in sky.rain)
            {
                spells++;
                double world = VillageSky.Begins(at, day, talk, SlowSun.Now.behind) + (r.from + r.to) * 0.5f;
                Assert.Greater(Falls(at, world, shift, systems), 0.02f, $"day {day}: they stand under a roof and it is dry");
            }
        }
        Assert.Greater(spells, 0);
        Assert.Greater(met, wet * 0.97f, $"of {wet} wet moments they knew {met}");
    }

    [Test]
    public void ThePeopleReadTheSkyOfTheHourAsItIsNow()
    {
        float shift = Waited(3600.0);
        Use(shift);
        var at = World.Of(IslandPlan.Home(1).village);
        int rains = 0;
        foreach (int day in Enumerable.Range(2, 12))
        {
            var sky = TalkTowns.SkyOf(1, at, day, talk, pace, shift);
            for (int h = 0; h < 24; h++)
            {
                double world = talk.TimeOf(day, h + 0.5f) - Warmth.DaysEast(at.x) * talk.daySeconds;
                if (sky.signs[h] != TalkSign.Rain) continue;
                rains++;
                Assert.Greater(Falls(at, world, shift, new WeatherCells.Systems()), 0f, $"day {day}, {h} h");
            }
        }
        Assert.Greater(rains, 1);
    }

    [Test]
    public void WithNoWaitItIsAsItWas()
    {
        Use(0f);
        var at = World.Of(IslandPlan.Home(1).village);
        VillageSky a = VillageSky.Of(1, at, 7, talk, pace), b = VillageSky.Of(1, at, 7, talk, pace, 0.0, 0f);
        Assert.IsNotEmpty(a.rain);
        CollectionAssert.AreEqual(a.rain, b.rain);
        Assert.AreEqual(VillageSky.Begins(at, 7, talk), VillageSky.Begins(at, 7, talk, 0.0));
    }
}
