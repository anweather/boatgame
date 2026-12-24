// The third note by plain sums and by the wave itself (brief 351): two tones beat as fast as they are apart, slower as one comes nearer, and stand still when the note is in; somebody who knows nothing but how fast it beats finds it within one breath or two; a child takes any place of its chord, others only the free one; a net grows light for whoever comes in at the pull; sitting beside is an answer too, and one breath ends.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ThirdNoteTests
{
    static float[] Both(float ratio, float note, float seconds)
    {
        var data = new float[(int)(seconds * Noise.Rate)];
        ThirdNote.Sung(data, ratio, 0.1f);
        ThirdNote.Sung(data, note, 0.1f);
        return data;
    }

    static float[] Swell(float[] data, float hz, float seconds = 0f)
    {
        const int Block = 441;
        var all = new float[data.Length / Block];
        int wide = (int)(Noise.Rate * (seconds > 0f ? seconds : 4f / hz));
        for (int k = 0; k < all.Length; k++)
        {
            double c = 0, s = 0;
            int from = Math.Max(0, Math.Min(data.Length - wide, k * Block - wide / 2));
            for (int i = from; i < from + wide; i++)
            {
                double a = 2 * Math.PI * hz * i / Noise.Rate;
                c += data[i] * Math.Cos(a);
                s += data[i] * Math.Sin(a);
            }
            all[k] = (float)(2 * Math.Sqrt(c * c + s * s) / wide);
        }
        return all;
    }

    static float BeatHeard(float ratio, float note, float seconds)
    {
        var swell = Swell(Both(ratio, note, seconds), note * ReefSpeaks.Ground);
        float mean = swell.Average();
        int ups = 0;
        for (int i = 1; i < swell.Length; i++) if (swell[i - 1] < mean && swell[i] >= mean) ups++;
        return swell.Max() - swell.Min() < 0.2f * mean ? 0f : ups / seconds;
    }

    [TestCase(1.5f, 6f)]
    [TestCase(2.5f, 5f)]
    [TestCase(2.5f, 3f)]
    [TestCase(3f, 1.5f)]
    [TestCase(1f, 2f)]
    public void TheWaveBeatsAsFastAsTheTwoAreApart(float note, float hz)
    {
        float heard = BeatHeard(note + hz / ReefSpeaks.Ground, note, 6f);
        Assert.AreEqual(hz, heard, 0.35f);
    }

    [Test]
    public void ItStandsStillWhenTheNoteIsIn()
    {
        for (int f = 0; f < ReefSpeaks.Families; f++) Assert.AreEqual(0f, BeatHeard(ReefSpeaks.Chord(f, 2), ReefSpeaks.Chord(f, 2), 2f), $"family {f}");
    }

    [Test]
    public void TheWholeChordIsSmoothAndAWrongNoteRubs()
    {
        float Rub(float third)
        {
            var data = new float[3 * Noise.Rate];
            foreach (float r in new[] { ReefSpeaks.Chord(3, 0), ReefSpeaks.Chord(3, 1), third }) ThirdNote.Sung(data, r, 0.1f);
            float at = ReefSpeaks.Chord(3, 0) * 5f * ReefSpeaks.Ground;
            var swell = Swell(data, at, 6f / ReefSpeaks.Ground);
            return (swell.Max() - swell.Min()) / (swell.Average() + 1e-6f);
        }
        Assert.Less(Rub(2.5f), 0.12f);
        Assert.Greater(Rub(2.5f + 1.5f / ReefSpeaks.Ground), 0.6f);
    }

    [Test]
    public void EveryPlaceOfEveryChordCanBeLookedAt()
    {
        for (int f = 0; f < ReefSpeaks.Families; f++)
            for (int n = 0; n < 3; n++)
            {
                float r = ReefSpeaks.Chord(f, n), look = ThirdNote.LookFor(r);
                Assert.That(look, Is.InRange(-41f, 41f), $"{r}");
                Assert.AreEqual(r, ThirdNote.OfLook(look), 1e-3f);
            }
        Assert.Greater(ThirdNote.OfLook(20f), ThirdNote.OfLook(-20f));
    }

    [Test]
    public void NearTheNoteTheThroatIsDrawnInAndNeverPastIt()
    {
        float was = 99f;
        for (float hz = 4f; hz >= 0f; hz -= 0.05f)
        {
            float r = ThirdNote.Drawn(2.5f + hz / ReefSpeaks.Ground, 2.5f), off = (r - 2.5f) * ReefSpeaks.Ground;
            Assert.LessOrEqual(off, was + 1e-4f);
            Assert.GreaterOrEqual(off, -1e-4f);
            Assert.LessOrEqual(off, hz + 1e-4f);
            was = off;
        }
        Assert.AreEqual(0f, was);
        Assert.AreEqual(2.5f, ThirdNote.Drawn(2.5f + 0.9f / ReefSpeaks.Ground, 2.5f));
        Assert.AreEqual(2.6f, ThirdNote.Drawn(2.6f, 2.5f));
    }

    public static float Finds(int family, float from, float shakes, int seed, float dt, float most)
    {
        var left = new ThirdNoteLeft();
        left.Begins(family, 2, false);
        float look = from, ratio = ThirdNote.OfLook(from), breath = 1f, time = 0f, turn = 0f, way = seed % 2 == 0 ? 1f : -1f, next = 0f, was = 99f;
        bool humming = true;
        while (time < most)
        {
            time += dt;
            if (humming && breath < 0.1f) humming = false;
            else if (!humming && breath > 0.9f) humming = true;
            breath = ThirdNote.Breath(breath, humming, dt);
            float tremble = shakes * (Mathf.Sin(time * 7.3f + seed) + 0.6f * Mathf.Sin(time * 11.9f + seed * 2f));
            ratio = ThirdNote.Slides(ratio, left.Answers(ThirdNote.OfLook(look + tremble)), dt);
            if (left.Step(dt, ratio, humming ? ThirdNote.BreathLoud(breath) : 0f, 1.3f, 0f)) return time;
            if (time >= next && humming)
            {
                float beat = left.gives > 0.05f ? left.beat : 99f;
                next = time + (beat > 90f ? 0.25f : Mathf.Clamp(1f / Mathf.Max(beat, 0.5f), 0.25f, 0.8f));
                if (beat < 90f && beat > was + 0.15f) way = -way;
                turn = beat > 90f ? 3f : beat < 0.7f ? 0f : Mathf.Clamp(beat * 0.14f, 0.1f, 2f);
                was = beat;
            }
            float before = look;
            look = Mathf.Clamp(look + way * turn * dt * 2.5f, -41f, 41f);
            if (look == before && Mathf.Abs(look) >= 41f) way = -way;
        }
        return most;
    }

    [Test]
    public void OneWhoOnlyHearsHowFastItBeatsFindsIt()
    {
        var took = new List<float>();
        for (int seed = 0; seed < 12; seed++) took.Add(Finds(3, -30f + seed * 5.5f, 0.06f, seed, 1f / 60f, 90f));
        TestContext.Progress.WriteLine("found after " + string.Join(" ", took.Select(t => t.ToString("0"))) + " s");
        Assert.Less(took.OrderBy(t => t).ElementAt(6), 25f);
        Assert.Less(took.Max(), 75f);
    }

    [Test]
    public void TheChildTakesAnyPlaceAndOthersOnlyTheFreeOne()
    {
        for (int n = 0; n < 3; n++) Assert.AreEqual(n, ThirdNote.Sought(0, 2, true, ReefSpeaks.Chord(0, n) * 1.01f));
        bool Fills(bool any, float ratio)
        {
            var left = new ThirdNoteLeft();
            left.Begins(0, 2, any);
            for (int i = 0; i < 180; i++) left.Step(1f / 60f, left.Answers(ratio), 1f, 1.5f, 0f);
            return left.filled;
        }
        Assert.IsTrue(Fills(true, 1f) && Fills(true, 1.5f) && Fills(true, 2.5f));
        Assert.IsTrue(Fills(false, 2.5f));
        Assert.IsFalse(Fills(false, 1f) || Fills(false, 1.5f) || Fills(false, 2.4f));
    }

    [Test]
    public void ANoteOnlyBrushedPastIsNotIn()
    {
        var left = new ThirdNoteLeft();
        left.Begins(0, 2, true);
        for (float look = -40f; look < 40f; look += 0.35f) Assert.IsFalse(left.Step(1f / 60f, left.Answers(ThirdNote.OfLook(look)), 1f, 1.5f, 0f));
    }

    [Test]
    public void NobodyFarOffIsAnswered()
    {
        Assert.IsTrue(ThirdNote.Heard(1f, 2f) && ThirdNote.Heard(1f, 8f));
        Assert.IsFalse(ThirdNote.Heard(1f, 20f) || ThirdNote.Heard(0.1f, 2f));
    }

    [Test]
    public void SittingBesideIsAnAnswerAndHummingOrSwimmingPastIsNot()
    {
        ThirdNoteLeft After(float seconds, float loud, float metres, float pace)
        {
            var left = new ThirdNoteLeft();
            left.Begins(3, 2, false);
            for (float t = 0f; t < seconds; t += 0.05f) left.Step(0.05f, 1.1f, loud, metres, pace);
            return left;
        }
        Assert.IsTrue(After(14f, 0f, 1.5f, 0.1f).kept);
        Assert.IsFalse(After(14f, 0f, 1.5f, 0.1f).filled);
        Assert.IsFalse(After(8f, 0f, 1.5f, 0.1f).kept || After(30f, 0f, 5f, 0f).kept || After(30f, 0f, 1.5f, 1.2f).kept || After(30f, 1f, 1.5f, 0f).kept);
    }

    [Test]
    public void TheNetIsLightForWhoeverComesInAtThePull()
    {
        Assert.AreEqual(1f, ThirdNote.PullsWith(ThirdNote.PullAt, 0f), 1e-4f);
        Assert.Less(ThirdNote.PullsWith(ThirdNote.PullAt, 300f), 0.35f);
        Assert.AreEqual(0f, ThirdNote.PullsWith(ThirdNote.PullAt + 0.5f, 0f), 1e-4f);
        int Pulls(float light)
        {
            float net = 0f;
            for (int k = 1; k < 400; k++) if ((net = ThirdNote.Risen(net, light)) >= ThirdNote.NetDeep) return k;
            return 400;
        }
        Assert.That(Pulls(1f), Is.InRange(4, 8));
        Assert.Greater(Pulls(0f), 60);
    }

    [Test]
    public void OneBreathEndsAndComesBack()
    {
        float left = 1f, t = 0f;
        for (; left > 0f; t += 0.05f) left = ThirdNote.Breath(left, true, 0.05f);
        Assert.AreEqual(ThirdNote.OneBreath, t, 0.2f);
        Assert.AreEqual(0f, ThirdNote.BreathLoud(left));
        for (t = 0f; left < 1f; t += 0.05f) left = ThirdNote.Breath(left, false, 0.05f);
        Assert.AreEqual(ThirdNote.BreathBack, t, 0.2f);
    }

    [Test]
    public void TheShimmerSlowsWithTheBeatAndNeverFlickers()
    {
        for (float b = 0f; b < 30f; b += 0.5f)
        {
            Assert.Less(ThirdNote.Shimmer(b), ThirdNote.Shimmer(b + 0.5f) + 1e-6f);
            Assert.Less(ThirdNote.Shimmer(b), 3f);
        }
        Assert.AreEqual(0f, ThirdNote.Shimmer(0f));
    }

    [Test]
    public void TheTownHasRoomForOneAndMostWhereANoteIsLacking()
    {
        float third = ReefSpeaks.Chord(ReefSpeaks.Lacking, 2);
        Assert.AreEqual(1f, ThirdNote.InTown(third, ReefSpeaks.GapFrom + 2f), 1e-3f);
        Assert.AreEqual(0f, ThirdNote.InTown(1f, ReefSpeaks.GapFrom + 2f), 1e-3f);
        Assert.AreEqual(1f, ThirdNote.InTown(1f, 20f), 1e-3f);
        Assert.Less(ThirdNote.InTown(1.06f, 20f), 0.1f);
    }

    [Test]
    public void TwoOfUsHearEachOtherAcrossAStreet()
    {
        Assert.Greater(ThirdNote.Between(6f), 0.7f);
        Assert.Less(ThirdNote.Between(45f), 0.15f);
    }
}
