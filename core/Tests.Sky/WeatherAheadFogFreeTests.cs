// The weather ahead asked in play without the fog (B504): a boat's pennant away from the eye, the keeper's watch for rogues at a far crew mate, its sea, the start's wind and the run's rows read the wind, the storm and the sea, never the fog, so asked so after a leap to a far place and time they plan no fog bank on the frame's own thread, and read what the whole weather ahead gives.
using NUnit.Framework;
using UnityEngine;

public class WeatherAheadFogFreeTests
{
    const int Seed = 5042;
    static readonly Vector2 Storm = new(12160f, 21115f);
    const double Arrived = 111500.0;

    [Test]
    public void TheWindAndTheStormAheadPlanNoFogBank()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        int before = Fog.PlansFoundOnThisThread;
        var bare = WeatherAhead.At(Seed, Storm, Arrived, pace, 0f, Sky.DefaultLatitude, s, false);
        Assert.That(Fog.PlansFoundOnThisThread, Is.EqualTo(before), "no fog bank planned on the asking thread");
        var whole = WeatherAhead.At(Seed, Storm, Arrived, pace, 0f, Sky.DefaultLatitude, s);
        Assert.That(Fog.PlansFoundOnThisThread, Is.GreaterThan(before), "the whole weather ahead plans the banks round a place never seen");
        Assert.That(bare.wind, Is.EqualTo(whole.wind));
        Assert.That(bare.own, Is.EqualTo(whole.own));
        Assert.That(bare.storm, Is.EqualTo(whole.storm));
        Assert.That(bare.strength, Is.EqualTo(whole.strength));
        Assert.That(bare.seaStrength, Is.EqualTo(whole.seaStrength));
        Assert.That(bare.still, Is.EqualTo(whole.still));
        Assert.That(bare.calm, Is.EqualTo(whole.calm));
        Assert.That(bare.fog, Is.EqualTo(0f));
    }

    [Test]
    public void TheSeaAheadPlansNoFogBank()
    {
        var pace = PaceSettings.Default;
        var place = Storm + new Vector2(30000f, -24000f);
        int before = Fog.PlansFoundOnThisThread;
        SeaOfWeatherAhead.Sea(Seed, place, Arrived + 7200.0, pace, new SeaWaves(), new float[SeaWaves.BankSize], new float[SeaWaves.BankSize], new WeatherCells.Systems());
        Assert.That(Fog.PlansFoundOnThisThread, Is.EqualTo(before), "the sea's ten lags planned no fog bank");
    }
}
