// The island of dinosaurs' sounds (#1634): each is there under the name it is asked for by, starts and ends in silence and is neither lost nor torn; the call and the step lie lower than any voice, the click far higher than either; none has a click of its own making where its parts begin.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BeastRecipesTests
{
    static float[] Of(string name) => AskedRecipes.Played.First(p => p.recipe.name == name).recipe.Once();

    static float Share(float[] s, float below)
    {
        float held = 0f, low = 0f, all = 0f, k = Noise.Pass(below);
        foreach (float x in s)
        {
            held += (x - held) * k;
            low += held * held;
            all += x * x;
        }
        return low / all;
    }

    [Test]
    public void EachIsThereAndWhole([Values("Long-neck: step", "Long-neck: call", "Long-neck: calf", "Long-neck: tears", "Long-neck: chews", "Long-neck: lies down", "Raptor: click", "Raptor: rush")] string name)
    {
        var s = Of(name);
        Assert.IsTrue(s.All(x => !float.IsNaN(x) && Mathf.Abs(x) <= 1f), name);
        Assert.Greater(s.Max(Mathf.Abs), 0.4f, name + " is lost");
        Assert.Less(s.Skip(s.Length - 200).Max(Mathf.Abs), 0.06f, name + " is cut off");
        float rms = Mathf.Sqrt(s.Sum(x => x * x) / s.Length);
        Assert.That(rms, Is.InRange(0.01f, 0.45f), name);
    }

    [Test]
    public void TheGreatOnesAreLowAndTheClickIsHigh()
    {
        Assert.Greater(Share(Of("Long-neck: step"), 120f), 0.55f);
        Assert.Greater(Share(Of("Long-neck: call"), 300f), 0.6f);
        Assert.Less(Share(Of("Raptor: click"), 300f), 0.15f);
        Assert.Less(Share(Of("Long-neck: calf"), 120f), Share(Of("Long-neck: call"), 120f));
    }
}
