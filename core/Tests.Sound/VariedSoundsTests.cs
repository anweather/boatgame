// The third round of recipes behind -sound-2 (E1348): a stream of plain noise beside the babble, the surf's hiss running up the sand after each crash and drawing back, light rain that is not the heavy rain played quieter, knocks and sand steps that differ from play to play by their own count, birds' cries that rasp and honk and drum, and the wind's lows a listener would hear.
using System;
using NUnit.Framework;
using UnityEngine;

public class VariedSoundsTests
{
    [TearDown]
    public void Off() => NewSounds.On = false;

    static float Crest(float[] x)
    {
        float peak = 0f;
        foreach (float v in x) peak = Math.Max(peak, Math.Abs(v));
        return Noise.Db(peak) - Noise.Db(Noise.Rms(x));
    }

    [Test]
    public void ThePlainStreamIsNoiseWithAMiddleAndNoRingingTones()
    {
        var a = WorldRecipes.StreamPlain.Looped();
        CollectionAssert.AreEqual(a, WorldRecipes.StreamPlain.Looped());
        Assert.GreaterOrEqual(WorldRecipes.StreamPlain.seconds, 30f);
        Assert.That(NewSoundsTests.Share(a, 300f, 3000f), Is.InRange(0.55f, 0.9f));
        Assert.Less(NewSoundsTests.MidPeaks(a), NewSoundsTests.RealSeaPeaks);
        Assert.AreEqual(Noise.Db(Noise.Rms(WorldRecipes.Stream2.Looped())), Noise.Db(Noise.Rms(a)), 1f);
    }

    [Test]
    public void TheSurfsHissRunsUpAfterTheCrashFadesAndDrawsBack()
    {
        Assert.AreEqual(0f, SurfHeard.RunLoud(0.1f, NewSounds.On));
        NewSounds.On = true;
        Assert.AreEqual(0f, SurfHeard.Run(-0.02f));
        float most = 0f, mostAt = 0f;
        for (float b = -0.3f; b < 0.7f; b += 0.005f)
            if (SurfHeard.Run(b) > most)
            {
                most = SurfHeard.Run(b);
                mostAt = b;
            }
        Assert.That(mostAt, Is.InRange(0.02f, 0.1f));
        Assert.Less(SurfHeard.Run(0.3f), most * 0.5f);
        Assert.Greater(SurfHeard.Run(0.3f), most * 0.1f);
        Assert.Less(SurfHeard.Run(SurfHeard.DrawAt), 0.05f);
        Assert.Greater(SurfHeard.RunLoud(SurfHeard.DrawAt, NewSounds.On), SurfHeard.RunLoud(SurfHeard.RunGone - 0.05f, NewSounds.On));
        Assert.Less(SurfHeard.RunPitch(SurfHeard.DrawAt), SurfHeard.RunPitch(0.1f));
        var run = WorldRecipes.SurfRun.Looped();
        Assert.Greater(NewSoundsTests.Share(run, 1000f, 11025f), 0.5f);
        Assert.Less(NewSoundsTests.MidPeaks(run), NewSoundsTests.RealSeaPeaks);
    }

    [Test]
    public void LightRainIsSparserAndBrighterNotTheHeavyPlayedQuieter()
    {
        NewSounds.On = true;
        Assert.AreEqual(0f, SeaRecipes.HeavyShare(SeaRecipes.HeavyFrom));
        Assert.AreEqual(1f, SeaRecipes.HeavyShare(SeaRecipes.HeavyBy));
        Assert.AreEqual(0f, SeaRecipes.RainHeavyLoud(0.2f));
        Assert.AreEqual(0f, SeaRecipes.RainLightLoud(1f));
        Assert.AreEqual(0.2f * 0.65f * SeaRecipes.OldRainRms, SeaRecipes.RainLightLoud(0.2f) * SeaRecipes.LightRms, 1e-4f);
        var light = SeaRecipes.RainLight2.Looped();
        var heavy = SeaRecipes.Rain2.Looped();
        Assert.Greater(Crest(light), Crest(heavy) + 3f);
        Assert.Greater(Crest(light), 18f);
        Assert.Greater(NewSoundsTests.Share(light, 3000f, 11025f), NewSoundsTests.Share(heavy, 3000f, 11025f));
        Assert.Greater(NewSoundsTests.Share(heavy, 100f, 1000f), NewSoundsTests.Share(light, 100f, 1000f));
        NewSounds.On = false;
        Assert.AreEqual(SeaRecipes.RainLoud(0.6f), SeaRecipes.RainLightLoud(0.6f));
        Assert.AreEqual(0f, SeaRecipes.RainHeavyLoud(1f));
    }

