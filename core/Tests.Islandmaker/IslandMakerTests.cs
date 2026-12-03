// The island maker (D26): the same square always makes the same island, every biome's islands have a landing reached from the open sea, a beach is sand you can walk up, and the world's islands are cold toward the ice wall, warm toward the sand coast and stranger the farther from home.
using NUnit.Framework;
using UnityEngine;

public class IslandMakerTests
{
    [Test]
    public void TheSameSquareMakesTheSameIsland()
    {
        var a = IslandMaker.For(1, 3, -2);
        var b = IslandMaker.For(1, 3, -2);
        Assert.AreEqual(a.recipe.Line(), b.recipe.Line());
        for (int k = 0; k < 50; k++)
        {
            var p = new Vector2(k * 13f - 300f, k * 7f - 150f);
            Assert.AreEqual(a.Height(p), b.Height(p));
        }
    }

    [Test]
    public void MirroredSquaresMakeDifferentIslands()
    {
        Assert.AreNotEqual(IslandRecipe.Roll(1, -19, 1).seed, IslandRecipe.Roll(1, 19, -1).seed);
    }

    [Test]
    public void EveryBiomesIslandsHaveALanding()
    {
        foreach (var b in Biomes.All)
            for (int k = 0; k < 6; k++)
            {
                var shape = IslandMaker.Fitted(IslandRecipe.Of(b, 1000 + k * 37), out _);
                var landings = IslandCheck.Landings(shape);
                Assert.Greater(landings.Count, 0, shape.recipe.Line());
                var l = landings[0];
                var inland = l.shore - IslandShape.Compass(l.bearing) * 8f;
                Assert.That(shape.Height(inland), Is.InRange(0f, IslandCheck.HighestBeach), shape.recipe.Line());
            }
    }

    [Test]
    public void EveryBiomeNamesABeachAndALowGround()
    {
        foreach (var b in Biomes.All)
        {
            Assert.IsNotNull(b.beach, b.id);
            Assert.IsNotNull(b.low, b.id);
            Assert.Greater(b.forms.Length, 0, b.id);
            Assert.Greater(b.goods.Length, 0, b.id);
        }
    }

    [Test, Category("Smoke")]
    public void TheNorthIsColdTheSouthWarmAndTheFarStrange()
    {
        float north = 0f, south = 0f, near = 0f, far = 0f;
        for (int i = -3; i <= 3; i++)
        {
            north += IslandRecipe.Roll(1, i, 9).warmth;
            south += IslandRecipe.Roll(1, i, -10).warmth;
            near += IslandRecipe.Roll(1, i, 1).strangeness;
            far += IslandRecipe.Roll(1, i + 17, 1).strangeness;
        }
        Assert.Less(north, south);
        Assert.Less(near, far);
    }

    [Test]
    public void AReefHasAGapOffTheFirstBeach()
    {
        foreach (var b in Biomes.All)
        {
            var r = IslandRecipe.Of(b, 4242);
            r.reef = ReefKind.Barrier;
            r.reefOut = 120f;
            var shape = new IslandShape(r);
            var way = IslandShape.Compass(shape.beachBearings[0]);
            float shoalest = float.MinValue;
            for (float t = r.Reach; t > 0f; t -= 2f)
            {
                float h = shape.Height(way * t, out float inland, out _);
                if (h > 0f) break;
                if (-inland > IslandCheck.LastStretch) shoalest = Mathf.Max(shoalest, h);
            }
            Assert.Less(shoalest, -IslandCheck.Draft, b.id);
        }
    }
}
