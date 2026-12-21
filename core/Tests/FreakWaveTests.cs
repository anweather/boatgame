using System;
using System.Collections.Generic;
using NUnit.Framework;

// A freak wave at a boat in a great storm (B292; seen coming, B490): raised when its moment begins, about once an hour of great storm, its trough and wall seen about a minute ahead; the only chance whether its crest breaks, drawn in its last 15 s, foretold the same as the book settles it, and shown by its crest's white from its start to its end.
public class FreakWaveTests
{
    const int Tps = 20;
    const double ToPeak = 55.0;

    static List<(double at, FreakFate fate)> Raised(int seed, double hours, Func<double, float> strength, IReadOnlyList<string> boats, FreakWaves freaks = null, ChanceBook book = null, double from = 0)
    {
        freaks ??= new FreakWaves();
        book ??= new ChanceBook(seed);
        var at = new List<(double, FreakFate)>();
        for (double t = from; t < from + hours * 3600.0; t += 1.0)
            if (freaks.Step(book, boats, t, strength(t), ToPeak, out var fate) != null) at.Add((t, fate));
        return at;
    }

    static List<double> Waves(int seed, double hours, Func<double, float> strength, IReadOnlyList<string> boats, FreakWaves freaks = null, ChanceBook book = null, double from = 0) =>
        Raised(seed, hours, strength, boats, freaks, book, from).ConvertAll(r => r.at);

    [Test]
    public void ItsGreatStormIsTheRogueWavesOne() => Assert.That(FreakWaves.GreatFrom, Is.EqualTo((float)StormRogues.GreatFrom));

    [Test]
    public void NeverOutsideAGreatStorm()
    {
        for (int seed = 1; seed <= 20; seed++)
            Assert.That(Waves(seed, 3, _ => 4.8f, new[] { "Ship" }), Is.Empty, $"seed {seed}");
    }

