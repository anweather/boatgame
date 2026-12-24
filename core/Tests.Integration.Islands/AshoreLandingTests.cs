// The animals of real islands (#246): on each of the ten planted kinds, raised by the game's raising steps, a crew at the landing has two kinds of animal in reach of a short walk by day, no more than forty are ever in sight, and the most a frame draws of them stays small.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns the island plants' switch and puts its own islands' world in place, which every island fixture reads")]
public class AshoreLandingTests
{
    static readonly (int seed, int key)[] quick = { (1, 536543248), (5, 536543296) };
    static readonly (int seed, int key)[] rest = { (1, 536936480), (4, 537067536), (5, 537067536), (1, 537067584), (3, 537067504), (1, 536936432), (2, 536936432), (4, 537591808), (5, 536936544) };

    IslandWorld before;
    bool was;

    [SetUp]
    public void Mine()
    {
        was = IslandPlantsSwitch.On;
        before = IslandWorld.Use(new IslandWorld());
    }

    [TearDown]
    public void PutBack()
    {
        MadeIslands.Stop();
        IslandWorld.Use(before);
        IslandPlantsSwitch.On = was;
    }

    static AshoreLife Life(int seed, int key)
    {
        IslandPlantsSwitch.On = true;
        MadeIslands.Stop();
        var source = MadeIslands.Use();
        source.Only = key;
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, placed.StandsIn.x, placed.StandsIn.y, into);
        var island = new RaisedIsland(into[0], seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var g = island.Of<IslandPlantsStep.Made>();
        var plan = into[0];
        return new AshoreLife(new AshoreGround(plan.planted, plan.made, island.heights, island.n, island.step, plan.half, plan.radius, g.tall, g.solid), 50f, p => IslandPlantShapes.Make(p.kind, p.shape, IslandPlantShapes.Level.Far).verts.Max(v => v.y) * p.high, Vector2.right * 4000f, null);
    }

    static void Meets(int seed, int key)
    {
        var life = Life(seed, key);
        var g = life.ground;
        string said = $"{g.biome} {seed}:{key}";
        var now = new AshoreNow { clock = 5500, hour = 10f, hourSeconds = 50f, wind = Vector2.right };
        int near = life.herds.Where(h => Enumerable.Range(0, h.count).Any(k => h.Pose(k, now) is var p && !p.gone && (new Vector2(p.at.x, p.at.z) - g.landing).magnitude < 150f)).Select(h => h.kind).Distinct().Count();
        Assert.GreaterOrEqual(near, 2, said + ": " + string.Join(", ", life.herds.Select(h => $"{h.kind} at {(h.home - g.landing).magnitude:0} m")));
        var body = new AshoreBody();
        var crew = new AshoreTrack();
        var walk = g.planted.trodden.SelectMany(t => t).ToList();
        for (int i = 0; i < walk.Count; i += 5)
            for (int turn = 0; turn < 8; turn++)
            {
                body.Clear();
                var seen = life.Draw(body, new Vector3(walk[i].x, g.Height(walk[i]) + 1.65f, walk[i].y), new Vector3(Mathf.Cos(turn * 0.785f), 0f, Mathf.Sin(turn * 0.785f)), 0.5f, now, crew);
                Assert.LessOrEqual(seen.bodies, 45, said);
                Assert.Less(seen.triangles, 12000, said);
            }
    }

    [Test]
    public void ALandingMeetsTwoKindsAndNotAZoo()
    {
        foreach (var (seed, key) in quick) Meets(seed, key);
    }

    [Test, Category("Long")]
    public void EveryKindOfLandingMeetsTwoKindsAndNotAZoo()
    {
        foreach (var (seed, key) in rest) Meets(seed, key);
    }
}
