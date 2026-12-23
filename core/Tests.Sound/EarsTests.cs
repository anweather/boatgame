using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The mix behind -ears held by number: off, every level is what it was; on, each loop lands at the loudness its truth asks for whatever its clip, a still night lies far under a breeze and a breeze under a storm, the quietest voice gives way and the unheard never starts, a sleeping loop wakes in step, no loop comes round at a steady time, and nothing passes the ceiling.
[NonParallelizable]
public class EarsTests
{
    [TearDown]
    public void Off() => NewSounds.Ears = NewSounds.On = NewSounds.Recorded = false;

    static void On() => NewSounds.Ears = NewSounds.On = NewSounds.Recorded = true;

    static float[] Hiss(float seconds, float loud, uint seed = 5u)
    {
        var m = new Maker { state = seed };
        var made = new float[(int)(seconds * Noise.Rate)];
        for (int i = 0; i < made.Length; i++) made[i] = m.White() * loud;
        return made;
    }

    [Test]
    public void OffTheLevelsAreWhatTheyWere()
    {
        Assert.AreEqual(0.2f + Mathf.Pow(8f / 30f, 1.4f) * 0.95f, SeaRecipes.WindLoud(8f));
        Assert.AreEqual(Mathf.Clamp01(0.4f + 1.2f * 0.07f + 0.5f * 0.3f), SeaRecipes.WashLoud(1.2f, 0.5f, 1f));
        Assert.AreEqual(Mathf.Clamp01(3f / 9f) * 0.6f, SeaRecipes.HullLoud(3f));
        Assert.AreEqual(0.65f * 0.5f, SeaRecipes.RainLightLoud(0.5f));
        Assert.AreEqual(1f, SeaRecipes.GustShare(1.3f));
        Assert.AreEqual(1f, Truly.Share("Steps"));
        Assert.AreEqual(1f, NewSounds.Unlifted);
        Assert.AreEqual(Mathf.Pow(10f, -HumRoom.SofterDb / 20f), HumRoom.Share(1f));
    }

    [Test]
    public void ALoopLandsWhereItsTruthPutsItWhoeverMadeTheClip()
    {
        On();
        foreach (float made in new[] { 0.05f, 0.2f, 0.6f })
        {
            var clip = Hiss(4f, made);
            Truly.Heard("a clip", clip);
            float volume = Truly.Volume("a clip", 60f);
            var heard = Array.ConvertAll(clip, x => x * volume * SoftCeiling.Lift * 0.7f);
            Assert.AreEqual(Truly.Lufs(60f), Loudness.Of(heard, Noise.Rate), 0.2f);
        }
    }

    [Test]
    public void ANightIsQuietABreezeIsNotAndAStormIsAStorm()
    {
        float night = Truly.Lufs(Truly.Wind(1f)), breeze = Truly.Lufs(Truly.Wind(8f)), storm = Truly.Lufs(Truly.Wind(28f));
        Assert.Greater(breeze - night, 15f);
        Assert.Greater(storm - breeze, 12f);
        Assert.Greater(Truly.Hull(3f), Truly.Wind(8f), "how fast she goes is heard over a breeze");
        for (float air = 1f; air < 30f; air += 1f) Assert.GreaterOrEqual(Truly.Wind(air + 1f), Truly.Wind(air));
        for (float waves = 0.1f; waves < 6f; waves += 0.1f) Assert.GreaterOrEqual(Truly.Surf(waves + 0.1f), Truly.Surf(waves));
    }

    [Test]
    public void SmallWavesBreakOneByOneAndABigSwellRoars()
    {
        float Swing(float waves) => Truly.OneByOne(1f, waves) / Truly.OneByOne(0f, waves);
        Assert.Greater(Swing(0.4f), 3f);
        Assert.AreEqual(1f, Swing(3f), 1e-4f);
        double sum = 0.0;
        for (int i = 0; i < 1000; i++) sum += Math.Pow(Truly.OneByOne(SurfHeard.Crash(i / 1000f - 0.3f), 0f), 2.0) / 1000.0;
        Assert.AreEqual(1.0, sum, 0.25, "as loud in all as a steady roar");
    }

