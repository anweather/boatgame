// The mends of what gave the game away on the first two islands (#1700): flora lit under the sky it stands in, old stones grey and rounded with their height over the ground known, grass long beside them, planks in the sand and no dearer than before.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WhatGivesItAwayTests
{
    const int StrewnBefore = 6062, ShoresBefore = 15026;
    static RaisedIsland cay;

    static RaisedIsland Cay()
    {
        if (cay != null) return cay;
        cay = new RaisedIsland(new IslandWorld(new IslandOptions(cayMade: true)).Wreck(1), 1);
        foreach (var step in RaisingStep.ByMake) step.Make(cay);
        return cay;
    }

    static float Light(Color c)
    {
        var l = c.linear;
        return 0.2126f * l.r + 0.7152f * l.g + 0.0722f * l.b;
    }

    [Test]
    public void WhatGrowsOnTheShoreIsLitByTheOpenSky()
    {
        foreach (var k in new[] { FloraKind.Naupaka, FloraKind.TreeHeliotrope, FloraKind.TropicalAlmond, FloraKind.BeachMahogany }) Assert.AreEqual(PlantStand.OpenSkyFoot, FloraStand.FootLight(k), k.ToString());
        Assert.IsTrue(FloraStand.Kinds.All(k => FloraStand.FootLight(k) >= IslandPlantStand.FootLight));
    }

    [Test]
    public void ABlackStoneGoesGreyInTheWeatherAndAPaleOneStaysAsItIs()
    {
        var black = new Color(0.18f, 0.17f, 0.17f, 1f);
        Assert.Greater(Light(MadeGround.Weathered(black)), Light(black) * 3f);
        Assert.Less(Light(MadeGround.Weathered(black)), MadeGround.WeatheredLight);
        var chalk = new Color(0.9f, 0.89f, 0.84f, 1f);
        Assert.AreEqual(Light(chalk), Light(MadeGround.Weathered(chalk)), 0.002f);
    }

    [Test]
    public void AStoneIsRoundedInItsLightAndKnowsItsFootAndTheGrassIsLongBesideIt()
    {
        var plan = new IslandWorld().Home(1);
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake.Where(s => s.MakeOrder <= 40)) step.Make(island);
        var g = island.Of<RocksStep.Made>();
        Assert.Greater(g.rocks.rocks.Count, 20);
        int bent = 0;
        foreach (var r in g.rocks.rocks)
        {
            float least = float.MaxValue;
            for (int k = r.first; k < r.first + r.count; k++)
            {
                Assert.AreEqual(1f, g.rocks.normals[k].magnitude, 0.001f);
                Assert.AreEqual(r.kind == IslandRocks.Kind.Column ? 0f : RockKnown.Told(r.shape, r.own), g.rocks.lichens[k].z);
                least = Mathf.Min(least, g.rocks.lichens[k].w);
            }
            Assert.Less(least, 0.05f, "a stone's foot is in the ground");
            for (int k = r.first; k < r.first + r.count; k += 3)
                if ((g.rocks.normals[k] - g.rocks.normals[k + 1]).magnitude > 0.01f) bent++;
        }
        Assert.Greater(bent, g.rocks.tris.Length / 3 / 2);
        Assert.AreEqual(island.n * island.n, g.sheltered.Length);
        Assert.That(g.sheltered.Count(b => b > 0) / (float)g.sheltered.Length, Is.InRange(0.0001f, 0.2f));
    }

    [Test]
    public void ThePlanksLieInTheSandAndCostNoMore()
    {
        var island = Cay();
        var g = island.Of<CayStep.Made>();
        TestContext.Out?.WriteLine($"strewn {g.strewn.Triangles}, shores {g.shore.Triangles}");
        Assert.LessOrEqual(g.strewn.Triangles, StrewnBefore * 1.1f);
        Assert.LessOrEqual(g.shore.Triangles, ShoresBefore * 1.1f);
        var planks = g.strewn.skins.Single(k => k.look == CityLooks.WreckPlank);
        int under = planks.vertices.Count(v => v.y < BeachPlants.GroundAt(island.heights, island.n, island.step, island.plan.half, new Vector2(v.x, v.z)));
        TestContext.Out?.WriteLine($"{under} of {planks.vertices.Count} corners under the sand");
        Assert.That(under / (float)planks.vertices.Count, Is.InRange(0.3f, 0.8f));
        Assert.IsTrue(planks.uvs.All(uv => uv.x is > 0f and < 1f));
    }

    [Test]
    public void AWrecksWoodHasGrainNailHolesAndSandOnIt()
    {
        var wood = KitPaintings.Of(CityLooks.WreckPlank);
        var strip = Enumerable.Range(0, 200).SelectMany(j => Enumerable.Range(0, 40).Select(i => Light(wood.At((i + 0.5f) / 40f / WreckPaint.Strips, j / 200f)))).ToList();
        Assert.Less(strip.Min(), 0.03f, "a nail hole");
        Assert.Greater(strip.Max(), 0.3f, "silver or sand");
    }
}
