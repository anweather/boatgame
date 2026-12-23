using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The storm that ruins the village beside the rest of the weather (RuiningStorm.Quells and Under): where its rain falls whole the wind is its own to the bit and to its own way, whatever front, lesser storm or shower the seed sent there; no front's squall or warning, no other storm's gust front, no front's gusts and no shower are left; outside it, and before its signs, all of them are as they were; and the least and the longest of what lost its own setting are what they were.
public class GreatStormWinsTests
{
    static PaceSettings Coming(float day)
    {
        var pace = PaceSettings.Default;
        pace[RuiningStorm.RuinDay] = day;
        pace[RuiningStorm.RuinSignDays] = 0.5f;
        return pace;
    }

    static WeatherCells.Local Here(int seed, Vector2 at, double world, PaceSettings pace, WeatherCells.Systems s, out Vector2 wind)
    {
        double weather = pace.Weather(world);
        WeatherCells.Now(seed, weather, pace, at, s, WeatherAhead.Near);
        wind = WeatherCells.Wind(seed, at, s);
        var by = WeatherCells.Steering(seed) * 8f;
        return WeatherCells.At(seed, at, new Vector2((float)(by.x * weather), (float)(by.y * weather)), s);
    }

    [Test]
    public void UnderItEveryOtherWindAndRainGivesWay()
    {
        var plain = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        int whole = 0, fronts = 0, showers = 0, gusts = 0;
        for (int seed = 1; seed <= 5; seed++)
            for (float day = 1f; day < 13f; day += 0.27f)
            {
                var pace = Coming(day);
                double world = RuiningStorm.OverheadAt(pace) + 0.5 * RuiningStorm.Over;
                var middle = RuiningStorm.At(seed, pace.Weather(world), pace, World.HomeCentre).disc.at;
                for (int k = 0; k < 6; k++)
                {
                    var at = middle + new Vector2(Mathf.Cos(k), Mathf.Sin(k)) * (k * 700f);
                    var was = Here(seed, at, world, plain, s, out _);
                    if (WeatherCells.Squall(at, s) > 0.05f) fronts++;
                    if (was.shower > 0.05f) showers++;
                    if (was.gusty > 0.05f || was.blow > 0.05f) gusts++;
                    var here = Here(seed, at, world, pace, s, out var wind);
                    if (RuiningStorm.StormAt(at, s.ruin) < 1f) continue;
                    whole++;
                    Assert.That((wind - s.ruin.way * RuiningStorm.WindSpeed).magnitude, Is.LessThan(1e-4f), $"seed {seed}, day {day}");
                    Assert.That(here.blow, Is.EqualTo(0f));
                    Assert.That(here.gusty, Is.EqualTo(0f));
                    Assert.That(here.shower, Is.EqualTo(0f));
                    Assert.That(WeatherCells.Squall(at, s), Is.EqualTo(0f));
                    var felt = WeatherHere.Felt(default, wind, here, 0f, seed, pace.Weather(world), pace);
                    Assert.That(Vector2.Angle(felt.windToward, s.ruin.way), Is.LessThan(0.1f));
                }
            }
        TestContext.Out?.WriteLine($"{whole} moments under it; without it {fronts} had a front's squall, {showers} a shower, {gusts} gusts or a gust front");
        Assert.That(whole, Is.GreaterThan(500));
        Assert.That(gusts, Is.GreaterThan(5), "there was something to win over");
        Assert.That(showers, Is.GreaterThan(0));
    }

    [Test]
    public void FarFromItAndBeforeItsSignsTheRestIsAsItWas()
    {
        var plain = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        var pace = Coming(6f);
        double overhead = RuiningStorm.OverheadAt(pace);
        foreach (int seed in new[] { 1, 2, 3 })
            for (int k = 0; k < 40; k++)
            {
                bool far = k % 2 == 0;
                var at = World.HomeCentre + (far ? new Vector2(150000f + k * 900f, 20000f) : new Vector2(k * 700f, -k * 500f));
                double world = far ? overhead + k : 300.0 + k * 110.0;
                var was = Here(seed, at, world, plain, s, out var wind);
                var here = Here(seed, at, world, pace, s, out var now);
                Assert.That(now, Is.EqualTo(wind));
                Assert.That(here.blow, Is.EqualTo(was.blow));
                Assert.That(here.gusty, Is.EqualTo(was.gusty));
                Assert.That(here.shower, Is.EqualTo(was.shower));
            }
    }

    [Test]
    public void WhatLostItsOwnSettingIsWhatItWas()
    {
        var pace = PaceSettings.Default;
        Assert.That(Fog.LeastOfMost * pace[Fog.FogMost], Is.EqualTo(3f));
        Assert.That(Fog.Spacing(pace), Is.EqualTo(World.Fit(6000f)));
        Assert.That(Showers.Spacing(pace), Is.EqualTo(World.Fit(3500f)));
        Assert.That(LandAndSeaBreeze.LandShape(11f, pace), Is.EqualTo(0f));
        Assert.That(WeatherKinds.Settings.Count(x => !x.name.StartsWith("test")), Is.LessThanOrEqualTo(WeatherDials.Count - 2), "two places are the weather tests' own, for the kind they add");
    }
}
