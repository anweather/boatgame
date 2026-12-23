// The world's climate as a sailor meets it (D31, D26): colder the farther north and warmer the farther south, every seed; the lands stranger the farther from home, round the world's seam as much as short of it; and an island's bounds hold all that is drawn of it, its reef and the land grown round a city too.
using NUnit.Framework;
using UnityEngine;

public class WorldClimateTests
{
    [Test]
    public void ItIsColderAllTheWayNorthAndWarmerAllTheWaySouth()
    {
        Assert.AreEqual(IslandRecipe.HomeWarmth, IslandRecipe.WarmthAt(0f), 1e-6f);
        Assert.AreEqual(0f, IslandRecipe.WarmthAt(World.North), 1e-4f, "at the ice wall");
        Assert.AreEqual(1f, IslandRecipe.WarmthAt(World.South), 1e-4f, "at the southern edge");
        for (float z = World.South; z + 2000f <= World.North; z += 2000f)
            Assert.Greater(IslandRecipe.WarmthAt(z), IslandRecipe.WarmthAt(z + 2000f), $"{z} m north of home");
    }

    [Test]
    public void TheLandsAreStrangerTheFartherFromHomeEveryWay()
    {
        foreach (var way in new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right, new Vector2(0.6f, 0.8f) })
        {
            float last = IslandRecipe.StrangenessAt(0f, 0f);
            Assert.AreEqual(IslandRecipe.HomeCalm, last, 1e-6f);
            for (float d = 5000f; d < World.Around * 0.5f - 5000f; d += 5000f)
            {
                float now = IslandRecipe.StrangenessAt(way.x * d, way.y * d);
                Assert.Greater(now, last, $"{d} m out along {way}");
                last = now;
            }
        }
        Assert.AreEqual(IslandRecipe.StrangenessAt(-10000f, 0f), IslandRecipe.StrangenessAt(World.Around - 10000f, 0f), 1e-4f, "ten kilometres west of home is ten kilometres, whichever way it is counted");
    }

    [Test]
    public void ASeedsClimateFollowsItsPlaceWithOnlyAShareOfItsOwn()
    {
        for (int seed = 1; seed <= 5; seed++)
            for (int j = -9; j <= 8; j++)
            {
                float warm = 0f;
                for (int i = -10; i < 10; i++)
                {
                    var c = IslandRecipe.ClimateOf(seed, i, j);
                    foreach (float part in new[] { c.x, c.y, c.z }) Assert.That(part, Is.InRange(0f, 1f));
                    Assert.That(c.x, Is.EqualTo(IslandRecipe.WarmthAt(j * IslandRecipe.Square)).Within(0.0751f), $"seed {seed}, square {i}, {j}");
                    warm += c.x / 20f;
                }
                Assert.That(warm, Is.EqualTo(IslandRecipe.WarmthAt(j * IslandRecipe.Square)).Within(0.04f), "neither warmer nor colder on the whole");
            }
    }

    [Test]
    public void TheWetAndTheDryLandsLieInBroadBeltsNotSquareBySquare()
    {
        float next = 0f, far = 0f;
        int n = 0;
        for (float x = -90000f; x < 90000f; x += 3000f, n++)
        {
            float here = IslandRecipe.Broad(1, x, 12000f, 3);
            Assert.That(here, Is.InRange(-1f, 1f));
            next += Mathf.Abs(IslandRecipe.Broad(1, x + 3000f, 12000f, 3) - here);
            far += Mathf.Abs(IslandRecipe.Broad(1, x + 45000f, 12000f, 3) - here);
        }
        Assert.Less(next / n, 0.2f, "one square is near as wet as the next");
        Assert.Greater(far / n, next / n * 2f, "and a far one is not");
    }

    [Test]
    public void AnIslandsBoundsHoldItsReefAndWhatIsGrownRoundIt()
    {
        foreach (var biome in Biomes.All)
            for (int seed = 1; seed <= 12; seed++)
            {
                var r = IslandRecipe.Of(biome, seed, (IslandScale)(1 + seed % 5));
                Assert.GreaterOrEqual(r.Reach, r.LandReach + (r.reef != ReefKind.None ? r.reefOut + r.reefWidth : 0f), $"{biome.id} {seed}: its reef cut off");
                Assert.That(r.beaches, Is.GreaterThanOrEqualTo(1), $"{biome.id} {seed} has no beach");
                if (r.scale == IslandScale.Islet) Assert.LessOrEqual(r.peak, r.radius * 0.6f, $"{biome.id} {seed}: an islet like a needle");
                r.grownX = 400f;
                r.grownRadius = 700f;
                r.grownStretch = 1.3f;
                r.grownRough = 0.2f;
                Assert.GreaterOrEqual(r.LandReach, 400f + 700f * 1.3f, $"{biome.id} {seed}: grown land outside its reach");
                Assert.Greater(r.Reach, r.LandReach);
            }
    }
}
