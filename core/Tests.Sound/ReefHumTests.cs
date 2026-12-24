// The hum of the people of the reef, made from numbers (ReefHum, brief 317): the same throat and moment the same samples, low, on steps and never a whale's slide, nothing high enough to tinkle, wide between the ears, five feelings an ear can tell by their beat, quiet at both ends.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ReefHumTests
{
    static readonly ReefHum.Throat Man = ReefHum.Throat.Of(3, false, false, false), Child = ReefHum.Throat.Of(8, true, false, false);
    static readonly ReefHum.Feeling[] All = (ReefHum.Feeling[])Enum.GetValues(typeof(ReefHum.Feeling));

    static float[] Said(ReefHum.Throat who, ReefHum.Feeling f, int ear = 0) => ReefHum.Of(who, ReefHum.Beats(who, f, 1), ear);

    static double Over(float[] a, float hz)
    {
        double all = 0, over = 0, k = 1 - Math.Exp(-2 * Math.PI * hz / Noise.Rate);
        var low = new double[4];
        foreach (float v in a)
        {
            double x = v;
            for (int i = 0; i < low.Length; i++)
            {
                low[i] += (x - low[i]) * k;
                x -= low[i];
            }
            all += v * v;
            over += x * x;
        }
        return over / all;
    }

    [Test]
    public void TheSameThroatAndMomentTheSameSamples()
    {
        foreach (var f in All) Assert.AreEqual(Said(Man, f), Said(Man, f));
    }

    [Test]
    public void ItIsLowAndNothingInItTinkles()
    {
        foreach (var who in new[] { Man, Child })
            foreach (var f in All)
                Assert.Less(Over(Said(who, f), 2000f), 0.002, $"{f} of {who.hz:0}");
    }

    [Test]
    public void EveryBeatStandsOnItsStep()
    {
        foreach (var f in All)
            foreach (var b in ReefHum.Beats(Man, f, 2))
            {
                Assert.AreEqual(Mathf.Round(b.step), b.step, 1e-4f);
                Assert.Less(b.seconds, 0.8f, "no long moan");
            }
    }

    [Test]
    public void FiveFeelingsBeatFiveWays()
    {
        float Rate(ReefHum.Feeling f)
        {
            var b = ReefHum.Beats(Man, f, 1);
            return b.Count / b[b.Count - 1].End;
        }
        float Step(ReefHum.Feeling f) => ReefHum.Beats(Man, f, 1).Average(b => b.step);
        float Filled(ReefHum.Feeling f)
        {
            var b = ReefHum.Beats(Man, f, 1);
            return b.Sum(x => x.seconds) / b[b.Count - 1].End;
        }
        Assert.Greater(Rate(ReefHum.Feeling.Glad), Rate(ReefHum.Feeling.Calm) * 1.8f);
        Assert.Greater(Rate(ReefHum.Feeling.Joke), Rate(ReefHum.Feeling.Calm) * 1.8f);
        Assert.Less(Filled(ReefHum.Feeling.Afraid), 0.4f);
        Assert.Greater(Filled(ReefHum.Feeling.Angry), 0.8f);
        Assert.Greater(Step(ReefHum.Feeling.Glad) - Step(ReefHum.Feeling.Calm), 3f);
        Assert.Less(Step(ReefHum.Feeling.Angry), Step(ReefHum.Feeling.Calm) - 1.5f);
    }

    [Test]
    public void TheTwoEarsHearItWide()
    {
        foreach (var f in All)
        {
            float[] l = Said(Man, f), r = Said(Man, f, 1);
            double xy = 0, xx = 0, yy = 0;
            for (int i = 0; i < l.Length; i++)
            {
                xy += l[i] * r[i];
                xx += l[i] * l[i];
                yy += r[i] * r[i];
            }
            Assert.Less(Math.Abs(xy / Math.Sqrt(xx * yy)), 0.8, f.ToString());
            Assert.AreEqual(1.0, xx / yy, 0.25, f.ToString());
        }
    }

    [Test]
    public void ItBeginsAndEndsInQuietAndNeverClips()
    {
        foreach (var who in new[] { Man, Child })
            foreach (var f in All)
            {
                var a = Said(who, f);
                Assert.Less(Mathf.Abs(a[0]), 1e-4f);
                Assert.Less(a.Skip(a.Length - 400).Max(Mathf.Abs), 0.004f);
                Assert.Less(a.Max(Mathf.Abs), 0.9f);
                Assert.Greater(a.Max(Mathf.Abs), 0.05f);
            }
    }

    [Test]
    public void AChildHumsHigherThanAMan() => Assert.Greater(Child.hz, Man.hz * 1.5f);
}
