// Passing time while resting (L16, PassingTime): the pace aimed at (every player resting, every one in bed, one standing, one aboard a boat under way, the fastest pace's setting), its rise and its drop the moment one gets up, each reason stopping it at once and holding it until the players get up and rest again, the stop on the very moment of dawn and dusk; and a night slept through from dusk to dawn at the fastest pace against the same night left to run at the common pace, at even frames and uneven ones: the real seconds each takes, the world's steps run (one a second of the world's time, the weather at the village and the village's canoe work), and the same hash for both. Out at the stormy seas a storm's first signs stop the night slept through at the same look as the night watched.
using System;
using NUnit.Framework;
using UnityEngine;

public class PassingTimeTests
{
    const PassingTime.Why None = PassingTime.Why.None;
    const float Frame = 1f / 60f;

    [Test]
    public void ThePaceAimedAt()
    {
        Assert.AreEqual(PassingTime.Sitting, PassingTime.Aim(1, 1, 0, 0, 30f), "one player sitting");
        Assert.AreEqual(30f, PassingTime.Aim(1, 1, 1, 0, 30f), "one player in bed");
        Assert.AreEqual(30f, PassingTime.Aim(2, 2, 2, 0, 30f), "both in bed");
        Assert.AreEqual(PassingTime.Sitting, PassingTime.Aim(2, 2, 1, 0, 30f), "one in bed, one sitting by the fire: the sitter's pace");
        Assert.AreEqual(1f, PassingTime.Aim(2, 1, 1, 0, 30f), "one still up");
        Assert.AreEqual(1f, PassingTime.Aim(1, 1, 0, 1, 30f), "aboard a boat under way: hurrying's, not this");
        Assert.AreEqual(1f, PassingTime.Aim(0, 0, 0, 0, 30f));
        Assert.AreEqual(PassingTime.FastestMost, PassingTime.Aim(1, 1, 1, 0, 500f), "the setting's most");
        Assert.AreEqual(PassingTime.Sitting, PassingTime.Aim(1, 1, 1, 0, 1f), "the setting's least");
        Assert.AreEqual(PassingTime.FastestByDefault, PassingTime.Fastest(float.NaN));
    }

    [Test]
    public void ItRisesAndDropsTheMomentOneGetsUp()
    {
        var rule = new PassingTime();
        double world = 0.0;
        for (int i = 0; i < 60; i++) world = rule.Step(1, 1, 1, 0, None, Frame, 30f, world, 1e9);
        Assert.AreEqual(1f + 29f / PassingTime.Rises, rule.Pace, 1e-3f, "a second in");
        for (int i = 0; i < 180; i++) world = rule.Step(1, 1, 1, 0, None, Frame, 30f, world, 1e9);
        Assert.AreEqual(30f, rule.Pace, "at the top after Rises");
        Assert.AreEqual(30.0 * Frame, rule.Moved, 1e-6);
        world = rule.Step(2, 1, 1, 0, None, Frame, 30f, world, 1e9);
        Assert.AreEqual(1f, rule.Pace, "a second player up: at once");
        Assert.AreEqual(PassingTime.Why.Standing, rule.Stopped);
        Assert.AreEqual(Frame, rule.Moved, 1e-6);
        for (int i = 0; i < 400; i++) world = rule.Step(1, 1, 1, 0, None, Frame, 30f, world, 1e9);
        world = rule.Step(1, 1, 0, 0, None, Frame, 30f, world, 1e9);
        Assert.AreEqual(PassingTime.Sitting, rule.Pace, "out of bed to sit: the sitting pace at once");
    }

    [Test]
    public void AReasonStopsItAtOnceAndHolds()
    {
        foreach (var why in new[] { PassingTime.Why.Sign, PassingTime.Why.Hail, PassingTime.Why.Adrift })
        {
            var rule = new PassingTime();
            double world = 0.0;
            for (int i = 0; i < 300; i++) world = rule.Step(2, 2, 2, 0, None, Frame, 30f, world, 1e9);
            Assert.IsTrue(rule.Passing);
            world = rule.Step(2, 2, 2, 0, why, Frame, 30f, world, 1e9);
            Assert.AreEqual(1f, rule.Pace, why.ToString());
            Assert.AreEqual(why, rule.Stopped);
            for (int i = 0; i < 300; i++) world = rule.Step(2, 2, 2, 0, None, Frame, 30f, world, 1e9);
            Assert.AreEqual(1f, rule.Pace, $"{why}: held while they lie on");
            world = rule.Step(2, 1, 1, 0, None, Frame, 30f, world, 1e9);
            for (int i = 0; i < 300; i++) world = rule.Step(2, 2, 2, 0, None, Frame, 30f, world, 1e9);
            Assert.AreEqual(30f, rule.Pace, $"{why}: one up and down again, and it passes again");
        }
    }

