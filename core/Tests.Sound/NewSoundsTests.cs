// The new recipes behind -sound-2 (E1335, #1335 to #1337; E1338): water with a middle (its energy between 300 Hz and 3 kHz, where real water's gurgle and splash sit, made of noise with no ringing tones standing over it), the weather's loops never heard to repeat within 30 s at the highest pitch the game plays them, a gale that swings in loudness as real gales do (its own puffs, and the game's gusts heard loud), each as loud as the recipe it stands beside, and the switch off by default.
using System;
using NUnit.Framework;
using UnityEngine;

public class NewSoundsTests
{
    [TearDown]
    public void Off() => NewSounds.On = false;

    static readonly SoundRecipe[] Old = { SeaRecipes.Wind, SeaRecipes.Sea, SeaRecipes.Rain, WorldRecipes.Surf, WorldRecipes.Falls, WorldRecipes.Stream };
    static readonly SoundRecipe[] New = { SeaRecipes.Wind2, SeaRecipes.Sea2, SeaRecipes.Rain2, WorldRecipes.Surf2, WorldRecipes.Falls2, WorldRecipes.Stream2 };

    [Test]
    public void TheSwitchIsOffByDefaultAndPicksTheRecipes()
    {
        Assert.IsFalse(NewSounds.On);
        Assert.AreEqual(SeaRecipes.Wind.seconds, SeaRecipes.WindPlayed.seconds);
        Assert.AreEqual(1f, SeaRecipes.GustShare(1.4f));
        Assert.AreEqual(Vector3.one, SeaRecipes.GustHeardAt(Vector3.one, Vector2.right));
        NewSounds.On = true;
        Assert.AreEqual(SeaRecipes.Wind2.seconds, SeaRecipes.WindPlayed.seconds);
        Assert.AreEqual(WorldRecipes.Surf2.seconds, WorldRecipes.SurfPlayed.seconds);
        Assert.AreNotEqual(Vector3.one, SeaRecipes.GustHeardAt(Vector3.one, Vector2.right));
    }

    [Test]
    public void EachNewLoopIsTheSameEachTimeAndAsLoudAsTheOld()
    {
        for (int i = 0; i < New.Length; i++)
        {
            var a = New[i].Looped();
            CollectionAssert.AreEqual(a, New[i].Looped(), New[i].name);
            foreach (float v in a) Assert.IsFalse(float.IsNaN(v) || Math.Abs(v) > Noise.Top, New[i].name);
            float shared = i == 2 ? SeaRecipes.OldRainRms / SeaRecipes.HeavyRms : 1f;
            Assert.AreEqual(Noise.Db(Noise.Rms(Old[i].Looped())), Noise.Db(Noise.Rms(a) * shared), 2f, New[i].name);
        }
    }

    [Test]
    public void NoLoopRepeatsWithinThirtySecondsAtItsHighestPitch()
    {
        NewSounds.On = true;
        Assert.GreaterOrEqual(SeaRecipes.Wind2.seconds / SeaRecipes.WindPitch(20f * 1.4f), 30f);
        Assert.GreaterOrEqual(SeaRecipes.Sea2.seconds / SeaRecipes.WashPitch(1f), 30f);
        Assert.GreaterOrEqual(WorldRecipes.Surf2.seconds / SurfHeard.Pitch(10f), 30f);
        foreach (var r in new[] { SeaRecipes.Rain2, WorldRecipes.Falls2, WorldRecipes.Stream2, WorldRecipes.Fire2 }) Assert.GreaterOrEqual(r.seconds, 30f, r.name);
    }

    [Test]
    public void WaterHasAMiddle()
    {
        foreach (var (r, least, most) in new[] { (SeaRecipes.Sea2, 0.3f, 0.7f), (WorldRecipes.Surf2, 0.3f, 0.7f), (WorldRecipes.Stream2, 0.7f, 0.95f), (WorldRecipes.Falls2, 0.3f, 0.6f) })
        {
            float middle = Share(r.Looped(), 300f, 3000f);
            Assert.That(middle, Is.InRange(least, most), r.name);
        }
        Assert.Less(Share(SeaRecipes.Sea.Looped(), 300f, 3000f), 0.1f);
        Assert.Less(Share(WorldRecipes.Stream.Looped(), 300f, 3000f), 0.15f);
    }

    public const float RealSeaPeaks = 0.022f;

