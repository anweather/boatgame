// The great storm that ruins the village (S06): never begun, the weather is as it was before it was written, to the bit (the prints taken on code without it, last on the branch of the fronts' warning, #1612); begun, its signs come in their order and long before it, each growing without a jump, its swell before any wind and before it is in sight; it is overhead when the weather ahead said, with a storm's wind from the sea; past, the weather is as if it had never been; and its text brings it back from any moment.
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;

public class RuiningStormTests
{
    static readonly string[] NeverBegun = { "", "cdb87f25bdc44cb0", "28fc3ec5f821417a", "16d5744cd07982dc" };

    static string Weather(int seed, PaceSettings pace)
    {
        using var stream = new MemoryStream();
        using var w = new BinaryWriter(stream);
        var s = new WeatherCells.Systems();
        var home = IslandPlan.Home(seed);
        var raised = new List<Storms.Raised>();
        var swell = new StormSwell();
        foreach (var at in new[] { home.village, home.village + new Vector2(5000f, -3000f), home.village + new Vector2(-24000f, 11000f), new Vector2(60000f, -30000f) })
            for (double world = 0.0; world < 4 * pace.DaySeconds; world += 97.0)
            {
                var m = WeatherAhead.At(seed, at, world, pace, 0f, 15f, s);
                foreach (float v in new[] { m.strength, m.seaStrength, m.storm, m.wind.x, m.wind.y, m.still, m.fog, m.local.cirrus, m.local.high, m.local.mid, m.local.tops, m.local.humidity, m.local.overcast, m.local.size, m.local.spreadDeck }) w.Write(v);
                Storms.Raising(seed, m.weather, pace, at, 40000f, 3600.0, 600.0, raised);
                foreach (var r in raised)
                {
                    w.Write(r.key);
                    w.Write(r.overheadAt);
                    w.Write(r.size);
                }
                swell.Find(seed, m.weather, pace, at, false);
                w.Write(swell.count);
                w.Write(swell.Height());
            }
        foreach (var storm in WeatherAhead.Storms(seed, home.village, 0.0, 3 * 3600.0, pace, 20.0))
        {
            w.Write(storm.arrives);
            w.Write(storm.leaves);
            w.Write(storm.size);
        }
        w.Flush();
        using var sha = SHA256.Create();
        return System.BitConverter.ToString(sha.ComputeHash(stream.ToArray()), 0, 8).Replace("-", "").ToLowerInvariant();
    }

    [Test]
    public void NeverBegunTheWeatherIsAsItWasToTheBit([Values(1, 2, 3)] int seed)
    {
        string now = Weather(seed, PaceSettings.Default);
        TestContext.Out?.WriteLine($"seed {seed}: {now}");
        Assert.AreEqual(NeverBegun[seed], now);
    }

    const double BeginsAt = 5000.0;

    static float Whole => StormShape.Default.Over;

    static PaceSettings Begun => RuiningStorm.Begin(PaceSettings.Default, BeginsAt);

    static readonly int[] Seeds = { 1, 2, 3, 4, 5 };

    [Test]
    public void ItsSignsComeInOrderAnHourOfPlayAhead([ValueSource(nameof(Seeds))] int seed)
    {
        var pace = Begun;
        double overhead = RuiningStorm.OverheadAt(pace);
        Assert.AreEqual(3600.0, overhead - RuiningStorm.BegunAt(pace), 0.5, "three game days");
        var kind = WeatherKinds.Named("ruining-storm");
        var onsets = WeatherKinds.SignsBefore(kind, seed, RuiningStorm.Village(seed), overhead, pace, 4000.0);
        Assert.IsFalse(WeatherKinds.Bare(kind, onsets));
        Assert.IsTrue(WeatherKinds.InOrder(kind, onsets));
        double last = double.NegativeInfinity;
        foreach (var sign in RuiningStorm.Signs)
        {
            double comes = RuiningStorm.ComesAt(sign, pace);
            Assert.Greater(comes, last + 60.0, sign.ToString());
            Assert.Less(comes, onsets[(int)sign] + 1.0);
            Assert.Less(onsets[(int)sign] - comes, 90.0, "it shows soon after it begins");
            last = comes;
        }
    }

