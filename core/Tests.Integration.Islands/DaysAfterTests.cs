// The two days after a night that waited (NightWaits), step by step as the game has them: the sun and the stars go on without a jump and never backwards, the weather is what it would have been to the last drop because its plans are not touched, the villages' hour is the sky's and their rain is the rain that falls, whoever lies down wakes at the dawn that is seen, a friend and a save have the same sky, and in some nights all of it is given back; and an evening at home begins for a friend who is there while whoever keeps the world is far off. There is no tide in this game to go wrong.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class DaysAfterTests
{
    static bool madeWas;

    [OneTimeSetUp]
    public void Made()
    {
        (madeWas, HomeVillageLaid.Made) = (HomeVillageLaid.Made, true);
        Pace.Use(DaysAfter.AsPlayed());
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        HomeVillageLaid.Made = madeWas;
        Pace.Use(PaceSettings.Default);
    }

    static double Skys(double world, float behind) => Pace.Settings.Days(world, DaysAfter.Shift + behind);

    static float Hour(double days) => (float)((days - Math.Floor(days)) * 24.0);

    [Test]
    public void TheSunNeitherJumpsNorTurnsBackAndIsWhereItWouldHaveBeenAfterSomeNights([Values(false, true)] bool sleeps)
    {
        var talk = TalkSettings.Default;
        double was = double.NaN, wasWorld = 0.0, wasDay = 0.0;
        float most = 0f;
        int nights = 0;
        foreach (var (world, night, hurried) in DaysAfter.Goes(12, sleeps))
        {
            double days = Skys(world, night.Behind);
            most = Mathf.Max(most, -night.Behind);
            SlowSun.Use(new SlowSun(Pace.Settings[SunPace.Slow], (DaysAfter.Shift + night.Behind) / 24.0, Pace.Settings[SunPace.NightPace]));
            if (!double.IsNaN(was))
            {
                double even = (world - wasWorld) / Pace.Settings.DaySeconds, on = days - was;
                Assert.That(on, Is.InRange(even * 0.1, even * 6.5), $"{world:0} s, {Hour(days):0.00} h");
                Assert.GreaterOrEqual(talk.Day(world), wasDay);
            }
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(talk.HourAt(world) * 15f, Hour(days) * 15f)), Is.LessThan(0.1f), "the villages' hour is the sky's");
            if (most > 0f && night.Behind < 0f) nights = (int)Math.Floor(days);
            (was, wasWorld, wasDay) = (days, world, talk.Day(world));
        }
        Assert.That(most, Is.InRange(4f, 7.6f));
        Assert.That(nights, Is.InRange(2, sleeps ? 5 : 9), "the last day it was behind");
        Assert.AreEqual(Skys(wasWorld, 0f), was, 1e-6);
    }

    [Test]
    public void WhoLiesDownWakesAtTheDawnThatIsSeen()
    {
        foreach (float behind in new[] { -0.4f, -3f, -7.2f })
            foreach (double world in new[] { 900.0, 1250.0, 2100.0 })
                Assert.That(Mathf.Repeat(Hour(Skys(PassingTime.NextLight(world, Pace.Settings, DaysAfter.Shift + behind), behind)) + 0.01f, 12f), Is.EqualTo(6.01f).Within(0.02f));
    }

    [Test]
    public void TheVillageTakesShelterFromTheRainThatFalls()
    {
        var at = World.Of(IslandPlan.Home(1).village);
        var s = TalkSettings.Default;
        var pace = PaceSettings.Default;
        const float Shift = -1.5f;
        double behind = -3.0 / 24.0;
        var sky = Enumerable.Range(6, 4).Select(d => (d, sky: VillageSky.Of(1, at, d, s, pace, (Shift / 24.0) + behind, Shift))).First(x => x.sky.rain.Count > 0);
        var systems = new WeatherCells.Systems();
        int wet = 0;
        for (float t = 0f; t < s.daySeconds; t += 5f)
        {
            double world = VillageSky.Begins(at, sky.d, s) - (Shift / 24.0 + behind) * s.daySeconds + t;
            var l = WeatherAhead.At(1, at, world, pace, Shift, 15f, systems).local;
            float rain = Mathf.Max(l.Rain, l.rainSheet);
            if (rain < VillageSky.RainsFrom) continue;
            wet++;
            Assert.IsTrue(sky.sky.rain.Exists(r => t > r.drops - 20f && t < r.to + 20f), $"it rains at {t:0} s of the day");
        }
        Assert.Greater(wet, 1);
    }

    [Test]
    public void AFriendAndASaveHaveTheSameSky()
    {
        foreach (var (world, night, _) in DaysAfter.Goes(3, false).Where((_, k) => k % 97 == 0))
        {
            Assert.AreEqual(Skys(world, night.Behind), Skys(world, night.Behind), "a friend is told the one number");
            var (shift, behind) = NightWaits.Loaded(true, DaysAfter.Shift, night.Text);
            Assert.AreEqual(DaysAfter.Shift, shift, "a save's weather plans are the ones it had");
            Assert.AreEqual(Skys(world, night.Behind), Skys(world, behind), 1e-6);
            var (without, none) = NightWaits.Loaded(false, DaysAfter.Shift, night.Text);
            Assert.AreEqual(Skys(world, night.Behind), Pace.Settings.Days(world, without + none), 1e-6);
        }
    }

    [Test]
    public void TheHensAreOutForAFriendAtHomeWhileTheHostIsFarOff()
    {
        bool Begins(params Vector2[] feet)
        {
            var alive = Evenings.Village(1);
            var beasts = new VillageBeasts(alive, true);
            var crew = feet.Select((f, k) => new BeastCrew { who = k, feet = new Vector3(f.x, 0f, f.y) }).ToList();
            float t = alive.SecondsAt(Evenings.From);
            for (double world = 50000.0; world < 50060.0; world += HensOut.Tick, t += HensOut.Tick) beasts.EveningSteps(world, t, crew, new List<HenLight>(), true);
            return beasts.HensOut.said.evening != HensEvening.Not;
        }
        var home = Evenings.Village(1).plan.site.middle;
        var far = home + new Vector2(9000f, 4000f);
        Assert.IsTrue(Begins(far, home + new Vector2(5f, 3f)));
        Assert.IsFalse(Begins(far, far + Vector2.one));
        BeastCrew One(Vector2 at) => new() { feet = new Vector3(at.x, 2f, at.y) };
        Assert.IsTrue(EveningWatch.AnyAtHome(new[] { One(far), One(home) }, home, 250f));
        Assert.IsFalse(EveningWatch.AnyAtHome(new[] { One(far) }, home, 250f));
    }

    [TestCase(20.5f), TestCase(21.3f), TestCase(21.7f)]
    public void ZerWalksAtAWalkWhileTheNightWaitsAndALateFriendSeesHerWhereSheIs(float begins)
    {
        var alive = Evenings.Village(1, 1);
        var home = LastBoatHome.Of(alive, new LastBoatSaid());
        var night = new NightWaits();
        double world = 50000.0;
        float t = alive.SecondsAt(begins);
        LiveNow Zer(LastBoatHome of, float at) => of.Zers(world, of.alive.life.Now(of.alive.life.people[HomeCast.Zer], at));
        Vector3 was = default;
        int day = 1;
        bool walked = false, upIt = false, deep = false;
        var none = new BoatLamp[0];
        for (int k = 0; k < 2000; k++)
        {
            night.Stirred();
            float held = night.Step(LastBoat.Tick, alive.HourAt(t), home.rule.said.Out, 24.0 * alive.secondsAnHour);
            home.rule.Waits(held);
            world += LastBoat.Tick;
            t += LastBoat.Tick - held;
            if (t >= 24f * alive.secondsAnHour)
            {
                t -= 24f * alive.secondsAnHour;
                alive = Evenings.Village(1, ++day);
                home = LastBoatHome.Of(alive, LastBoatSaid.Read(home.rule.said.Text), home.water).Follows(home);
            }
            home.rule.Step(world, day, alive.HourAt(t), true, home.Dawn(world, t), true, none);
            home.Step(world, t);
            if (k > 40 && !home.rule.said.Out || day == 2 && alive.HourAt(t) > LastBoat.Daybreak) break;
            var now = Zer(home, t);
            if (home.rule.said.listens > 0f && world - home.rule.said.since > LastBoatHome.StandsDown + 1f)
            {
                if (was != default) Assert.Less((now.at - was).magnitude, LastBoat.Tick * 1.6f + 0.25f, "she is in no two places");
                if (night.Pace < 0.4f && now.walks && walked)
                {
                    deep = true;
                    Assert.Greater((now.at - was).magnitude, LastBoat.Tick * 0.6f, "a walk is a walk");
                }
                upIt |= now.stay.post?.place == LastBoatHome.Shows;
                (was, walked) = (now.at, now.walks);
            }
        }
        Assert.IsTrue(upIt);
        Assert.IsTrue(deep, "and climbed while the night waited");
        var friends = LastBoatHome.Of(Evenings.Village(1, day), LastBoatSaid.Read(home.rule.said.Text), home.water);
        for (int k = 0; k < 400; k++)
        {
            world += LastBoat.Tick;
            friends.Step(world, t);
            home.Step(world, t);
            Assert.Less((Zer(friends, t).at - Zer(home, t).at).magnitude, 0.5f);
            Assert.AreEqual(home.Lantern(world), friends.Lantern(world));
        }
    }
}
