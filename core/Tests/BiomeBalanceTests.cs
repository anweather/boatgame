// The biomes' balance over the world (D29): every biome holds within half and twice its share of the world's islands, and the islands nearest home are ordinary ones (strangeness low).
using System.Collections.Generic;
using NUnit.Framework;

public class BiomeBalanceTests
{
    [Test]
    public void EveryBiomeHoldsAboutItsShare()
    {
        var counts = new Dictionary<string, int>();
        int all = 0;
        for (int j = -10; j < 10; j++)
            for (int i = -20; i < 20; i++)
            {
                if ((i == 0 && j == 0) || IslandPlan.For(1, i, j) == null) continue;
                var id = IslandRecipe.Roll(1, i, j).biome.id;
                counts[id] = counts.TryGetValue(id, out var n) ? n + 1 : 1;
                all++;
            }
        float shares = 0f;
        foreach (var b in Biomes.All) shares += b.share;
        foreach (var b in Biomes.All)
        {
            float fair = all * b.share / shares;
            counts.TryGetValue(b.id, out var got);
            Assert.That(got, Is.InRange(fair * 0.5f, fair * 2f), b.id);
        }
    }

    [Test]
    public void HomesNeighboursAreOrdinary()
    {
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
            {
                if ((i == 0 && j == 0) || IslandPlan.For(1, i, j) == null) continue;
                Assert.Less(IslandRecipe.Roll(1, i, j).biome.strangeness, 0.3f, $"({i},{j})");
            }
    }
}
