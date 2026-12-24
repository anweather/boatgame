// Wind in plants as plain sums (#202): each voice's loop is the same each time, as loud as asked, never broken, runs into its start with no jump, and is told from the others by where its energy lies: needles low, leaves over them, dry grass highest.
using System;
using System.Linq;
using NUnit.Framework;

public class WoodRecipesTests
{
    static readonly WoodVoices.Voice[] voices = (WoodVoices.Voice[])Enum.GetValues(typeof(WoodVoices.Voice));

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
    public void EachLoopIsTheSameEachTimeAndRunsIntoItsStart()
    {
        foreach (var voice in voices)
        {
            var r = WoodRecipes.Of(voice);
            var d = r.Looped();
            CollectionAssert.AreEqual(d, r.Looped(), r.name);
            Assert.IsTrue(d.All(v => !float.IsNaN(v) && Math.Abs(v) <= Noise.Top), r.name);
            Assert.That(Noise.Rms(d), Is.InRange(0.05f, 0.14f), r.name);
            float most = 0f;
            for (int i = 1; i < d.Length; i++) most = Math.Max(most, Math.Abs(d[i] - d[i - 1]));
            Assert.LessOrEqual(Math.Abs(d[0] - d[d.Length - 1]), most, r.name);
        }
    }

    [Test]
    public void EachVoiceIsToldFromTheOthers()
    {
        double needles = Brightness(WoodRecipes.Needles.Looped()), leaves = Brightness(WoodRecipes.Leaves.Looped()), grass = Brightness(WoodRecipes.Grass.Looped());
        Assert.Greater(leaves, needles * 2.0);
        Assert.Greater(grass, leaves * 1.2);
    }
}
