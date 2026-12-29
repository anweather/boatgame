using NUnit.Framework;
using UnityEngine;

// The clear evening (ClearEvening, #1814): off unless asked for; which evening is which kind is the weather's word alone, dry clear air blue, damp air, fog, or the veils of a front close by violet; high thin cloud alone leaves it blue, with no step between; whole a little after the sun is gone, and gone into the night with the afterglow, never in a jump.
public class ClearEveningTests
{
    static float Up(float degrees) => Mathf.Sin(degrees * Mathf.Deg2Rad);

    static WeatherCells.Local Air(float damp = 0.3f, float cirrus = 0f, float high = 0f, float overcast = 0f) => new() { humidity = damp, cirrus = cirrus, high = high, overcast = overcast };

    [Test]
    public void OffUnlessAskedForAndHeldByItsNumber()
    {
        Assert.That(ClearEvening.On, Is.False);
        Assert.That(ClearEvening.Shown(Air(), 0f, false, 1f), Is.Zero);
        Assert.That(ClearEvening.HeldAt(new[] { "Boat.exe" }), Is.EqualTo(ClearEvening.ByTheWeather));
        Assert.That(ClearEvening.HeldAt(new[] { ClearEvening.Flag }), Is.EqualTo(ClearEvening.ByTheWeather));
        Assert.That(ClearEvening.HeldAt(new[] { ClearEvening.Flag, "-seed" }), Is.EqualTo(ClearEvening.ByTheWeather));
        Assert.That(ClearEvening.HeldAt(new[] { ClearEvening.Flag, "0.5" }), Is.EqualTo(0.5f));
        Assert.That(ClearEvening.Shown(Air(damp: 1f), 1f, true, 0.5f), Is.EqualTo(0.5f));
    }

    [Test]
    public void DryClearAirIsBlueAndDampAirAVeilAFrontOrFogIsViolet()
    {
        Assert.That(ClearEvening.Of(Air(), 0f), Is.EqualTo(1f));
        Assert.That(ClearEvening.Of(Air(cirrus: 1f), 0f), Is.EqualTo(1f), "high cloud a day before the front takes the colour in a blue sky");
        Assert.That(ClearEvening.Of(Air(damp: 0.7f), 0f), Is.Zero);
        Assert.That(ClearEvening.Of(Air(high: 0.7f), 0f), Is.Zero);
        Assert.That(ClearEvening.Of(Air(overcast: 0.7f), 0f), Is.Zero);
        Assert.That(ClearEvening.Of(Air(), 0.5f), Is.Zero);
        Assert.That(ClearEvening.Of(Air(damp: 0.59f), 0f), Is.InRange(0.4f, 0.6f), "an evening half way between");
    }

    [Test]
    public void NoStepAsTheAirGrowsDamp()
    {
        for (float damp = 0f; damp < 1f; damp += 0.01f) Assert.That(Mathf.Abs(ClearEvening.Of(Air(damp), 0f) - ClearEvening.Of(Air(damp + 0.01f), 0f)), Is.LessThan(0.09f));
    }

    [Test]
    public void ItComesAsTheDiscGoesAndIsWholeWithinADegreeAndGoneByNight()
    {
        Assert.That(Afterglow.Share(1f, Up(1.61f), 1f), Is.Zero);
        Assert.That(Afterglow.Share(1f, Up(-0.7f), 1f), Is.EqualTo(1f).Within(1e-4f));
        Assert.That(Afterglow.Share(1f, Up(-10.01f), 1f), Is.Zero);
        for (float up = 3f; up > -12f; up -= 0.05f) Assert.That(Mathf.Abs(Afterglow.Share(1f, Up(up), 1f) - Afterglow.Share(1f, Up(up - 0.05f), 1f)), Is.LessThan(0.05f), $"{up} degrees");
    }

    [Test]
    public void TheAfterglowItselfIsAsItWas()
    {
        for (float up = 3f; up > -12f; up -= 0.5f) Assert.That(Afterglow.Shown(1f, Up(up), 1f, 0f), Is.EqualTo(Afterglow.Shown(1f, Up(up), 1f)));
        Assert.That(Afterglow.Shown(1f, Up(-2f), 1f).w, Is.Zero);
    }

    [Test]
    public void TheSeaKeepsItsDuskButInAClearEvening()
    {
        Assert.That((Vector3)ClearEvening.Sea(0f, 1f), Is.EqualTo(Vector3.one * ClearEvening.SeaMirrorsLow));
        Assert.That((Vector3)ClearEvening.Sea(1f, 0f), Is.EqualTo(Vector3.one * ClearEvening.SeaMirrorsLow));
        Assert.That(ClearEvening.Sea(1f, 1f).z, Is.GreaterThan(ClearEvening.Sea(1f, 1f).x * 1.5f));
    }
}
