// The water's own drift with -sea-drift (B418, experiment #1130): in a swell and a wind sea, the surface's velocity at fixed places over whole periods averages half the waves' Stokes drift down the waves, and a speck carried by it drifts at the Stokes drift, as real water does; with it off the sea is as before, its mean backward; and many places asked at once give the bits one place at a time gives.
using NUnit.Framework;
using UnityEngine;

public class SeaDriftTests
{
    const int Seed = 1104;

    static SeaWaves Sea(float swell, float wind, bool drifts)
    {
        var waves = new SeaWaves { drifts = drifts };
        waves.Build(Seed, new SeaWeather { swellHeight = swell, swellLength = 60f, swellToward = new Vector2(1f, 0f), windStrength = wind, windToward = new Vector2(1f, 0f) });
        return waves;
    }

    static float Stokes(SeaWaves w)
    {
        float s = 0f;
        for (int i = 0; i < w.count; i++) s += w.waves[i].dir.x * w.waves[i].a * w.waves[i].a * w.waves[i].k * w.waves[i].omega;
        return s;
    }

    static float FixedMean(SeaWaves w)
    {
        double sum = 0;
        int n = 0;
        for (double t = 0; t < 300.0; t += 0.25)
        {
            w.Advance(t);
            for (int p = 0; p < 24; p++)
            {
                sum += w.Sample(new Vector2(p * 12.5f, p * 7.3f % 40f)).velocity.x;
                n++;
            }
        }
        return (float)(sum / n);
    }

    static float SpeckDrift(SeaWaves w)
    {
        const float dt = 0.1f, seconds = 300f;
        double sum = 0;
        for (int p = 0; p < 12; p++)
        {
            var at = new Vector2(p * 25f, p * 5.1f % 30f);
            float from = at.x;
            for (int s = 0; s < (int)(seconds / dt); s++)
            {
                w.Advance(s * dt);
                var v1 = w.Sample(at).velocity;
                w.Advance(s * dt + dt * 0.5);
                var v2 = w.Sample(at + new Vector2(v1.x, v1.z) * (dt * 0.5f)).velocity;
                at += new Vector2(v2.x, v2.z) * dt;
            }
            sum += at.x - from;
        }
        return (float)(sum / 12 / seconds);
    }

    [TestCase(1.5f, 0f)]
    [TestCase(1.5f, 2f)]
    [TestCase(3f, 0f)]
    public void AFixedPlaceSeesHalfTheStokesDriftDownTheWaves(float swell, float wind)
    {
        var w = Sea(swell, wind, true);
        float stokes = Stokes(w), mean = FixedMean(w);
        Assert.That(stokes, Is.GreaterThan(0.02f), "the sea has a drift to measure");
        Assert.That(mean, Is.InRange(0.4f * stokes, 0.6f * stokes), $"the mean at fixed places {mean:0.000} m/s against the Stokes drift {stokes:0.000}");
    }

    [TestCase(1.5f, 0f)]
    [TestCase(1.5f, 2f)]
    public void ASpeckDriftsAtTheStokesDrift(float swell, float wind)
    {
        var w = Sea(swell, wind, true);
        float stokes = Stokes(w), drift = SpeckDrift(w);
        Assert.That(drift, Is.InRange(0.8f * stokes, 1.25f * stokes), $"the speck {drift:0.000} m/s against the Stokes drift {stokes:0.000}");
    }

    [Test]
    public void WithItOffTheSeaIsAsBeforeItsMeanBackward()
    {
        var w = Sea(1.5f, 0f, false);
        Assert.That(FixedMean(w), Is.LessThan(-0.5f * Stokes(w)));
    }

    [Test]
    public void ManyPlacesAtOnceGiveWhatOneAtATimeGives()
    {
        var w = Sea(1.5f, 2f, true);
        var open = new OpenSea(w, 0.5f);
        const int n = 200;
        var places = new Vector3[n];
        var height = new float[n];
        var velocity = new Vector3[n];
        for (double t = 3.0; t < 60.0; t += 7.25)
        {
            w.Advance(t, 1234.5, -987.25);
            for (int i = 0; i < n; i++) places[i] = new Vector3(i * 1.7f - 150f, 0f, i * 0.9f % 37f);
            open.SampleMany(places, n, height, velocity);
            for (int i = 0; i < n; i++)
            {
                var (h, v) = w.Sample(new Vector2(places[i].x, places[i].z));
                Assert.AreEqual(h + 0.5f, height[i], "the height");
                Assert.AreEqual(v, velocity[i], "the velocity");
            }
        }
    }
}
