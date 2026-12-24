using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The three ways people murmur (-ears; VoicesMade, SpokenNonsense, HumMade.Bettered), over a bank made of a plain buzz: as it was to the sample with the switch off, the same line the same samples, as long and as loud as the old hum, the line's melody followed, and quiet where the line is.
public class SpokenNonsenseTests
{
    static SpokenBits Buzz()
    {
        const int period = 184, count = 34, bits = 6;
        int length = period * count;
        var bank = new float[length * bits];
        var text = $"speaker woman {Noise.Rate / (float)period:0.0}\n".Replace(',', '.');
        for (int b = 0; b < bits; b++)
        {
            for (int k = 0; k < count; k++)
                for (int i = 0; i < period; i++) bank[b * length + k * period + i] = 0.4f * Mathf.Exp(-i / 24f) * Mathf.Cos(2f * Mathf.PI * i * (500f + 90f * b) / Noise.Rate);
            text += $"{b * length} {length} 119.8 0,{length / 2},{length} 0 {string.Join(" ", Enumerable.Repeat(period, count - 1))}\n";
        }
        return new SpokenBits(text, HeldSamples.Of(bank));
    }

    static HumLine Line(float pitch, int moment = 1)
    {
        var notes = new List<HumNote>();
        for (int i = 0; i < 7; i++) notes.Add(new HumNote(0.3f + 0.2f * i, 0.2f, pitch, 0.6f, i % 3 == 0, i == 6, 'm', 'a'));
        return new HumLine { notes = notes, mouth = HumMouth.Of(3, true, false, false), moment = moment };
    }

    [TearDown]
    public void NobodyIsLeftSpeaking()
    {
        SpokenBits.Here = null;
        NewSounds.Ears = false;
    }

    [Test]
    public void WithTheSwitchOffTheMurmurIsAsItWasToTheSample()
    {
        SpokenBits.Here = Buzz();
        NewSounds.Ears = false;
        CollectionAssert.AreEqual(HumMade.Of(Line(0f)), VoicesMade.Of(Line(0f)));
    }

    [Test]
    public void TheThreeWaysSayTheSameLineAsLongAndAsLoud()
    {
        SpokenBits.Here = Buzz();
        var old = HumMade.Of(Line(0f));
        foreach (int way in new[] { VoicesMade.Hummed, VoicesMade.Spoken, VoicesMade.Joined })
        {
            var a = VoicesMade.Of(Line(0f), way);
            CollectionAssert.AreEqual(a, VoicesMade.Of(Line(0f), way));
            CollectionAssert.AreNotEqual(a, VoicesMade.Of(Line(0f, 2), way), "said again it is said a little otherwise");
            Assert.AreEqual(old.Length, a.Length, 2, "way " + way);
            Assert.AreEqual(0f, Noise.Db(Noise.Rms(a) / Noise.Rms(old)), 2.5f, "way " + way);
            Assert.Less(a.Max(Math.Abs), 0.95f);
            Assert.Less(Noise.Rms(a.Take((int)(0.12f * Noise.Rate)).ToArray()), 0.02f, "nothing before they speak");
        }
    }

    static float Pitch(float[] a, float at)
    {
        int from = (int)(at * Noise.Rate), n = (int)(0.06f * Noise.Rate), best = 0;
        float most = 0f;
        for (int lag = 50; lag < 260; lag++)
        {
            float xy = 0f, xx = 1e-9f, yy = 1e-9f;
            for (int i = from; i < from + n; i++)
            {
                xy += a[i] * a[i + lag];
                xx += a[i] * a[i];
                yy += a[i + lag] * a[i + lag];
            }
            float r = xy / Mathf.Sqrt(xx * yy);
            if (r > most * 1.04f) (most, best) = (r, lag);
        }
        return Noise.Rate / (float)best;
    }

    [Test]
    public void TheNonsenseFollowsTheLinesMelody()
    {
        var bits = Buzz();
        float low = Pitch(SpokenNonsense.Of(bits, Line(0f)), 0.75f), high = Pitch(SpokenNonsense.Of(bits, Line(7f)), 0.75f);
        Assert.AreEqual(7f, 12f * Mathf.Log(high / low) / Mathf.Log(2f), 1.2f);
    }

    [Test]
    public void TheBanksSyllablesLieInsideTheirBank()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets"))) d = d.Parent;
        var bits = new SpokenBits(File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Resources", "LivingSound", "speech_marks.txt")), new HeldSamples(new short[60 * Noise.Rate]));
        Assert.IsTrue(bits.speakers.Exists(s => s.who == "man") && bits.speakers.Exists(s => s.who == "woman"));
        foreach (var s in bits.speakers)
            foreach (var b in s.bits)
            {
                Assert.That(b.Syllables, Is.InRange(2, 4));
                Assert.AreEqual(b.cuts[b.Syllables], b.length, 256);
                Assert.Less(b.marks[^1], b.length);
                for (int k = 1; k < b.marks.Length; k++) Assert.Greater(b.marks[k], b.marks[k - 1]);
            }
    }
}
