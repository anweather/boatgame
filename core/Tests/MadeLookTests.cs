using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A generated island tells the game what its ground looks like (K16): the biome's look of each of its grounds, and of the ground at a point, through the islands' plan's face for made ground, so the raising and the far view can colour it by its biome without knowing the island maker.
[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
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

    [Test]
    public void TheGroundOnTheMeshsGridIsTheMakersGround()
    {
        MadeIslands.Use();
        var gorge = new Vector2(29635f, 260f);
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, gorge, 100f, near);
        var plan = near.Find(p => (p.centre - gorge).magnitude < 1f);
        Assert.That(plan, Is.Not.Null);
        var ground = (MadeGround)plan.made;
        int n = plan.GridPoints(out float step);
        int asked = 0, same = 0, wet = 0, sea = 0, land = 0;
        for (int j = 0; j < n; j += 3)
            for (int i = 0; i < n; i += 3)
            {
                var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
                var exact = MadeGround.LookOf(ground.shape.GroundAt(local, step));
                var read = ground.GroundAt(local);
                asked++;
                if (read == exact) same++;
                Assert.That(read == MadeLook.Sea, Is.EqualTo(exact == MadeLook.Sea), $"sea or land at {local}");
                Assert.That(read == MadeLook.Lake, Is.EqualTo(exact == MadeLook.Lake), $"a lake at {local}");
                var drawn = MadeLooks.Drawn(ground, local, out bool water);
                if (water) wet++;
                if (read == MadeLook.Sea) sea++;
                else land++;
                Assert.That(drawn.a, Is.EqualTo(read == MadeLook.Sea ? 0f : 1f));
                Assert.That(drawn, Is.EqualTo(new Color(ground.Look(read).linear.r, ground.Look(read).linear.g, ground.Look(read).linear.b, drawn.a)));
            }
        TestContext.Out?.WriteLine($"{asked} points: {same} the maker's own ground, {land} land, {sea} sea, {wet} river or lake");
        Assert.That(same, Is.GreaterThan(asked * 0.97f), "the grid's ground is the maker's but for a cliff's edge");
        Assert.That(wet, Is.GreaterThan(0), "the gorge island's river is drawn as water");
        Assert.That(land, Is.GreaterThan(0));
        Assert.That(ground.Look(MadeLook.Sea), Is.EqualTo(Biomes.DeepWater.colour));
        foreach (MadeLook look in System.Enum.GetValues(typeof(MadeLook)))
            Assert.That(MadeGround.LookOf(MadeGround.GroundOf(look)), Is.EqualTo(look));
    }
}
