// The slow sun's sums (Climate/SlowSun.cs): a day as long as before, noon, midnight, sunrise and sunset where they were, a third of the pace within 7.5 degrees of the horizon at home, no jump in pace anywhere, the clock and the sky turned into each other and back, and the even sun giving back what it is given to the bit.
using System;
using NUnit.Framework;
using UnityEngine;

public sealed class SlowSunTests
{
    static readonly SlowSun Slow = new(SlowSun.Asked);

    static float Altitude(double skyDays) => Mathf.Asin(Mathf.Clamp(Mathf.Cos(Warmth.HomeLatitude * Mathf.Deg2Rad) * (float)Math.Cos((skyDays - 0.5) * 2.0 * Math.PI), -1f, 1f)) * Mathf.Rad2Deg;

    [Test]
    public void ADayIsAsLongAsItWasAndNoonMidnightSunriseAndSunsetStayWhereTheyAre()
    {
        for (int day = -2; day < 40; day++)
            foreach (double quarter in new[] { 0.0, 0.25, 0.5, 0.75 })
                Assert.That(Slow.SkyDays(day + quarter), Is.EqualTo(day + quarter).Within(1e-12));
    }

    [Test]
    public void TheSunGoesAtAThirdOfItsPaceFromSevenAndAHalfDegreesOverTheHorizonToSevenAndAHalfUnder()
    {
        double band = 0.0;
        const double step = 1.0 / 86400.0;
        for (double clock = 0.0; clock < 1.0; clock += step)
        {
            double sky = Slow.SkyDays(clock);
            if (Mathf.Abs(Altitude(sky)) > SlowSun.Band - 0.01f) continue;
            band += step;
            Assert.That((Slow.SkyDays(clock + step) - sky) / step, Is.EqualTo(1.0 / 3.0).Within(0.002), "at " + clock);
        }
        Assert.That(band * GameDay.Seconds / 2.0, Is.EqualTo(155.0).Within(1.0), "seconds of play a sunset, with nobody hurrying");
    }

    [Test]
    public void ThePaceNeverJumpsAndTheSkyNeverGoesBack()
    {
        const double step = 1.0 / 20000.0;
        double was = double.NaN;
        float quickest = 0f;
        for (double clock = 0.0; clock < 2.0; clock += step)
        {
            double pace = (Slow.SkyDays(clock + step) - Slow.SkyDays(clock)) / step;
            Assert.That(pace, Is.GreaterThan(0.33));
            if (!double.IsNaN(was)) Assert.That(Math.Abs(pace - was), Is.LessThan(0.005), "at " + clock);
            Assert.That(Slow.Pace((float)(Slow.SkyDays(clock) % 1.0 * 24.0)), Is.EqualTo(pace).Within(0.005), "at " + clock);
            was = pace;
            quickest = Mathf.Max(quickest, (float)pace);
        }
        Assert.That(quickest, Is.EqualTo(1.27f).Within(0.02f), "noon and night, times as quick");
    }

    [Test]
    public void TheClockIsFoundBackFromTheSkysHour()
    {
        foreach (float times in new[] { 1.5f, 2f, 3f, 4f })
        {
            var sun = new SlowSun(times);
            for (double clock = -1.0; clock < 3.0; clock += 0.000731)
                Assert.That(sun.ClockDays(sun.SkyDays(clock)), Is.EqualTo(clock).Within(1e-10));
            for (float hour = 0f; hour < 24f; hour += 0.13f)
                Assert.That(Mathf.DeltaAngle(sun.SkyHour(sun.ClockHour(hour)) * 15f, hour * 15f), Is.EqualTo(0f).Within(0.001f));
        }
    }

    [Test]
    public void APlaceToTheEastHasItsOwnSlowDuskSooner()
    {
        for (float clock = 0f; clock < 24f; clock += 0.17f)
            foreach (float east in new[] { -11f, -1f, 0f, 0.4f, 6f })
                Assert.That(Mathf.DeltaAngle(Slow.LocalHour(Slow.SkyHour(clock), east) * 15f, Slow.SkyHour(Mathf.Repeat(clock + east, 24f)) * 15f), Is.EqualTo(0f).Within(0.001f));
    }

    [Test]
    public void TheEvenSunGivesBackWhatItIsGivenToTheBit()
    {
        foreach (var sun in new[] { SlowSun.None, new SlowSun(1f), new SlowSun(0f), default })
        {
            Assert.IsFalse(sun.On);
            for (double days = -3.0; days < 50.0; days += 0.0137)
            {
                Assert.AreEqual(BitConverter.DoubleToInt64Bits(days), BitConverter.DoubleToInt64Bits(sun.SkyDays(days)));
                Assert.AreEqual(BitConverter.DoubleToInt64Bits(days), BitConverter.DoubleToInt64Bits(sun.ClockDays(days)));
            }
            Assert.AreEqual(1f, sun.Pace(18f));
        }
    }
}
