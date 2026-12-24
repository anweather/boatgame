// The throats of the third note as the sound's thread runs them (ThirdVoices, brief 390), listened to by sums: one's own hum beside a note left free swells as often a second as the two are apart, and stands when they agree; it is loud enough and never too loud, never clicks, and lies low; two machines told the same make the same.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ThirdVoicesTests
{
    const int Rate = 48000, Block = 1024;

    static float[] Runs(ThirdVoices v, float seconds, Action<float> each = null)
    {
        var all = new float[(int)(seconds * Rate / Block) * Block * 2];
        var block = new float[Block * 2];
        for (int at = 0; at < all.Length; at += block.Length)
        {
            each?.Invoke(at / (2f * Rate));
            Array.Clear(block, 0, block.Length);
            v.Run(block, 2);
            Array.Copy(block, 0, all, at, block.Length);
        }
        return all;
    }

    static ThirdVoices Beside(float own, float breathed, float two = 0f)
    {
        var v = new ThirdVoices(Rate);
        var sung = new ThirdSung();
        (sung.notes[2][0], sung.notes[2][1], sung.notes[2][2]) = (two, two, breathed);
        v.ear.said[2] = ThirdEar.Of(sung, 2, 1.3f, 0f);
        (v.ear.ownRatio, v.ear.ownLoud) = (own, 1f);
        return v;
    }

    static float[] Swells(float[] heard, float from)
    {
        const int Wide = Rate / 50;
        int first = (int)(from * Rate);
        return Enumerable.Range(0, (heard.Length / 2 - first) / Wide).Select(k => Mathf.Sqrt(Enumerable.Range(first + k * Wide, Wide).Sum(i => heard[i * 2] * heard[i * 2]) / Wide)).ToArray();
    }

    static float Beats(float[] heard)
    {
        var s = Swells(heard, 0.6f);
        var smooth = s.Select((_, i) => s.Skip(Math.Max(0, i - 2)).Take(5).Average()).ToArray();
        float lo = smooth.Min(), hi = smooth.Max(), mean = 0.5f * (lo + hi);
        if (hi - lo < 0.25f * mean) return 0f;
        bool up = smooth[0] > mean;
        int ups = 0;
        foreach (float x in smooth)
        {
            if (!up && x > mean + 0.15f * (hi - lo)) (up, ups) = (true, ups + 1);
            else if (up && x < mean - 0.15f * (hi - lo)) up = false;
        }
        return ups / (s.Length / 50f);
    }

    [TestCase(2f)]
    [TestCase(4f)]
    [TestCase(6f)]
    public void OnesOwnHumBeatsAgainstTheirsAsFastAsTheyAreApart(float hz)
    {
        Assert.That(Beats(Runs(Beside(2.5f + hz / ReefSpeaks.Ground, 0.9f), 5f)), Is.EqualTo(hz).Within(0.4f));
    }

    [Test]
    public void ItStandsWhenTheNoteIsIn() => Assert.That(Beats(Runs(Beside(2.5f, 0.9f), 5f)), Is.EqualTo(0f));

    [Test]
    public void ItIsHeardAndNeverTooLoudAndNeverClicks()
    {
        var v = Beside(2.5f, 0.9f, 0.6f);
        var others = new ThirdSung();
        for (int i = 0; i < 2; i++) (others.notes[i][0], others.notes[i][1], v.ear.said[i]) = (0.7f, 0.7f, default);
        for (int i = 0; i < 2; i++) v.ear.said[i] = ThirdEar.Of(others, i, 8f, 0f);
        v.ear.said[ThirdEar.FriendsFrom] = ThirdEar.OfFriend(2.5f, 1f, 1f, 0.5f);
        var heard = Runs(v, 4f, t => (v.ear.ownLoud, v.ear.skull) = (t % 1f < 0.5f ? 1f : 0f, t > 2f ? 1f : 0f));
        float most = heard.Max(Mathf.Abs), leaps = Enumerable.Range(0, heard.Length - 2).Max(i => Mathf.Abs(heard[i + 2] - heard[i]));
        TestContext.Progress.WriteLine($"the loudest {most:0.00}, the greatest step {leaps:0.000}");
        float sharpest = Enumerable.Range(0, heard.Length - 4).Max(i => Mathf.Abs(heard[i + 4] - 2f * heard[i + 2] + heard[i]));
        Assert.That(most, Is.InRange(0.3f, 0.95f));
        Assert.That(leaps, Is.LessThan(0.15f));
        Assert.That(sharpest, Is.LessThan(0.05f), "a click is a corner in the wave");
        var alone = Swells(Runs(Beside(1.5f, 0f), 2f), 0.5f).Average();
        TestContext.Progress.WriteLine($"one's own hum alone {20f * Mathf.Log10(alone):0} dB");
        Assert.That(20f * Mathf.Log10(alone), Is.InRange(-26f, -12f));
    }

    [Test]
    public void SilenceIsSilentAndTwoMachinesToldTheSameMakeTheSame()
    {
        Assert.That(Runs(new ThirdVoices(Rate), 0.3f).All(x => x == 0f));
        float[] a = Runs(Beside(2.4f, 0.8f, 0.5f), 1f), b = Runs(Beside(2.4f, 0.8f, 0.5f), 1f);
        Assert.That(a, Is.EqualTo(b));
        Assert.That(a.All(float.IsFinite));
    }

    [Test]
    public void NothingLiesHigh()
    {
        var heard = Runs(Beside(3.3f, 0.9f, 0.6f), 1.5f);
        double Part(double hz)
        {
            double c = 0, s = 0;
            for (int i = Rate / 2; i < Rate; i++)
            {
                double a = 2 * Math.PI * hz * i / Rate;
                c += heard[i * 2] * Math.Cos(a);
                s += heard[i * 2] * Math.Sin(a);
            }
            return Math.Sqrt(c * c + s * s);
        }
        double low = Enumerable.Range(1, 30).Max(k => Part(k * 41.25)), high = Enumerable.Range(0, 60).Max(k => Part(2000 + k * 100));
        Assert.That(high, Is.LessThan(low * 0.03));
    }

    [Test]
    public void TheTownsHumIsWhereTheClockSaysOnBothMachines()
    {
        var clip = new float[(int)(ReefSpeaks.TownSeconds * Noise.Rate / ThirdVoices.TownStep) * 2];
        for (int i = 0; i < clip.Length / 2; i++) clip[i * 2] = clip[i * 2 + 1] = i / (clip.Length / 2f);
        float At(float from, float seconds)
        {
            var v = new ThirdVoices(Rate) { town = clip };
            return Runs(v, seconds, t => v.ear.townAt = from + t)[^1];
        }
        Assert.That(At(20f, 2f), Is.EqualTo(At(21f, 1f)).Within(0.002f));
        Assert.That(At(20f, 2f), Is.EqualTo(22f / 82f * ThirdVoices.TownClip * ThirdVoices.Volume).Within(0.01f));
    }
}