    [Test]
    public void AKnockIsOneOfFourTakesByItsOwnCountEachOnceInFour()
    {
        Assert.IsNull(AskedRecipes.TakesOf("Door: planks"));
        NewSounds.On = true;
        Assert.IsNull(AskedRecipes.TakesOf("Bell: rung"));
        foreach (var takes in AskedRecipes.KnockTakes)
        {
            string name = takes[0].name;
            Assert.AreSame(takes, AskedRecipes.TakesOf(name));
            var seen = new bool[AskedRecipes.Knocks];
            for (int count = 0; count < 40; count++)
            {
                seen[AskedRecipes.TakeOf(name, count)] = true;
                Assert.AreEqual(AskedRecipes.TakeOf(name, count), AskedRecipes.TakeOf(name, count));
                Assert.That(AskedRecipes.PitchOf(name, count), Is.InRange(0.92f, 1.08f));
                Assert.That(AskedRecipes.LoudOf(name, count), Is.InRange(0.7f, 1f));
            }
            CollectionAssert.DoesNotContain(seen, false, name);
            for (int count = 1; count < 40; count++)
                if (count % AskedRecipes.Knocks != 0) Assert.AreNotEqual(AskedRecipes.TakeOf(name, count - 1), AskedRecipes.TakeOf(name, count), name + " twice in a row");
            CollectionAssert.AreNotEqual(takes[0].Once(), takes[1].Once(), name);
        }
    }

    [Test]
    public void TheSandsThreeStepsDiffer()
    {
        var takes = Array.ConvertAll(DeedRecipes.Sand2, r => FeetOarsTests.Loudness(r.Once(), Noise.Rate / 100));
        float least = 1f;
        for (int i = 0; i < takes.Length; i++)
            for (int j = i + 1; j < takes.Length; j++) least = Math.Min(least, 1f - FeetOarsTests.Correlation(takes[i], takes[j]));
        Assert.Greater(least, 0.05f);
    }

    [Test]
    public void TheCriesAreTheSameEachTimeAndEndInSilence()
    {
        NewSounds.On = true;
        foreach (var r in WorldRecipes.CriesPlayed)
        {
            var a = r.Once();
            CollectionAssert.AreEqual(a, r.Once(), r.name);
            foreach (float v in a) Assert.IsFalse(float.IsNaN(v) || Math.Abs(v) > Noise.Top + 1e-4f, r.name);
            var db = FeetOarsTests.Loudness(a, Noise.Rate / 100);
            float top = float.MinValue;
            foreach (float d in db) top = Math.Max(top, d);
            Assert.Less(db[db.Length - 1] - top, -20f, r.name + " ends without a click");
        }
        Assert.Greater(NewSoundsTests.Share(WorldRecipes.Tern2.Once(), 1000f, 4000f), 0.6f);
        NewSounds.On = false;
        Assert.AreEqual(WorldRecipes.Tern.seconds, WorldRecipes.CriesPlayed[0].seconds);
    }

    [Test]
    public void TheWindHoldsTheLowsAListenerHears() => Assert.Greater(NewSoundsTests.Share(SeaRecipes.Wind2.Looped(), 20f, 100f), 0.2f);
}
