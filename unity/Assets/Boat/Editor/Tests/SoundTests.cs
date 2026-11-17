using NUnit.Framework;
using UnityEngine;

// The sound's arithmetic (B05): a sound made from numbers is the same every time from its seed (D2), the meter's decibels, the fall-off with distance, and the weather ducking while someone near speaks.
public class SoundTests
{
    static float Hiss(ref Maker m)
    {
        m.a += (m.White() - m.a) * 0.3f;
        return m.a;
    }

    [Test]
    public void TheSameSeedMakesTheSameSound()
    {
        var a = Noise.Make(4000, 7u, Hiss);
        var b = Noise.Make(4000, 7u, Hiss);
        var c = Noise.Make(4000, 8u, Hiss);
        Assert.AreEqual(a, b);
        Assert.AreNotEqual(a, c);
    }

    [Test]
    public void ASoundIsMadeToItsTop()
    {
        var a = Noise.Make(4000, 7u, Hiss);
        float peak = 0f;
        foreach (float v in a) peak = Mathf.Max(peak, Mathf.Abs(v));
        Assert.AreEqual(Noise.Top, peak, 1e-4f);
    }

    [Test]
    public void ASineIsThreeDecibelsUnderItsPeak()
    {
        var d = new float[Noise.Rate];
        for (int i = 0; i < d.Length; i++) d[i] = 0.5f * Mathf.Sin(i * 2f * Mathf.PI * 441f / Noise.Rate);
        Assert.AreEqual(Noise.Db(0.5f) - 3.01f, Noise.Db(Noise.Rms(d)), 0.05f);
        Assert.AreEqual(-20f, Noise.Db(Noise.Amplitude(-20f)), 1e-3f);
    }

    [Test]
    public void ASoundFallsOffWithDistanceAndIsGoneAtItsFarthest()
    {
        Assert.AreEqual(1f, Voices.Fall(2f, 100f, 1f));
        Assert.AreEqual(1f, Voices.Fall(2f, 100f, 2f));
        Assert.AreEqual(0.5f, Voices.Fall(2f, 100f, 4f), 1e-4f);
        Assert.AreEqual(0f, Voices.Fall(2f, 100f, 100f));
        float before = 2f;
        for (float d = 1f; d < 100f; d += 0.5f)
        {
            float g = Voices.Fall(2f, 100f, d);
            Assert.LessOrEqual(g, before);
            before = g;
        }
        Assert.AreEqual(1f, Voices.Fall(2f, 0f, 500f), "the player's own sound does not fall off");
    }

    [Test]
    public void TheWeatherDucksWhileSomeoneNearSpeaksAndComesBack()
    {
        float was = Voices.Weather;
        try
        {
            Voices.Weather = 1f;
            for (int i = 0; i < 60; i++) Voices.Duck(true, 0.02f);
            Assert.AreEqual(Noise.Amplitude(-Voices.DuckDb), Voices.Weather, 1e-4f);
            for (int i = 0; i < 60; i++) Voices.Duck(false, 0.02f);
            Assert.AreEqual(1f, Voices.Weather, 1e-4f);
        }
        finally
        {
            Voices.Weather = was;
        }
    }
}
