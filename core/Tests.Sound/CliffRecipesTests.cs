// The fresh scar's three sounds (#1661): each starts and ends whole, neither lost nor torn; the block is low and in the ground, the pebble high and dry, and the crack stands clear of both, for it is the warning.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CliffRecipesTests
{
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
    public void EachIsWhole()
    {
        foreach (var recipe in CliffRecipes.All)
        {
            var s = recipe.Once();
            Assert.IsTrue(s.All(x => !float.IsNaN(x) && Mathf.Abs(x) <= 1f), recipe.name);
            Assert.Greater(s.Max(Mathf.Abs), 0.4f, recipe.name + " is lost");
            Assert.Less(s.Skip(s.Length - 200).Max(Mathf.Abs), 0.06f, recipe.name + " is cut off");
        }
    }

    [Test]
    public void TheBlockIsLowAndThePebbleHigh()
    {
        float block = Share(CliffRecipes.Block.Once(), 200f), crack = Share(CliffRecipes.Crack.Once(), 200f), pebble = Share(CliffRecipes.Pebble.Once(), 200f);
        TestContext.Out.WriteLine($"under 200 Hz: block {block:0.00}, crack {crack:0.00}, pebble {pebble:0.00}");
        Assert.Greater(block, 0.5f);
        Assert.Less(pebble, 0.1f);
        Assert.Less(crack, block);
        Assert.Greater(crack, pebble);
    }
}
