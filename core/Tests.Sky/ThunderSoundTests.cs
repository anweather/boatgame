// The thunder behind -sound-2 (E1338, #1339): a roll that builds over a fraction of a second to seconds and comes in lumps, longer and duller the farther the strike, its body between 100 Hz and 1 kHz as real thunder's, one sound a strike picked by its distance and its moment; and the old rumble and crack as they were with the switch off.
using System;
using NUnit.Framework;

public class ThunderSoundTests
{
    const int Rate = 22050;

    [TearDown]
    public void Off() => NewSounds.On = false;

    [Test]
    public void TheSwitchPicksTheRollByDistanceAndMoment()
    {
        Assert.AreEqual(2, ThunderSound.Heard(1000f, 0.0).Length);
        Assert.AreEqual(ThunderSound.Rumble, ThunderSound.Heard(3000f, 0.0)[0].name);
        NewSounds.On = true;
        Assert.AreEqual(1, ThunderSound.Heard(1000f, 0.0).Length);
        StringAssert.StartsWith("Thunder: near", ThunderSound.Heard(1000f, 0.0)[0].name);
        StringAssert.StartsWith("Thunder: middle", ThunderSound.Heard(3000f, 0.0)[0].name);
        StringAssert.StartsWith("Thunder: far", ThunderSound.Heard(8000f, 0.0)[0].name);
        Assert.AreNotEqual(ThunderSound.Heard(1000f, 0.0)[0].name, ThunderSound.Heard(1000f, 0.3)[0].name);
        Assert.AreEqual(ThunderSound.Heard(1000f, 0.3)[0].name, ThunderSound.Heard(1000f, 0.3)[0].name);
        foreach (var roll in ThunderSound.Rolls)
        {
            var x = ThunderSound.Samples(roll);
            CollectionAssert.AreEqual(x, ThunderSound.Samples(roll), roll);
            foreach (float v in x) Assert.IsFalse(float.IsNaN(v) || Math.Abs(v) > 0.9001f, roll);
        }
    }

    [Test]
    public void ThunderBuildsAndRollsLongerAndDullerFarther()
    {
        float lastLong = 0f, lastBright = 1f;
        for (int band = 0; band < 3; band++)
        {
            var x = ThunderSound.RolledSamples(band, 0);
            var db = Loudness(x, Rate / 20);
            float top = Max(db);
            int on = Array.FindIndex(db, v => v > top - 30f), last = Array.FindLastIndex(db, v => v > top - 30f), peak = Array.FindIndex(db, v => v > top - 3f);
            float rise = (peak - on) * 0.05f, lasts = (last - on) * 0.05f;
            Assert.That(rise, Is.InRange(0.2f, 3f), "rise, band " + band);
            Assert.GreaterOrEqual(Lumps(db, top), 3, "lumps, band " + band);
            Assert.Greater(lasts, Math.Max(lastLong, 8f), "length, band " + band);
            Assert.Greater(Share(x, 100f, 1000f), 0.4f, "band " + band);
            float bright = Share(x, 1000f, Rate / 2f);
            Assert.Less(bright, lastBright, "duller farther, band " + band);
            lastLong = lasts;
            lastBright = bright;
        }
        Assert.Greater(Share(ThunderSound.RumbleSamples(), 20f, 100f), Share(ThunderSound.RolledSamples(2, 0), 20f, 100f) + 0.1f);
    }

    static float Share(float[] x, float lowHz, float highHz)
    {
        float kLow = 1f - (float)Math.Exp(-2.0 * Math.PI * lowHz / Rate), kHigh = 1f - (float)Math.Exp(-2.0 * Math.PI * highHz / Rate);
        float a = 0f, a2 = 0f, b = 0f, b2 = 0f;
        double inBand = 0.0, all = 0.0;
        foreach (float v in x)
        {
            a += (v - a) * kHigh;
            a2 += (a - a2) * kHigh;
            b += (v - b) * kLow;
            b2 += (b - b2) * kLow;
            float band = highHz >= Rate / 2f ? v - b2 : a2 - b2;
            inBand += band * (double)band;
            all += v * (double)v;
        }
        return (float)(inBand / all);
    }

    static float[] Loudness(float[] x, int frame)
    {
        var db = new float[x.Length / frame];
        for (int f = 0; f < db.Length; f++)
        {
            double sum = 0.0;
            for (int i = 0; i < frame; i++) sum += x[f * frame + i] * (double)x[f * frame + i];
            db[f] = 20f * (float)Math.Log10(Math.Max(Math.Sqrt(sum / frame), 1e-6));
        }
        return db;
    }

    static float Max(float[] x)
    {
        float top = float.MinValue;
        foreach (float v in x) top = Math.Max(top, v);
        return top;
    }

    static int Lumps(float[] db, float top)
    {
        var smooth = new float[db.Length];
        for (int i = 0; i < db.Length; i++)
        {
            float sum = 0f;
            int n = 0;
            for (int k = Math.Max(0, i - 2); k <= Math.Min(db.Length - 1, i + 2); k++, n++) sum += db[k];
            smooth[i] = sum / n;
        }
        int lumps = 0;
        float low = float.MaxValue;
        bool rising = true;
        for (int i = 1; i < smooth.Length; i++)
        {
            if (rising && smooth[i] < smooth[i - 1] && smooth[i - 1] > top - 25f && smooth[i - 1] - low > 3f)
            {
                lumps++;
                rising = false;
                low = smooth[i];
            }
            if (!rising && smooth[i] > low + 3f) rising = true;
            low = Math.Min(low, smooth[i]);
        }
        return lumps;
    }
}