    [Test]
    public void AThumpInALoopIsTakenDownToItsFellows()
    {
        var clip = Hiss(20f, 0.05f);
        for (int i = 9 * Noise.Rate; i < 9 * Noise.Rate + Noise.Rate / 5; i++) clip[i] *= 6f;
        var even = Truly.Evened(clip, 0.35f);
        float Loud(float[] x, int second) => Noise.Rms(x.AsSpan(second * Noise.Rate, Noise.Rate / 5).ToArray());
        Assert.Greater(Loud(clip, 9) / Loud(clip, 3), 5f);
        Assert.Less(Loud(even, 9) / Loud(even, 3), 2f);
    }

    [Test]
    public void NothingIsTurnedDownForAVoice()
    {
        On();
        Assert.AreEqual(1f, HumRoom.Share(1f));
    }

    [Test]
    public void ALinesVoicesFitInTheirClip()
    {
        On();
        var sung = SungLines.Of(new SungLine { line = 0, how = SungAs.TheFire });
        Assert.LessOrEqual(sung.Max(Mathf.Abs), 1f);
        Assert.AreEqual(Truly.SungLufs, Loudness.Of(sung, Noise.Rate), 1f);
    }

    [Test]
    public void TheUnheardNeverStartsAndTheQuietestGivesWay()
    {
        Assert.IsFalse(WhichPlays.Starts(Noise.Amplitude(-70f)));
        Assert.IsTrue(WhichPlays.Starts(Noise.Amplitude(-60f)));
        var playing = Enumerable.Range(0, 40).Select(i => new Playing { loud = 0.1f + 0.01f * i, gone = 0f, lasts = 2f, matters = WhichPlays.Usual }).ToArray();
        playing[17].loud = 0.02f;
        Assert.AreEqual(17, WhichPlays.GivesWay(playing, 40, 0.05f));
        Assert.AreEqual(-1, WhichPlays.GivesWay(playing, 40, 0.01f), "never one louder than what asks");
        playing[30].gone = 1.95f;
        Assert.AreEqual(30, WhichPlays.GivesWay(playing, 40, 0.05f), "one all but over goes before one just begun");
    }

    [Test]
    public void WhatOneDoesGivesWayLastAndAnEchoFirst()
    {
        int Of(string group) => WhichPlays.Matters(group);
        Assert.Greater(Of("Steps"), Of("Thunder"));
        Assert.Greater(Of("Thunder"), Of("Living: talk"));
        Assert.Greater(Of("Living: talk"), Of("Birds"));
        Assert.Greater(Of("Birds"), WhichPlays.Echoes);
        Assert.AreEqual(7, WhichPlays.Matters("Trade", 7), "who asks by name says how much it matters");
        var playing = Enumerable.Range(0, 40).Select(i => new Playing { loud = 0.3f, gone = 0f, lasts = 2f, matters = Of("Steps") }).ToArray();
        Assert.AreEqual(-1, WhichPlays.GivesWay(playing, 40, 0.9f, Of("Thunder")), "nothing that only warns cuts what one is doing");
        playing[4].matters = Of("Birds");
        Assert.AreEqual(4, WhichPlays.GivesWay(playing, 40, 0.05f, Of("Steps")), "a loud bird goes before a quiet step is lost");
    }

    [Test]
    public void ASleepingLoopWakesInStep()
    {
        var sleep = new LoopAsleep();
        const int rate = 22050, length = 22050 * 7;
        double at = 1000.0;
        const float pitch = 1.1f, dt = 1f / 60f;
        for (int i = 0; i < 6000; i++)
        {
            at = (at + pitch * (double)dt * rate) % length;
            bool turned = sleep.Step(i < 300 ? 0.5f : i < 5000 ? 0f : 0.4f, pitch, dt, rate, length, (int)at);
            if (i == 5000) Assert.IsTrue(turned);
            if (i > 1000 && i < 5000) Assert.IsTrue(sleep.Asleep);
            if (sleep.Asleep || i == 5000) Assert.AreEqual(at, sleep.At, 40.0);
        }
        Assert.IsFalse(sleep.Asleep);
    }

