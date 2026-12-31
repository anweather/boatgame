// The island maker (D26): the same square always makes the same island, every biome's islands have a landing reached from the open sea, a beach is sand you can walk up, and the world's islands are cold toward the ice wall, warm toward the sand coast and stranger the farther from home.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandMakerTests
{
    [Test]
    public void TheIslandsWhoseBeachesAreCalledShingleOrPebblesHaveStones()
    {
        foreach (var biome in Biomes.All)
            Assert.That(biome.stonyBeach, Is.EqualTo(biome.beach.name.Contains("shingle") || biome.beach.name.Contains("pebbles")), biome.id);
    }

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

    const int MiddleSeeds = 20, RingBearings = 72;
    const float SpokeLeast = 0.25f;
    const int MostTurns = 4;
    static readonly float[] MiddleRings = { 1f, 2f, 4f };

    [Test]
    public void NoIslandsGroundIsSpokedRoundItsMiddle()
    {
        var spoked = new List<string>();
        var scales = new[] { IslandScale.Islet, IslandScale.Small, IslandScale.Medium, IslandScale.Large, IslandScale.Huge };
        foreach (var b in Biomes.All)
            foreach (var scale in scales)
                for (int k = 0; k < MiddleSeeds; k++)
                    Spoked(new IslandShape(IslandRecipe.Of(b, 3000 + k * 41, scale)), spoked);
        Spoked(PlanExport.Bare(PlanExport.Island(13, "bone", out _)), spoked);
        Assert.IsEmpty(spoked, string.Join("\n", spoked));
    }

    static void Spoked(IslandShape shape, List<string> spoked)
    {
        foreach (float r in MiddleRings)
        {
            int turns = Turns(shape, r);
            if (turns > MostTurns) spoked.Add($"{shape.recipe.Line()}: {turns} rises and falls on the ring of {r} m round its middle");
        }
    }

    public static int Turns(IslandShape shape, float r)
    {
        var heights = new float[RingBearings];
        for (int k = 0; k < RingBearings; k++) heights[k] = shape.Height(IslandShape.Compass(k * 360f / RingBearings) * r);
        if (heights.Max() < 0f) return 0;
        int lowest = 0;
        for (int k = 1; k < RingBearings; k++)
            if (heights[k] < heights[lowest]) lowest = k;
        int turns = 0;
        bool rising = true;
        float extreme = heights[lowest];
        for (int n = 1; n <= RingBearings; n++)
        {
            float h = heights[(lowest + n) % RingBearings];
            if (rising ? h > extreme : h < extreme) extreme = h;
            else if (Mathf.Abs(h - extreme) > SpokeLeast)
            {
                turns++;
                rising = !rising;
                extreme = h;
            }
        }
        return rising ? turns : turns + 1;
    }
}
