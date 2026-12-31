using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The castle island's own sounds (#1823): each name its rules ask for is made, starts and ends in silence and is neither lost nor torn; the bell is deep and rings on, the frogs and the canes are high and short.
public class CastleRecipesTests
{
    static float[] Of(string name) => AskedRecipes.Played.First(p => p.recipe.name == name).recipe.Once();

    [Test]
    public void EveryNameIsMadeAndWhole()
    {
        foreach (string name in CastleHeard.Names)
        {
            var s = Of(name);
            Assert.IsTrue(s.All(x => !float.IsNaN(x) && Mathf.Abs(x) <= 1f), name);
            Assert.Greater(s.Max(Mathf.Abs), 0.4f, name + " is lost");
            Assert.Less(s.Skip(s.Length - 200).Max(Mathf.Abs), 0.03f, name + " is cut off");
        }
        Assert.AreEqual(CastleRecipes.All.Length, CastleHeard.Names.Count(), "nothing is made that nobody asks for");
        Assert.IsTrue(CastleHeard.Names.All(n => n.StartsWith(CastleRecipes.Mark)), "its mark keeps it from being made at the game's start");
    }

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
    public void TheBellIsDeepAndRingsOn()
    {
        var bell = Of(CastleHeard.Bell);
        float Loud(float from) => Mathf.Sqrt(bell.Skip((int)(from * Noise.Rate)).Take(Noise.Rate / 2).Average(x => x * x));
        Assert.Greater(Share(bell, 300f), 0.5f);
        Assert.Greater(Loud(5f) / Loud(0.5f), 0.12f, "still heard after five seconds");
        Assert.Less(Share(Of($"{CastleHeard.Frogs} 1"), 300f), 0.1f);
        Assert.Less(Share(Of($"{CastleHeard.Bamboo} 1"), 200f), 0.2f);
    }
}