    [Test]
    public void OneAnHourOfGreatStormTheFirstWithinIt()
    {
        int total = 0;
        double hours = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            var at = Waves(seed, 6, _ => 5.5f, new[] { "Ship" });
            Assert.That(at, Is.Not.Empty, $"seed {seed}");
            Assert.That(at[0], Is.InRange(FreakWaves.FirstLeast * FreakWaves.Hour - 1.0, FreakWaves.Hour + ChanceBook.Gap), $"seed {seed}: the first");
            for (int i = 1; i < at.Count; i++) Assert.That(at[i] - at[i - 1], Is.InRange(FreakWaves.Hour, FreakWaves.Hour + ChanceBook.Gap), $"seed {seed}");
            total += at.Count;
            hours += 6;
        }
        TestContext.Out?.WriteLine($"freak waves a boat meets in an hour of great storm: {total / hours:0.00}");
        Assert.That(total / hours, Is.InRange(0.8, 1.0));
    }

    [Test]
    public void OnlyTheGreatStormsTimeCounts()
    {
        var freaks = new FreakWaves();
        var book = new ChanceBook(5);
        var at = Waves(5, 4, t => (t / 600.0) % 2.0 < 1.0 ? 6f : 3f, new[] { "Ship" }, freaks, book);
        Assert.That(at, Is.Not.Empty);
        for (int i = 1; i < at.Count; i++) Assert.That(at[i] - at[i - 1], Is.GreaterThanOrEqualTo(2.0 * FreakWaves.Hour - 1200.0), "an hour of storm in two of half calm");
    }

    [Test]
    public void TwoBoatsEachMeetTheirOwnAtMostOnceAnHour()
    {
        var freaks = new FreakWaves();
        var book = new ChanceBook(7);
        var byBoat = new Dictionary<string, List<double>> { ["Ship"] = new(), ["Log raft"] = new() };
        var boats = new[] { "Ship", "Log raft" };
        for (double t = 0; t < 8 * 3600.0; t += 1.0)
            if (freaks.Step(book, boats, t, 6f, ToPeak, out _) is { } hit) byBoat[hit].Add(t);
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
        double met = double.NaN;
        for (double t = 0; t < 2 * 3600.0 && double.IsNaN(met); t += 1.0)
            if (freaks.Step(book, new[] { "Ship" }, t, 6f, ToPeak, out _) != null) met = t;
        Assert.That(met, Is.Not.NaN);
        var loaded = new FreakWaves();
        loaded.Load(freaks.Saved());
        var after = Waves(3, 59.0 / 60.0, _ => 6f, new[] { "Ship" }, loaded, new ChanceBook(3), met + 1.0);
        Assert.That(after, Is.Empty);
        Assert.That(loaded.LastAt("Ship"), Is.EqualTo(met));
        var stormed = new FreakWaves();
        Waves(3, 0.5, _ => 6f, new[] { "Ship" }, loaded, new ChanceBook(3), met + 3600.0);
        stormed.Load(loaded.Saved());
        Assert.That(stormed.StormedFor("Ship"), Is.EqualTo(loaded.StormedFor("Ship")), "the storm's time since is kept");
    }

    [Test]
    public void ItsCrestIsSettledInItsLastFifteenSecondsAsForetold()
    {
        int breaks = 0, all = 0;
        for (int seed = 1; seed <= 60; seed++)
        {
            var freaks = new FreakWaves();
            var book = new ChanceBook(seed);
            bool raised = false;
            FreakFate fate = default;
            for (double t = 0; t < 2 * 3600.0; t += 1.0)
            {
                if (!raised)
                {
                    raised = freaks.Step(book, new[] { "Ship" }, t, 6f, ToPeak, out fate) != null;
                    if (raised) Assert.That(FreakWaves.WaitingFor(book, "Ship"), Is.True);
                    continue;
                }
                freaks.Step(book, new[] { "Ship" }, t, 6f, ToPeak, out _);
                if (book.IsWaiting) continue;
                double peak = fate.began + ToPeak;
                Assert.That(book.Last.At, Is.EqualTo(fate.settles), $"seed {seed}: settled when foretold");
                Assert.That(peak - book.Last.At, Is.InRange(FreakWaves.SettlesBefore - ChanceBook.Tick, FreakWaves.SettlesBefore), $"seed {seed}: in its last 15 s");
                Assert.That(book.Last.end == ChanceEnd.Happened, Is.EqualTo(fate.breaks), $"seed {seed}: as foretold");
                if (fate.breaks) breaks++;
                all++;
                break;
            }
        }
        TestContext.Out?.WriteLine($"{breaks} of {all} freak waves broke aboard, the rest rolled under");
        Assert.That(all, Is.EqualTo(60));
        Assert.That(breaks / (double)all, Is.InRange(0.4, 0.8));
    }

    [Test]
    public void ItsCrestIsWhiteFromItsStartToItsEndAndWhiterTheGreaterTheSea()
    {
        var mild = new FreakFate(false, 100.0, 140.0, ChanceRule.BigSea.PerTick(FreakWaves.Sign(5f)));
        var wild = new FreakFate(true, 100.0, 140.0, ChanceRule.BigSea.PerTick(FreakWaves.Sign(6.5f)));
        Assert.That(wild.odds, Is.GreaterThan(mild.odds));
        for (double t = 100.0; t < 140.0; t += 0.5)
        {
            Assert.That(mild.White(t), Is.GreaterThanOrEqualTo(FreakFate.WhiteLeast), $"{t}");
            Assert.That(wild.White(t), Is.GreaterThan(mild.White(t)), $"{t}");
        }
        Assert.AreEqual(1f, wild.White(140.0), "settled to break: white");
        Assert.AreEqual(0f, mild.White(140.0), "settled to roll under: the white gone");
    }

    [Test]
    public void OneThatRollsUnderSinksToHalfItsHeightAsItsWhiteFadesAndOneThatBreaksKeepsItAll()
    {
        var rolls = new FreakFate(false, 100.0, 140.0, 0.6f);
        var breaks = new FreakFate(true, 100.0, 140.0, 0.6f);
        Assert.That(rolls.HeightKept(139.9), Is.EqualTo(1f));
        Assert.That(rolls.HeightKept(140.0 + FreakFate.FadesOver / 2), Is.EqualTo((1f + FreakFate.RolledHeight) / 2).Within(1e-5f));
        Assert.That(rolls.HeightKept(140.0 + FreakFate.FadesOver), Is.EqualTo(FreakFate.RolledHeight));
        Assert.That(rolls.HeightKept(200.0), Is.EqualTo(FreakFate.RolledHeight));
        Assert.That(FreakFate.RolledHeight, Is.LessThanOrEqualTo(0.5f));
        float last = 1f;
        for (double t = 139.0; t < 150.0; t += 0.25)
        {
            float kept = rolls.HeightKept(t);
            Assert.That(kept, Is.LessThanOrEqualTo(last));
            last = kept;
            Assert.That(breaks.HeightKept(t), Is.EqualTo(1f));
        }
    }

    [Test]
    public void ItsFateTravelsWhole()
    {
        foreach (var f in new[] { new FreakFate(true, 1234.5, 1274.5, 0.5f), new FreakFate(false, 99.0, 151.0, 0.625f), new FreakFate(true, 0.0, 5.0, 1f) })
        {
            var g = FreakFate.Unpacked(f.Packed, f.began);
            Assert.AreEqual(f.breaks, g.breaks);
            Assert.AreEqual(f.settles, g.settles, 0.05);
            Assert.AreEqual(f.odds, g.odds, 0.001f);
        }
    }

    [Test]
    public void ACalmBoatMeetsNoneWhileAnotherIsInAGreatStorm()
    {
        var freaks = new FreakWaves();
        var book = new ChanceBook(7);
        var boats = new[] { "Own raft 2", "Ship" };
        var seas = new[] { 1.2f, 6f };
        var peaks = new[] { ToPeak, ToPeak };
        int calm = 0, storm = 0;
        for (double t = 0; t < 30 * FreakWaves.Hour; t += 1.0)
        {
            var hit = freaks.Step(book, boats, seas, peaks, t, out _);
            if (hit == "Own raft 2") calm++;
            if (hit == "Ship") storm++;
        }
        Assert.AreEqual(0, calm, "no freak wave in calm water while another boat is in a great storm");
        Assert.Greater(storm, 0, "the boat in the great storm meets them");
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
}
