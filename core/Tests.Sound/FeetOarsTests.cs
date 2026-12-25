// The second recipes for feet, knocks, oars and the sail, mast, hull and gong behind -sound-2 (E1338, #1338 and #1340; the thunder's in Tests.Sky/ThunderSoundTests): steps and knocks as struck wood and crunching sand with their energy where real ones keep it, wading as separate sloshes, strokes a little different each time by the stroke's own count, and the switch leaving the old sounds as they were.
using System;
using NUnit.Framework;

public class FeetOarsTests
{
    [TearDown]
    public void Off() => NewSounds.On = false;

    static float Share(float[] x, float lowHz, float highHz)
    {
        var padded = new float[(x.Length + 4096) / 4096 * 4096 + 4096];
        Array.Copy(x, 0, padded, 2048, x.Length);
        return NewSoundsTests.Share(padded, lowHz, highHz);
    }

    static float[] Mixed(SoundRecipe[] takes)
    {
        var all = Array.ConvertAll(takes, r => r.Once());
        int n = 0;
        foreach (var a in all) n += a.Length;
        var mixed = new float[n];
        int at = 0;
        foreach (var a in all)
        {
            Array.Copy(a, 0, mixed, at, a.Length);
            at += a.Length;
        }
        return mixed;
    }

    internal static float[] Loudness(float[] x, int frame)
    {
        var db = new float[x.Length / frame];
        for (int f = 0; f < db.Length; f++)
        {
            double sum = 0.0;
            for (int i = 0; i < frame; i++) sum += x[f * frame + i] * (double)x[f * frame + i];
            db[f] = Noise.Db((float)Math.Sqrt(sum / frame));
        }
        return db;
    }

    static float AttackMs(float[] x)
    {
        int top = 0;
        for (int i = 0; i < x.Length; i++) if (Math.Abs(x[i]) > Math.Abs(x[top])) top = i;
        int start = 0;
        while (Math.Abs(x[start]) < 0.1f * Math.Abs(x[top])) start++;
        return (top - start) * 1000f / Noise.Rate;
    }

    [Test]
    public void TheSwitchOffKeepsTheOldSounds()
    {
        Assert.IsFalse(NewSounds.On);
        Assert.AreSame(DeedRecipes.Boards, DeedRecipes.BoardsPlayed);
        Assert.AreSame(DeedRecipes.Sand, DeedRecipes.SandPlayed);
        Assert.AreSame(AskedRecipes.All, AskedRecipes.Played);
        Assert.AreEqual(SeaRecipes.Hull.seconds, SeaRecipes.HullPlayed.seconds);
        Assert.AreEqual(1, DeedRecipes.StepTake(1));
        NewSounds.On = true;
        Assert.AreSame(DeedRecipes.Boards2, DeedRecipes.BoardsPlayed);
        Assert.AreEqual(AskedRecipes.All.Length, AskedRecipes.Played.Length);
    }

    [Test]
    public void EachNewSoundIsTheSameEachTimeAndSound()
    {
        var all = new System.Collections.Generic.List<SoundRecipe>();
        all.AddRange(DeedRecipes.Boards2);
        all.AddRange(DeedRecipes.Sand2);
        for (int d = 0; d < 3; d++) all.AddRange(DeedRecipes.Wade2(d));
        all.AddRange(DeedRecipes.Oar2);
        all.AddRange(AskedRecipes.Knocks2);
        all.AddRange(new[] { DeedRecipes.Knock2, DeedRecipes.Flap2, SeaRecipes.Hull2, SeaRecipes.Creak2, AskedRecipes.Gong2 });
        foreach (var r in all)
        {
            var a = r.Once();
            CollectionAssert.AreEqual(a, r.Once(), r.name);
            foreach (float v in a) Assert.IsFalse(float.IsNaN(v) || Math.Abs(v) > Noise.Top + 1e-4f, r.name);
        }
    }

    [Test]
    public void AStepOnADeckIsAKnockNotADrum()
    {
        var deck = Mixed(DeedRecipes.Boards2);
        Assert.Less(Share(deck, 20f, 100f), 0.15f);
        Assert.Greater(Share(deck, 300f, 3000f), 0.3f);
        Assert.Greater(Share(Mixed(DeedRecipes.Boards), 20f, 100f), 0.3f);
        foreach (var take in DeedRecipes.Boards2) Assert.Less(AttackMs(take.Once()), 10f);
    }