    [Test]
    public void DawnAndDusk()
    {
        var pace = PaceSettings.Default;
        double hour = pace.DaySeconds / 24.0;
        double dusk = (PassingTime.Dusk - pace.startHour) * hour, dawn = dusk + 12.0 * hour;
        Assert.AreEqual(dusk, PassingTime.NextLight(0.0, pace, 0f), 1e-9);
        Assert.AreEqual(dawn, PassingTime.NextLight(dusk, pace, 0f), 1e-9, "on dusk, the next is dawn");
        Assert.AreEqual(dawn, PassingTime.NextLight(dusk + 1.0, pace, 0f), 1e-9);
        Assert.AreEqual(PassingTime.Dawn, pace.HourAt(dawn, 0f), 1e-3f);
        Assert.AreEqual(PassingTime.Dusk, pace.HourAt(PassingTime.NextLight(dawn, pace, 0f), 0f), 1e-3f);
        Assert.AreEqual(PassingTime.Dawn, pace.HourAt(PassingTime.NextLight(dusk, pace, 3f), 3f), 1e-3f, "a shifted hour");
        var rule = new PassingTime();
        double world = dusk;
        while (!rule.Held) world = rule.Step(1, 1, 1, 0, None, Frame, 30f, world, dawn);
        Assert.AreEqual(dawn, world, "stopped on the very moment");
        Assert.AreEqual(PassingTime.Why.Light, rule.Stopped);
        Assert.AreEqual(1f, rule.Pace);
        var watched = new PassingTime();
        world = dawn - 1.0;
        for (int i = 0; i < 120; i++) world = watched.Step(1, 0, 0, 0, None, Frame, 30f, world, dawn);
        Assert.IsFalse(watched.Held, "at the common pace dawn just passes");
        Assert.That(world, Is.GreaterThan(dawn));
    }

    struct Night
    {
        public double real, end, signAt;
        public int steps, frames;
        public ulong hash;
        public PassingTime.Why why;
    }

    static ulong Fold(ulong h, float v)
    {
        h ^= (uint)BitConverter.SingleToInt32Bits(v);
        return h * 1099511628211UL;
    }

    static ulong Sample(ulong h, int seed, Vector2 at, double world, PaceSettings pace, WeatherCells.Systems s, double logsIn)
    {
        var m = WeatherAhead.At(seed, at, world, pace, 0f, 15f, s);
        foreach (var v in new[] { m.hour, m.strength, m.seaStrength, m.wind.x, m.wind.y, m.storm, m.calm, m.fog, m.see }) h = Fold(h, v);
        var step = CanoeBuild.At(logsIn, logsIn + 100.0, world, pace.DaySeconds / 24.0, out float share);
        return Fold(Fold(h, (int)step), share);
    }

    static Night Run(int seed, Vector2 at, double from, double mark, float fastest, bool resting, Func<int, float> frame, bool signs = false, int players = 1)
    {
        var pace = PaceSettings.Default;
        var rule = new PassingTime();
        var s = new WeatherCells.Systems();
        var n = new Night { hash = 14695981039346656037UL, signAt = double.NaN };
        double world = from;
        var reason = None;
        while (true)
        {
            float dt = frame(n.frames++);
            double before = world;
            int resters = resting ? players : 0;
            world = rule.Step(players, resters, resters, 0, reason, dt, fastest, world, mark);
            n.real += dt;
            for (double k = Math.Floor(before) + 1.0; k <= Math.Floor(world); k += 1.0)
            {
                n.hash = Sample(n.hash, seed, at, k, pace, s, from);
                n.steps++;
            }
            if (signs && reason == None && PassingTime.LooksNow(before, world))
            {
                double look = Math.Floor(world / PassingTime.LooksEvery) * PassingTime.LooksEvery;
                if (PassingTime.StormSigns(seed, at, look, pace, 0f))
                {
                    reason = PassingTime.Why.Sign;
                    n.signAt = look;
                }
            }
            if (resting ? rule.Held : world >= mark || reason != None) break;
        }
        n.end = world;
        n.why = rule.Stopped;
        return n;
    }

    static float Uneven(int i) => Mathf.Lerp(1f / 144f, 1f / 24f, Seeded.Sine(i * 7 + 3));

