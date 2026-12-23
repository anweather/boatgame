// A cold front's squall gives fair warning with no eyes (#1612), and its wind goes round and stays round (#1608): at open sea the wind gets up and backs round minutes before every squall, never so hard that it would break a raft's mast, blowing up through a fog; the squall at the line and the calms' and fogs' own wind are as without the warning; between a low's fronts and behind its cold front the wind keeps to the weather's own way; and in the home waters it is the belts' as before.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class FrontSquallsTests
{
    const int Seed = 1;

    static Vector2 OpenSea(int k)
    {
        float a = (k * 45f + 22.5f) * Mathf.Deg2Rad;
        return World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 50000f;
    }

    static PaceSettings Unwarned()
    {
        var pace = PaceSettings.Default;
        pace[FrontSqualls.GetsUp] = 0f;
        return pace;
    }

    static List<(Vector2 at, double comes)> Squalls(int places, double days)
    {
        var pace = PaceSettings.Default;
        var found = new List<(Vector2, double)>();
        for (int k = 0; k < places; k++)
            foreach (var spell in WeatherKinds.Spells(FrontSqualls.Weather, Seed, OpenSea(k), 7200.0, days * pace.DaySeconds, pace, 0f, 20.0))
                found.Add((OpenSea(k), spell.comes));
        return found;
    }

    static void NoneBare(int places, double days, int atLeast)
    {
        var pace = PaceSettings.Default;
        var squalls = Squalls(places, days);
        Assert.That(squalls.Count, Is.GreaterThanOrEqualTo(atLeast));
        int bare = 0;
        var early = new List<double>();
        foreach (var (at, comes) in squalls)
        {
            var onsets = WeatherKinds.SignsBefore(FrontSqualls.Weather, Seed, at, comes, pace, 900.0, 5.0);
            if (WeatherKinds.Bare(FrontSqualls.Weather, onsets))
            {
                bare++;
                TestContext.Out?.WriteLine($"bare at {at}, {comes:0} s: {string.Join(", ", onsets)}");
            }
            else early.Add(comes - onsets[0]);
        }
        early.Sort();
        TestContext.Out?.WriteLine($"{squalls.Count} squalls, {bare} bare; the first sign {early[0]:0} to {early[early.Count - 1]:0} s before, {early[early.Count / 2]:0} in the middle");
        Assert.That(bare, Is.Zero);
        Assert.That(early[early.Count / 2], Is.GreaterThan(300.0));
    }

    [Test]
    public void NoSquallComesBare() => NoneBare(4, 40.0, 5);

    [Test, Category("Long")]
    public void NoSquallComesBareInAHundredAndTwentyDays() => NoneBare(8, 120.0, 40);

    [Test]
    public void TheWarningHarmsNoMastAndLeavesTheSquallAndThePlansWindAsTheyWere()
    {
        var pace = PaceSettings.Default;
        var off = Unwarned();
        var s = new WeatherCells.Systems();
        float most = 0f;
        int warned = 0, struck = 0;
        foreach (var (at, comes) in Squalls(4, 40.0))
            for (double t = comes - 720.0; t <= comes + 240.0; t += 15.0)
            {
                WeatherCells.Now(Seed, pace.Weather(t), pace, at, s, WeatherAhead.Near);
                var with = WeatherCells.Wind(Seed, at, s);
                var plans = WeatherCells.Unbelted(Seed, at, s);
                WeatherCells.Fronts(at, s, out _, out float line);
                s.pace = off;
                var without = WeatherCells.Wind(Seed, at, s);
                Assert.That(WeatherCells.Unbelted(Seed, at, s), Is.EqualTo(plans));
                if (with != without)
                {
                    warned++;
                    if (with.magnitude > without.magnitude + 1e-3f) most = Mathf.Max(most, WeatherCells.Strength(with.magnitude));
                    Assert.That(with.magnitude, Is.GreaterThan(without.magnitude - 1e-3f), "never a lull");
                }
                if (float.IsNaN(line) || line > 0f || line < -2000f) continue;
                struck++;
                Assert.That(with, Is.EqualTo(without), $"the squall at {at}, {t:0} s, {line:0} m");
            }
        Assert.That(warned, Is.GreaterThan(50));
        Assert.That(struck, Is.GreaterThan(20));
        Assert.That(most, Is.InRange(2.5f, FrontSqualls.HarmsNoMast + 0.01f));
    }

    [Test]
    public void ItBlowsUpThroughAFog()
    {
        var sign = FrontSqualls.Ahead(0.8f, 5f);
        Assert.That(sign.up, Is.EqualTo(1f).Within(1e-4f));
        foreach (float speed in new[] { 0f, 0.5f, 1.6f, 2.5f })
        {
            var wind = new Vector2(speed, 0f);
            var up = FrontSqualls.Warned(wind, Vector2.zero, sign, FrontSqualls.GetsUp.byDefault, 1f, Vector2.up);
            var inFog = FrontSqualls.Warned(wind, Vector2.zero, sign, FrontSqualls.GetsUp.byDefault, Fog.FogWind, Vector2.up);
            Assert.That(WeatherCells.Strength(inFog.magnitude), Is.InRange(WeatherCells.Strength(speed) + 1f, 3f), $"in a fog's {speed} m/s");
            Assert.That(WeatherCells.Strength(up.magnitude) - WeatherCells.Strength(speed), Is.GreaterThan(1f), $"in {speed} m/s");
        }
        Assert.That(FrontSqualls.Ahead(0.8f, 9f).up, Is.Zero);
        Assert.That(FrontSqualls.Ahead(0.8f, 0f).up, Is.Zero);
        Assert.That(FrontSqualls.Ahead(0.8f, -5f).up, Is.Zero);
    }

    [Test]
    public void AnyWindBacksAndAStrongOneGetsUpNoFurther()
    {
        foreach (float speed in new[] { 1.6f, 5f })
        {
            var breeze = new Vector2(0f, speed);
            Assert.That(Vector2.SignedAngle(breeze, FrontSqualls.Warned(breeze, Vector2.zero, FrontSqualls.Ahead(0.8f, 5f), FrontSqualls.GetsUp.byDefault, 1f, Vector2.up)), Is.EqualTo(FrontSqualls.BacksBy).Within(0.5f), $"{speed} m/s");
        }
        var wind = new Vector2(0f, 11f);
        var turned = FrontSqualls.Warned(wind, Vector2.zero, FrontSqualls.Ahead(0.8f, 5f), FrontSqualls.GetsUp.byDefault, 1f, Vector2.up);
        Assert.That(Vector2.SignedAngle(wind, turned), Is.EqualTo(FrontSqualls.BacksBy).Within(0.5f));
        Assert.That(WeatherCells.Strength(turned.magnitude), Is.LessThanOrEqualTo(FrontSqualls.HarmsNoMast + 0.01f));
    }

    [Test]
    public void BehindAColdFrontTheWindStaysRoundAndIsGusty()
    {
        var pace = PaceSettings.Default;
        pace[Calm.CalmDays] = 0f;
        pace[Fog.FogDays] = 0f;
        var s = new WeatherCells.Systems();
        int n = 0, held = 0, gusty = 0;
        foreach (var (at, comes) in Squalls(4, 40.0))
            for (double t = comes + 180.0; t <= comes + 900.0; t += 60.0)
            {
                WeatherCells.Now(Seed, pace.Weather(t), pace, at, s, WeatherAhead.Near);
                WeatherCells.Fronts(at, s, out _, out float line);
                if (float.IsNaN(line) || line > -2000f || line < -20000f) continue;
                n++;
                if (Vector2.Angle(WeatherCells.Wind(Seed, at, s), WeatherCells.Unbelted(Seed, at, s)) <= 30f) held++;
                if (WeatherCells.At(Seed, at, Vector2.zero, s).gusty > 0.5f) gusty++;
            }
        TestContext.Out?.WriteLine($"{n} moments 2 to 20 km behind: {held} within 30 degrees of the weather's own, {gusty} gusty");
        Assert.That(n, Is.GreaterThan(30));
        Assert.That(held, Is.GreaterThan(0.85f * n));
        Assert.That(gusty, Is.GreaterThan(0.8f * n));
    }

    [Test]
    public void TheShareHoldsAcrossTheStretchAndEasesBehind()
    {
        float Share(float aheadWarm, float aheadCold) => FrontWind.Share(0.9f, 0.9f, 0.9f, 30f, aheadWarm, 30f, aheadCold, 40f);
        Assert.That(Share(20f, 60f), Is.Zero);
        for (float x = 5f; x > -40f; x -= 1f) Assert.That(Share(x, x + 45f), Is.EqualTo(1f).Within(1e-3f), $"{x} km ahead of the warm front");
        for (float y = 5f; y >= -FrontWind.KeptBehindKm; y -= 1f) Assert.That(Share(y - 45f, y), Is.EqualTo(1f).Within(1e-3f), $"{y} km ahead of the cold front");
        Assert.That(Share(-90f, -FrontWind.GoneBehindKm), Is.Zero);
        float last = 0f;
        for (float x = FrontWind.RisesOverKm; x >= 0f; x -= 1f)
        {
            float rise = FrontWind.Rise(1f, x);
            Assert.That(rise - last, Is.LessThan(1.01f * FrontWind.RisesBy / FrontWind.RisesOverKm + 1e-5f), "evenly");
            last = rise;
        }
        Assert.That(last, Is.EqualTo(FrontWind.RisesBy).Within(1e-5f));
    }
}
