// The deep's hearing and speech by plain sums (brief 336): it grows quiet downward, loudest at dusk and dawn; bubbles tell the depth; one ear opens before the other; no family's chord is another's and all of them fit; a greeting's place is filled by somebody else, sorrow's only at the end, and the town's gap by the neighbours; nothing the people hum tinkles or clicks; the grotto answers with no more than it was given; the same every time.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DeepHearingTests
{
    static readonly ReefSpeaks.Saying[] Short = { ReefSpeaks.Saying.Alone, ReefSpeaks.Saying.Greeting, ReefSpeaks.Saying.Warning, ReefSpeaks.Saying.Joy, ReefSpeaks.Saying.Sorrow };

    static float Rms(float[] a, float from, float to)
    {
        int i = (int)(from * Noise.Rate), j = Math.Min(a.Length, (int)(to * Noise.Rate));
        double sum = 0;
        for (int k = i; k < j; k++) sum += a[k] * (double)a[k];
        return (float)Math.Sqrt(sum / Math.Max(1, j - i));
    }

    [Test]
    public void ItGrowsQuietOnTheWayDown()
    {
        for (float d = 8f; d < 50f; d += 2f)
        {
            Assert.Less(DeepHearing.Crackle(d + 2f, 18f, 0f), DeepHearing.Crackle(d, 18f, 0f));
            Assert.Less(DeepHearing.Swell(d + 2f), DeepHearing.Swell(d));
            Assert.LessOrEqual(DeepHearing.CrackleHz(d + 2f, 0f), DeepHearing.CrackleHz(d, 0f));
            Assert.GreaterOrEqual(DeepHearing.Heart(d + 2f), DeepHearing.Heart(d));
            Assert.GreaterOrEqual(DeepHearing.HeartApart(d + 2f), DeepHearing.HeartApart(d));
        }
    }

    [Test]
    public void TheReefIsLoudestAtDuskAndDawn()
    {
        float At(float h) => DeepHearing.CrackleHour(h);
        Assert.Greater(At(18.5f), 1.8f * At(12f));
        Assert.Greater(At(5.7f), 1.8f * At(0f));
        Assert.AreEqual(At(23.99f), At(0f), 0.01f);
    }

    [Test]
    public void BubblesTellHowDeepOneIs()
    {
        Assert.AreEqual(Mathf.Sqrt(5.3f / 1.2f), DeepHearing.BubblePitch(43f), 1e-3f);
        Assert.Greater(DeepHearing.BubblePitch(10f) / DeepHearing.BubblePitch(0f), 1.4f);
    }

    [Test]
    public void OneEarOpensBeforeTheOther()
    {
        Assert.AreEqual(DeepHearing.EarShutHz, DeepHearing.EarHz(0.1f, false));
        Assert.Greater(DeepHearing.EarHz(0.5f, false), 14000f);
        Assert.AreEqual(DeepHearing.EarShutHz, DeepHearing.EarHz(1.8f, true));
        Assert.Greater(DeepHearing.EarHz(2.3f, true), 14000f);
    }

    [Test]
    public void EveryFamilyHasItsOwnChordAndAllOfThemFit()
    {
        string Of(int f) => string.Join(" ", Enumerable.Range(0, 3).Select(n => ReefSpeaks.Chord(f, n).ToString("0.000")));
        Assert.AreEqual(ReefSpeaks.Families, Enumerable.Range(0, ReefSpeaks.Families).Select(Of).Distinct().Count());
        var row = new[] { 1f, 1.125f, 1.25f, 1.5f, 1.6666667f };
        for (int f = 0; f < ReefSpeaks.Families; f++)
            for (int n = 0; n < 3; n++)
            {
                float r = ReefSpeaks.Chord(f, n);
                while (r >= 2f) r /= 2f;
                while (r < 0.9999f) r *= 2f;
                Assert.IsTrue(row.Any(x => Mathf.Abs(x - r) < 1e-3f), $"{f} {n}: {r}");
            }
    }

    [Test]
    public void ThePlaceLeftFreeIsFilledBySomebodyElse()
    {
        for (int f = 0; f < ReefSpeaks.Families; f++)
        {
            float free = ReefSpeaks.Chord(f, 2);
            Assert.IsFalse(ReefSpeaks.Of(ReefSpeaks.Saying.Alone, f).Any(n => n.ratio == free));
            var greeting = ReefSpeaks.Of(ReefSpeaks.Saying.Greeting, f);
            Assert.IsTrue(greeting.Any(n => n.ratio == free && n.throat != greeting[0].throat));
            Assert.IsFalse(greeting.Any(n => n.ratio == free && n.throat == greeting[0].throat));
        }
        var sorrow = ReefSpeaks.Of(ReefSpeaks.Saying.Sorrow, ReefSpeaks.Lacking);
        float place = ReefSpeaks.Chord(ReefSpeaks.Lacking, 2);
        Assert.Greater(sorrow.Where(n => n.ratio == place).Min(n => n.at), 15f, "twice nobody comes");
        Assert.IsTrue(sorrow.Where(n => n.ratio == place).All(n => n.throat != sorrow[0].throat));
    }

    [Test]
    public void TheTownGoesQuietForTheOneThatLacksANoteAndThenFillsIt()
    {
        var town = ReefSpeaks.Of(ReefSpeaks.Saying.Town, 0);
        var lacking = town.Where(n => n.family == ReefSpeaks.Lacking).ToArray();
        Assert.GreaterOrEqual(town.Select(n => n.throat).Distinct().Count(), 25);
        float place = ReefSpeaks.Chord(ReefSpeaks.Lacking, 2);
        Assert.GreaterOrEqual(lacking.Where(n => n.ratio == place || n.ratio == place * 0.5f).Min(n => n.at), ReefSpeaks.GapFilled);
        Assert.IsFalse(town.Any(n => n.at < ReefSpeaks.GapFilled && n.ratio >= place), "nobody sings the free note before it is given");
        float Loud(float from, float to) => town.Where(n => n.family != ReefSpeaks.Lacking && n.at < to && n.at + n.seconds + 0.6f * n.goes > from).Sum(n => n.loud);
        Assert.Less(Loud(35f, 39f), 0.35f * Loud(22f, 26f));
    }

    [Test]
    public void NothingTheyHumTinklesOrClicksAndItIsTheSameEachTime()
    {
        foreach (var s in Short)
        {
            var notes = ReefSpeaks.Of(s, 4);
            var a = ReefSpeaks.Hummed(notes, 0);
            Assert.AreEqual(a, ReefSpeaks.Hummed(ReefSpeaks.Of(s, 4), 0), s.ToString());
            Assert.IsTrue(notes.All(n => ReefSpeaks.Ground * n.ratio < 420f), s.ToString());
            float all = Rms(a, 0f, a.Length / (float)Noise.Rate), jump = 0f;
            for (int i = 1; i < a.Length; i++) jump = Mathf.Max(jump, Mathf.Abs(a[i] - a[i - 1]));
            Assert.Less(jump, 2.5f * all, $"{s} clicks");
            Assert.Less(Mathf.Abs(a[a.Length - 1]), 0.01f * all, s.ToString());
        }
    }

    [Test]
    public void TheGrottoGivesBackNoMoreThanItWasGiven()
    {
        const int Rate = 8000;
        foreach (bool right in new[] { false, true })
        {
            var g = DeepRecipes.Grotto(right, Rate);
            foreach (float hz in new[] { 82.5f, 100f, 123.75f, 140f, 165f, 206.25f, 330f, 600f })
            {
                double x = 0, y = 0;
                for (int i = 0; i < g.Length; i++)
                {
                    x += g[i] * Math.Cos(2 * Math.PI * hz * i / Rate);
                    y += g[i] * Math.Sin(2 * Math.PI * hz * i / Rate);
                }
                Assert.Less(Math.Sqrt(x * x + y * y), 1.05, $"{hz}");
            }
            Assert.Less(Mathf.Abs(g[g.Length - 1]), 1e-3f);
        }
    }

    [Test]
    public void TheHeartIsTwoSoftKnocksAndNothingRings()
    {
        foreach (var r in DeepRecipes.Heart)
        {
            var a = r.Once();
            Assert.Greater(Rms(a, 0.01f, 0.13f), 4f * Rms(a, 0.18f, 0.28f));
            Assert.Greater(Rms(a, 0.32f, 0.39f), 2f * Rms(a, 0.18f, 0.28f));
        }
        foreach (var (name, takes) in DeepRecipes.Strokes)
            foreach (var r in takes)
            {
                var a = r.Once();
                float end = a.Length / (float)Noise.Rate;
                Assert.Less(Rms(a, end - 0.02f, end), 0.08f * a.Max(Mathf.Abs), name);
            }
    }
}
