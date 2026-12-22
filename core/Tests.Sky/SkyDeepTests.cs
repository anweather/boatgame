using NUnit.Framework;
using UnityEngine;

// The clear sky deepened upward (#1519): on by default, off with -sky-flat, the line's pale band kept, the top darker and richer, gone once the sun is down.
public class SkyDeepTests
{
    static readonly Vector3 Sun = new Vector3(0.5f, 0.866f, 0f).normalized;

    static Vector3 Up(float degrees, float around = 180f)
    {
        float e = degrees * Mathf.Deg2Rad, a = around * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(e) * Mathf.Cos(a), Mathf.Sin(e), Mathf.Cos(e) * Mathf.Sin(a)).normalized;
    }

    static Vector3 HorizonMean(Vector3 sun)
    {
        var sum = Vector3.zero;
        for (int i = 0; i < 8; i++) sum += Atmosphere.Sky(new Vector3(Mathf.Cos(i * Mathf.PI / 4f), 0.035f, Mathf.Sin(i * Mathf.PI / 4f)).normalized, sun);
        return sum / 8f;
    }

    static float Saturation(Vector3 c) => 1f - Mathf.Min(c.x, Mathf.Min(c.y, c.z)) / Mathf.Max(c.x, Mathf.Max(c.y, c.z));

    [Test]
    public void OnUnlessFlatAskedFor()
    {
        Assert.That(SkyDeep.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(SkyDeep.Strength(new[] { "Boat.exe", "-sky-flat" }), Is.EqualTo(0f));
        Assert.That(SkyDeep.Strength(new[] { "Boat.exe", "-sky-flat", "-sky-deep", "0.6" }), Is.EqualTo(0f));
        Assert.That(SkyDeep.Strength(new[] { "Boat.exe", "-sky-deep" }), Is.EqualTo(1f));
        Assert.That(SkyDeep.Strength(new[] { "Boat.exe", "-sky-deep", "0.6" }), Is.EqualTo(0.6f));
        var c = Atmosphere.Sky(Up(60f), Sun);
        Assert.That(SkyDeep.Deepened(c, HorizonMean(Sun), SkyDeep.Powers(0f, Sun.y)), Is.EqualTo(c));
    }

    [Test]
    public void TheLineKeptTheTopDeeperAndRicher()
    {
        var horizon = HorizonMean(Sun);
        var powers = SkyDeep.Powers(1f, Sun.y);
        var line = Atmosphere.Sky(Up(2f), Sun);
        var lineDeep = SkyDeep.Deepened(line, horizon, powers);
        Assert.That((lineDeep - line).magnitude, Is.LessThan(0.02f * line.magnitude));
        var top = Atmosphere.Sky(Up(70f), Sun);
        var topDeep = SkyDeep.Deepened(top, horizon, powers);
        Assert.That(topDeep.z, Is.LessThan(top.z * 0.8f));
        Assert.That(Saturation(topDeep), Is.GreaterThan(Saturation(top)));
        float before = 0f;
        foreach (float up in new[] { 70f, 45f, 25f, 10f })
        {
            float b = SkyDeep.Deepened(Atmosphere.Sky(Up(up), Sun), horizon, powers).z;
            Assert.That(b, Is.GreaterThan(before), $"{up} degrees up");
            before = b;
        }
    }

    [Test]
    public void GoneOnceTheSunIsDown()
    {
        Assert.That(SkyDeep.Powers(1f, -0.2f), Is.EqualTo(Vector2.zero));
        Assert.That(SkyDeep.Powers(1f, 0.5f).x, Is.EqualTo(SkyDeep.Darkening));
    }
}
