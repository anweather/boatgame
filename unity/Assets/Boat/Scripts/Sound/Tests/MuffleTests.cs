using NUnit.Framework;
using UnityEngine;

// Under water the world goes quiet (B104): the head under is about 12 dB down and muffled, a wave at the eyes of a swimmer at the surface never flicks it, it comes and goes quickly and without a click, untouched above water, and one's breath goes out on the clock.
public class MuffleTests
{
    const float Step = 1f / 60f;
    const int Rate = 48000;

    static float Db(float[] d, int from)
    {
        double sum = 0.0;
        for (int i = from; i < d.Length; i++) sum += d[i] * (double)d[i];
        return 10f * Mathf.Log10((float)(sum / (d.Length - from)));
    }

    static float[] Sine(float hz, int n)
    {
        var d = new float[n];
        for (int i = 0; i < n; i++) d[i] = 0.5f * Mathf.Sin(i * 2f * Mathf.PI * hz / Rate);
        return d;
    }

    static float DownBy(float hz)
    {
        var d = Sine(hz, Rate);
        float before = Db(d, Rate / 2);
        var dull = new Dulling();
        dull.Run(d, 0, 1, 256, 1f, Rate);
        dull.Run(d, 256, 1, d.Length - 256, 1f, Rate);
        return Db(d, Rate / 2) - before;
    }

    [Test]
    public void DeepIsUnderAndTheSurfaceIsNot()
    {
        var m = new Muffle();
        for (float t = 0f; t < 1f; t += Step) m.Step(0.6f, Step);
        Assert.IsTrue(m.Under);
        Assert.Greater(m.Amount, 0.99f);
        for (float t = 0f; t < 1f; t += Step) m.Step(0f, Step);
        Assert.IsFalse(m.Under);
        Assert.AreEqual(0f, m.Amount);
    }

    [Test]
    public void AWaveAtTheEyesNeverFlicksIt()
    {
        var m = new Muffle();
        for (float t = 0f; t < 30f; t += Step) m.Step(0.075f + 0.075f * Mathf.Sin(t * 2.1f), Step);
        Assert.AreEqual(0, m.Turns);
        Assert.AreEqual(0f, m.Amount);
        for (float t = 0f; t < 1f; t += Step) m.Step(0.5f, Step);
        for (float t = 0f; t < 30f; t += Step) m.Step(0.2f + 0.1f * Mathf.Sin(t * 2.1f), Step);
        Assert.AreEqual(1, m.Turns);
        Assert.Greater(m.Amount, 0.99f);
    }

    [Test]
    public void EyesFlickingAtTheSurfaceTurnItSeldom()
    {
        var m = new Muffle();
        int frame = 0;
        for (float t = 0f; t < 3f; t += Step) m.Step(frame++ % 2 == 0 ? 0.4f : 0f, Step);
        Assert.LessOrEqual(m.Turns, Mathf.CeilToInt(3f / Muffle.Hold) + 1);
    }

    [Test, Category("Smoke")]
    public void GoingUnderAndComingUpAreQuick()
    {
        var m = new Muffle();
        float t = 0f;
        for (; m.Amount < 0.9f && t < 5f; t += Step) m.Step(1f, Step);
        Assert.Less(t, 0.2f);
        for (float s = 0f; s < 2f; s += Step) m.Step(1f, Step);
        t = 0f;
        for (; m.Amount > 0.02f && t < 5f; t += Step) m.Step(0f, Step);
        Assert.Less(t, 0.5f);
    }

    [Test]
    public void UnderIsTwelveDecibelsDownAndMuffled()
    {
        Assert.AreEqual(-12f, 20f * Mathf.Log10(Muffle.Gain(1f)), 1e-3f);
        Assert.AreEqual(-12f, DownBy(60f), 1f);
        Assert.Less(DownBy(2000f), -35f);
        Assert.Less(DownBy(6000f), -50f);
    }

    [Test]
    public void AboveWaterTheSoundIsUntouched()
    {
        var d = Sine(440f, 4096);
        var kept = (float[])d.Clone();
        new Dulling().Run(d, 0, 1, d.Length, 0f, Rate);
        Assert.AreEqual(kept, d);
    }

    [Test]
    public void GoingUnderAndUpNeverClicks()
    {
        var d = Sine(100f, 1024 * 40);
        var dull = new Dulling();
        var m = new Muffle();
        for (int block = 0; block < 40; block++)
        {
            m.Step(block >= 5 && block < 20 ? 1f : 0f, 1024f / Rate);
            dull.Run(d, block * 1024, 1, 1024, m.Amount, Rate);
        }
        float most = 0f;
        for (int i = 1; i < d.Length; i++) most = Mathf.Max(most, Mathf.Abs(d[i] - d[i - 1]));
        Assert.Less(most, 0.5f * 2f * Mathf.PI * 100f / Rate * 1.5f);
    }

    [Test]
    public void BreathGoesOutOnTheClock()
    {
        for (int k = 0; k < 20; k++)
        {
            Assert.AreEqual(Muffle.BreathAfter(k), Muffle.BreathAfter(k));
            Assert.That(Muffle.BreathAfter(k), Is.InRange(2.5f, 4.5f));
        }
        Assert.Greater(Muffle.FirstBreath, 0.5f);
    }
}