    [Test]
    public void AStepOnSandIsADullCrunchNotATick()
    {
        var sand = Mixed(DeedRecipes.Sand2);
        Assert.Greater(Share(sand, 100f, 1000f), 0.6f);
        Assert.Less(Share(sand, 3000f, 11025f), 0.05f);
        Assert.Greater(Share(Mixed(DeedRecipes.Sand), 3000f, 11025f), 0.1f);
    }

    [Test]
    public void WadingIsSeparateSloshesInTheMiddle()
    {
        for (int d = 0; d < 3; d++)
        {
            var slosh = Mixed(DeedRecipes.Wade2(d));
            Assert.Less(Share(slosh, 20f, 300f), 0.1f, "depth " + d);
            Assert.Greater(Share(slosh, 300f, 3000f), 0.6f, "depth " + d);
            var db = Loudness(DeedRecipes.Wade2(d)[0].Once(), Noise.Rate / 100);
            Assert.Less(db[db.Length - 5] - Max(db), -25f, "quiet before the next step, depth " + d);
        }
    }

    static float Max(float[] x)
    {
        float top = float.MinValue;
        foreach (float v in x) top = Math.Max(top, v);
        return top;
    }

    [Test]
    public void KnocksAreBroadAndShort()
    {
        foreach (var r in AskedRecipes.Knocks2)
        {
            var x = r.Once();
            if (r.name != "Pole: fend") Assert.Greater(Share(x, 1000f, 11025f), 0.04f, r.name);
            Assert.Less(AttackMs(x), 5f, r.name);
            var db = Loudness(x, Noise.Rate / 100);
            if (r.name != "Game: falling knock") Assert.Less(db[Math.Min(12, db.Length - 1)] - Max(db), -20f, r.name + ": 20 dB down within 0.12 s");
        }
        foreach (var name in new[] { "Door: planks", "Peg: knock", "Pole: strike", "Game: knock" })
        {
            var old = Array.Find(AskedRecipes.All, a => a.recipe.name == name).recipe.Once();
            Assert.Less(Share(old, 1000f, 11025f), 0.03f, name);
        }
    }

    [Test]
    public void EveryStrokeIsALittleDifferentByItsOwnCount()
    {
        var seen = new bool[DeedRecipes.Oar2.Length];
        for (int stroke = 0; stroke < 40; stroke++)
            for (int side = 0; side < 2; side++)
            {
                seen[DeedRecipes.OarTake(stroke, side)] = true;
                Assert.AreEqual(DeedRecipes.OarTake(stroke, side), DeedRecipes.OarTake(stroke, side));
                Assert.That(DeedRecipes.OarPitch(stroke, side), Is.InRange(0.93f, 1.07f));
            }
        CollectionAssert.DoesNotContain(seen, false);
        foreach (var take in DeedRecipes.Oar2) Assert.Less(AttackMs(take.Once()), 20f, take.name);
        var a = DeedRecipes.Oar2[0].Once();
        var b = DeedRecipes.Oar2[1].Once();
        Assert.Less(Correlation(Loudness(a, Noise.Rate / 50), Loudness(b, Noise.Rate / 50)), 0.9f);
    }

    internal static float Correlation(float[] a, float[] b)
    {
        int n = Math.Min(a.Length, b.Length);
        double ma = 0, mb = 0;
        for (int i = 0; i < n; i++) { ma += a[i]; mb += b[i]; }
        ma /= n;
        mb /= n;
        double ab = 0, aa = 0, bb = 0;
        for (int i = 0; i < n; i++)
        {
            ab += (a[i] - ma) * (b[i] - mb);
            aa += (a[i] - ma) * (a[i] - ma);
            bb += (b[i] - mb) * (b[i] - mb);
        }
        return (float)(ab / Math.Sqrt(aa * bb));
    }

    [Test]
    public void TheHullNoLongerLoopsWithinThirtySeconds() => Assert.GreaterOrEqual(SeaRecipes.Hull2.seconds / SeaRecipes.HullPitch(7f), 30f);
}
