using NUnit.Framework;
using UnityEngine;

// The great winds by heat at the edges (W26, D57; the study docs/design/studies/temperature-and-ice.md, section 6): a steady trade wind from the north-east by the hot coast, a cold ice wind off the wall strongest before dawn, and the middle's belts, home's with them, exactly as before.
public class GreatWindsTests
{
    const int Seed = 1;

    static Vector2 FromWall(float km, float x = 0f) => new(World.HomeCentre.x + x, Warmth.WallLine - km * 1000f);

    static float BearingFrom(Vector2 toward) => Mathf.Repeat(Mathf.Atan2(-toward.x, -toward.y) * Mathf.Rad2Deg, 360f);

    [Test]
    public void TheMiddleKeepsItsBeltsHomeWithThem()
    {
        var belts = WindBelts.For(Seed, PaceSettings.Default);
        Assert.AreEqual(0f, WindBelts.EdgeShare(World.HomeCentre));
        for (float km = WindBelts.IceGoneKm; km <= WindBelts.TradeFromKm; km += 0.5f)
            for (float x = -100000f; x <= 100000f; x += 12500f)
                for (float hour = 0f; hour < 24f; hour += 3f)
                {
                    var at = FromWall(km, x);
                    Assert.AreEqual(belts.BeltWind(at), belts.Wind(at, hour), $"{km} km from the wall, {x} m east, {hour} h");
                    Assert.AreEqual(belts.BeltLevel(at), belts.Level(at, hour));
                }
        Assert.Less(WindBelts.IceGoneKm, Warmth.HomeFromWall - 30f);
        Assert.Greater(WindBelts.TradeFromKm, Warmth.HomeFromWall + 15f);
    }

    [Test]
    public void ATradeWindFromTheNorthEastByTheHotCoastAllDayRoundTheWorld()
    {
        var belts = WindBelts.For(Seed, PaceSettings.Default);
        for (float km = WindBelts.TradeFullKm; km <= Warmth.CoastFromWall; km += 5f)
            for (float x = -120000f; x < 120000f; x += 10000f)
                for (float hour = 0f; hour < 24f; hour += 4f)
                {
                    var w = belts.Wind(FromWall(km, x), hour);
                    Assert.AreEqual(WindBelts.TradeWindFrom, BearingFrom(w), 0.01f);
                    Assert.AreEqual(belts.TradeWindLevel, belts.Level(FromWall(km, x), hour), 1e-3f);
                }
        Assert.AreEqual(0f, belts.SlackShare(FromWall(100f)), "no slack in the trade");
    }

    [Test]
    public void AnIceWindOffTheWallStrongestBeforeDawnGoneBeforeHome()
    {
        var belts = WindBelts.For(Seed, PaceSettings.Default);
        for (float x = -120000f; x < 120000f; x += 10000f)
        {
            var at = FromWall(1f, x);
            Assert.AreEqual(WindBelts.IceWindFrom, Mathf.DeltaAngle(0f, BearingFrom(belts.Wind(at, 5f))), 0.01f);
            Assert.AreEqual(WindBelts.IceDawn, belts.Level(at, 5f), 1e-3f);
            Assert.AreEqual(WindBelts.IceDay, belts.Level(at, 14f), 1e-3f);
        }
        for (float hour = 0f; hour < 24f; hour += 1f)
            TestContext.Out?.WriteLine($"{hour:0} h: the ice wind at the wall {belts.Level(FromWall(1f), hour):0.00}, 10 km out {belts.Level(FromWall(10f), hour):0.00}");
        for (float km = 0f; km <= Warmth.CoastFromWall; km += 1f)
        {
            var at = FromWall(km);
            TestContext.Out?.WriteLine($"row {km:0} before {BearingFrom(belts.BeltWind(at)):0} {belts.BeltLevel(at):0.00} dawn {BearingFrom(belts.Wind(at, 5f)):0} {belts.Level(at, 5f):0.00} afternoon {BearingFrom(belts.Wind(at, 14f)):0} {belts.Level(at, 14f):0.00}");
        }
        Assert.AreEqual(0f, WindBelts.IceShare(FromWall(WindBelts.IceGoneKm)));
    }

    [Test]
    public void InPlayTheWindByTheWallBlowsFromTheNorthAndByTheCoastFromTheNorthEast()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        foreach (var (km, from, name) in new[] { (1f, WindBelts.IceWindFrom, "by the wall"), (105f, WindBelts.TradeWindFrom, "by the coast") })
        {
            var at = FromWall(km, 30000f);
            Vector2 sum = Vector2.zero, dawn = Vector2.zero, afternoon = Vector2.zero;
            int dawns = 0, afternoons = 0;
            for (double t = Storms.QuietSeconds(pace); t < Storms.QuietSeconds(pace) + 6 * pace.DaySeconds; t += 20.0)
            {
                WeatherCells.Now(Seed, pace.Weather(t), pace, at, s, 20000f);
                var w = WeatherCells.Wind(Seed, at, s);
                sum += w;
                float hour = pace.HourAt(t, 0f, at);
                if (hour >= 3f && hour < 6f) { dawn += w; dawns++; }
                if (hour >= 13f && hour < 16f) { afternoon += w; afternoons++; }
            }
            float bearing = BearingFrom(sum);
            TestContext.Out?.WriteLine($"{name}: the wind on average from {bearing:0} degrees, {sum.magnitude / (6 * pace.DaySeconds / 20.0):0.0} m/s; before dawn {dawn.magnitude / dawns:0.0} m/s, in the afternoon {afternoon.magnitude / afternoons:0.0} m/s");
            Assert.AreEqual(0f, Mathf.DeltaAngle(from, bearing), 30f, name);
            if (from == WindBelts.IceWindFrom) Assert.Greater(dawn.magnitude / dawns, afternoon.magnitude / afternoons, "the ice wind strongest before dawn");
        }
    }
}
