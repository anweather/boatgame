// The wind belts in the weather's wind (W16): two machines, each asking in its own order with its own caches and the pace carried as a save or the host carries it, get the same wind to the bit at every place and moment, and the kept winds by the start; the belt takes its share of the weather's own wind outside storms and fronts and none in either, the pace's settings take it away, the belt's wind never leaps across an edge, and a mid-belt's wind blows the belt's way, within the 45 degrees a sail cannot point.
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

public class WindBeltsTests
{
    const int Seed = 1;

    static Vector2[] Places()
    {
        var home = World.HomeCentre;
        var at = new List<Vector2>();
        foreach (var off in new[] { new Vector2(0f, 0f), new Vector2(1500f, -800f), new Vector2(-9000f, 14000f), new Vector2(21000f, 3000f), new Vector2(-40000f, -25000f), new Vector2(World.Around * 0.5f, 7000f) })
            at.Add(home + off);
        return at.ToArray();
    }

    static readonly double[] Moments = { 0.0, 617.0, 3600.0, 4321.5, 20000.0, 86400.0 };

    static Vector2[] Ask(PaceSettings pace, bool warmFirst, bool backwards)
    {
        var places = Places();
        var winds = new Vector2[places.Length * Moments.Length];
        var s = new WeatherCells.Systems();
        if (warmFirst)
            for (int k = 0; k < 5; k++) WeatherAhead.At(Seed + 1, new Vector2(k * 3000f, -k * 5000f), 1000.0 * k, PaceSettings.Default, 0f, Sky.DefaultLatitude, s);
        for (int n = 0; n < winds.Length; n++)
        {
            int i = backwards ? winds.Length - 1 - n : n;
            winds[i] = WeatherAhead.At(Seed, places[i / Moments.Length], Moments[i % Moments.Length], pace, 0f, Sky.DefaultLatitude, s).wind;
        }
        return winds;
    }

    static Vector2[] OnItsOwnThread(System.Func<Vector2[]> ask)
    {
        Vector2[] got = null;
        var t = new Thread(() => got = ask());
        t.Start();
        t.Join();
        return got;
    }

    [Test]
    public void TwoMachinesGetTheSameWindAtTheSamePlaceAndTime()
    {
        var host = PaceSettings.Default;
        host[FairStart.Minutes] = 0f;
        host[Fog.FogDays] = 1f;
        var carried = PaceSettings.FromJson(host.ToJson(), PaceSettings.Default, out _);
        Assert.AreEqual(host[WindBelts.Share], carried[WindBelts.Share]);
        Assert.AreEqual(host[WindBelts.WidthKm], carried[WindBelts.WidthKm]);
        var one = OnItsOwnThread(() => Ask(host, false, false));
        var two = OnItsOwnThread(() => Ask(carried, true, true));
        for (int i = 0; i < one.Length; i++)
        {
            Assert.AreEqual(one[i].x, two[i].x, 0f, "the wind's x, ask " + i);
            Assert.AreEqual(one[i].y, two[i].y, 0f, "the wind's z, ask " + i);
        }
        var inv = CultureInfo.InvariantCulture;
        var said = new List<string>();
        foreach (int p in new[] { 1, 3 })
            for (int m = 0; m < Moments.Length; m++) said.Add(string.Format(inv, "{0:0.000},{1:0.000}", one[p * Moments.Length + m].x, one[p * Moments.Length + m].y));
        TestContext.Out?.WriteLine("off home and 21 km east of it: " + string.Join(" ", said));
        Assert.AreEqual(Kept, string.Join(" ", said));
    }

    const string Kept = "12.438,-8.069 -7.830,-5.586 5.472,-2.414 0.000,0.000 9.784,-3.741 11.195,-5.539 -11.643,-1.354 -9.665,0.287 -0.878,-0.386 -0.897,-0.383 -3.775,-2.343 -13.712,-7.773";

    const float PassageHeadwind = 45f;

    [Test]
    public void TheBeltTakesItsShareOutsideStormsAndFrontsAndNoneInEither()
    {
        var belts = new WindBelts(Seed, PaceSettings.Default);
        var at = new Vector2(1234f, belts.offset + belts.Edge(1234f) + belts.width * 0.5f);
        var own = new Vector2(1f, 2f);
        var expected = Vector2.Lerp(own, belts.Wind(at), WindBelts.Share.byDefault);
        Assert.AreEqual(expected.x, belts.Blown(own, at, 0f).x, 1e-5f);
        Assert.AreEqual(expected.y, belts.Blown(own, at, 0f).y, 1e-5f);
        Assert.AreEqual(own, belts.Blown(own, at, 1f));
        Assert.AreEqual(own, belts.Blown(own, at, 0f, WindBelts.MeanHour, 1f));
        Assert.AreEqual(WindBelts.TradeLevel.byDefault, WeatherCells.Strength(belts.Wind(at).magnitude), 0.05f);
        var off = PaceSettings.Default;
        off[WindBelts.Share] = 0f;
        Assert.AreEqual(own, new WindBelts(Seed, off).Blown(own, at, 0f));
        var still = PaceSettings.Default;
        still[WindBelts.TradeLevel] = 0f;
        still[WindBelts.ReturnLevel] = 0f;
        Assert.AreEqual(own, new WindBelts(Seed, still).Blown(own, at, 0f));
        float edge = belts.offset + belts.Edge(1234f);
        for (float d = -600f; d < 600f; d += 10f)
            Assert.Less((belts.Wind(new Vector2(1234f, edge + d + 10f)) - belts.Wind(new Vector2(1234f, edge + d))).magnitude, 0.2f, "no leap across an edge, " + d + " m");
        Assert.AreEqual(0f, belts.Wind(new Vector2(1234f, edge)).magnitude, 0.01f);
        Assert.IsFalse(new WindBelts.Belts().Given(off));
        Assert.IsTrue(new WindBelts.Belts().Given(PaceSettings.Default));
    }

