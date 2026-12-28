// The short nights' sums (Climate/SlowSun.cs, -short-nights): of a day of twenty minutes six are dark and the day is as long as before, noon and midnight where they were, the sun up earlier by the clock and down later by as much, dusk and dawn as long as with the slow sun alone, no jump in pace, and the clock and the sky turned into each other and back.
using System;
using NUnit.Framework;
using UnityEngine;

public sealed class ShortNightsTests
{
    static readonly SlowSun Slow = new(SlowSun.Asked), Short = new(SlowSun.Asked, 0.0, SlowSun.NightsQuicker);

    static double SunsHeight(double skyDays) => Math.Cos(Warmth.HomeLatitude * Math.PI / 180.0) * Math.Cos((skyDays - 0.5) * 2.0 * Math.PI);

    static double Minutes(SlowSun sun, Func<double, bool> when)
    {
        const int steps = 86400;
        int counted = 0;
        for (int i = 0; i < steps; i++)
            if (when(SunsHeight(sun.SkyDays((i + 0.5) / steps)))) counted++;
        return counted * (double)GameDay.Minutes / steps;
    }

    [Test]
    public void SixMinutesOfTwentyAreDarkWhereNearlyEightWere()
    {
        Assert.That(Minutes(Slow, h => h < -0.12), Is.EqualTo(7.6).Within(0.1));
        Assert.That(Minutes(Short, h => h < -0.12), Is.EqualTo(6.0).Within(0.1));
    }

    [Test]
    public void DuskAndDawnAreAsLongAsTheyWere()
    {
        double band = Math.Sin(SlowSun.Band * Math.PI / 180.0);
        Assert.That(Minutes(Short, h => Math.Abs(h) < band), Is.EqualTo(Minutes(Slow, h => Math.Abs(h) < band)).Within(0.002));
    }

    [Test]
    public void NoonAndMidnightStayAndTheSunIsUpLongerByBothEnds()
    {
        for (int day = -2; day < 40; day++)
        {
            foreach (double half in new[] { 0.0, 0.5 }) Assert.That(Short.SkyDays(day + half), Is.EqualTo(day + half).Within(1e-12));
            Assert.That(Short.SkyDays(day + Short.Sunrise / 24.0), Is.EqualTo(day + 0.25).Within(1e-6));
            Assert.That(Short.SkyDays(day + Short.Sunset / 24.0), Is.EqualTo(day + 0.75).Within(1e-6));
        }
        Assert.That(6f - Short.Sunrise, Is.EqualTo(Short.Sunset - 18f).Within(1e-5f));
        Assert.That(6f - Short.Sunrise, Is.EqualTo(0.97f).Within(0.02f));
    }

    [Test]
    public void ThePaceNeverJumpsAndTheSkyNeverGoesBack()
    {
        const double step = 1.0 / 20000.0;
        double was = double.NaN;
        for (double clock = 0.0; clock < 2.0; clock += step)
        {
            double pace = (Short.SkyDays(clock + step) - Short.SkyDays(clock)) / step;
            Assert.That(pace, Is.GreaterThan(0.33));
            double noonOrMidnight = Math.Abs(clock * 2.0 - Math.Round(clock * 2.0));
            if (!double.IsNaN(was)) Assert.That(Math.Abs(pace - was), Is.LessThan(0.007), "at " + clock);
            if (noonOrMidnight > 0.01) Assert.That(Short.Pace((float)(Short.SkyDays(clock) % 1.0 * 24.0)), Is.EqualTo(pace).Within(0.007), "at " + clock);
            was = pace;
        }
    }

    [Test]
    public void TheClockIsFoundBackFromTheSkysHour()
    {
        foreach (float times in new[] { 1f, 1.5f, 3f, 4f })
            foreach (float nights in new[] { 1.2f, 1.6f, 3f })
            {
                var sun = new SlowSun(times, 0.0, nights);
                Assert.IsTrue(sun.On);
                for (double clock = -1.0; clock < 3.0; clock += 0.000731) Assert.That(sun.ClockDays(sun.SkyDays(clock)), Is.EqualTo(clock).Within(1e-10));
            }
    }

    [Test]
    public void LeftOutTheSlowSunIsWhatItWasToTheBit()
    {
        var left = new SlowSun(SlowSun.Asked, 0.0, SlowSun.Even);
        for (double days = -3.0; days < 50.0; days += 0.0137)
        {
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(Slow.SkyDays(days)), BitConverter.DoubleToInt64Bits(left.SkyDays(days)));
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(Slow.ClockDays(days)), BitConverter.DoubleToInt64Bits(left.ClockDays(days)));
        }
        Assert.AreEqual(6f, Slow.Sunrise);
    }
}
