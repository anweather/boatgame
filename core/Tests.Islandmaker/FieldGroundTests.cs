// The field's test ground (C143's overnight biomes): a brook under its water, a sunken lane, a flat green by the lane for a quarter, fields of several uses with hedges along most of their edges and gaps in them, hedgerow trees and alders, the same every time.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class FieldGroundTests
{
    static readonly FieldGround ground = (FieldGround)TestGrounds.Of(FieldGround.Key);
    static readonly TestGroundScatter scatter = ground.Scatter();

    [Test]
    public void TheBrookRunsUnderItsWaterTheLaneIsSunkAndTheGroundRisesFromTheBrook()
    {
        foreach (var p in new[] { new Vector2(60f, 52f), new Vector2(220f, 42f), new Vector2(300f, 60f) })
            Assert.Less(ground.Height(p.x, p.y), FieldGround.WaterLevel - 0.25f, $"the brook at {p}");
        Assert.Greater(ground.Height(200f, 380f), ground.Height(200f, 120f) + 4f, "the slope rises north from the brook");
        var onLane = new Vector2(250f, 200f);
        var dir = (FieldGround.Lane[6] - FieldGround.Lane[4]).normalized;
        var off = new Vector2(-dir.y, dir.x) * 4.6f;
        float beside = Mathf.Max(ground.Height(onLane.x + off.x, onLane.y + off.y), ground.Height(onLane.x - off.x, onLane.y - off.y));
        Assert.Greater(beside, ground.Height(onLane.x, onLane.y) + 0.5f, "the lane sunk between its banks");
        Assert.AreEqual(ground.Height(123.4f, 56.7f), ground.Height(123.4f, 56.7f), "fixed, no seed");
    }

    [Test]
    public void AGreenOfFlatGrassLiesByTheLaneForAQuarter()
    {
        int flat = 0, all = 0;
        for (float x = FieldGround.Green.x - 12f; x <= FieldGround.Green.x + 12f; x += 2f)
            for (float z = FieldGround.Green.y - 12f; z <= FieldGround.Green.y + 12f; z += 2f)
            {
                if (Vector2.Distance(new Vector2(x, z), FieldGround.Green) > 12f) continue;
                all++;
                if (TestGrounds.Slope(ground, x, z) < 0.08f && TestGrounds.LookAt(ground, x, z).Grass > 0.6f) flat++;
            }
        Assert.Greater(flat, all * 0.9f, "24 m of near-flat grass");
        Assert.Less(ground.FromLane(FieldGround.Green.x, FieldGround.Green.y), 35f, "by the route");
    }

    [Test]
    public void FieldsOfSeveralUsesWithHedgesAlongMostEdgesTreesAndAlders()
    {
        var uses = new HashSet<FieldGround.Use>();
        for (float x = 20f; x < 400f; x += 23f)
            for (float z = 20f; z < 400f; z += 23f)
            {
                ground.Cell(x, z, out _, out _, out var use, out _);
                uses.Add(use);
            }
        Assert.GreaterOrEqual(uses.Count, 5, "worked land of several kinds");
        var count = new Dictionary<TestSpecies, int>();
        int shrubs = 0;
        foreach (var t in scatter.trees)
        {
            Assert.Greater(t.foot.y, FieldGround.WaterLevel - 0.1f, "never in the water");
            if (t.kind == TestTreeKind.Hedge) shrubs++;
            else count[t.species] = count.TryGetValue(t.species, out int c) ? c + 1 : 1;
        }
        TestContext.Out?.WriteLine($"{shrubs} hedge shrubs; trees {string.Join(", ", count)}; {scatter.stones.Count} stones, {scatter.tufts.Count} tufts");
        Assert.Greater(shrubs, 1500, "hedges");
        Assert.Greater(count.GetValueOrDefault(TestSpecies.Oak), 20, "hedgerow oaks");
        Assert.Greater(count.GetValueOrDefault(TestSpecies.Alder), 10, "alders by the brook");
        int gaps = 0, hedged = 0;
        for (float x = 0f; x < 400f; x += 1f)
        {
            float z = 150f;
            var cell = ground.Cell(x, z, out _, out float edge, out _, out _);
            if (edge > 0.6f) continue;
            if (ground.Hedged(x, z, cell, edge)) hedged++;
            else gaps++;
        }
        Assert.Greater(hedged, gaps, "most edges hedged");
    }
}