    [Test]
    public void ALoopNeverComesRoundAtASteadyTime()
    {
        var run = new NeverTwice(3, 47.0);
        var all = new List<HeardStretch> { run.Now };
        while (all[^1].Ends < 1200.0) all.Add(run.After());
        for (int i = 1; i < all.Count; i++)
        {
            Assert.AreEqual(all[i - 1].Ends - NeverTwice.Over, all[i].at, 1e-6);
            double d = Math.Abs(all[i].from - all[i - 1].from) % 47.0;
            Assert.Greater(Math.Min(d, 47.0 - d), 2.0, "a stretch begins well away from the last");
        }
        var returns = new List<int>();
        for (double t = 130.0; t < 1200.0; t += 1.0)
            for (double back = 5.0; back < 120.0; back += 0.5)
                if (Math.Abs(Place(all, t) - Place(all, t - back)) < 0.25) returns.Add((int)(back * 2.0));
        int steadiest = returns.GroupBy(r => r).Max(g => g.Count());
        Assert.Less(steadiest / 1070.0, 0.12, "how much of twenty minutes comes back after one same time");
    }

    static double Place(List<HeardStretch> all, double t)
    {
        var s = all.Last(x => x.at <= t);
        return (s.from + t - s.at) % 47.0;
    }

    [Test]
    public void AnEndlessRunIsAsLoudAsItsClipAndTheSameEveryTime()
    {
        var clip = Hiss(20f, 0.3f);
        float[] Run()
        {
            var run = new EndlessRun(EndlessRun.Packed(clip), Noise.Rate, 9);
            var all = new List<float>();
            var block = new float[4096];
            for (int i = 0; i < 300; i++)
            {
                run.Read(block);
                all.AddRange(block);
            }
            return all.ToArray();
        }
        float[] a = Run(), b = Run();
        CollectionAssert.AreEqual(a, b);
        Assert.AreEqual(Loudness.Of(clip, Noise.Rate), Loudness.Of(a, Noise.Rate), 0.3f);
        for (int s = 0; s + Noise.Rate < a.Length; s += Noise.Rate) Assert.AreEqual(Noise.Rms(clip), Noise.Rms(a.AsSpan(s, Noise.Rate).ToArray()), 0.02f, "no dip where two stretches meet");
    }

    [Test]
    public void NothingPassesTheCeilingAndUnderItOnlyTheLiftIsHeard()
    {
        var quiet = new SoftCeiling(48000, 2);
        var data = new float[9600];
        for (int i = 0; i < data.Length; i++) data[i] = 0.1f * Mathf.Sin(i * 0.05f);
        var was = (float[])data.Clone();
        quiet.Run(data, 4800);
        int late = (int)(SoftCeiling.LookAhead * 48000) * 2;
        for (int i = late; i < data.Length; i++) Assert.AreEqual(was[i - late] * SoftCeiling.Lift, data[i], 1e-5f);

        var loud = new SoftCeiling(48000, 1);
        var m = new Maker { state = 77u };
        float before = 1f;
        for (int block = 0; block < 60; block++)
        {
            var part = new float[1024];
            for (int i = 0; i < part.Length; i++) part[i] = m.White() * (block % 7 == 3 ? 1.5f : 0.05f);
            loud.Run(part, part.Length);
            Assert.LessOrEqual(part.Max(Mathf.Abs), SoftCeiling.Top + 1e-6f);
            Assert.LessOrEqual(loud.Gain, 1f);
            before = Math.Min(before, loud.Gain);
        }
        Assert.Less(before, 0.3f);
    }

    [Test]
    public void EveningTakesHalfOfASwellAndLeavesTheLoudness()
    {
        var clip = Hiss(30f, 0.2f);
        for (int i = 0; i < clip.Length; i++) clip[i] *= Mathf.Pow(10f, 0.3f * Mathf.Sin(i * 2f * Mathf.PI / (Noise.Rate * 10f)));
        var even = Truly.Evened(clip, 0.5f);
        float Range(float[] x) => Loudness.Of(x.AsSpan(2 * Noise.Rate, Noise.Rate).ToArray(), Noise.Rate) - Loudness.Of(x.AsSpan(7 * Noise.Rate, Noise.Rate).ToArray(), Noise.Rate);
        Assert.AreEqual(Range(clip) * 0.5f, Range(even), 1f);
    }
}