    [Test]
    public void ItIsOverheadWhenTheWeatherAheadSaidWithAStormsWindOffTheSea([ValueSource(nameof(Seeds))] int seed)
    {
        var pace = Begun;
        var village = RuiningStorm.Village(seed);
        double said = WeatherAhead.NextStorm(seed, village, BeginsAt, 0f, pace, 3 * 3600.0);
        Assert.AreEqual(RuiningStorm.OverheadAt(pace), said, 60.0);
        var s = new WeatherCells.Systems();
        float most = 0f;
        double under = 0.0;
        for (double t = said - 120.0; t < said + Whole + 400.0; t += 10.0)
        {
            var m = WeatherAhead.At(seed, village, t, pace, 0f, 15f, s);
            most = Mathf.Max(most, m.strength);
            if (m.storm >= WeatherAhead.StormOverhead) under += 10.0;
            float since = (float)(t - RuiningStorm.OverheadAt(pace));
            if (since > 60f && since < StormShape.Default.EyeFrom - StormShape.Edge) Assert.GreaterOrEqual(m.strength, 4f, $"seed {seed} at {t - said:0} s");
        }
        TestContext.Out?.WriteLine($"seed {seed}: overhead at {said - RuiningStorm.OverheadAt(pace):0.0} s of its moment, for {under / 60.0:0} min, the wind at most level {most:0.0}");
        Assert.Greater(most, 5.8f);
        string ahead = WeatherAhead.Ahead(seed, village, BeginsAt - 60.0, 1.5, pace, 0f, 15f, 30.0);
        foreach (var sign in RuiningStorm.Signs) StringAssert.Contains(RuiningStorm.Words(sign), ahead);
        StringAssert.Contains("a great storm arrives overhead", ahead);
        StringAssert.Contains("the ruining storm's eye", ahead);
    }

    [Test]
    public void TheSwellComesFirstFromItsQuarterAndNothingJumps()
    {
        var pace = Begun;
        var village = RuiningStorm.Village(1);
        var swell = new StormSwell();
        float Height(double world, out Vector2 toward)
        {
            toward = Vector2.zero;
            swell.Find(1, pace.Weather(world), pace, village, false);
            for (int i = 0; i < swell.count; i++)
                if (swell.swells[i].key == RuiningStorm.Key)
                {
                    toward = swell.swells[i].toward;
                    return swell.swells[i].drawn;
                }
            return 0f;
        }
        double overhead = RuiningStorm.OverheadAt(pace);
        Assert.AreEqual(0f, Height(RuiningStorm.BegunAt(pace), out _), 0.01f);
        float early = Height(RuiningStorm.ComesAt(RuinSign.HighCloud, pace), out var way), late = Height(overhead - 700.0, out _);
        TestContext.Out?.WriteLine($"the swell: {early:0.00} m when the high cloud comes, {late:0.00} m just before the storm");
        Assert.Greater(early, 0.5f);
        Assert.Greater(late, early * 1.5f);
        Assert.Greater(Vector2.Dot(way, RuiningStorm.Way(1)), 0.99f);
        var heights = new List<float>();
        var storms = new List<float>();
        var clouds = new List<float>();
        for (double t = RuiningStorm.BegunAt(pace) - 60.0; t < RuiningStorm.PastAt(pace) + 2000.0; t += 1.0)
        {
            heights.Add(Height(t, out _));
            var ruin = RuiningStorm.At(1, pace.Weather(t), pace, village);
            storms.Add(ruin.disc.storm);
            clouds.Add(ruin.disc.cirrus);
        }
        NoJump(heights, "the swell");
        NoJump(storms, "the storm");
        NoJump(clouds, "the cloud");
        Assert.AreEqual(0f, heights[heights.Count - 1], 1e-4f);
        Assert.AreEqual(1f, RuiningStorm.BirdsHome(pace, RuiningStorm.BegunAt(pace)));
        Assert.AreEqual(0f, RuiningStorm.BirdsHome(pace, overhead));
        Assert.AreEqual(1f, RuiningStorm.BirdsHome(pace, RuiningStorm.PastAt(pace) + 2.0 * pace.DaySeconds));
    }

    static void NoJump(List<float> each, string what)
    {
        float one = 0f, two = 0f;
        for (int i = 2; i < each.Count; i++)
        {
            one = Mathf.Max(one, Mathf.Abs(each[i] - each[i - 1]));
            two = Mathf.Max(two, Mathf.Abs(each[i] - each[i - 2]));
        }
        Assert.Greater(two, 0f, what);
        Assert.Less(one, 0.6f * two, what + ": half the time, half the change; a jump would be as big in one second as in two");
    }

    [Test]
    public void ItsTowersStandOverTheSeaAndFlashBeforeItComes()
    {
        var pace = Begun;
        var village = RuiningStorm.Village(1);
        double overhead = RuiningStorm.OverheadAt(pace);
        var before = RuiningStorm.At(1, pace.Weather(RuiningStorm.ComesAt(RuinSign.Flashes, pace)), pace, village);
        float km = (before.disc.at - village).magnitude / 1000f;
        Assert.That(km, Is.InRange(12f, 30f), "on the horizon");
        Assert.Greater(before.disc.towers, 0.9f);
        Assert.Greater(Storms.FlashesAMinute(before.Flash), 1f);
        Assert.AreEqual(0f, RuiningStorm.At(1, pace.Weather(overhead - 3500.0), pace, village).Flash);
        Assert.Greater(Vector2.Dot((village - before.disc.at).normalized, RuiningStorm.Way(1)), 0.99f, "it comes in off the sea");
    }

