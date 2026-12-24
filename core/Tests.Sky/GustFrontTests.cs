// A storm's gust front (#1601, experiment #1142): its wind comes a minute or more before its rain, at a place it drifts over and at one it grows over, full within half a minute and blowing out from it; never in the village's waters; the same for a copy of the weather; and with gustFront 0 a storm's wind is its rain's, as before.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GustFrontTests
{
    const int Seed = 1;

    static WeatherCells.Systems With(GustFront.Blow b) => new() { blows = new[] { b }, blowCount = 1 };

    static GustFront.Blow Storm(float size, bool drifts = true) => new()
    {
        at = Vector2.zero, way = drifts ? new Vector2(1f, 0f) : Vector2.zero, moves = drifts ? 1f : 0f, radius = Storms.Radius(size),
        lead = 600f, size = size, gale = 1f, ran = 1e6f,
    };

    static float Blows(GustFront.Blow b, Vector2 at) => GustFront.Share(b, at, out _, out _);

    [Test]
    public void TheEdgeStandsAheadOnTheSideTheStormDriftsTo()
    {
        foreach (float size in new[] { 0.1f, 0.5f, 0.9f })
        {
            var b = Storm(size);
            float r = Storms.Radius(size);
            Assert.That(Blows(b, new Vector2(r + 601f, 0f)), Is.Zero);
            Assert.That(Blows(b, new Vector2(r + 499f, 0f)), Is.EqualTo(1f).Within(1e-3f));
            Assert.That(Storms.Rain(r + 499f, size), Is.Zero, "no rain there yet");
            Assert.That(Blows(b, new Vector2(-r - 1f, 0f)), Is.Zero, "closed to the rain behind");
            GustFront.Share(b, new Vector2(r + 300f, 0f), out var toward, out _);
            Assert.That(Vector2.Angle(toward, Vector2.right), Is.LessThan(1f));
            GustFront.Share(b, new Vector2(0f, r - 50f), out toward, out _);
            Assert.That(toward.y, Is.GreaterThan(0.8f), "out from the storm at its side");
            var standing = Storm(size, false);
            for (int k = 0; k < 8; k++)
            {
                var way = new Vector2(Mathf.Cos(k * 0.785f), Mathf.Sin(k * 0.785f));
                Assert.That(Blows(standing, way * (r + 450f)), Is.EqualTo(1f).Within(1e-3f), "a standing storm's runs out all round");
            }
        }
    }

    [Test]
    public void TheWindIsTheStormsOwnAheadOfTheRainAndTurnsOutFromIt()
    {
        var s = With(Storm(0.9f));
        var l = new WeatherCells.Local();
        GustFront.Add(new Vector2(Storms.Radius(0.9f) + 400f, 0f), s, ref l);
        var own = new Vector2(0f, 6f);
        Assert.That(WeatherHere.FeltStrength(own, l), Is.EqualTo(WeatherHere.StormWind(0.9f)).Within(1e-3f));
        Assert.That(WeatherHere.SeaStrength(own, l), Is.EqualTo(WeatherHere.StormSeaWind(0.9f)).Within(1e-3f));
        var felt = WeatherHere.Felt(SeaWeather.Default, own, l, 0f, Seed, 0.0, PaceSettings.Default);
        Assert.That(Vector2.Angle(felt.windToward, Vector2.right), Is.LessThan(1f));
        Assert.That(felt.gusts, Is.GreaterThan(0.6f));
    }

    static List<(Vector2 at, double comes, bool grew)> Rains(PaceSettings pace, int places, double days)
    {
        var s = new WeatherCells.Systems();
        var found = new List<(Vector2, double, bool)>();
        for (int k = 0; k < places; k++)
        {
            float a = k * 45f * Mathf.Deg2Rad;
            var at = World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 25000f;
            foreach (var spell in WeatherKinds.Spells(Storms.Weather, Seed, at, 1200.0, days * pace.DaySeconds, pace, 0f, 20.0))
            {
                WeatherCells.Now(Seed, pace.Weather(spell.comes), pace, at, s, WeatherAhead.Near);
                bool grew = false;
                for (int i = 0; i < s.blowCount; i++) grew |= (s.blows[i].at - at).magnitude < s.blows[i].radius - 200f;
                found.Add((at, spell.comes, grew));
            }
        }
        return found;
    }

    static double WindBefore(PaceSettings pace, Vector2 at, double rain)
    {
        var s = new WeatherCells.Systems();
        double t = rain + 40.0;
        for (; t > rain - 400.0; t -= 4.0)
        {
            WeatherCells.Now(Seed, pace.Weather(t), pace, at, s, WeatherAhead.Near);
            var l = WeatherCells.At(Seed, at, Vector2.zero, s);
            if (t < rain && Mathf.Max(l.blow, Mathf.SmoothStep(0f, 1f, l.storm / 0.75f)) < 0.5f) break;
        }
        return rain - t;
    }

    [Test]
    public void EveryStormsWindComesAMinuteOrMoreBeforeItsRain()
    {
        var pace = PaceSettings.Default;
        int grew = 0, came = 0;
        foreach (var (at, comes, over) in Rains(pace, 8, 20.0))
        {
            if (over) grew++;
            else came++;
            Assert.That(WindBefore(pace, at, comes), Is.GreaterThan(60.0), $"at {at}, {comes:0} s, {(over ? "grew overhead" : "came across")}");
        }
        Assert.That(grew, Is.GreaterThan(5));
        Assert.That(came, Is.GreaterThan(5));
        var off = pace;
        off[GustFront.Lead] = 0f;
        foreach (var (at, comes, _) in Rains(off, 2, 10.0)) Assert.That(WindBefore(off, at, comes), Is.LessThan(30.0), "with none the wind comes with the rain");
    }

    [Test]
    public void StormsComeWhenAndWhereTheyDid()
    {
        var off = PaceSettings.Default;
        off[GustFront.Lead] = 0f;
        var with = Rains(PaceSettings.Default, 8, 20.0);
        var without = Rains(off, 8, 20.0);
        Assert.That(with.Count, Is.EqualTo(without.Count));
        for (int i = 0; i < with.Count; i++) Assert.That(with[i].comes, Is.EqualTo(without[i].comes).Within(1e-6));
    }

    [Test]
    public void NoneReachesTheVillagesWaters()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        for (int seed = 1; seed <= 3; seed++)
            for (double t = 0.0; t < 20.0 * pace.DaySeconds; t += 40.0)
            {
                WeatherCells.Now(seed, pace.Weather(t), pace, World.HomeCentre, s, 10000f);
                for (int k = 0; k < 8 && s.blowCount > 0; k++)
                {
                    float a = k * 45f * Mathf.Deg2Rad;
                    var l = new WeatherCells.Local();
                    GustFront.Add(World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (pace[Storms.HomeKm] * 1000f), s, ref l);
                    Assert.That(l.blow, Is.Zero, $"seed {seed}, {t:0} s, {k * 45} degrees");
                }
            }
    }

    [Test]
    public void ACopyOfTheWeatherBlowsTheSame()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        var copy = new WeatherCells.Systems();
        int blew = 0;
        foreach (var (at, comes, _) in Rains(pace, 8, 20.0))
        {
            WeatherCells.Now(Seed, pace.Weather(comes - 40.0), pace, at, s);
            copy.CopyFrom(s);
            var a = WeatherCells.At(Seed, at, Vector2.zero, s);
            var b = WeatherCells.At(Seed, at, Vector2.zero, copy);
            Assert.That(b, Is.EqualTo(a));
            if (a.blow > 0.5f) blew++;
        }
        Assert.That(blew, Is.GreaterThan(1));
    }
}
