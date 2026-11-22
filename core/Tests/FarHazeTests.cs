// The far haze on every bearing (F02, FarHaze, Air.hlsl's FarHaze): the ring filled once from the sky's own sums gives, between its bearings, the sky's own colour just over the horizon within 2 of 255 a channel, at 16 bearings and 8 hours in fair, grey and storm-edge weather; its mean is the scene's fog colour; and under the water every bearing is the water's colour.
using System;
using NUnit.Framework;
using UnityEngine;

public class FarHazeTests
{
    static readonly float[] Hours = { 0f, 5.5f, 6.3f, 10f, 12f, 16f, 17.9f, 20f };
    const float Latitude = 15f, CloudBase = 1100f, EyeHeight = 2f, JustOver = 0.001f;

    static Vector3 SunAt(float hour)
    {
        float turn = (hour - 12f) * 15f * Mathf.Deg2Rad, lat = Latitude * Mathf.Deg2Rad;
        float up = Mathf.Cos(turn) * Mathf.Cos(lat);
        var east = new Vector3(-Mathf.Sin(turn), 0f, 0f);
        var south = new Vector3(0f, 0f, -Mathf.Cos(turn) * Mathf.Sin(lat));
        return (east + south + new Vector3(0f, up, 0f)).normalized;
    }

    static FarHaze.Sky SkyAt(float hour, string weather)
    {
        var sun = SunAt(hour);
        float day = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.1f, 0.1f, sun.y));
        float night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.04f, -0.2f, sun.y));
        var light = Vector3.Lerp(new Vector3(0.02f, 0.025f, 0.035f), new Vector3(1f, 0.98f, 0.95f), day);
        var horizon = Vector3.Lerp(new Vector3(0.01f, 0.012f, 0.02f), new Vector3(0.7f, 0.8f, 0.9f), day);
        return new FarHaze.Sky
        {
            sun = sun,
            sunColor = light,
            exposure = 14f,
            eyeKm = EyeHeight * 0.001f,
            nightGlow = new Vector3(0.010f, 0.014f, 0.026f) * night,
            night = night,
            horizon = horizon,
            grey = horizon * 0.6f,
            gloom = weather == "grey" ? 0.6f : 0f,
            wet = weather == "grey" ? 0.3f : 0f,
        };
    }

    static Func<Vector2, float> DeckIn(string weather) => weather switch
    {
        "grey" => _ => 0.8f,
        "storm" => xz =>
        {
            float bearing = Mathf.Atan2(xz.y, xz.x) * Mathf.Rad2Deg;
            float off = Mathf.Abs(Mathf.DeltaAngle(bearing, 90f));
            float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(60f, 20f, off));
            return edge * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(6000f, 12000f, xz.magnitude));
        },
        _ => _ => 0f,
    };

    static FarHaze Filled(FarHaze.Sky s, string weather)
    {
        var haze = new FarHaze();
        var shape = WorldShapes.Of(2000f);
        haze.Lit(s.sun, s.eyeKm);
        haze.Decked(i => FarHaze.Along(FarHaze.Way(i), Vector2.zero, EyeHeight, CloudBase, shape, DeckIn(weather)));
        haze.Fill(s);
        return haze;
    }

    static int Byte(float linear) => Mathf.RoundToInt(255f * Mathf.LinearToGammaSpace(Mathf.Clamp01(linear)));

    [TestCase("fair")]
    [TestCase("grey")]
    [TestCase("storm")]
    public void TheRingIsTheSkyJustOverTheHorizon(string weather)
    {
        var shape = WorldShapes.Of(2000f);
        int worst = 0;
        string where = "";
        foreach (float hour in Hours)
        {
            var s = SkyAt(hour, weather);
            var haze = Filled(s, weather);
            for (int b = 0; b < 16; b++)
            {
                float a = (b * 22.5f + 180f / FarHaze.Ways) * Mathf.Deg2Rad;
                var level = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var over = new Vector3(level.x, JustOver, level.z).normalized;
                var deck = FarHaze.Along(level, Vector2.zero, EyeHeight, CloudBase, shape, DeckIn(weather));
                var sky = FarHaze.Seen(Atmosphere.Sky(over, s.sun, s.eyeKm, FarHaze.AirSteps), level, s, deck);
                var ring = haze.At(level);
                int off = Mathf.Max(Mathf.Max(Mathf.Abs(Byte(ring.x) - Byte(sky.x)), Mathf.Abs(Byte(ring.y) - Byte(sky.y))), Mathf.Abs(Byte(ring.z) - Byte(sky.z)));
                if (off > worst)
                {
                    worst = off;
                    where = $"{hour} h, {b * 22.5f:0.0} degrees: ring {Byte(ring.x)},{Byte(ring.y)},{Byte(ring.z)} sky {Byte(sky.x)},{Byte(sky.y)},{Byte(sky.z)}";
                }
            }
        }
        TestContext.Out?.WriteLine($"{weather}: the worst {worst} of 255 ({where})");
        Assert.That(worst, Is.LessThanOrEqualTo(2), where);
    }

    [Test]
    public void TheMeanIsTheRingsMean()
    {
        var haze = Filled(SkyAt(17.9f, "fair"), "fair");
        Vector3 sum = Vector3.zero;
        for (int i = 0; i < FarHaze.Ways; i++) sum += haze.At(FarHaze.Way(i));
        var mean = haze.Mean;
        Assert.That((sum / FarHaze.Ways - mean).magnitude, Is.LessThan(1e-5f));
    }

    [Test]
    public void ABearingBetweenTwoWaysFollowsASmoothCurveThroughFour()
    {
        var haze = Filled(SkyAt(17.9f, "fair"), "fair");
        for (int i = 0; i < FarHaze.Ways; i++)
        {
            Vector3 Ring(int k) { var c = haze.ring[(k + FarHaze.Ways) % FarHaze.Ways]; return new Vector3(c.x, c.y, c.z); }
            Assert.That((haze.At(FarHaze.Way(i)) - Ring(i)).magnitude, Is.LessThan(1e-5f), $"way {i}");
            float mid = (i + 0.5f) * 2f * Mathf.PI / FarHaze.Ways;
            var m = haze.At(new Vector3(Mathf.Cos(mid), 0.3f, Mathf.Sin(mid)));
            var curve = (Ring(i) * 9f + Ring(i + 1) * 9f - Ring(i - 1) - Ring(i + 2)) / 16f;
            Assert.That((m - curve).magnitude, Is.LessThan(1e-4f), $"way {i}");
        }
    }

    [Test]
    public void UnderTheWaterEveryBearingIsTheWater()
    {
        var haze = new FarHaze();
        var water = new Vector3(0.02f, 0.1f, 0.12f);
        haze.Fill(water);
        for (int b = 0; b < 16; b++)
        {
            float a = b * 22.5f * Mathf.Deg2Rad;
            Assert.That((haze.At(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a))) - water).magnitude, Is.LessThan(1e-6f));
        }
    }
}
