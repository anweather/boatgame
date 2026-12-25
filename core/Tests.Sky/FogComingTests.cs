// A fog coming is known from clear water (B111, Fog.Coming): wherever a fog or its haze lies, a bank is coming within the haze's reach of it, and a place in clear air with no haze, 1.5 to 4 km from a fog, already sees it coming within the wall's farthest reach; none comes in the quiet start or with fog taken away.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class FogComingTests
{
    const int Seed = 1;
    static readonly Vector2 Village = new(159f, 325f);

    static (double weather, PaceSettings pace) Thick()
    {
        var pace = PaceSettings.Default;
        double onset = WeatherKinds.Next(Fog.Weather, Seed, Village, 0.0, 0f, pace, 96 * 3600.0);
        Assert.That(double.IsNaN(onset), Is.False, "a fog over the village within four days");
        double weather = pace.Weather(onset + 120.0);
        Assert.That(Fog.At(Seed, Village, weather, pace).fog, Is.GreaterThanOrEqualTo(0.5f));
        return (weather, pace);
    }

    [Test]
    public void WhereverAFogOrItsHazeLiesABankIsComing()
    {
        var (weather, pace) = Thick();
        int foggy = 0;
        for (int t = -300; t <= 900; t += 150)
            for (int x = -12; x <= 12; x++)
                for (int z = -12; z <= 12; z++)
                {
                    var at = Village + new Vector2(x, z) * 500f;
                    double w = weather + t * pace.weatherPace;
                    var a = Fog.At(Seed, at, w, pace);
                    if (a.fog <= 0f && a.haze <= 0f) continue;
                    foggy++;
                    Assert.That(Fog.Coming(Seed, at, w, pace, Fog.HazeOut), Is.True, $"{at} at {t} s: fog {a.fog}, haze {a.haze}");
                }
        Assert.That(foggy, Is.GreaterThan(50));
    }

    [Test]
    public void AFewKilometresOffAFogItIsSeenComingInClearAir()
    {
        var (weather, pace) = Thick();
        var foggy = new List<Vector2>();
        var clear = new List<Vector2>();
        for (int x = -24; x <= 24; x++)
            for (int z = -24; z <= 24; z++)
            {
                var at = Village + new Vector2(x, z) * 500f;
                var a = Fog.At(Seed, at, weather, pace);
                if (a.fog >= 0.5f) foggy.Add(at);
                else if (a.fog <= 0f && a.haze <= 0f) clear.Add(at);
            }
        int seen = 0;
        foreach (var at in clear)
        {
            float nearest = float.MaxValue;
            foreach (var f in foggy) nearest = Mathf.Min(nearest, (f - at).magnitude);
            if (nearest < 1500f || nearest > 4000f) continue;
            seen++;
            Assert.That(Fog.Coming(Seed, at, weather, pace, Fog.BankSeenFrom), Is.True, $"{at}, {nearest:0} m from the fog");
        }
        Assert.That(seen, Is.GreaterThanOrEqualTo(4));
    }

    [Test]
    public void NoneInTheQuietStart()
    {
        var pace = PaceSettings.Default;
        Assert.That(Fog.Coming(Seed, Village, pace.Weather(0.0), pace, Fog.BankSeenFrom), Is.False);
    }

    [Test]
    public void NoneComesWhenFogIsTakenAway()
    {
        var (weather, pace) = Thick();
        var none = pace;
        none[Fog.FogDays] = 0f;
        Assert.That(Fog.Coming(Seed, Village, weather, none, Fog.BankSeenFrom), Is.False);
        Assert.That(Fog.Coming(Seed, Village, double.NaN, pace, Fog.BankSeenFrom), Is.False);
    }
}