    [Test]
    public void TheWaterIsNoiseNotRingingTones()
    {
        foreach (var r in new[] { SeaRecipes.Sea2, WorldRecipes.Surf2, WorldRecipes.Falls2, WorldRecipes.Stream2 })
            Assert.Less(MidPeaks(r.Looped()), RealSeaPeaks, r.name);
        Assert.Less(WorldRecipes.StreamRingsAtMost / (Mathf.PI * 500f) * Mathf.Log(10f), 0.02f);
        Assert.Less(5f / (Mathf.PI * 280f) * Mathf.Log(10f), 0.02f);
    }

    internal static float MidPeaks(float[] x)
    {
        const int n = 1024, around = 12;
        double standing = 0.0, all = 0.0;
        var re = new double[n];
        var im = new double[n];
        var p = new double[n / 2];
        var near = new double[2 * around + 1];
        int low = (int)(300.0 * n / Noise.Rate), high = (int)(3000.0 * n / Noise.Rate);
        for (int at = 0; at + n <= x.Length; at += n / 2)
        {
            for (int i = 0; i < n; i++)
            {
                re[i] = x[at + i] * (0.5 - 0.5 * Math.Cos(2.0 * Math.PI * i / n));
                im[i] = 0.0;
            }
            Fft(re, im);
            for (int k = 0; k < n / 2; k++) p[k] = re[k] * re[k] + im[k] * im[k];
            for (int k = low; k < high; k++)
            {
                int count = 0;
                for (int j = Math.Max(0, k - around); j <= Math.Min(n / 2 - 1, k + around); j++) near[count++] = p[j];
                Array.Sort(near, 0, count);
                all += p[k];
                if (p[k] > 10.0 * near[count / 2]) standing += p[k];
            }
        }
        return (float)(standing / all);
    }

    [Test]
    public void TheRainIsDarkerThanItWas() => Assert.Less(Share(SeaRecipes.Rain2.Looped(), 6000f, 11025f), Share(SeaRecipes.Rain.Looped(), 6000f, 11025f) * 0.5f);

    [Test]
    public void AGaleSwingsAsRealGalesDo()
    {
        NewSounds.On = true;
        var clip = SeaRecipes.Wind2.Looped();
        int frame = Noise.Rate / 10, frames = clip.Length / frame;
        var db = new float[frames];
        for (int f = 0; f < frames; f++)
        {
            double sum = 0.0;
            for (int i = 0; i < frame; i++) sum += clip[f * frame + i] * (double)clip[f * frame + i];
            db[f] = Noise.Db((float)Math.Sqrt(sum / frame));
        }
        Array.Sort(db);
        Assert.That(db[frames * 9 / 10] - db[frames / 10], Is.InRange(6f, 11f));
        Assert.GreaterOrEqual(Noise.Db(SeaRecipes.WindLoud(20f * 1.4f) / SeaRecipes.WindLoud(20f * 0.71f)), 4.5f);
    }

    internal static float Share(float[] x, float lowHz, float highHz)
    {
        const int n = 4096;
        double inBand = 0.0, all = 0.0;
        var re = new double[n];
        var im = new double[n];
        for (int at = 0; at + n <= x.Length; at += n)
        {
            for (int i = 0; i < n; i++)
            {
                re[i] = x[at + i] * (0.5 - 0.5 * Math.Cos(2.0 * Math.PI * i / n));
                im[i] = 0.0;
            }
            Fft(re, im);
            for (int k = 1; k < n / 2; k++)
            {
                double p = re[k] * re[k] + im[k] * im[k], hz = k * (double)Noise.Rate / n;
                all += p;
                if (hz >= lowHz && hz < highHz) inBand += p;
            }
        }
        return (float)(inBand / all);
    }

    static void Fft(double[] re, double[] im)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i < j)
            {
                (re[i], re[j]) = (re[j], re[i]);
                (im[i], im[j]) = (im[j], im[i]);
            }
        }
        for (int len = 2; len <= n; len <<= 1)
        {
            double a = -2.0 * Math.PI / len;
            for (int i = 0; i < n; i += len)
                for (int k = 0; k < len / 2; k++)
                {
                    double c = Math.Cos(a * k), s = Math.Sin(a * k);
                    double xr = re[i + k + len / 2] * c - im[i + k + len / 2] * s, xi = re[i + k + len / 2] * s + im[i + k + len / 2] * c;
                    re[i + k + len / 2] = re[i + k] - xr;
                    im[i + k + len / 2] = im[i + k] - xi;
                    re[i + k] += xr;
                    im[i + k] += xi;
                }
        }
    }
}
