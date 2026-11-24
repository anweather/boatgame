// The crossing's wind and sea in the core are play's (T28): at seed 1, the points and hours tools/measure/sea/crossing-sea.mjs laid the village canoe at in play (the village, a quarter over, the middle, three quarters over, off the forest landing, the clock put on as a 45-minute leg passes them), the wind level and the waves' height as play read them there; and between the knots a crossing reads them at, the sea blends with no step; and the home leg sets off when the out leg ends, as in play (B155).
using NUnit.Framework;
using UnityEngine;

public class CrossingSeaTests
{
    [TestCase(22.0, 219f, 335f, 2.43f, 1.87f)]
    [TestCase(696.0, 817f, 1748f, 2.59f, 2.25f)]
    [TestCase(1371.0, 1419f, 3164f, 2.27f, 2.21f)]
    [TestCase(2046.0, 2018f, 4577f, 3.51f, 2.75f)]
    [TestCase(2721.0, 2595f, 5937f, 2.29f, 2.33f)]
    public void TheWindAndTheWavesAlongTheCrossingAreAsInPlay(double world, float x, float z, float wind, float waves)
    {
        var crossing = new CrossingSea(1, PaceSettings.Default);
        var place = new Vector3(x, 0f, z);
        TestContext.Out?.WriteLine(QuickRun.SeaSaid(crossing, place, world) + string.Format(System.Globalization.CultureInfo.InvariantCulture, " (play: {0:0.00}, {1:0.00} m)", wind, waves));
        Assert.AreEqual(wind, crossing.weather.windStrength, 0.05f);
        Assert.AreEqual(waves, crossing.sea.waves.SignificantHeight, waves * 0.03f);
    }

    [Test]
    public void TheWavesGrowWithTheWindOfTheLastMinutesNotTheSwellAlone()
    {
        var crossing = new CrossingSea(1, PaceSettings.Default);
        crossing.At(new Vector3(2018f, 0f, 4577f), 2046.0);
        var swellAlone = new SeaWaves();
        swellAlone.Build(1, SeaWaves.WithFarSwell(default, 1, PaceSettings.Default.Weather(2046.0), PaceSettings.Default[SeaWaves.SwellStrength]));
        TestContext.Out?.WriteLine($"the waves {crossing.sea.waves.SignificantHeight:0.00} m in the wind, {swellAlone.SignificantHeight:0.00} m from the swell alone");
        Assert.Greater(crossing.sea.waves.SignificantHeight, swellAlone.SignificantHeight + 0.6f);
    }

    [Test]
    public void BetweenKnotsTheSeaAndTheWindBlendWithNoStep()
    {
        var crossing = new CrossingSea(1, PaceSettings.Default);
        var place = new Vector3(2018f, 0f, 4577f);
        crossing.Ahead(place, 1996.0);
        crossing.Ahead(place, 1996.0 + QuickRun.WindEvery);
        crossing.Blend(1996.0);
        float from = crossing.sea.waves.SignificantHeight, last = from, most = 0f;
        for (double t = 1996.0; t <= 1996.0 + QuickRun.WindEvery; t += CoreBody.PhysicsStep)
        {
            crossing.Blend(t);
            float h = crossing.sea.waves.SignificantHeight;
            most = Mathf.Max(most, Mathf.Abs(h - last));
            last = h;
        }
        float knot = Mathf.Abs(last - from);
        TestContext.Out?.WriteLine($"the waves {from:0.000} to {last:0.000} m over a knot, at most {most:0.0000} m a tick");
        Assert.Greater(knot, 0.005f);
        Assert.Less(most, knot * 0.01f + 1e-4f);
    }

    [Test]
    public void TheHomeLegSetsOffAtTheHourTheOutLegEnds()
    {
        var (there, home) = QuickRun.Both(1, QuickRun.Craft.CanoePaddled, QuickRun.TourClock, 5f);
        TestContext.Out?.WriteLine(there.line + "\n" + home.line);
        Assert.AreEqual(QuickRun.TourClock, there.from, 1e-9);
        Assert.AreEqual(5f, there.time, 0.05f);
        Assert.AreEqual(there.from + there.time, home.from, 1e-6);
    }
}
