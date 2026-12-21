// A scene shifted from the world (F38) sees the world as it is: with the scene's origin 101 km east and 25 km north, the islands near a scene's place are the world's near its world place, each at its place in the scene with the same ground under the same scene places; the whirlpools round a scene's place are the world's, carrying the water the same way at the same moment; the steady currents round a scene's place are the world's, a stream carrying the same way at the same speed; and with no shift every place is the world's.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class WorldShiftTests
{
    const int Seed = 1;
    static readonly Vector2 By = new Vector2(101000f, 25000f);

    [TearDown]
    public void Unshift() => World.ShiftTo(Vector2.zero);

    [Test]
    public void WithNoShiftAScenePlaceIsTheWorldPlace()
    {
        var at = new Vector2(1234.5f, -678.25f);
        Assert.AreEqual(at, World.Of(at));
        Assert.AreEqual(at, World.InScene(at));
    }

    [Test]
    public void TheIslandsNearASceneHaveTheWorldsGroundAtTheirScenePlaces()
    {
        var world = new List<IslandPlan>();
        var scene = new List<IslandPlan>();
        var place = By + new Vector2(300f, -200f);
        IslandPlan.Near(Seed, place, 12000f, world);
        World.ShiftTo(By);
        IslandPlan.Near(Seed, World.InScene(place), 12000f, scene);
        TestContext.Out?.WriteLine($"{world.Count} islands within 12 km of ({place.x:0}, {place.y:0}) in the world, {scene.Count} near its place in the scene");
        Assert.Greater(world.Count, 0);
        Assert.AreEqual(world.Count, scene.Count);
        for (int i = 0; i < world.Count; i++)
        {
            Assert.AreEqual(world[i].seed, scene[i].seed);
            Assert.Less((scene[i].centre - (world[i].centre - By)).magnitude, 0.01f);
            for (int k = 0; k < 8; k++)
            {
                var off = IslandPlan.Compass(k * 45f) * world[i].radius * 0.6f;
                Assert.AreEqual(world[i].Height(world[i].centre + off), scene[i].Height(scene[i].centre + off), 0.01f);
            }
        }
    }

    [Test]
    public void TheWhirlpoolsRoundASceneAreTheWorldsInTheScene()
    {
        var home = IslandPlan.Home(Seed).DockHead;
        var found = new List<Whirlpool>();
        Whirlpools.Near(Seed, home, 8000f, found);
        Assume.That(found.Count, Is.GreaterThan(0));
        var pool = found[0].centre + new Vector2(40f, 25f);
        var by = new Vector2(Mathf.Round(home.x / 1000f) * 1000f + 3000f, Mathf.Round(home.y / 1000f) * 1000f - 2000f);
        var inWorld = new WhirlpoolWaters();
        inWorld.Around(Seed, pool);
        var world = inWorld.Flow(new Vector3(pool.x, 0f, pool.y), 1234.0);
        World.ShiftTo(by);
        var inScene = new WhirlpoolWaters();
        var scenePool = World.InScene(pool);
        inScene.Around(Seed, scenePool);
        var scene = inScene.Flow(new Vector3(scenePool.x, 0f, scenePool.y), 1234.0);
        TestContext.Out?.WriteLine($"beside the whirlpool at ({found[0].centre.x:0}, {found[0].centre.y:0}): {world.magnitude:0.00} m/s in the world, {scene.magnitude:0.00} m/s in a scene shifted by ({by.x:0}, {by.y:0})");
        Assert.Greater(world.magnitude, 0.01f);
        Assert.Less((world - scene).magnitude, 0.001f);
    }

    [Test]
    public void TheCurrentsRoundASceneAreTheWorlds()
    {
        var inWorld = new SeaCurrentWaters();
        var place = Vector2.zero;
        var world = Vector3.zero;
        for (float z = -9000f; z <= 9000f; z += 500f)
        {
            var at = new Vector2(20000f, z);
            inWorld.Around(Seed, at);
            var f = inWorld.Flow(new Vector3(at.x, 0f, at.y));
            if (f.magnitude > world.magnitude) { world = f; place = at; }
        }
        var by = new Vector2(Mathf.Round(place.x / 1000f) * 1000f - 2000f, Mathf.Round(place.y / 1000f) * 1000f + 1000f);
        World.ShiftTo(by);
        var inScene = new SeaCurrentWaters();
        var scenePlace = World.InScene(place);
        inScene.Around(Seed, scenePlace);
        var scene = inScene.Flow(new Vector3(scenePlace.x, 0f, scenePlace.y));
        TestContext.Out?.WriteLine($"the current at ({place.x:0}, {place.y:0}): {world.magnitude:0.00} m/s in the world, {scene.magnitude:0.00} m/s in a scene shifted by ({by.x:0}, {by.y:0})");
        Assert.Greater(world.magnitude, 0.3f);
        Assert.Less((world - scene).magnitude, 0.001f);
    }
}
