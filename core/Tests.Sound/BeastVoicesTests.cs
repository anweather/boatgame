// The voices of the animals people keep (#99, BeastRecipes), by number, for nobody has listened: the cock's last note the longest and falling, the hen's talk softer in its middle than her squawk, the bark one and short, the claws a tick over the wood's own knock.
using System;
using NUnit.Framework;

public class BeastVoicesTests
{
    static float[] Of(string name) => Array.Find(AskedRecipes.All, a => a.recipe.name == name).recipe.Once();

    static double Middle(float[] d, float from, float to, double low = 60, double high = 7000)
    {
        int a = (int)(from * Noise.Rate), n = (int)((to - from) * Noise.Rate);
        double sum = 0, all = 0;
        for (double f = low; f < high; f *= 1.03)
        {
            double re = 0, im = 0, w = 2 * Math.PI * f / Noise.Rate;
            for (int i = 0; i < n; i++)
            {
                double window = 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / n);
                re += window * d[a + i] * Math.Cos(w * i);
                im += window * d[a + i] * Math.Sin(w * i);
            }
            double power = (re * re + im * im) * f;
            sum += power * f;
            all += power;
        }
        return sum / all;
    }

    static float Sounds(float[] d)
    {
        int first = Array.FindIndex(d, x => Math.Abs(x) > 0.03f), last = Array.FindLastIndex(d, x => Math.Abs(x) > 0.03f);
        return (last - first) / (float)Noise.Rate;
    }

    [Test]
    public void EachVoiceIsItsOwn()
    {
        float[] crow = Of("Cock: crow"), talk = Of("Hen: talk"), squawk = Of("Hen: squawk"), bark = Of("Dog: bark"), claws = Of("Dog: claws");
        double high = Middle(crow, 0.9f, 1.1f, 450, 1000), low = Middle(crow, 1.6f, 1.8f, 450, 1000);
        Assert.Greater(high, low * 1.1, "the last note falls");
        Assert.Greater(Middle(squawk, 0.35f, 0.7f), Middle(talk, 0.86f, 1.2f) * 1.3, "a squawk is higher than talk");
        Assert.Less(Middle(bark, 0.02f, 0.25f), Middle(talk, 0.86f, 1.2f), "a dog is lower than a hen");
        Assert.That(Sounds(crow), Is.InRange(1.7f, 2.2f));
        Assert.That(Sounds(bark), Is.InRange(0.15f, 0.35f), "once, and short");
        Assert.Less(Sounds(claws), 0.09f);
        TestContext.Out.WriteLine($"middles: the crow's pitch {high:0} falling to {low:0} Hz, talk {Middle(talk, 0.86f, 1.2f):0}, squawk {Middle(squawk, 0.35f, 0.7f):0}, bark {Middle(bark, 0.02f, 0.25f):0}");
    }
}
