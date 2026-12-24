// The open sea made calmer, and asked less often: at half its height every wave is half as high at the same place and moment and at its whole height again it is the sea it was, to the bit; asked every second step and carried on between, a hull's corners read the sea within two millimetres of asking each step.
using NUnit.Framework;
using UnityEngine;

public class OpenSeaCalmedTests
{
    static OpenSea Sea(int every = 1)
    {
        var waves = new SeaWaves();
        var weather = new SeaWeather { windStrength = 2.5f, windToward = new Vector2(0.6f, 0.8f), swellHeight = 1.2f, swellLength = 90f, swellToward = new Vector2(-1f, 0f) };
        waves.Build(1, weather);
        waves.Advance(40.0);
        return new OpenSea(waves) { strength = weather.windStrength, every = every };
    }

    static Vector3[] Corners(float t)
    {
        var at = new Vector3[12];
        for (int i = 0; i < at.Length; i++) at[i] = new Vector3(100f + i % 4 + 2.5f * t, 0f, -60f + i / 4 * 1.5f + 1.2f * t);
        return at;
    }

    [Test]
    public void TheWholeSeaIsTheSeaItWasOnceTheCalmIsOver()
    {
        var (sea, was) = (Sea(), Sea());
        sea.waves.Calm(0.3f);
        sea.waves.Calm(0.05f);
        sea.waves.Calm(1f);
        foreach (var at in Corners(0f)) Assert.AreEqual(was.HeightAt(at), sea.HeightAt(at));
    }

    [Test]
    public void ACalmerSeaIsLowerEverywhereAndAlmostFlatAtNone()
    {
        var sea = Sea();
        float Highest()
        {
            float most = 0f;
            for (int i = 0; i < 400; i++) most = Mathf.Max(most, Mathf.Abs(sea.HeightAt(new Vector3(i * 3.7f, 0f, i * 1.9f))));
            return most;
        }
        float whole = Highest();
        sea.waves.Calm(0.5f);
        Assert.That(Highest(), Is.InRange(0.4f * whole, 0.6f * whole));
        sea.waves.Calm(0.04f);
        Assert.Less(Highest(), 0.05f * whole);
    }

    [Test]
    public void ASeaBuiltAnewIsNotCalmed()
    {
        var (sea, was) = (Sea(), Sea());
        sea.waves.Calm(0.2f);
        sea.waves.Build(1, new SeaWeather { windStrength = 3f, windToward = new Vector2(1f, 0f) });
        was.waves.Build(1, new SeaWeather { windStrength = 3f, windToward = new Vector2(1f, 0f) });
        sea.waves.Advance(40.0);
        was.waves.Advance(40.0);
        sea.waves.Calm(1f);
        foreach (var at in Corners(0f)) Assert.AreEqual(was.HeightAt(at), sea.HeightAt(at));
    }

    [Test]
    public void AskedEverySecondStepItIsTheSameSeaWithinTwoMillimetres()
    {
        OpenSea each = Sea(), seldom = Sea(2);
        const float step = 0.0125f;
        float[] a = new float[12], b = new float[12];
        Vector3[] u = new Vector3[12], v = new Vector3[12];
        float worst = 0f, worstFlow = 0f;
        for (int i = 0; i < 800; i++)
        {
            var at = Corners(i * step);
            foreach (var sea in new[] { each, seldom }) sea.waves.Advance(40.0 + i * step);
            each.SampleMany(at, 12, a, u);
            seldom.SampleMany(at, 12, b, v);
            for (int k = 0; k < 12; k++)
            {
                worst = Mathf.Max(worst, Mathf.Abs(a[k] - b[k]));
                worstFlow = Mathf.Max(worstFlow, (u[k] - v[k]).magnitude);
            }
        }
        Assert.Less(worst, 0.002f);
        Assert.Less(worstFlow, 0.03f);
        Assert.Greater(worst, 0f, "it was asked every step");
    }
}