    [Test]
    public void ANightSleptThroughIsTheNightWatched()
    {
        int seed = 1;
        var pace = PaceSettings.Default;
        var plan = IslandPlan.Home(seed);
        var village = plan.village;
        double dusk = PassingTime.NextLight(0.0, pace, 0f), dawn = PassingTime.NextLight(dusk, pace, 0f);
        Assert.AreEqual(PassingTime.Dusk, pace.HourAt(dusk, 0f), 1e-3f);
        var watched = Run(seed, village, dusk, dawn, 30f, false, _ => Frame);
        TestContext.Out?.WriteLine($"a night at the village, seed {seed}, dusk {dusk:0} s to dawn {dawn:0} s of the world's clock (a {pace.dayMinutes:0}-minute day)");
        TestContext.Out?.WriteLine("| the night | frames | real seconds | the world's steps run | hash |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|");
        TestContext.Out?.WriteLine($"| watched at the common pace, 60 frames a second | {watched.frames} | {watched.real:0.0} | {watched.steps} | {watched.hash:x16} |");
        Assert.AreEqual(dawn - dusk, watched.steps, "one a second of the world's night");
        foreach (float fastest in new[] { PassingTime.FastestByDefault, PassingTime.FastestMost })
            foreach (bool uneven in new[] { false, true })
            {
                var slept = Run(seed, village, dusk, dawn, fastest, true, uneven ? Uneven : _ => Frame);
                TestContext.Out?.WriteLine($"| slept in bed at {fastest:0} times, {(uneven ? "uneven frames (24 to 144 a second)" : "60 frames a second")} | {slept.frames} | {slept.real:0.0} | {slept.steps} | {slept.hash:x16} |");
                TestContext.Out?.WriteLine($"  (stopped by {slept.why} at {slept.end:0.000} s)");
                Assert.AreEqual(dawn, slept.end, "stopped on the very moment of dawn");
                Assert.AreEqual(PassingTime.Why.Light, slept.why);
                Assert.AreEqual(watched.steps, slept.steps, "no step skipped, none run twice");
                Assert.AreEqual(watched.hash, slept.hash, "the same world after it");
                Assert.That(slept.real, Is.LessThan((dawn - dusk) / fastest + PassingTime.Rises), "faster than the common pace by the fastest pace");
            }
        var together = Run(seed, village, dusk, dawn, 30f, true, _ => Frame, players: 2);
        Assert.AreEqual(watched.hash, together.hash, "two players in bed: the same night");
    }

    [Test]
    public void StormSignsSayYesWithinAStormsLeadAndNoBeforeIt()
    {
        int seed = 1;
        var pace = PaceSettings.Default;
        var seas = Storms.SeasMiddle(seed, pace);
        var s = new WeatherCells.Systems();
        double onset = double.NaN;
        float lead = 0f;
        var was = new bool[WeatherKinds.All.Count];
        for (double t = PassingTime.LooksFurthest; t < 4.0 * pace.DaySeconds && double.IsNaN(onset); t += PassingTime.LooksStep)
            for (int k = 0; k < WeatherKinds.All.Count; k++)
            {
                var kind = WeatherKinds.All[k];
                if (!(kind is Storms.Overhead)) continue;
                bool on = kind.Here(seed, seas, t, pace, 0f, s) >= kind.Over;
                if (on && !was[k] && t > PassingTime.LooksFurthest)
                {
                    onset = t;
                    lead = Mathf.Min(kind.Lead(pace), PassingTime.LooksFurthest);
                    break;
                }
                was[k] = on;
            }
        Assert.That(double.IsNaN(onset), Is.False, "a storm comes to the stormy seas within four days");
        Assert.That(lead, Is.GreaterThan(0f), "a storm gives its signs ahead of it");
        TestContext.Out?.WriteLine($"a storm at the stormy seas at {onset:0} s, its signs {lead:0} s ahead");
        Assert.IsTrue(PassingTime.StormSigns(seed, seas, onset - 0.5 * lead, pace, 0f), "its signs show within its lead");
        Assert.IsFalse(PassingTime.StormSigns(seed, seas, onset - lead - 2.0 * PassingTime.LooksStep, pace, 0f), "no signs before its lead");
    }

