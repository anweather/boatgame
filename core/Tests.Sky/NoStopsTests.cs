// Nothing of the fog's and the calms' plans is worked out by the thread that draws (brief 627): counted by the looks at the weather a plan takes, not by the clock, that thread makes none, neither on a walk in the Valley Island or the castle town, nor under sail, nor after a leap. The worker has each plan whole before it says anything, so two players, one on a quick machine and one on a slow, read the same fog and the same calms to the bit at the same moment as if each had been worked out where it was asked. A player's plans are kept by the pace, so one who sees a metre further in fog has plans of their own that are the same plans.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class NoStopsTests
{
    const int Seed = 627;

    sealed class Player
    {
        public PaceSettings pace = PaceSettings.Default;
        public double now, every, workerTakes;
        public readonly Queue<(double at, Action work)> handed = new();
        public readonly List<(double now, Vector2 at, Fog.Amounts fog, bool coming, float calm)> read = new();
        public int longest, missedSince;

        public Player(float sees, double every, double workerTakes)
        {
            pace[Fog.FogSee] = sees;
            (this.every, this.workerTakes) = (every, workerTakes);
        }

        public void Goes(Func<double, Vector2> way, double from, double seconds, double settles, Func<double, double> worldAt = null)
        {
            worldAt ??= real => real;
            double went = worldAt(from);
            PlansAway.Hands = work => handed.Enqueue((now + workerTakes, work));
            try
            {
                for (now = from; now < from + seconds; now += every)
                {
                    while (handed.Count > 0 && handed.Peek().at <= now) handed.Dequeue().work();
                    int looks = Fog.LooksOnThisThread + Calm.LooksOnThisThread, missed = PlansAway.Missed;
                    double world = worldAt(now), weather = pace.Weather(world);
                    PlansAway.WorldWent(world - went, (float)every);
                    went = world;
                    var at = way(now - from);
                    using (new PlansAway.Scope(true, false))
                        read.Add((world, at, Fog.At(Seed, at, weather, pace), Fog.Coming(Seed, at, weather, pace, 0f), Calm.Regional(Seed, at, weather, pace)));
                    longest = Math.Max(longest, Fog.LooksOnThisThread + Calm.LooksOnThisThread - looks);
                    if (now - from >= settles) missedSince += PlansAway.Missed - missed;
                }
                while (handed.Count > 0) handed.Dequeue().work();
            }
            finally
            {
                PlansAway.Hands = null;
                PlansAway.WorldWent(1.0, 1f);
            }
        }
    }

    static PaceSettings WorkedOutAtOnce(float sees)
    {
        var pace = PaceSettings.Default;
        pace[Fog.FogSee] = sees;
        return pace;
    }

    static Func<double, Vector2> Round(Vector2 middle) => t => middle + 350f * new Vector2(Mathf.Sin((float)(t * 1.4 / 350.0)), Mathf.Cos((float)(t * 1.4 / 350.0)));

    [TestCase("valley", 41f)]
    [TestCase("castle", 44f)]
    [TestCase("sail", 47f)]
    public void TwoPlayersReadTheSameWeatherAtTheSameMomentAndNeitherWorksAPlanOutWhileDrawing(string where, float sees)
    {
        var way = where == "valley" ? Round(IslandPlan.ValleyCentre) : where == "castle" ? Round(new Vector2(-12000f, 12000f)) : t => new Vector2((float)(9.0 * t), (float)(-4000.0 + 4.0 * t));
        var quick = new Player(sees, 0.5, 0.5);
        var slow = new Player(sees + 1f, 0.7, 4.0);
        foreach (var player in new[] { quick, slow })
        {
            player.Goes(way, 2400.0, 3000.0, 10.0);
            Assert.That(player.longest, Is.Zero, "looks at the weather for a plan in the longest slice of the thread that draws");
            Assert.That(player.missedSince, Is.Zero, "plans that were not whole when they were needed, from ten seconds on");
        }
        var truth = WorkedOutAtOnce(sees + 2f);
        int foggy = 0, calm = 0;
        foreach (var player in new[] { quick, slow })
            foreach (var r in player.read)
            {
                if (r.now < 2410.0) continue;
                double weather = truth.Weather(r.now);
                var fog = Fog.At(Seed, r.at, weather, truth);
                Assert.That((r.fog.fog, r.fog.haze, r.fog.ease, r.fog.deep, r.fog.why), Is.EqualTo((fog.fog, fog.haze, fog.ease, fog.deep, fog.why)), $"the fog at {r.now:0.0} s");
                Assert.That(r.calm, Is.EqualTo(Calm.Regional(Seed, r.at, weather, truth)), $"the calm at {r.now:0.0} s");
                Assert.That(r.coming, Is.EqualTo(Fog.Coming(Seed, r.at, weather, truth, 0f)), $"a bank coming at {r.now:0.0} s");
                if (fog.ease > 0f) foggy++;
                if (r.calm != 1f) calm++;
            }
        TestContext.Out.WriteLine($"{where}: {foggy} foggy readings, {calm} in a calm, of {quick.read.Count + slow.read.Count}");
        Assert.That(foggy + calm, Is.GreaterThan(0), "a way with neither fog nor calm says nothing");
    }

    static double Slept(double real, double from)
    {
        double lying = real - from, rises = 3.0, most = PlansAway.RunsMost;
        if (lying <= 0.0) return real;
        return from + (lying < rises ? lying + (most - 1.0) * lying * lying / (2.0 * rises) : rises + (most - 1.0) * rises / 2.0 + most * (lying - rises));
    }

    [TestCase(0f)]
    [TestCase(9f)]
    public void WhileAllSleepTheWorkersAreAheadOnASlowMachineToo(float evening)
    {
        var at = IslandPlan.ValleyCentre + new Vector2(120f, 40f);
        var quick = new Player(61f + evening, 1.0 / 60.0, 0.05);
        var slow = new Player(62f + evening, 0.05, 4.0);
        double liesDown = 9000.0 + evening * 60.0;
        foreach (var player in new[] { quick, slow })
        {
            player.Goes(_ => at, liesDown - 12.0, 72.0, 10.0, real => Slept(real, liesDown));
            Assert.That(player.longest, Is.Zero, "looks at the weather in the longest slice of the thread that draws");
            Assert.That(player.missedSince, Is.Zero, "plans that were not whole when they were needed");
        }
        var truth = WorkedOutAtOnce(63f + evening);
        int foggy = 0, calm = 0, read = 0;
        foreach (var player in new[] { quick, slow })
            foreach (var r in player.read)
            {
                if (r.now < liesDown - 2.0) continue;
                double weather = truth.Weather(r.now);
                var fog = Fog.At(Seed, r.at, weather, truth);
                Assert.That((r.fog.fog, r.fog.haze, r.fog.ease, r.calm), Is.EqualTo((fog.fog, fog.haze, fog.ease, Calm.Regional(Seed, r.at, weather, truth))), $"at {r.now:0.0} s");
                if (fog.ease > 0f) foggy++;
                if (r.calm != 1f) calm++;
                read++;
            }
        TestContext.Out.WriteLine($"{(slow.read[^1].now - liesDown) / 60.0:0} minutes of the world slept; {foggy} foggy readings, {calm} in a calm, of {read}");
        Assert.That(foggy + calm, Is.GreaterThan(0), "a night with neither says nothing");
    }

    [Test]
    public void AFriendWhoHearsTheHostsClockInJumpsStillCountsAsAsleepAndIsAwakeASecondAfter()
    {
        for (int picture = 0; picture < 120; picture++)
        {
            PlansAway.WorldWent(picture % 4 == 0 ? 2.0 : 0.0, 1f / 120f);
            Assert.That(PlansAway.Runs, Is.GreaterThan(50f));
        }
        PlansAway.WorldWent(5000.0, 1f / 120f);
        Assert.That(PlansAway.Runs, Is.GreaterThan(50f), "a leap is no pace");
        for (int picture = 0; picture < 130; picture++) PlansAway.WorldWent(1.0 / 120.0, 1f / 120f);
        Assert.That(PlansAway.Runs, Is.EqualTo(1f).Within(0.01f));
        Assert.That(PlansAway.AheadSeconds, Is.EqualTo(PlansAway.AheadAtRest).Within(0.2f));
        PlansAway.WorldWent(1.0, 1f);
    }

    [Test]
    public void AfterALeapNothingIsWorkedOutWhileDrawingAndAllIsRightOnceTheWorkerHasIt()
    {
        var player = new Player(50f, 0.5, 2.0);
        var there = new Vector2(64000f, -2000f);
        player.Goes(_ => there, 300000.0, 30.0, 10.0);
        Assert.That(player.longest, Is.Zero);
        Assert.That(player.missedSince, Is.Zero);
        var last = player.read[^1];
        var truth = WorkedOutAtOnce(51f);
        Assert.That(last.fog.fog, Is.EqualTo(Fog.At(Seed, there, truth.Weather(last.now), truth).fog));
    }

    [Test]
    public void ASearchFarAheadIsExactThoughTheThreadThatDrawsAsks()
    {
        PaceSettings drawn = WorkedOutAtOnce(53f), truth = WorkedOutAtOnce(54f);
        double asked;
        using (new PlansAway.Scope(true, false)) asked = WeatherKinds.Next(Calm.Weather, Seed, World.HomeCentre, 3000.0, 0f, drawn, 7200.0, 30.0);
        Assert.That(asked, Is.EqualTo(WeatherKinds.Next(Calm.Weather, Seed, World.HomeCentre, 3000.0, 0f, truth, 7200.0, 30.0)));
        Assert.That(PlansAway.Here, Is.False);
    }
}
