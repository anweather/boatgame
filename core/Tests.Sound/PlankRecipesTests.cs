// A plank walk's sounds (703): each starts and ends whole; the fog bell is low, so that it carries, rings on for seconds and beats, and a creak is far above it, so the one is never taken for the other.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PlankRecipesTests
{
    static float Loud(float[] s, float from, float to) => Mathf.Sqrt(s.Skip((int)(from * Noise.Rate)).Take((int)((to - from) * Noise.Rate)).Average(x => x * x));

    static float Tone(float[] s, float hz)
    {
        float a = 0f, b = 0f;
        int n = Mathf.Min(s.Length, 2 * Noise.Rate);
        for (int k = 0; k < n; k++)
        {
            a += s[k] * Mathf.Cos(2f * Mathf.PI * hz * k / Noise.Rate);
            b += s[k] * Mathf.Sin(2f * Mathf.PI * hz * k / Noise.Rate);
        }
        return Mathf.Sqrt(a * a + b * b) / n;
    }

    [Test]
    public void EachIsWhole()
    {
        foreach (var recipe in PlankRecipes.All)
        {
            var s = recipe.Once();
            TestContext.Out?.WriteLine($"{recipe.name}: at most {s.Max(Mathf.Abs):0.00}");
            Assert.IsTrue(s.All(x => !float.IsNaN(x) && Mathf.Abs(x) <= 1f), recipe.name);
            Assert.Greater(s.Max(Mathf.Abs), 0.35f, recipe.name + " is lost");
            Assert.Less(s.Skip(s.Length - 200).Max(Mathf.Abs), 0.06f, recipe.name + " is cut off");
        }
    }

    [Test]
    public void TheBellIsLowAndRingsOn()
    {
        var bell = PlankRecipes.Bell.Once();
        Assert.Greater(Loud(bell, 2.5f, 3f), 0.08f * Loud(bell, 0f, 0.5f), "still heard when its next stroke is due");
        Assert.Greater(Tone(bell, 196f), 3f * Tone(bell, 610f));
        var creak = PlankRecipes.Creak.Once();
        Assert.Greater(Loud(creak, 0.05f, 0.3f), 2f * Loud(creak, 0.45f, 0.55f));
    }
}
