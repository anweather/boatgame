using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A generated island tells the game what its ground looks like (K16): the biome's look of each of its grounds, and of the ground at a point, through the islands' plan's face for made ground, so the raising and the far view can colour it by its biome without knowing the island maker.
public class MadeLookTests
{
    [TearDown]
    public void Stop() => MadeIslands.Stop();

    [Test]
    public void TheGreenDownsTellTheirBiomesLooks()
    {
        MadeIslands.Use();
        var city = new Vector2(-11471f, 18858f);
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, city, 100f, near);
        var plan = near.Find(p => (p.centre - city).magnitude < 1f);
        Assert.That(plan, Is.Not.Null);
        var ground = (MadeGround)plan.made;
        var biome = ground.shape.recipe.biome;
        Assert.That(ground.Look(MadeLook.Beach), Is.EqualTo(biome.beach.colour));
        Assert.That(ground.Look(MadeLook.Low), Is.EqualTo(biome.low.colour));
        Assert.That(ground.Look(MadeLook.High), Is.EqualTo(biome.Look(IslandGround.High).colour));
        Assert.That(ground.Look(MadeLook.Cliff), Is.EqualTo(biome.Look(IslandGround.Cliff).colour));
        Assert.That(ground.LookAt(new Vector2(plan.half + 3000f, 0f)), Is.EqualTo(Biomes.DeepWater.colour));
        var land = new HashSet<Color>();
        foreach (IslandGround g in System.Enum.GetValues(typeof(IslandGround)))
            if (g != IslandGround.Deep && g != IslandGround.Shallows && g != IslandGround.Reef) land.Add(biome.Look(g).colour);
        Assert.That(land, Does.Contain(ground.LookAt(Vector2.zero)), "the island's middle is one of its biome's land looks");
        Assert.That(ground.Peak, Is.GreaterThan(1f));
    }
}
