// The sound recipes as plain sums (T179): every recipe the sea, the deeds, the world and the names ask for makes the same samples every time, as long as it says, at the top level and never silent or broken; a loop's end runs into its start with no jump.
using System.Collections.Generic;
using NUnit.Framework;

public class RecipesTests
{
    static IEnumerable<SoundRecipe> Every()
    {
        foreach (var r in new[] { SeaRecipes.Wind, SeaRecipes.Sea, SeaRecipes.Hull, SeaRecipes.Rain, SeaRecipes.Motor, SeaRecipes.Creak, SeaRecipes.Whirlpool, SeaRecipes.Landing }) yield return r;
        foreach (var r in new[] { DeedRecipes.Into, DeedRecipes.OutOf, DeedRecipes.Stroke, DeedRecipes.Fill, DeedRecipes.Dip, DeedRecipes.Pull, DeedRecipes.Plunge, DeedRecipes.Thud, DeedRecipes.Knock, DeedRecipes.Splash, DeedRecipes.Under, DeedRecipes.Flap, DeedRecipes.Halyard, DeedRecipes.Line, DeedRecipes.StoneDrags }) yield return r;
        foreach (var set in new[] { DeedRecipes.Sand, DeedRecipes.Boards, DeedRecipes.Creak, DeedRecipes.Bubbles, DeedRecipes.Wade(0), DeedRecipes.Wade(1), DeedRecipes.Wade(2) })
            foreach (var r in set) yield return r;
        foreach (var r in new[] { WorldRecipes.Surf, WorldRecipes.Falls, WorldRecipes.Stream, WorldRecipes.Tern, WorldRecipes.Booby, WorldRecipes.Frigatebird, WorldRecipes.Fire(0) }) yield return r;
        foreach (var (_, r) in AskedRecipes.All) yield return r;
    }

    [Test]
    public void OneCoinFiveCoinsAndAPourAreToldApartByHowLongTheyRing()
    {
        float Rings(string name)
        {
            var clip = System.Array.Find(AskedRecipes.All, r => r.recipe.name == name).recipe.Once();
            float most = 0f, last = 0f;
            foreach (float v in clip) most = UnityEngine.Mathf.Max(most, UnityEngine.Mathf.Abs(v));
            for (int k = 0; k < clip.Length; k++)
                if (UnityEngine.Mathf.Abs(clip[k]) > most * 0.12f) last = k / (float)Noise.Rate;
            return last;
        }
        float one = Rings("Coins: one"), five = Rings("Coins: five"), poured = Rings("Coins: poured");
        TestContext.Out?.WriteLine($"one {one:0.00} s, five {five:0.00} s, poured {poured:0.00} s");
        Assert.Greater(five, one * 1.4f);
        Assert.Greater(poured, five * 1.7f);
    }

    [Test]
    public void EveryRecipeIsTheSameEachTimeAndAsLongAsItSays()
    {
        int n = 0;
        foreach (var r in Every())
        {
            var a = r.Once();
            Assert.AreEqual((int)(r.seconds * Noise.Rate), a.Length, r.name);
            CollectionAssert.AreEqual(a, r.Once(), r.name);
            float peak = 0f;
            foreach (float v in a)
            {
                Assert.IsFalse(float.IsNaN(v) || float.IsInfinity(v), r.name);
                peak = System.Math.Max(peak, System.Math.Abs(v));
            }
            Assert.AreEqual(Noise.Top, peak, 1e-4f, r.name);
            n++;
        }
        Assert.AreEqual(8 + 15 + 21 + 7 + 56 + 8 + 26 + 12, n);
    }

    [Test]
    public void ALoopRunsIntoItsStartWithNoJump()
    {
        foreach (var r in new[] { SeaRecipes.Wind, SeaRecipes.Sea, SeaRecipes.Rain, WorldRecipes.Surf, DeedRecipes.Flap, DeedRecipes.StoneDrags })
        {
            var d = r.Looped();
            float seam = System.Math.Abs(d[0] - d[d.Length - 1]), most = 0f;
            for (int i = 1; i < d.Length; i++) most = System.Math.Max(most, System.Math.Abs(d[i] - d[i - 1]));
            Assert.LessOrEqual(seam, most, r.name);
        }
    }
}
