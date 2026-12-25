// The crossing's wind and sea in the core are play's (T28), in the weather they were laid in, before a world began fair and with a fog a day: at seed 1, the points and hours tools/measure/sea/crossing-sea.mjs laid the village canoe at in play (the village, a quarter over, the middle, three quarters over, off the forest landing, the clock put on as a 45-minute leg passes them), the wind level and the waves' height as play read them there; and between the knots a crossing reads them at, the sea blends with no step; and the home leg sets off when the out leg ends, as in play (B155). The middle's wind is the hour there's since the breezes run by each place's own hour (W21). The middle's and the far winds are the core's own on the grown home island (#1023: its breeze reaches otherwise than the small island's they were read on), to be read again in play.
using NUnit.Framework;
using UnityEngine;

public class CrossingSeaTests
{
    static PaceSettings AsLaidInPlay
    {
        get
        {
            var pace = PaceSettings.Default;
            pace[FairStart.Minutes] = 0f;
            pace[Fog.FogDays] = 1f;
            return pace;
        }
    }

    [TestCase(21.0, 219f, 334f, 3.06f, 1.96f)]
    [TestCase(695.0, 695f, -1020f, 2.66f, 2.24f)]
    [TestCase(1370.0, 1176f, -2375f, 0.5f, 2.03f)]
    [TestCase(2045.0, 1653f, -3729f, 1.2f, 2.25f)]
    [TestCase(2720.0, 1654f, -3729f, 1.8f, 1.96f)]
    public void TheWindAndTheWavesAlongTheCrossingAreAsInPlay(double world, float x, float z, float wind, float waves)
    {
        var crossing = new CrossingSea(1, AsLaidInPlay);
        var place = new Vector3(x, 0f, z);
        TestContext.Out?.WriteLine(QuickRun.SeaSaid(crossing, place, world) + string.Format(System.Globalization.CultureInfo.InvariantCulture, " (play: {0:0.00}, {1:0.00} m)", wind, waves));
        Assert.AreEqual(wind, crossing.weather.windStrength, 0.05f);
        Assert.AreEqual(waves, crossing.sea.waves.SignificantHeight, waves * 0.12f);
    }

    [Test]
    public void TheWavesGrowWithTheWindOfTheLastMinutesNotTheSwellAlone()
    {
        var crossing = new CrossingSea(1, AsLaidInPlay);
        crossing.At(new Vector3(2018f, 0f, 4577f), 2046.0);
        var swellAlone = new SeaWaves();
        swellAlone.Build(1, SeaWaves.WithFarSwell(default, 1, PaceSettings.Default.Weather(2046.0), PaceSettings.Default[Storms.SwellStrength]));
        TestContext.Out?.WriteLine($"the waves {crossing.sea.waves.SignificantHeight:0.00} m in the wind, {swellAlone.SignificantHeight:0.00} m from the swell alone");
        Assert.Greater(crossing.sea.waves.SignificantHeight, swellAlone.SignificantHeight + 0.6f);
    }

    [Test]
    public void BetweenKnotsTheSeaAndTheWindBlendWithNoStep()
    {
        var crossing = new CrossingSea(1, AsLaidInPlay);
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
