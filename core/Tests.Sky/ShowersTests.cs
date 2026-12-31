// The showers of a fair afternoon (Showers): none in a world's first half hour; each two to five minutes on a patch 1 to 3 km wide, its heap grown tall a minute or more before its first drop, drifting with the clouds; in the afternoon by the sky's own hour, slowed or not; none born over an island, none where the sky has no heaped clouds; dry beside one and wet under it; the same for everyone; and with none asked for, the weather, the fogs and the calms are as they were; the sky draws its rain where it falls, and the sea's waves know no storm.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class ShowersTests
{
    static PaceSettings Without()
    {
        var pace = PaceSettings.Default;
        pace[Showers.Share] = 0f;
        return pace;
    }

    static List<Showers.Shower> Met(int seed, double from, double to, double step, PaceSettings pace, float radius = 20000f)
    {
        var s = new WeatherCells.Systems();
        var met = new List<Showers.Shower>();
        for (double t = from; t < to; t += step)
        {
            WeatherCells.Now(seed, pace.Weather(t), pace, World.HomeCentre, s, radius);
            met.AddRange(s.showers?.Take(s.showerCount) ?? Enumerable.Empty<Showers.Shower>());
        }
        return met;
    }

    static WeatherCells.Local At(int seed, Vector2 place, double world, PaceSettings pace, WeatherCells.Systems s)
    {
        double weather = pace.Weather(world);
        WeatherCells.Now(seed, weather, pace, place, s, WeatherAhead.Near);
        var by = WeatherCells.Steering(seed) * 8f;
        return WeatherCells.At(seed, place, new Vector2((float)(by.x * weather), (float)(by.y * weather)), s);
    }

    [Test]
    public void NoneRainsInAWorldsFirstHalfHour()
    {
        for (int seed = 1; seed <= 40; seed++)
            Assert.That(Met(seed, 0.0, 1800.0, 60.0, PaceSettings.Default).Any(c => c.rain > 0f || c.begins < 1800.0), Is.False, "seed " + seed);
    }

    [Test]
    public void EachLastsTwoToFiveMinutesOnAPatchOneToThreeKilometresWideInTheAfternoon()
    {
        foreach (float slow in new[] { SlowSun.Even, SlowSun.Asked })
        {
            var pace = PaceSettings.Default;
            pace[SunPace.Slow] = slow;
            var met = Met(1, 1800.0, 12000.0, 40.0, pace);
            Assert.That(met.Count, Is.GreaterThan(100));
            foreach (var c in met)
            {
                Assert.That(c.ends - c.begins, Is.InRange(119.9, 300.1));
                Assert.That(2f * c.radius, Is.InRange(1000f, 3000f));
                float hour = pace.HourAt(c.begins, 0f, c.at);
                Assert.That(hour, Is.InRange(Showers.FromHour - 0.4f, Showers.ToHour + 0.4f));
            }
        }
    }

    [Test]
    public void ItsHeapStandsTallAMinuteOrMoreBeforeItsFirstDropAndItDriftsWithTheClouds()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        var one = Met(1, 2400.0, 6000.0, 30.0, pace).First(c => c.rain >= 1f);
        Showers.Shower At(double t)
        {
            WeatherCells.Now(1, pace.Weather(t), pace, World.HomeCentre, s, 25000f);
            return s.showers.Take(s.showerCount).FirstOrDefault(c => System.Math.Abs(c.begins - one.begins) < 1e-6);
        }
        Assert.That(At(one.begins - 60.0).grown, Is.GreaterThan(0.5f));
        Assert.That(At(one.begins - 60.0).rain, Is.EqualTo(0f));
        var moved = At(one.begins + 100.0).at - At(one.begins).at;
        Assert.That((moved - WeatherCells.Steering(1) * 800f).magnitude, Is.LessThan(1f));
        Assert.That(At(one.ends + Showers.Shrinks + 1.0).radius, Is.EqualTo(0f), "gone");
    }

    [Test]
    public void ItIsWetUnderOneAndDryBesideItAndTheSameForEveryone()
    {
        var pace = PaceSettings.Default;
        var dry = Without();
        var s = new WeatherCells.Systems();
        int wet = 0;
        for (int seed = 1; seed <= 12; seed++)
            foreach (var c in Met(seed, 2400.0, 6000.0, 150.0, pace).Where(c => c.rain >= 1f))
            {
                double world = c.begins + Showers.Begins;
                WeatherCells.Now(seed, pace.Weather(world), pace, World.HomeCentre, s, 20000f);
                var now = s.showers.Take(s.showerCount).FirstOrDefault(o => System.Math.Abs(o.begins - c.begins) < 1e-6);
                if (now.radius <= 0f || now.rain < 0.95f || World.Distance(now.at, World.HomeCentre) > 15000f) continue;
                var others = s.showers.Take(s.showerCount).Where(o => o.begins != c.begins).ToArray();
                float heaped = Showers.Heaped(At(seed, now.at, world, dry, new WeatherCells.Systems()));
                var under = At(seed, now.at, world, pace, new WeatherCells.Systems());
                Assert.That(under.shower, Is.GreaterThanOrEqualTo(heaped * now.rain - 0.3f));
                if (heaped < 0.9f) continue;
                wet++;
                Assert.That(under.Seen.rainSheet, Is.GreaterThan(0.5f));
                var beside = now.at + new Vector2(now.radius + Showers.Edge + 50f, 0f);
                if (others.Any(o => (o.at - beside).magnitude < o.radius + Showers.Edge)) continue;
                Assert.That(At(seed, beside, world, pace, new WeatherCells.Systems()).shower, Is.EqualTo(0f), "a boat that sails round it stays dry");
            }
        Assert.That(wet, Is.GreaterThan(10));
    }

    [Test]
    public void NoneIsBornOverAnIsland()
    {
        var near = new List<IslandSeen>();
        var toward = WeatherCells.Steering(1) * Showers.Drift;
        var s = new WeatherCells.Systems();
        for (double t = 2400.0; t < 6000.0; t += 20.0)
        {
            WeatherCells.Now(1, t, PaceSettings.Default, World.HomeCentre, s, 12000f);
            for (int k = 0; k < s.showerCount; k++)
            {
                var born = s.showers[k].at - toward * (float)(t - s.showers[k].begins);
                IslandsSeen.NearInWorld(1, born, 7000f, near);
                foreach (var isle in near) Assert.That(World.Distance(isle.Extent.centre, born), Is.GreaterThan(isle.Extent.LandReach));
            }
        }
    }

    [Test]
    public void OnlyHeapedCloudsGrowThem()
    {
        float Heaped(float humidity, float overcast = 0f, float mid = 0f, float sheet = 0f) => Showers.Heaped(new WeatherCells.Local { humidity = humidity, overcast = overcast, mid = mid, rainSheet = sheet });
        Assert.That(Heaped(0.45f), Is.EqualTo(1f));
        Assert.That(Heaped(0.2f), Is.EqualTo(0f), "clear");
        Assert.That(Heaped(0.95f), Is.EqualTo(0f), "a deck");
        Assert.That(Heaped(0.5f, overcast: 0.6f), Is.EqualTo(0f), "overcast");
        Assert.That(Heaped(0.5f, mid: 0.7f), Is.EqualTo(0f), "a front's grey veil");
        Assert.That(Heaped(0.5f, sheet: 0.8f), Is.EqualTo(0f), "a front's rain");
    }

    [Test]
    public void WithNoneAskedForTheWeatherIsAsItWasAndTheFogsAndCalmsNeverKnowOfThem()
    {
        var pace = PaceSettings.Default;
        var dry = Without();
        var s = new WeatherCells.Systems();
        for (double t = 0.0; t < 9000.0; t += 113.0)
        {
            WeatherCells.Now(1, t, dry, World.HomeCentre, s);
            Assert.That(s.showerCount, Is.EqualTo(0));
            var place = World.HomeCentre + new Vector2((float)(t % 7000.0), 2500f);
            var l = At(1, place, t, pace, s);
            var was = At(1, place, t, dry, s);
            if (l.shower > 0f) continue;
            Assert.That(l.storm, Is.EqualTo(was.storm));
            Assert.That(l.overcast, Is.EqualTo(was.overcast));
            Assert.That(l.rainSheet, Is.EqualTo(was.rainSheet));
        }
        const int own = 1638;
        for (long i = -1; i <= 1; i++)
            for (long g = 0; g < 3; g++)
            {
                var site = Fog.SiteOf(own, new Vector2(i * Fog.Spacing(pace), 0f), pace);
                Assert.That(Fog.Plan(own, i, 0, g, site, pace).start, Is.EqualTo(Fog.Plan(own, i, 0, g, site, dry).start));
                Assert.That(Calm.PlanAlone(own, i, 0, g, site, pace, 0f).start, Is.EqualTo(Calm.PlanAlone(own, i, 0, g, site, dry, 0f).start));
            }
    }

    [Test]
    public void TheSkysMapDrawsItsRainWhereItFallsAndTheSeasMapKnowsNoStorm()
    {
        var under = new WeatherCells.Local { humidity = 0.62f, tops = 0.5f, rainSheet = Showers.Heavy, shower = 1f }.Seen;
        Assert.That((WeatherMapBake.Drawn(under) >> 16) & 255u, Is.EqualTo(255u), "a dark base with its rain under it");
        Assert.That((WeatherMapBake.Sheets(under) >> 16) & 255u, Is.EqualTo(0u), "no front's wide grey sheet");
        Assert.That((WeatherMapBake.Weather(under) >> 16) & 255u, Is.EqualTo(0u), "no storm's sea");
        var front = new WeatherCells.Local { humidity = 0.8f, mid = 1f, rainSheet = 0.7f }.Seen;
        Assert.That(WeatherMapBake.Drawn(front), Is.EqualTo(WeatherMapBake.Weather(front)), "with none about the two maps are one");
        Assert.That((WeatherMapBake.Sheets(front) >> 16) & 255u, Is.EqualTo((uint)WeatherMapBake.B(0.7f)));
    }
}
