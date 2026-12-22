using NUnit.Framework;

// The village's smoke by its heat (experiment #1470): at a calm clear dawn the puffs stop under a lid 30 to 60 m up and spread sideways, on a fair afternoon they rise tall, and with a front's grey veil overhead they stay low and sink back.
public class SmokeByHeatTests
{
    static SmokeByHeat.Rise Seen(string what, float hour, WeatherCells.Local sky, float wind)
    {
        var air = SmokeByHeat.From(hour, sky, wind);
        var r = SmokeByHeat.Puff(air);
        TestContext.Out?.WriteLine($"{what}: dawn {air.dawn:0.00} sun {air.sun:0.00} front {air.front:0.00} lid {air.lid:0} m; top {r.top:0.0} m, last {r.last:0.0} m, fastest {r.fastest:0.0} m/s, spread {r.spread:0.00}, speeds {string.Join(" ", System.Array.ConvertAll(r.speed, s => s.ToString("0.00")))}");
        return r;
    }

    static WeatherCells.Local Clear => new WeatherCells.Local();

    static WeatherCells.Local FrontComing => new WeatherCells.Local { high = 0.9f, mid = 0.8f, overcast = 0.6f, humidity = 0.85f };

    static float ViewWind(float strength, float gust) => SeaWeather.OfWind(strength).Wind.magnitude * gust;

    static WeatherCells.Local ViewSky(float overcast, float mid, float high, float humidity) =>
        new WeatherCells.Local { overcast = overcast, mid = mid, high = high, humidity = humidity }.Seen;

    [Test]
    public void TheDawnViewsWindAndSkyMakeALid()
    {
        var sky = ViewSky(0f, 0f, 0f, 0.3f);
        foreach (float gust in new[] { 2f - WindGusts.Peak(0.15f), 1f, WindGusts.Peak(0.15f) })
        {
            float wind = ViewWind(0.5f, gust);
            var air = SmokeByHeat.From(6.8f, sky, wind);
            var r = Seen($"dawn view, wind {wind:0.00} m/s", 6.8f, sky, wind);
            Assert.That(air.dawn, Is.GreaterThan(0.95f), "the view's wind=0.5 is a felt 2.5 m/s, still calm enough for a lid");
            Assert.That(air.lid, Is.InRange(30f, 60f));
            Assert.That(r.top, Is.InRange(30f, 60f));
            Assert.That(r.spread, Is.GreaterThan(1.5f));
        }
    }

    [Test]
    public void TheFairViewsPlumeStillLeans()
    {
        var sky = ViewSky(0f, 0f, 0f, 0.3f);
        float wind = ViewWind(0.8f, 1f);
        var r = Seen($"fair view, wind {wind:0.00} m/s", 15f, sky, wind);
        Assert.That(r.top, Is.GreaterThan(90f));
        for (int i = SmokeByHeat.Samples / 2; i < SmokeByHeat.Samples; i++)
            Assert.That(r.speed[i], Is.LessThan(wind * 0.8f), "in its second half the plume rises slower than the wind carries it");
    }

    [Test]
    public void TheFrontViewIsLow()
    {
        var sky = ViewSky(0.6f, 0.8f, 0.9f, 0.85f);
        float wind = ViewWind(2.5f, 1f);
        var r = Seen($"front view, wind {wind:0.00} m/s", 15f, sky, wind);
        Assert.That(r.top, Is.LessThan(20f));
    }

    [Test]
    public void ACalmClearDawnPutsALidThirtyToSixtyMetresUp()
    {
        var r = Seen("dawn calm", 6.5f, Clear, 0.5f);
        Assert.That(r.top, Is.InRange(30f, 60f));
        Assert.That(r.last, Is.InRange(25f, 60f), "the puffs stay under the lid");
        Assert.That(r.spread, Is.GreaterThan(1.5f), "stopped under the lid, they spread sideways");
        Assert.That(r.top, Is.EqualTo(SmokeByHeat.From(6.5f, Clear, 0.5f).lid).Within(SmokeByHeat.LidThick * 1.5f), "the lid stops them, not their cooling");
    }

    [Test]
    public void AFairAfternoonRisesTall()
    {
        var dawn = Seen("dawn calm", 6.5f, Clear, 0.5f);
        var fair = Seen("fair 15 h", 15f, Clear, 3f);
        Assert.That(fair.top, Is.GreaterThan(90f));
        Assert.That(fair.top, Is.GreaterThan(dawn.top * 1.8f));
        Assert.That(fair.spread, Is.LessThan(1.2f));
    }

    [Test]
    public void AFrontComingKeepsItLowAndSinkingBack()
    {
        var fair = Seen("fair 15 h", 15f, Clear, 3f);
        var front = Seen("front 15 h", 15f, FrontComing, 8f);
        Assert.That(front.top, Is.LessThan(20f));
        Assert.That(front.last, Is.LessThan(front.top * 0.7f), "the puffs sink back");
        Assert.That(front.top, Is.LessThan(fair.top * 0.25f));
        var frontAtDawn = Seen("front at dawn", 6.5f, FrontComing, 6f);
        Assert.That(frontAtDawn.top, Is.LessThan(20f));
    }

    [Test]
    public void AWindyOrGreyDawnHasNoLid()
    {
        var windy = Seen("windy dawn", 6.5f, Clear, 7f);
        var grey = Seen("grey dawn", 6.5f, new WeatherCells.Local { overcast = 1f }, 0.5f);
        Assert.That(SmokeByHeat.From(6.5f, Clear, 7f).lid, Is.GreaterThan(200f));
        Assert.That(SmokeByHeat.From(6.5f, new WeatherCells.Local { overcast = 1f }, 0.5f).lid, Is.GreaterThan(200f));
        Assert.That(windy.spread, Is.LessThan(1.1f));
        Assert.That(grey.top, Is.GreaterThan(55f));
    }

    [Test]
    public void ItsRiseFitsAParticleCurve()
    {
        Assert.That(SmokeByHeat.Samples, Is.LessThanOrEqualTo(8), "a particle system's curve takes at most 8 keys");
    }

    [Test]
    public void TheWeathersSmokeIsTheSameEverywhere()
    {
        var a = SmokeByHeat.Puff(SmokeByHeat.From(9.3f, Clear, 2f));
        var b = SmokeByHeat.Puff(SmokeByHeat.From(9.3f, Clear, 2f));
        Assert.AreEqual(a.top, b.top);
        Assert.AreEqual(SmokeByHeat.Samples, a.speed.Length);
    }
}