    [Test]
    public void BeforeItsMomentAndAfterItIsPastTheWeatherIsAsIfItWereNot([ValueSource(nameof(Seeds))] int seed)
    {
        var never = PaceSettings.Default;
        var begun = Begun;
        var a = new WeatherCells.Systems();
        var b = new WeatherCells.Systems();
        double past = RuiningStorm.PastAt(begun) + RuiningStorm.VeilStays;
        foreach (var at in new[] { RuiningStorm.Village(seed), RuiningStorm.Village(seed) + new Vector2(4000f, 2500f) })
            foreach (double from in new[] { 0.0, past + 1.0 })
                for (double t = from; t < (from == 0.0 ? BeginsAt : from + 2 * 1200.0); t += 41.0)
                {
                    var x = WeatherAhead.At(seed, at, t, never, 0f, 15f, a);
                    var y = WeatherAhead.At(seed, at, t, begun, 0f, 15f, b);
                    Assert.AreEqual(x.wind, y.wind, $"{t}");
                    Assert.AreEqual(x.strength, y.strength);
                    Assert.AreEqual(x.storm, y.storm);
                    Assert.AreEqual(x.fog, y.fog);
                    Assert.AreEqual(x.local, y.local);
                }
        Assert.AreEqual(0f, begun[Storms.HomeShare]);
    }

    [Test]
    public void ItsTextBringsItBackFromAnyMoment()
    {
        var pace = Begun;
        var stages = new[] { (BeginsAt - 100.0, RuinStage.NotBegun), (BeginsAt + 1800.0, RuinStage.Signs), (RuiningStorm.OverheadAt(pace) + 500.0, RuinStage.Overhead), (RuiningStorm.PastAt(pace) + 10.0, RuinStage.Past) };
        foreach (var (at, stage) in stages) Assert.AreEqual(stage, RuiningStorm.StageAt(pace, at));
        Assert.AreEqual(RuinStage.NotBegun, RuiningStorm.StageAt(PaceSettings.Default, 1e6));
        string text = RuiningStorm.Saved(pace, "whole;torn").Text;
        Assert.IsTrue(RuinSaved.TryRead(text, out var read));
        Assert.AreEqual("whole;torn", read.village);
        var again = RuiningStorm.Restored(PaceSettings.Default, read);
        Assert.AreEqual(pace, again);
        double half = RuiningStorm.OverheadAt(pace) + 0.5 * Whole;
        var a = new WeatherCells.Systems();
        var b = new WeatherCells.Systems();
        for (double t = half; t < half + 1500.0; t += 60.0)
            Assert.AreEqual(WeatherAhead.At(1, RuiningStorm.Village(1), t, pace, 0f, 15f, a).local, WeatherAhead.At(1, RuiningStorm.Village(1), t, again, 0f, 15f, b).local);
        Assert.IsTrue(RuinSaved.TryRead("", out var none));
        Assert.IsFalse(none.Begun);
        foreach (var spoilt in new[] { "ruin1", "ruin2;1;3;", "ruin1;x;3;", "ruin1;NaN;3;", "ruin1;-1;3;" }) Assert.IsFalse(RuinSaved.TryRead(spoilt, out _), spoilt);
        Assert.AreEqual(pace, RuiningStorm.Begin(pace, 99999.0), "once: begun again it keeps its first moment");
    }

    [Test]
    public void AnEveningBeforeTheGreatStormHasNoneOfItWhenItIsLoadedNorAFriendsWorldThatHasNone()
    {
        var was = Pace.Settings;
        try
        {
            Pace.UseOfAnotherWorld(PaceSettings.Default);
            var before = Pace.Settings;
            Assert.IsFalse(RuiningStorm.Begun(before));
            Pace.Use(RuiningStorm.BeginAfterAny(1, before, 9000.0));
            var stormy = Pace.Settings;
            Assert.IsTrue(RuiningStorm.Begun(stormy));
            Pace.UseOfAnotherWorld(PaceSettings.Of(before.Record, before.Kept()));
            Assert.IsFalse(RuiningStorm.Begun(Pace.Settings), "the save of the evening before it");
            Assert.AreEqual(before, Pace.Settings);
            Pace.UseOfAnotherWorld(stormy);
            Assert.AreEqual(stormy, Pace.Settings, "a world with the storm in it brings it");
            Pace.UseOfAnotherWorld(before);
            Assert.AreEqual(before, Pace.Settings, "the host's world is the friend's, to the number");
        }
        finally { Pace.UseOfAnotherWorld(was); }
    }
}
