// Fog banks as long ovals drifting with the wind (experiment #1297, behind -fog-banks, off by default): each bank three to five times longer than it is wide, lying along the wind it formed in and drifting with it at 1 to 3 m/s, only where that wind was light; thick inside, clear a little past its grey wall, its top low enough for a mast to stand over it; a pure sum of the seed, the clock and the place, the same round the world.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class FogBankTests
{
    const int Seed = 1;

    [TearDown]
    public void Off() => FogBanks.On = false;

    static List<FogBanks.Bank> Seen(int days)
    {
        FogBanks.On = true;
        var pace = PaceSettings.Default;
        var all = new List<FogBanks.Bank>();
        var near = new List<FogBanks.Bank>();
        var known = new HashSet<(double, float)>();
        double from = Storms.QuietSeconds(pace);
        for (double t = from; t < from + days * pace.DaySeconds; t += 300.0)
        {
            FogBanks.Near(Seed, Storms.Clock(pace.Weather(t), pace), pace, World.HomeCentre, 40000f, near);
            foreach (var b in near)
                if (known.Add((b.start, b.halfWide))) all.Add(b);
        }
        return all;
    }

    [Test]
    public void OffUnlessAsked() => Assert.IsFalse(FogBanks.On);

    [Test]
    public void LongOvalsAlongTheWindDriftingWithIt()
    {
        var banks = Seen(10);
        Assert.Greater(banks.Count, 10, "banks within 40 km of home over 10 days");
        foreach (var b in banks)
        {
            Assert.That(2f * b.halfWide, Is.InRange(FogBanks.LeastWide, FogBanks.MostWide));
            Assert.That(b.halfLong / b.halfWide, Is.InRange(FogBanks.LeastLong - 1e-4f, FogBanks.MostLong + 1e-4f));
            Assert.That(b.drift.magnitude, Is.InRange(FogBanks.LeastDrift - 1e-4f, FogBanks.MostDrift + 1e-4f));
            Assert.Greater(Vector2.Dot(b.drift.normalized, b.along), 0.999f, "drifting the way it lies");
            Assert.That(b.top, Is.InRange(FogBanks.LeastTop, FogBanks.MostTop));
        }
    }

    [Test]
    public void ThickInsideClearPastItsWall()
    {
        var pace = PaceSettings.Default;
        int judged = 0;
        foreach (var b in Seen(10))
        {
            double clock = b.start + 0.5 * b.lasts, weather = clock * pace.weatherPace;
            var mid = b.At(clock);
            var across = new Vector2(-b.along.y, b.along.x);
            float outside = Fog.At(Seed, mid + across * (b.halfWide + Fog.Rim + 50f), weather, pace).fog;
            if (outside > 0f) continue;
            Assert.Greater(Fog.At(Seed, mid, weather, pace).fog, 0.99f, "the bank's middle");
            Assert.Greater(Fog.At(Seed, mid + b.along * (0.9f * b.halfLong), weather, pace).fog, 0.5f, "near its long end");
            judged++;
        }
        Assert.Greater(judged, 5);
    }

    [Test]
    public void TheSameRoundTheWorld()
    {
        var pace = PaceSettings.Default;
        foreach (var b in Seen(10))
        {
            double clock = b.start + 0.5 * b.lasts, weather = clock * pace.weatherPace;
            foreach (float r in new[] { 0f, 0.9f, 1.1f })
            {
                var at = b.At(clock) + new Vector2(0f, r * b.halfWide);
                var here = Fog.At(Seed, at, weather, pace);
                Assert.AreEqual(here.fog, Fog.At(Seed, at, weather, pace).fog);
                Assert.AreEqual(here.fog, Fog.At(Seed, at + new Vector2(World.Around, 0f), weather, pace).fog, 1e-4f);
            }
        }
    }
}
