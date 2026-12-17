// How a square's biome is drawn (D31): the shares the decision names, a fit raised to the 12th power times the world's balance, the balance worked out once a world and bringing each biome's expected part of the world to its share, and the seed's roll drawing a biome in proportion to its weight.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BiomeChoiceTests
{
    const int Seed = 1;

    static Biome Named(string id) => Biomes.All.Single(b => b.id == id);

    [Test]
    public void TheSharesAreTheDecisions()
    {
        var more = new[] { "palms", "downs", "pines", "moor" };
        var less = new[] { "giant", "geode", "glass", "rust" };
        foreach (var b in Biomes.All)
        {
            float want = more.Contains(b.id) ? 1.4f : less.Contains(b.id) ? 0.7f : 1f;
            Assert.AreEqual(want, b.share, 1e-6f, b.id);
        }
    }

    [Test]
    public void AWeightIsTheFitToTheTwelfthPowerTimesTheWorldsBalance()
    {
        Assert.AreEqual(12f, BiomeChoice.Sharp);
        Assert.AreEqual(12, BiomeChoice.Rounds);
        var balance = BiomeChoice.Balance(Seed);
        var climates = new[] { new Vector3(0.5f, 0.5f, 0.2f), new Vector3(0.85f, 0.7f, 0.05f), new Vector3(0.1f, 0.3f, 0.6f) };
        foreach (var c in climates)
            for (int b = 0; b < Biomes.All.Length; b++)
            {
                float want = Mathf.Pow(Biomes.All[b].Fit(c.x, c.y, c.z), 12f) * balance[b];
                Assert.AreEqual(want, BiomeChoice.Weight(Seed, b, c.x, c.y, c.z), Mathf.Abs(want) * 1e-4f + 1e-30f, $"{Biomes.All[b].id} at {c}");
            }
    }

    [Test]
    public void TheBalanceIsWorkedOutOnceAWorld()
    {
        Assert.AreSame(BiomeChoice.Balance(Seed), BiomeChoice.Balance(Seed));
        Assert.AreEqual(Biomes.All.Length, BiomeChoice.Balance(Seed).Length);
        foreach (var x in BiomeChoice.Balance(Seed)) Assert.Greater(x, 0f);
    }

    [Test]
    public void TheBalanceBringsEachBiomesExpectedPartOfTheWorldNearItsShare()
    {
        var balance = BiomeChoice.Balance(Seed);
        int count = Biomes.All.Length;
        var expected = new double[count];
        int squares = 0;
        int west = -World.SquaresAround / 2, south = -World.SquaresNorthSouth / 2;
        for (int j = south; j < south + World.SquaresNorthSouth; j++)
            for (int i = west; i < west + World.SquaresAround; i++)
            {
                var c = IslandRecipe.ClimateOf(Seed, i, j);
                var w = new double[count];
                double total = 0;
                for (int b = 0; b < count; b++) total += w[b] = Mathf.Pow(Biomes.All[b].Fit(c.x, c.y, c.z), 12f) * balance[b] + 1e-12 * balance[b];
                for (int b = 0; b < count; b++) expected[b] += w[b] / total;
                squares++;
            }
        float shares = Biomes.All.Sum(b => b.share);
        for (int b = 0; b < count; b++)
        {
            double want = Biomes.All[b].share / shares * squares;
            Assert.That(expected[b], Is.InRange(want * 0.8, want * 1.25), $"{Biomes.All[b].id}: {expected[b]:0.0} squares expected, its share {want:0.0}");
        }
    }

    [Test]
    public void TheRollDrawsEachBiomeInProportionToItsWeight()
    {
        const int rolls = 20000;
        var climates = new[] { new Vector3(0.6f, 0.6f, 0.3f), new Vector3(0.8f, 0.4f, 0.6f), new Vector3(0.3f, 0.8f, 0.15f) };
        foreach (var c in climates)
        {
            var weights = Enumerable.Range(0, Biomes.All.Length).Select(b => BiomeChoice.Weight(Seed, b, c.x, c.y, c.z)).ToArray();
            float total = weights.Sum();
            var drawn = new Dictionary<string, int>();
            for (int r = 0; r < rolls; r++)
            {
                var b = BiomeChoice.Draw(Seed, c.x, c.y, c.z, (r + 0.5f) / rolls);
                drawn[b.id] = drawn.TryGetValue(b.id, out var n) ? n + 1 : 1;
            }
            for (int b = 0; b < Biomes.All.Length; b++)
            {
                drawn.TryGetValue(Biomes.All[b].id, out var got);
                Assert.AreEqual(weights[b] / total, got / (float)rolls, 2f / rolls, $"{Biomes.All[b].id} at {c}");
            }
        }
    }

    [Test]
    public void TheSameRollInTheSameWorldDrawsTheSameBiome()
    {
        for (float roll = 0f; roll < 1f; roll += 0.037f)
            Assert.AreSame(BiomeChoice.Draw(Seed, 0.55f, 0.5f, 0.4f, roll), BiomeChoice.Draw(Seed, 0.55f, 0.5f, 0.4f, roll), $"roll {roll}");
    }

    [Test]
    public void ClimateDecidesWhereABiomeLives()
    {
        foreach (var name in new[] { "palms", "ice", "glass", "moor" })
        {
            var own = Named(name);
            int b = System.Array.IndexOf(Biomes.All, own);
            var home = new Vector3(own.warmth, own.wetness, own.strangeness);
            var far = new Vector3(1f - own.warmth, 1f - own.wetness, 1f - own.strangeness);
            Assert.Greater(BiomeChoice.Weight(Seed, b, home.x, home.y, home.z), BiomeChoice.Weight(Seed, b, far.x, far.y, far.z) * 1000f, name);
        }
    }
}