    [Test]
    public void TheWeathersWindTakesTheBeltAndThePacesSettingsTakeItAway()
    {
        var pace = PaceSettings.Default;
        pace[FairStart.Minutes] = 0f;
        var off = pace;
        off[WindBelts.Share] = 0f;
        var belts = new WindBelts(Seed, pace);
        var s = new WeatherCells.Systems();
        int moved = 0, n = 0;
        foreach (var at in Places())
            foreach (double world in Moments)
            {
                double weather = pace.Weather(world);
                WeatherCells.Now(Seed, weather, pace, at, s, WeatherAhead.Near);
                var with = WeatherCells.Wind(Seed, at, s);
                WeatherCells.Now(Seed, weather, off, at, s, WeatherAhead.Near);
                var without = WeatherCells.Wind(Seed, at, s);
                n++;
                if ((with - without).magnitude > 0.5f) moved++;
                if (WeatherCells.StormAt(at, s) > 0.5f) Assert.AreEqual(without.magnitude, with.magnitude, 0.5f);
            }
        Assert.Greater(moved, n / 2);
    }

    [Test]
    public void AMidBeltsWindBlowsTheBeltsWay()
    {
        var pace = PaceSettings.Default;
        var belts = new WindBelts(Seed, pace);
        var s = new WeatherCells.Systems();
        foreach (bool trade in new[] { true, false })
        {
            Vector2 sum = Vector2.zero;
            for (int k = 0; k < 48; k++)
            {
                float x = -60000f + k * 2500f;
                float y = belts.offset + belts.Edge(x) + belts.width * 0.5f;
                var at = new Vector2(x, y);
                if (belts.Trade(at) != trade) at.y += belts.width;
                double world = k * 1800.0;
                sum += WeatherAhead.At(Seed, at, world, pace, 0f, Sky.DefaultLatitude, s).wind.normalized;
            }
            float from = Mathf.Repeat(Mathf.Atan2(-sum.x, -sum.y) * Mathf.Rad2Deg, 360f);
            float want = trade ? WindBelts.TradeFrom : WindBelts.ReturnFrom;
            TestContext.Out?.WriteLine((trade ? "trade" : "return") + " belt, the mean wind from " + from.ToString("0", CultureInfo.InvariantCulture));
            Assert.Less(Mathf.Abs(Mathf.DeltaAngle(from, want)), PassageHeadwind);
        }
    }
    [Test]
    public void ByTheWallTheWindBlownKeepsTheHourTheWeatherAheadReports()
    {
        var pace = PaceSettings.Default;
        pace[WindBelts.Share] = 1f;
        const float shift = 8f;
        var kind = new WindBelts.Belts();
        var belts = WindBelts.For(Seed, pace);
        var s = new WeatherCells.Systems();
        bool Belted(Vector2 at, double world, float hourShift, out float level)
        {
            WeatherCells.Now(Seed, pace.Weather(world), pace, at, s, WeatherAhead.Near, hourShift);
            var wind = WeatherCells.Wind(Seed, at, s, out float still, out float calm);
            level = WindBelts.LevelOf(wind.magnitude);
            return still <= 0f && calm <= 0f && WeatherCells.StormAt(at, s) <= 0f && Vector2.Angle(wind, belts.Wind(at, pace.HourAt(world, hourShift, at))) < 1f;
        }
        int held = 0, moved = 0;
        for (int p = 0; p < 12; p++)
        {
            var at = new Vector2(p * 37000f, Warmth.WallLine - 1500f);
            for (double world = 600.0; world < 12.0 * pace.DaySeconds; world += pace.DaySeconds / 7.0)
            {
                if (!Belted(at, world, 0f, out float level0) || Mathf.Abs(level0 - kind.Here(Seed, at, world, pace, 0f, s)) > 0.02f || !Belted(at, world, shift, out float level)) continue;
                float said = kind.Here(Seed, at, world, pace, shift, s);
                held++;
                if (Mathf.Abs(said - level0) > 0.3f) moved++;
                Assert.AreEqual(said, level, 0.02f, $"at {at} {world:0} s with the hour shifted {shift} h");
            }
        }
        Assert.Greater(held, 20);
        Assert.Greater(moved, 5, "the shift moves the ice wind's level");
    }

    [Test]
    public void WhatTheTreesHaveGrownByIsTheWindThatBlows()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            var belts = new WindBelts(seed);
            foreach (var at in Places())
            {
                var blows = belts.Wind(at);
                if (blows.magnitude < 0.5f) continue;
                var from = PrevailingWind.From(seed, at);
                Assert.Less(Vector2.Angle(-blows, from), 25f, $"seed {seed} at {at}");
                Assert.That(from.magnitude, Is.InRange(PrevailingWind.Slackest - 1e-3f, 1.001f));
            }
        }
    }
}
