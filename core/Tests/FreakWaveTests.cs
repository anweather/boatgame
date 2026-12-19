using System;
using System.Collections.Generic;
using NUnit.Framework;

// A freak wave at a boat in a great storm (B292): when the chance book raises one, how often, and how early it is seen.
public class FreakWaveTests
{
    const int Tps = 20;

    static List<double> Waves(int seed, double hours, Func<double, float> strength, IReadOnlyList<string> boats, FreakWaves freaks = null, ChanceBook book = null, double from = 0)
    {
        freaks ??= new FreakWaves();
        book ??= new ChanceBook(seed);
        var at = new List<double>();
        for (double t = from; t < from + hours * 3600.0; t += 1.0)
            if (freaks.Step(book, boats, t, strength(t)) != null) at.Add(t);
        return at;
    }

    [Test]
    public void ItsGreatStormIsTheRogueWavesOne() => Assert.That(FreakWaves.GreatFrom, Is.EqualTo((float)StormRogues.GreatFrom));

    [Test]
    public void NeverOutsideAGreatStorm()
    {
        for (int seed = 1; seed <= 20; seed++)
            Assert.That(Waves(seed, 3, _ => 4.8f, new[] { "Ship" }), Is.Empty, $"seed {seed}");
    }

    [Test]
    public void NoMoreThanOneAnHourPerBoatAndItComes()
    {
        int total = 0;
        double hours = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            var at = Waves(seed, 6, _ => 5.5f, new[] { "Ship" });
            for (int i = 1; i < at.Count; i++) Assert.That(at[i] - at[i - 1], Is.GreaterThanOrEqualTo(FreakWaves.Hour), $"seed {seed}");
            total += at.Count;
            hours += 6;
            if (at.Count > 0) TestContext.Progress.WriteLine($"seed {seed}: first at {at[0] / 60:0} min, {at.Count} in 6 h");
        }
        TestContext.Progress.WriteLine($"freak waves a boat meets in an hour of great storm: {total / hours:0.00}");
        Assert.That(total / hours, Is.InRange(0.5, 1.0), "most hours of great storm bring one, none brings two");
    }

    [Test]
    public void TwoBoatsEachMeetTheirOwnAtMostOnceAnHour()
    {
        var freaks = new FreakWaves();
        var book = new ChanceBook(7);
        var byBoat = new Dictionary<string, List<double>> { ["Ship"] = new(), ["Log raft"] = new() };
        var boats = new[] { "Ship", "Log raft" };
        for (double t = 0; t < 8 * 3600.0; t += 1.0)
            if (freaks.Step(book, boats, t, 6f) is { } hit) byBoat[hit].Add(t);
        foreach (var kv in byBoat)
        {
            for (int i = 1; i < kv.Value.Count; i++) Assert.That(kv.Value[i] - kv.Value[i - 1], Is.GreaterThanOrEqualTo(FreakWaves.Hour), kv.Key);
            Assert.That(kv.Value, Is.Not.Empty, kv.Key);
        }
    }

    [Test]
    public void AReloadBringsNoSecondOneInsideTheHour()
    {
        var freaks = new FreakWaves();
        var book = new ChanceBook(3);
        var first = Waves(3, 2, _ => 6f, new[] { "Ship" }, freaks, book);
        Assert.That(first, Is.Not.Empty);
        double met = first[^1];
        var loaded = new FreakWaves();
        loaded.Load(freaks.Saved());
        var reloadedBook = new ChanceBook(3);
        var after = Waves(3, 1.0 / 60.0 * 59.0, _ => 6f, new[] { "Ship" }, loaded, reloadedBook, met + 1.0);
        Assert.That(after, Is.Empty);
        Assert.That(loaded.LastAt("Ship"), Is.EqualTo(freaks.LastAt("Ship")));
    }

    [Test]
    public void AStormThatEasesPassesItsWaitingMoment()
    {
        var freaks = new FreakWaves();
        var book = new ChanceBook(11);
        Assert.That(freaks.Step(book, new[] { "Ship" }, 0, 6f), Is.Null);
        Assert.That(FreakWaves.WaitingFor(book, "Ship"), Is.True);
        freaks.Step(book, new[] { "Ship" }, 1, 3f);
        Assert.That(book.IsWaiting, Is.False);
        Assert.That(book.Last.end, Is.EqualTo(ChanceEnd.Passed));
    }

    [Test]
    public void ItBreaksAboardAtThreeTimesTheCrestsReach() => Assert.That(FreakWaves.ReachTimes * 0.4f, Is.EqualTo(1.2f).Within(1e-5f));

    [Test]
    public void TheTroughAndTheWallAreSeenFiveSecondsAhead()
    {
        foreach (var hs in new[] { 6.0, 8.0, 10.0 })
        {
            double x = 0, z = 0;
            var w = StormRogues.At(x, z, 0, 0.0, -1.0, hs, Tps);
            long peak = 0;
            double high = double.MinValue;
            for (long t = w.StartTick; t <= w.EndTick; t++)
            {
                double h = w.HeightAt(x, z, t);
                if (h > high) { high = h; peak = t; }
            }
            long ahead = peak - 5 * Tps;
            double trough = double.MaxValue, troughAt = 0;
            for (double d = 0; d <= StormRogues.Length(hs); d += 1.0)
            {
                double h = w.HeightAt(x, z + d, ahead);
                if (h < trough) { trough = h; troughAt = d; }
            }
            double wall = double.MinValue;
            for (double d = troughAt; d <= troughAt + StormRogues.Length(hs); d += 1.0) wall = Math.Max(wall, w.HeightAt(x, z + d, ahead));
            double atBoat = w.HeightAt(x, z, ahead);
            TestContext.Progress.WriteLine($"Hs {hs:0} m, 5 s before it peaks: at the boat {atBoat:0.0} m, a trough {trough:0.0} m {troughAt:0} m ahead, the wall behind it {wall:0.0} m, a face of {wall - trough:0.0} m (its crest {high:0.0} m, {(peak - w.StartTick) / (double)Tps:0} s after it rises)");
            Assert.That(trough, Is.LessThan(-0.7 * hs), "a deep trough opens ahead");
            Assert.That(wall - trough, Is.GreaterThan(hs), "the face behind it, from the trough, hides the horizon from a deck");
            Assert.That((peak - w.StartTick) / (double)Tps, Is.GreaterThan(5));
        }
    }

    [Test]
    public void EachBoatIsSignedByTheSeaAtItself()
    {
        var freaks = new FreakWaves();
        var book = new ChanceBook(7);
        var boats = new[] { "Own raft 2", "Ship" };
        var seas = new[] { 1.2f, 6f };
        int calm = 0, storm = 0;
        for (double t = 0; t < 30 * FreakWaves.Hour; t += 1.0)
        {
            var hit = freaks.Step(book, boats, seas, t);
            if (hit == "Own raft 2") calm++;
            if (hit == "Ship") storm++;
        }
        Assert.AreEqual(0, calm, "no freak wave in calm water while another boat is in a great storm");
        Assert.Greater(storm, 0, "the boat in the great storm meets them");
    }
}
