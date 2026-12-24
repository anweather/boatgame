// The murmur of a person talking, made from numbers (#1567, HumMade): the same line the same samples, a voice in its own mouth's range, two people never one voice, no two syllables alike, a question that climbs at its end and a plain sentence that sinks, a breath drawn between sentences, no click, quiet at both ends, and made in a few milliseconds.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HumMadeTests
{
    static readonly HumMouth Woman = HumMouth.Of(3, true, false, false), Man = HumMouth.Of(3, false, false, false);

    static HumLine Said(HumMouth mouth, bool asked = false, int syllables = 7, int moment = 1, bool alike = false)
    {
        var notes = new List<HumNote>();
        for (int i = 0; i < syllables; i++) notes.Add(new HumNote(0.15f + 0.21f * i, 0.18f, asked && i >= syllables - 2 ? i - syllables + 3 : asked ? 0f : i >= syllables - 2 ? -1f : 0f, 0.5f, i % 3 == 0, i == syllables - 1, alike ? 'n' : "wtnbs"[i % 5], alike ? 'a' : "aeiou"[i % 5]));
        return new HumLine { notes = notes, mouth = mouth, moment = moment };
    }

    static float Pitch(float[] a, float from, float seconds)
    {
        int at = (int)(from * Noise.Rate), n = (int)(seconds * Noise.Rate), best = 0;
        float most = 0f;
        var sums = new float[(int)(Noise.Rate / 70f)];
        for (int lag = (int)(Noise.Rate / 480f); lag < sums.Length; lag++)
        {
            float xy = 0f, xx = 1e-9f, yy = 1e-9f;
            for (int i = at; i < at + n; i++)
            {
                xy += a[i] * a[i + lag];
                xx += a[i] * a[i];
                yy += a[i + lag] * a[i + lag];
            }
            sums[lag] = xy / Mathf.Sqrt(xx * yy);
            most = Mathf.Max(most, sums[lag]);
        }
        for (int lag = 1; lag < sums.Length - 1 && best == 0; lag++)
            if (sums[lag] > 0.9f * most && sums[lag] >= sums[lag - 1] && sums[lag] >= sums[lag + 1]) best = lag;
        return Noise.Rate / (float)best;
    }

    static float Rms(float[] a, float from, float to) => Noise.Rms(a.Skip((int)(from * Noise.Rate)).Take((int)((to - from) * Noise.Rate)).ToArray());

    [Test]
    public void TheSameLineIsTheSameVoiceAndNobodyElses()
    {
        var a = HumMade.Of(Said(Woman));
        CollectionAssert.AreEqual(a, HumMade.Of(Said(Woman)));
        CollectionAssert.AreNotEqual(a, HumMade.Of(Said(Woman, moment: 2)), "said again it is said a little otherwise");
        CollectionAssert.AreNotEqual(a, HumMade.Of(Said(HumMouth.Of(4, true, false, false))));
        Assert.IsEmpty(HumMade.Of(new HumLine { notes = new List<HumNote>(), mouth = Woman }));
    }

    [Test]
    public void AManIsLowerThanAWomanAndAChildsThroatIsTheShortest()
    {
        float her = Pitch(HumMade.Of(Said(Woman)), 0.6f, 0.05f), him = Pitch(HumMade.Of(Said(Man)), 0.6f, 0.05f);
        Assert.That(her, Is.InRange(130f, 330f));
        Assert.That(him, Is.InRange(75f, 200f));
        Assert.Greater(her, him * 1.3f);
        for (int seed = 0; seed < 40; seed++)
            Assert.Greater(HumMouth.Of(seed, true, true, false).tract, HumMouth.Of(seed, false, false, false).tract);
    }

    [Test]
    public void FortyPeopleHaveFortyMouths()
    {
        var all = Enumerable.Range(0, 40).Select(i => HumMouth.Of(i, i % 2 == 0, i % 5 == 0, i % 7 == 0)).ToList();
        for (int i = 0; i < all.Count; i++)
            for (int j = 0; j < i; j++)
                Assert.Greater(Mathf.Abs(all[i].hz - all[j].hz) / 5f + Mathf.Abs(all[i].tract - all[j].tract) * 20f + Mathf.Abs(all[i].nose - all[j].nose) + Mathf.Abs(all[i].breath - all[j].breath) + Mathf.Abs(all[i].shut - all[j].shut), 0.05f, $"{i} and {j}");
    }

    [Test]
    public void NoTwoSyllablesAreAlikeEvenOfOneSound()
    {
        var line = Said(Woman, alike: true);
        var a = HumMade.Of(line);
        var heard = line.notes.Select(n => (Pitch(a, n.at + 0.08f, 0.04f), Rms(a, n.at + 0.05f, n.at + 0.15f))).ToList();
        for (int i = 0; i < heard.Count; i++)
            for (int j = 0; j < i; j++)
                Assert.IsTrue(Mathf.Abs(heard[i].Item1 / heard[j].Item1 - 1f) > 0.004f || Mathf.Abs(heard[i].Item2 / heard[j].Item2 - 1f) > 0.03f, $"{i} and {j}");
    }

    [Test]
    public void AQuestionClimbsAtItsEndAndAPlainSentenceSinks()
    {
        int climbs = 0, sinks = 0;
        for (int k = 0; k < 10; k++)
        {
            var asked = Said(Woman, true, moment: k);
            var plain = Said(Woman, moment: k);
            float last = asked.notes[6].at;
            if (Pitch(HumMade.Of(asked), last + 0.13f, 0.04f) > Pitch(HumMade.Of(asked), last + 0.03f, 0.04f) * 1.05f) climbs++;
            var said = HumMade.Of(plain);
            float highest = Enumerable.Range(1, 28).Max(i => Pitch(said, 0.15f + 0.05f * i, 0.03f)), ends = Pitch(said, last + 0.15f, 0.04f);
            if (ends < highest * 0.85f) sinks++;
        }
        Assert.GreaterOrEqual(climbs, 9);
        Assert.GreaterOrEqual(sinks, 8);
    }

    [Test]
    public void ABreathIsDrawnBetweenSentencesAndNothingClicks()
    {
        var first = Said(Woman).notes;
        var both = first.Concat(first.Select(n => new HumNote(n.at + 2.4f, n.seconds, n.pitch, n.loud, n.stressed, n.ends, n.onset, n.vowel))).ToList();
        var a = HumMade.Of(new HumLine { notes = both, mouth = Woman, moment = 1 });
        float starts = both[7].at, voiced = Rms(a, 0.3f, 1.3f), drawn = Rms(a, starts - 0.25f, starts - 0.08f), still = Rms(a, both[6].End + 0.3f, both[6].End + 0.4f);
        Assert.Greater(drawn, still * 3f);
        Assert.Less(drawn, voiced * 0.35f);
        float peak = a.Max(Mathf.Abs), jump = 0f;
        for (int i = 2; i < a.Length; i++) jump = Mathf.Max(jump, Mathf.Abs(a[i] - 2f * a[i - 1] + a[i - 2]));
        Assert.Less(jump, peak * 0.35f);
        Assert.Less(Mathf.Abs(a[0]), 0.002f);
        Assert.Less(Mathf.Abs(a[^1]), 0.002f);
        Assert.Less(peak, 0.9f);
    }

    [Test]
    public void TheWholeCityOfMouthsIsAsLoudAsItsLinesSay()
    {
        for (int seed = 0; seed < 12; seed++)
            Assert.That(Rms(HumMade.Of(Said(HumMouth.Of(seed, seed % 2 == 0, seed % 3 == 0, seed % 5 == 0))), 0.15f, 1.6f), Is.InRange(0.08f, 0.15f), $"mouth {seed}");
    }
}
