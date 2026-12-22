// Sailing's quick run without Unity (T16): its first trip's wind bit for bit the first breeze play blows (WeatherHere.Breeze, B172); the first crossing held to the Unity run's within 15% (tools/check/tour-quick.txt: 3 min 23 s and 3.14 m/s since B362, 6 min 04 s and 1.76 m/s before; the mast broken 92.7 m from the dock's head and rowed in 25 s on the Mac's Unity run since B398 put the gust back to 5 with the mast feeling 1.5 of the sail's 4 shares of drive; 93.0 m and 21 s here); the raft before the wind in the swell held to the core's own way since her mast went forward (B322; T101: 1.06, 1.16, 1.15, 1.21 m/s, and since B362 twice as fast, 1.96, 1.92, 2.07, 2.00 m/s, where Unity's B112 run gave 1.09, 1.09, 1.01, 1.01 and T20 found the two apart for a reason not yet known); the swell's roll abeam and pitch ahead and astern above the other (H02); and a raft coasting to a stop in a calm (B87), the swell's to and fro allowed in her last seconds. Long: about a minute and a half in all.
using System;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class QuickRunTests
{
    [Test]
    public void TheFirstCrossingTakesTheScriptedRunsTimeAndTheGustBreaksTheMastNearTheDock()
    {
        var t = QuickRun.FirstTrip();
        TestContext.Out?.WriteLine(t.line);
        Assert.True(t.arrived);
        Assert.AreEqual(203f, t.time, 203f * 0.15f);
        Assert.AreEqual(3.14f, t.went / t.time, 3.14f * 0.15f);
        Assert.AreEqual(120f, t.signFrom, 1f);
        Assert.AreEqual(92.8f, t.brokeFrom, 92.8f * 0.15f);
        Assert.AreEqual(25.0, t.rowedFor, 25.0 * 0.15);
    }

    [Test]
    public void TheFirstTripsGustBreaksARaisedSailsMastInEveryGustAndMostlySparesOneReefedToHalf()
    {
        int reefedBroke = 0;
        for (int gusts = 1; gusts <= 10; gusts++)
        {
            var raised = QuickRun.FirstTrip(1f, gusts);
            var reefed = QuickRun.FirstTrip(0.5f, gusts);
            TestContext.Out?.WriteLine($"gusts {gusts}: raised, strain at most {raised.mostStrain:0.00}, {raised.line}");
            TestContext.Out?.WriteLine($"gusts {gusts}: reefed, strain at most {reefed.mostStrain:0.00}, {reefed.line}");
            Assert.False(double.IsNaN(raised.brokeInto), $"gusts {gusts}: the raised sail's mast broke in the first trip's gust");
            if (!double.IsNaN(reefed.brokeInto)) reefedBroke++;
        }
        Assert.LessOrEqual(reefedBroke, ReefedMayBreak, "reefed to half, the mast is spared in most gusts (the user's choice, 2026-12-10: the mast feels 1.5 of the sail's 4 shares of drive)");
    }

    public const int ReefedMayBreak = 2;

    public const float KeptWayWithin = 0.05f;

    [TestCase(0, 1.96f), TestCase(1, 1.92f), TestCase(2, 2.07f), TestCase(3, 2.00f)]
    public void BeforeTheWindInTheSwellTheRaftKeepsHerWaySinceHerMastWentForward(int which, float kept)
    {
        var w = QuickRun.Sailed(which);
        TestContext.Out?.WriteLine(QuickRun.Said(w));
        Assert.AreEqual(kept, w.down, kept * KeptWayWithin);
    }

    [Test]
    public void TheSwellRollsTheRaftAbeamAndPitchesItAheadAndAstern()
    {
        var f = QuickRun.Feels();
        foreach (var x in f) TestContext.Out?.WriteLine(QuickRun.Said(x));
        Feel(f, "abeam", out var abeam);
        Feel(f, "ahead", out var ahead);
        Feel(f, "astern", out var astern);
        Assert.Greater(abeam.rollRms, ahead.rollRms * 1.2f);
        Assert.Greater(ahead.pitchRms, abeam.pitchRms * 1.5f);
        Assert.Greater(astern.pitchRms, abeam.pitchRms * 1.5f);
    }

    static void Feel(System.Collections.Generic.List<QuickRun.Feel> f, string name, out QuickRun.Feel one) => one = f.Find(x => x.name == name);

    public const float SwellsToAndFro = 0.05f;

    [Test]
    public void InADeadCalmTheRaftCoastsToAStopWithinAboutAMinuteThoughTheSwellRocksHerLastSeconds()
    {
        var c = QuickRun.Calm();
        TestContext.Out?.WriteLine(c.line);
        Assert.AreEqual(0.61f, c.madeGood[1], 0.61f * 0.15f);
        for (int i = 1; i < c.madeGood.Count; i++) Assert.Less(c.madeGood[i], c.madeGood[i - 1] + SwellsToAndFro);
        Assert.Less(c.madeGood[c.madeGood.Count - 1], 0.25f);
        Assert.AreEqual(0f, c.wind[c.wind.Count - 1], 1e-6f, "a dead calm: no wind felt (B87)");
    }

    static int Bits(float f) => BitConverter.SingleToInt32Bits(f);

    [Test]
    public void TheFirstBreezeIsQuickRunsWind()
    {
        int seed = QuickRun.Seed;
        var wreck = IslandPlan.Wreck(seed);
        var pace = PaceSettings.Default;
        var at = new Vector2(532f, 857f);
        var s = new WeatherCells.Systems();
        double start = Pace.Weather(0.0);
        var drift = WeatherCells.Steering(seed) * 8f;
        WeatherCells.Now(seed, start, at, s);
        var here = WeatherCells.At(seed, at, new Vector2((float)(drift.x * start), (float)(drift.y * start)), s);
        var wind = WeatherCells.Wind(seed, at, s, out float still, out _);
        int n = 0;
        foreach (double strikes in new[] { double.NaN, 400.0, 1234.5 })
            for (double world = QuickRun.TourClock; world < QuickRun.TourClock + 2400.0; world += 0.5)
            {
                var quick = QuickRun.FirstTripWind(world, strikes);
                var own = WeatherHere.Felt(default, wind, here, still, seed, pace.Weather(world), pace);
                var first = new WeatherHere.FirstBreeze { toward = wreck.villageWay, strength = IslandPlan.BreezeStrength, until = double.PositiveInfinity, gustStrikes = strikes, gustStrength = StartingWind.GustStrength, gustLeaves = StartingWind.GustLeaves };
                var play = WeatherHere.Breeze(own, world, first);
                string what = $"the first trip's wind at {world}";
                Assert.AreEqual(Bits(play.windStrength), Bits(quick.windStrength), what + ": the wind's strength");
                Assert.AreEqual(Bits(play.windToward.x), Bits(quick.windToward.x), what + ": the wind's way x");
                Assert.AreEqual(Bits(play.windToward.y), Bits(quick.windToward.y), what + ": the wind's way z");
                Assert.AreEqual(Bits(play.gusts), Bits(quick.gusts), what + ": the gusts");
                Assert.AreEqual(Bits(play.still), Bits(quick.still), what + ": the still");
                Assert.AreEqual(Bits(play.seaBelow), Bits(quick.seaBelow), what + ": the sea below the wind");
                Assert.AreEqual(Bits(play.swellHeight), Bits(quick.swellHeight), what + ": the swell's height");
                Assert.AreEqual(Bits(play.swellLength), Bits(quick.swellLength), what + ": the swell's length");
                Assert.AreEqual(Bits(play.swellToward.x), Bits(quick.swellToward.x), what + ": the swell's way x");
                Assert.AreEqual(Bits(play.swellToward.y), Bits(quick.swellToward.y), what + ": the swell's way z");
                n++;
            }
        TestContext.Out?.WriteLine($"QuickRun's wind is WeatherHere's first breeze: {n} moments alike, the wind's strength, way, gusts and swell bit for bit");
    }
}
