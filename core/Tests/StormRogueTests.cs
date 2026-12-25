// A great storm's rogue waves (B163): where and when one comes, fixed by the seed; how often one comes near a boat in an hour of great storm; and how high it stands against the sea, the table in unity/docs/sea-and-waves.md.
using System;
using System.Collections.Generic;
using NUnit.Framework;

public class StormRogueTests
{
    const int Tps = 6;

    [Test]
    public void TheSeedAloneSaysWhereAndWhenOneComes()
    {
        var a = new List<StormRogues.Rogue>();
        var b = new List<StormRogues.Rogue>();
        StormRogues.Near(1, 500, -300, 4000, 0, 6 * 3600, a);
        StormRogues.Near(1, 500, -300, 4000, 0, 6 * 3600, b);
        Assert.That(a.Count, Is.GreaterThan(10));
        Assert.That(b, Is.EqualTo(a), "the same rogues a second time");
        StormRogues.Near(2, 500, -300, 4000, 0, 6 * 3600, b);
        Assert.That(b, Is.Not.EqualTo(a), "another seed, other rogues");
        foreach (var r in a)
        {
            Assert.That(r.X, Is.InRange(r.I * StormRogues.Cell, (r.I + 1) * StormRogues.Cell));
            Assert.That(r.Time, Is.InRange(r.N * StormRogues.Slot, (r.N + 1) * StormRogues.Slot));
        }
    }

    [Test]
    public void OneComesWithinThreeHundredMetresOfABoatAboutOnceInFiveHoursOfGreatStorm()
    {
        var found = new List<StormRogues.Rogue>();
        double hours = 2000, within = 300;
        int count = 0;
        for (int k = 0; k < 40; k++)
        {
            StormRogues.Near(7, k * 9100.0, k * -5300.0, within, 0, hours / 40 * 3600, found);
            count += found.Count;
        }
        double perHour = count / hours, expected = StormRogues.PerHour(within);
        TestContext.Progress.WriteLine($"within {within} m: {perHour:0.000} an hour counted, {expected:0.000} expected");
        Assert.That(perHour, Is.EqualTo(expected).Within(expected * 0.25));
        Assert.That(expected, Is.InRange(0.15, 0.3));
        foreach (var r in new[] { 150.0, 300, 600, 1000, 1500 })
            TestContext.Progress.WriteLine($"  within {r,5:0} m: one an hour {StormRogues.PerHour(r):0.00}, one every {60 / StormRogues.PerHour(r):0} min");
    }

    [Test]
    public void ItStandsAboutTwiceTheSeasSignificantHeightAtItsPlace()
    {
        foreach (var hs in new[] { 6.0, 7.0, 8.0, 10.0 })
        {
            var r = new StormRogues.Rogue(0, 0, 0, 100, 200, 600);
            var w = StormRogues.Of(r, 0.0, -1.0, hs, Tps);
            double high = 0, low = 0, peakAt = 0;
            for (long t = w.StartTick; t <= w.EndTick; t++)
            {
                double h = w.HeightAt(r.X, r.Z, t);
                if (h > high) { high = h; peakAt = (t - w.StartTick) / (double)Tps; }
                low = Math.Min(low, h);
            }
            double upwind = 0;
            for (long t = w.StartTick; t <= w.EndTick; t++) upwind = Math.Max(upwind, w.HeightAt(r.X, r.Z + 3 * StormRogues.Length(hs), t));
            TestContext.Progress.WriteLine($"Hs {hs:0} m: {StormRogues.Length(hs):0} m long, trough to crest {high - low:0.0} m ({(high - low) / hs:0.00} Hs), crest {high:0.0} m, peaks {peakAt:0} s after it rises (the sum {StormRogues.SecondsToPeak(hs):0}), {upwind:0.0} m crest 3 lengths upwind on its way in");
            Assert.That((high - low) / hs, Is.InRange(1.6, 2.2), "about twice the sea's significant height");
            Assert.That(high, Is.EqualTo(StormRogues.Height(hs)).Within(0.1 * hs));
            Assert.That(upwind, Is.LessThan(high * 0.75), "lower as it comes in, gathering to its place");
            Assert.That(peakAt, Is.GreaterThan(30), "seen coming for half a minute and more");
        }
    }
}
