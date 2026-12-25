using System.Globalization;
using System.Text;
using NUnit.Framework;
using UnityEngine;

// The frame-rate check's views (T06): each holds the weather it names, whatever the storms' interval, the home waters or the clouds' drift; the fair views have no storm, the island one on its horizon, the storm one overhead; and the seed's weather comes back once it is gathered again.
public class BenchViewTests
{
    const int Seed = 1;

    static Vector2 Eye(BenchView v)
    {
        if (v.place != null)
        {
            BenchPlaces.Place(v.place, Seed, out var at, out _, out _);
            return new Vector2(at.x, at.z);
        }
        return BenchPlaces.Over(v, Seed);
    }

    static WeatherCells.Systems Held(BenchView v)
    {
        var s = new WeatherCells.Systems();
        v.weather.Hold(Seed, Eye(v), s);
        return s;
    }

    static BenchView Named(string name) => System.Array.Find(BenchViews.All, v => v.name == name);

    [Test]
    public void TheForestViewsStandOnTheForestIslandWhereverItLies()
    {
        var middle = BenchPlaces.ForestMiddle(Seed);
        foreach (var name in new[] { "forest-under", "forest-sea", "cliff-storm" })
        {
            var eye = Eye(Named(name));
            Assert.That((eye - middle).magnitude, Is.LessThan(BenchPlaces.ForestReach + 200f), $"{name} stands {(eye - middle).magnitude:0} m from the forest island's middle");
        }
        Assert.That(BenchPlaces.ForestGround(Eye(Named("forest-under")), Seed), Is.GreaterThan(0f), "forest-under is not over the forest island's land");
    }

    static string Sampled(BenchView v, Vector2 drift)
    {
        var s = Held(v);
        var eye = Eye(v);
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        for (int j = -8; j <= 8; j++)
            for (int i = -8; i <= 8; i++)
            {
                var l = WeatherCells.At(Seed, eye + new Vector2(i, j) * 5000f, drift, s);
                sb.Append(string.Format(inv, "{0:0.0000} {1:0.0000} {2:0.0000} {3:0.0000} {4:0.0000} {5:0.0000} {6:0.0000} {7:0.0000} {8:0.0000} {9:0.0000};",
                    l.humidity, l.storm, l.overcast, l.tops, l.high, l.mid, l.rainSheet, l.stratus, l.cirrus, l.size));
            }
        var wind = WeatherCells.Wind(Seed, eye, s);
        sb.Append(string.Format(inv, "{0:0.0000} {1:0.0000}", wind.x, wind.y));
        return sb.ToString();
    }

    [Test]
    public void EveryViewDrawsTheSameWeatherWhateverThePace()
    {
        var was = Pace.Settings;
        try
        {
            var paces = new PaceSettings[4];
            for (int k = 0; k < 4; k++)
            {
                var p = PaceSettings.Default;
                p[Storms.HomeShare] = k % 2;
                p[Storms.StormDays] = k < 2 ? 1.5f : 3f;
                paces[k] = p;
            }
            foreach (var v in BenchViews.All)
            {
                if (v.ownSky) continue;
                Pace.Use(paces[0]);
                string first = Sampled(v, Vector2.zero);
                for (int k = 1; k < paces.Length; k++)
                {
                    Pace.Use(paces[k]);
                    Assert.AreEqual(first, Sampled(v, new Vector2(k * 7000f, -k * 3000f)), $"{v.name} with the home waters {paces[k][Storms.HomeShare]} and storms every {paces[k][Storms.StormDays]} days");
                }
            }
        }
        finally { Pace.Use(was); }
    }

    static float MostStorm(BenchView v, out Vector2 where)
    {
        var s = Held(v);
        var eye = Eye(v);
        float most = 0f;
        where = eye;
        for (int j = -60; j <= 60; j++)
            for (int i = -60; i <= 60; i++)
            {
                var at = eye + new Vector2(i, j) * 1000f;
                float storm = WeatherCells.At(Seed, at, Vector2.zero, s).storm;
                if (storm <= most) continue;
                most = storm;
                where = at;
            }
        return most;
    }

    [Test]
    public void TheFairViewsHaveNoStormTheIslandOneOnItsHorizonAndTheStormOneOverhead()
    {
        foreach (var name in new[] { "aboard-fair", "fair-sea", "sunset", "island-ashore", "looking-down", "village-night", "dock-night", "reef-under", "flax" })
            Assert.AreEqual(0f, MostStorm(Named(name), out _), name);
        var island = Named("island");
        Assert.AreEqual(1f, MostStorm(island, out var storm), 1e-3f);
        var way = storm - Eye(island);
        float bearing = Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);
        Assert.That(way.magnitude, Is.InRange(15000f, 25000f));
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(bearing, island.yaw)), Is.LessThan(40f));
        var here = WeatherCells.At(Seed, Eye(island), Vector2.zero, Held(island));
        Assert.AreEqual(0f, here.storm);
        Assert.AreEqual(0f, here.tops);
        Assert.IsTrue(Named("the-storm").weather.Overhead);
        Assert.AreEqual(1f, Named("the-storm").weather.sky.storm);
    }

    [Test]
    public void TheSeedsWeatherComesBackWhenGatheredAgain()
    {
        var s = Held(Named("island"));
        var place = new Vector2(1000f, 2000f);
        WeatherCells.Now(Seed, 2400.0, PaceSettings.Default, place, s);
        var own = new WeatherCells.Systems();
        WeatherCells.Now(Seed, 2400.0, PaceSettings.Default, place, own);
        Assert.IsNull(s.background);
        var a = WeatherCells.At(Seed, place, Vector2.zero, s);
        var b = WeatherCells.At(Seed, place, Vector2.zero, own);
        Assert.AreEqual(b.humidity, a.humidity);
        Assert.AreEqual(b.storm, a.storm);
        Assert.AreEqual(b.overcast, a.overcast);
    }
}
