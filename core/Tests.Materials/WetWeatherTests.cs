using System;
using NUnit.Framework;
using UnityEngine;

// How wet rain makes a place and how it dries (WetWeather, #1110): soaked in three minutes of full rain, the first drops before that, the film gone and the stuff dry in their order, and the same state for one who was there and one who comes late.
public class WetWeatherTests
{
    static float Drying(float sun, float wind) => 0.15f + 0.5f * sun + 0.35f * Mathf.Clamp01(wind / 9f);

    static WetWeather After(float seconds, float rain, float dry = 0f, float sun = 1f)
    {
        var w = new WetWeather();
        for (float t = 0f; t < seconds; t += 1f) w = w.Then(new WetWeather.Air(rain, 0f, Vector2.zero), 0f, 1f);
        for (float t = 0f; t < dry; t += 1f) w = w.Then(new WetWeather.Air(0f, sun, Vector2.up * 4f), Drying(sun, 4f), 1f);
        return w;
    }

    [Test]
    public void FullRainSoaksInThreeMinutesAndSpotsFirst()
    {
        var first = After(10f, 1f);
        Assert.That(first.spots, Is.InRange(0.3f, 0.7f));
        Assert.That(first.soak, Is.LessThan(0.1f));
        Assert.That(After(170f, 1f).soak, Is.LessThan(1f));
        Assert.That(After(181f, 1f).soak, Is.EqualTo(1f));
        Assert.That(After(120f, 0.2f).soak, Is.LessThan(After(120f, 1f).soak));
    }

    [Test]
    public void ItStaysShiningAfterTheRainThenDriesWithThePuddlesLast()
    {
        var soon = After(600f, 1f, 60f);
        Assert.IsTrue(soon.Drying);
        Assert.That(soon.film, Is.GreaterThan(0.5f));
        Assert.That(soon.steam, Is.GreaterThan(0.5f));
        var later = After(600f, 1f, 1500f);
        Assert.That(later.film, Is.EqualTo(0f));
        Assert.That(later.soak, Is.EqualTo(0f));
        Assert.That(later.pool, Is.GreaterThan(0.1f));
        Assert.IsTrue(After(600f, 1f, WetWeather.Memory).Dry);
    }

    [Test]
    public void ACloudyNightDriesSlowerThanASunnyNoon() => Assert.That(After(600f, 1f, 400f, 0f).soak, Is.GreaterThan(After(600f, 1f, 400f, 1f).soak));

    [Test]
    public void WhoComesLateSeesWhatWhoWasThereSees()
    {
        WetWeather.Air Weather(double t) => new(Mathf.Clamp01(Mathf.Sin((float)(t / 700.0))), Mathf.Clamp01(Mathf.Cos((float)(t / 900.0))), Vector2.up * 3f);
        double now = 20000.0;
        var late = WetWeather.At(now, Weather, Drying);
        var there = WetWeather.At(now - 3000.0, Weather, Drying);
        for (long k = (long)Math.Floor((now - 3000.0) / WetWeather.Step) + 1; k <= (long)Math.Floor(now / WetWeather.Step); k++) there = there.Stepped(k, Weather, Drying);
        Assert.That(there.soak, Is.EqualTo(late.soak));
        Assert.That(there.film, Is.EqualTo(late.film));
        Assert.That(there.pool, Is.EqualTo(late.pool));
        Assert.That(WetWeather.At(now + 4.0, Weather, Drying).soak, Is.EqualTo(late.soak));
    }

    [Test]
    public void TheDarkestCalmestNightDriesWithinWhatALatecomerLooksBackOn()
    {
        Assert.That(WetWeather.PoolGoes / Drying(0f, 0f), Is.LessThan(WetWeather.Memory));
        WetWeather.Air Weather(double t) => new(t < 10000.0 ? 1f : 0f, 0f, Vector2.zero);
        for (double after = 600.0; after <= 24000.0; after += 2600.0)
        {
            var there = new WetWeather();
            for (long k = 0; k <= (long)Math.Floor((10000.0 + after) / WetWeather.Step); k++) there = there.Stepped(k, Weather, Drying);
            var late = WetWeather.At(10000.0 + after, Weather, Drying);
            Assert.That(late.pool, Is.EqualTo(there.pool), $"{after} s after the rain");
            Assert.That(late.soak, Is.EqualTo(there.soak), $"{after} s after the rain");
        }
    }

    [Test]
    public void PorousStuffsAreTheDullOnes()
    {
        foreach (var s in WetStuff.All)
        {
            Assert.That(s.porous, Is.InRange(0f, 1f), s.name);
            Assert.That(s.shine, Is.InRange(0f, 1f), s.name);
            if (s == WetStuff.Dry) continue;
            Assert.IsFalse(s.porous >= 0.7f && s.shine >= 0.7f, s.name);
            if (s.porous < 0.3f) Assert.That(s.shine, Is.GreaterThan(0.7f), s.name);
        }
    }
}
