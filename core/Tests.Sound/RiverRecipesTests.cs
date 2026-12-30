// A river's four sounds (#1756, RiverRecipes): each the same every time, whole, running into its start with no jump, told from the others by where its energy lies (the spring lowest, the slack water over it, then the fall, the riffle brightest), and the riffle and the fall with no tone standing over their noise, held under the real sea's.
using System;
using System.Linq;
using NUnit.Framework;

public class RiverRecipesTests
{
    static readonly float[][] loops = Enumerable.Range(0, RiverHeard.Kinds).AsParallel().AsOrdered().Select(k => RiverRecipes.Of(k).Looped()).ToArray();

    static double Brightness(float[] d)
    {
        double change = 0.0, all = 0.0;
        for (int i = 1; i < d.Length; i++)
        {
            change += (d[i] - d[i - 1]) * (double)(d[i] - d[i - 1]);
            all += d[i] * (double)d[i];
        }
        return Math.Sqrt(change / all) * Noise.Rate / (2.0 * Math.PI);
    }

    [Test]
    public void EachIsTheSameEveryTimeAndRunsIntoItsStart()
    {
        for (int k = 0; k < loops.Length; k++)
        {
            var (d, name) = (loops[k], RiverRecipes.Of(k).name);
            CollectionAssert.AreEqual(d, RiverRecipes.Of(k).Looped(), name);
            Assert.That(d.All(v => !float.IsNaN(v) && Math.Abs(v) <= Noise.Top), name);
            Assert.That(Noise.Rms(d), Is.InRange(0.04f, 0.3f), name);
            float most = 0f;
            for (int i = 1; i < d.Length; i++) most = Math.Max(most, Math.Abs(d[i] - d[i - 1]));
            Assert.That(Math.Abs(d[0] - d[^1]), Is.LessThanOrEqualTo(most), name);
        }
    }

    [Test]
    public void EachIsToldFromTheOthers()
    {
        double riffle = Brightness(loops[RiverHeard.Riffle]), fall = Brightness(loops[RiverHeard.Fall]), slack = Brightness(loops[RiverHeard.Slack]), spring = Brightness(loops[RiverHeard.Spring]);
        TestContext.Out?.WriteLine($"riffle {riffle:0} Hz, fall {fall:0}, slack {slack:0}, spring {spring:0}; standing tones riffle {NewSoundsTests.MidPeaks(loops[0]):0.000}, fall {NewSoundsTests.MidPeaks(loops[1]):0.000}, under {NewSoundsTests.RealSeaPeaks:0.000}");
        Assert.That(riffle, Is.GreaterThan(fall * 1.15));
        Assert.That(fall, Is.GreaterThan(slack * 1.15));
        Assert.That(slack, Is.GreaterThan(spring * 1.1));
    }

    [Test]
    public void NoToneStandsOverTheWater()
    {
        Assert.That(NewSoundsTests.MidPeaks(loops[RiverHeard.Riffle]), Is.LessThan(NewSoundsTests.RealSeaPeaks));
        Assert.That(NewSoundsTests.MidPeaks(loops[RiverHeard.Fall]), Is.LessThan(NewSoundsTests.RealSeaPeaks));
    }
}
