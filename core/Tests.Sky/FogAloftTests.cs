using NUnit.Framework;
using UnityEngine;

// The sky low over the line in a fog (FogAloft, -fog-drifts): nothing without the look or without a fog; in a thin fog the sky is hidden at the line and its own again some 20 degrees up, in a thicker one it closes higher; the pale sun is never quite put out; what a hidden island takes is the sky's own blue by day and the deck's grey under a lid; under the water it is let go of.
public class FogAloftTests
{
    static readonly Vector3 Noon = new Vector3(0f, 0.93f, -0.37f).normalized;

    static Vector3 Line()
    {
        var sum = Vector3.zero;
        for (int i = 0; i < 8; i++) sum += Atmosphere.Sky(new Vector3(Mathf.Cos(i * Mathf.PI / 4f), 0.035f, Mathf.Sin(i * Mathf.PI / 4f)).normalized, Noon);
        return sum / 8f;
    }

    static float Added(float look) => Air.Beyond(WeatherHereNow.FogTold / Fog.DrawnSee(look, WeatherHereNow.FogTold / Air.Clear, 40f), Air.Clear);

    static Vector4 At(float drifts, float look, float lid = 0f)
    {
        var line = Line();
        return FogAloft.Of(drifts, Added(look), line, FogAloft.Over(Noon, line, SkyDeep.Powers(1f, Noon.y)), lid);
    }

    [Test]
    public void NothingWithoutTheLookOrWithoutAFog()
    {
        Assert.That(At(0f, 0.4f), Is.EqualTo(Vector4.zero));
        Assert.That(At(1f, 0f), Is.EqualTo(Vector4.zero));
        Assert.That(At(1f, 0.1f), Is.EqualTo(Vector4.zero), "a haze no thicker than the clear air");
        Assert.That(default(Air).Aloft, Is.EqualTo(Vector4.zero));
    }

    [Test]
    public void AThinFogHidesTheLowSkyAndIsGoneTwentyDegreesUp()
    {
        float thin = At(1f, 0.2f).x, thick = At(1f, 0.4f).x;
        Assert.That(FogAloft.SkyLeft(thin, 0.02f), Is.LessThan(0.05f));
        Assert.That(FogAloft.SkyLeft(thin, Mathf.Sin(20f * Mathf.Deg2Rad)), Is.GreaterThan(0.85f));
        Assert.That(FogAloft.SkyLeft(thick, Mathf.Sin(20f * Mathf.Deg2Rad)), Is.LessThan(0.3f));
        for (float look = 0.16f; look < 1f; look += 0.04f) Assert.That(At(1f, look + 0.04f).x, Is.GreaterThanOrEqualTo(At(1f, look).x));
        Assert.That(FogAloft.SkyLeft(At(1f, 1f).x, 0.05f), Is.EqualTo(FogAloft.Least));
    }

    [Test]
    public void WhatIsHiddenTakesTheSkysBlueByDayAndGreyUnderALid()
    {
        var open = At(1f, 0.2f);
        Assert.That(open.w / open.y, Is.GreaterThan(1.2f), "bluer than the line");
        Assert.That(open.y, Is.LessThan(1f));
        var shut = At(1f, 0.2f, 1f);
        Assert.That(new Vector3(shut.y, shut.z, shut.w), Is.EqualTo(Vector3.one));
    }

    [Test]
    public void UnderTheWaterItIsLetGoOf()
    {
        var air = Air.Of(Air.Clear, 0f, 0f, 0.3f, Added(0.4f), 0.4f, 0f, 0f, Color.white).Lying(At(1f, 0.4f));
        Assert.That(air.Aloft.x, Is.GreaterThan(0f));
        Assert.That(air.Under(new Color(0f, 0.2f, 0.4f), 0.1f).Aloft, Is.EqualTo(Vector4.zero));
    }

    [Test]
    public void TheShaderHasTheSameNumbers()
    {
        string air = TextOf("Air/Shaders/Air.hlsl");
        Assert.That(air, Does.Contain($"AloftColoured = {FogAloft.Up.ToString(System.Globalization.CultureInfo.InvariantCulture)}, AloftLeast = {FogAloft.Least.ToString(System.Globalization.CultureInfo.InvariantCulture)}"));
    }

    static string TextOf(string file)
    {
        for (var d = new System.IO.DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = System.IO.Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", file);
            if (System.IO.File.Exists(at)) return System.IO.File.ReadAllText(at);
        }
        throw new System.IO.FileNotFoundException(file);
    }
}
