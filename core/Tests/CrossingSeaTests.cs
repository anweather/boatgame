// The crossing's wind and sea in the core are play's (T28): at seed 1, the points and hours tools/crossing-sea.mjs laid the village canoe at in play (the village, a quarter over, the middle, three quarters over, off the forest landing, the clock put on as a 45-minute leg passes them), the wind level and the waves' height as play read them there.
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
}
