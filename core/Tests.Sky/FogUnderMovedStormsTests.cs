// Fog thins away under the afternoon storms of the moved day too: the fog's own look for storm and rain reads the storms at the sky's hour, as the weather does (#1581).
using NUnit.Framework;
using UnityEngine;

public class FogUnderMovedStormsTests
{
    const int Seed = 1;
    const float Moved = 9f, FullStorm = 0.6f, ThickFog = 0.3f;

    static (float storm, float fog) Seen(Vector2 at, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s)
    {
        double weather = pace.Weather(world);
        WeatherCells.Now(Seed, weather, pace, at, s, WeatherAhead.Near, hourShift);
        return (Storms.StormAt(at, s), Fog.At(Seed, at, weather, pace, hourShift).fog);
    }

    [Test]
    public void TheStormOffTheHotIslandAfterTheDayIsMovedOnHasNoFogUnderIt()
    {
        var (storm, fog) = Seen(new Vector2(-24408f, -41544f), 6041.0, PaceSettings.Default, Moved, new WeatherCells.Systems());
        TestContext.Out?.WriteLine($"storm {storm:0.00}, fog {fog:0.00}");
        Assert.That(storm, Is.GreaterThan(FullStorm), "the afternoon storm stands there");
        Assert.That(fog, Is.LessThan(ThickFog), "the fog thins away under it");
    }

    [Test]
    public void TheFogsOwnLookFindsTheStormTheWeatherHas()
    {
        var pace = PaceSettings.Default;
        var at = new Vector2(-24408f, -41544f);
        Fog.RainAtPlace(Seed, at, pace.Weather(6041.0), pace, new WeatherCells.Systems(), out float storm, out _, Moved);
        Assert.That(storm, Is.EqualTo(Seen(at, 6041.0, pace, Moved, new WeatherCells.Systems()).storm).Within(1e-4f));
    }

    [Test]
    public void TheSameBankAskedUnmovedAndMovedKeepsEachDaysOwnAnswer()
    {
        var pace = PaceSettings.Default;
        var at = new Vector2(-24408f, -41544f);
        var s = new WeatherCells.Systems();
        float before = Seen(at, 6041.0, pace, 0f, s).fog;
        Seen(at, 6041.0, pace, Moved, s);
        Assert.That(Seen(at, 6041.0, pace, 0f, s).fog, Is.EqualTo(before));
        Assert.That(Seen(at, 6041.0, pace, Moved, s).fog, Is.LessThan(ThickFog));
    }
}