    [Test]
    public void AStormsFirstSignsWakeTheSleepers()
    {
        int seed = 1;
        var pace = PaceSettings.Default;
        var seas = Storms.SeasMiddle(seed, pace);
        Assert.IsFalse(PassingTime.StormSigns(seed, IslandPlan.Home(seed).village, PassingTime.NextLight(0.0, pace, 0f), pace, 0f), "no storm comes to the village");
        double from = double.NaN;
        for (double t = 0.0; t < 4.0 * pace.DaySeconds; t += PassingTime.LooksEvery)
            if (!PassingTime.StormSigns(seed, seas, t, pace, 0f) && PassingTime.StormSigns(seed, seas, t + 300.0, pace, 0f))
            {
                from = t;
                break;
            }
        Assert.That(double.IsNaN(from), Is.False, "a storm's signs out at the stormy seas within four days");
        var watched = Run(seed, seas, from, 1e9, 30f, false, _ => Frame, signs: true);
        var slept = Run(seed, seas, from, 1e9, 30f, true, _ => Frame, signs: true);
        TestContext.Out?.WriteLine($"at the stormy seas from {from:0} s: the signs found at {watched.signAt:0} s watched and {slept.signAt:0} s slept, in {watched.real:0.0} and {slept.real:0.0} real seconds; slept stopped by {slept.why} at {slept.end:0.00} s");
        Assert.AreEqual(watched.signAt, slept.signAt, "the same look finds them");
        Assert.AreEqual(PassingTime.Why.Sign, slept.why);
        Assert.That(slept.end - slept.signAt, Is.LessThan(2f * 30f * Frame + 1e-6), "stopped within two frames of the look");
        Assert.That(slept.real, Is.LessThan(watched.real));
    }

    [Test]
    public void AnOrdinaryStormOverHomeStopsHurriedTimeOnce()
    {
        const int seed = 2;
        var pace = PaceSettings.Default;
        pace[StormsAtHome.On] = 1f;
        PassingTime.ForgetTold();
        var village = StormsAtHome.Village(seed);
        var fronts = StormsAtHome.Until(seed, pace, 60000.0);
        foreach (var front in new[] { fronts[0], fronts[1] })
        {
            double comes = StormsAtHome.WorldOf(front.overheadAt, pace), lead = Storms.Weather.Lead(pace);
            Assert.IsFalse(PassingTime.StormSigns(seed, village, comes - lead - 2.0 * PassingTime.LooksStep, pace, 0f), "not before its signs");
            int stops = 0;
            for (double t = comes - lead - 60.0; t < comes + front.Over; t += PassingTime.LooksEvery)
                if (PassingTime.StormSigns(seed, village, t, pace, 0f)) stops++;
            Assert.AreEqual(1, stops);
        }
        PassingTime.ForgetTold();
    }

    [Test]
    public void ANightSleptIsWorthKeepingAtOnceAndASitIsNot([Values(false, true)] bool inBed)
    {
        var rule = new PassingTime();
        double world = 0.0;
        int asked = KeepSoon.Asked;
        for (int i = 0; i < 4000 && rule.Stopped != PassingTime.Why.Light; i++) world = rule.Step(2, 2, inBed ? 2 : 1, 0, None, Frame, 30f, world, 200.0);
        Assert.AreEqual(PassingTime.Why.Light, rule.Stopped);
        Assert.AreEqual(asked + (inBed ? 1 : 0), KeepSoon.Asked);
    }

    [TestCase(60.0), TestCase(700.0), TestCase(1500.0), TestCase(3500.0), TestCase(3700.0)]
    public void WhoLiesDownWhileTheFirstDayWaitsWakesAtTheLightThatIsSeen(double liesDown)
    {
        var pace = PaceSettings.Default;
        float laid = 0f;
        float Seen(double world)
        {
            if (laid == 0f && !FirstDayWaits.Holds(world, laid, false)) laid = FirstDayWaits.Laid(FirstDayWaits.Waits(world, pace.startHour, pace.DaySeconds));
            return pace.HourAt(world, laid == 0f ? FirstDayWaits.Waits(world, pace.startHour, pace.DaySeconds) : laid);
        }
        double lies = 0.0;
        for (; lies < liesDown; lies += 0.5) Seen(lies);
        double wakes = PassingTime.NextLight(lies, pace, laid, true);
        for (double world = lies; world < wakes - 1.0; world += 0.5)
        {
            Assert.That(Seen(world), Is.InRange(PassingTime.Dawn, PassingTime.Dusk), $"at {world:0} s the light has not gone");
            Assert.AreEqual(wakes, PassingTime.NextLight(world, pace, laid, true), 0.1, "and it is the same moment all the while");
        }
        Assert.AreEqual(PassingTime.Dusk, Seen(wakes), 0.02f);
        Assert.AreEqual(PassingTime.NextLight(100.0, pace, 0f), PassingTime.NextLight(100.0, pace, 0f, false), "a game whose first day does not wait");
    }
}
