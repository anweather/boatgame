// The shapes of an ordinary island's plants (#202): every kind a rule plants, every mark of its paths and everything at a view or a camp, has its shapes at three levels, each lighter than the one before, made the same twice, whole numbers all, standing on its foot and no wider than its square is drawn for.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandPlantShapesTests
{
    static IEnumerable<(IslandPlant kind, int shape)> Planted()
    {
        foreach (string biome in PlantRules.Biomes)
            foreach (var rule in PlantRules.Of(biome))
                for (int s = 0; s < rule.shapes; s++) yield return (rule.kind, rule.firstShape + s);
        foreach (var mark in new[] { IslandPlant.Cairn, IslandPlant.StepLog, IslandPlant.LaidBranch })
            for (int s = 0; s < 2; s++) yield return (mark, s);
        foreach (var (rest, shape) in new[] { (IslandPlant.Hearth, 0), (IslandPlant.WindWall, 0), (IslandPlant.Seat, 0), (IslandPlant.Seat, 1), (IslandPlant.Seat, 2), (IslandPlant.DesertRose, 0), (IslandPlant.IceWindow, 0), (IslandPlant.LightningTree, 2), (IslandPlant.WarmPools, 0), (IslandPlant.NailStone, 0), (IslandPlant.JawGate, 0), (IslandPlant.ShutEye, 0), (IslandPlant.RainClam, 0), (IslandPlant.GiantCap, 3), (IslandPlant.LanternTree, 2), (IslandPlant.WindFlutes, 0), (IslandPlant.EggSeat, 0) })
            yield return (rest, shape);
    }

    [Test]
    public void EveryShapeHasThreeLevelsEachLighter()
    {
        foreach (var (kind, shape) in Planted().Distinct())
        {
            var tris = new List<int>();
            foreach (IslandPlantShapes.Level level in Enum.GetValues(typeof(IslandPlantShapes.Level)))
            {
                var made = IslandPlantShapes.Make(kind, shape, level);
                string said = $"{kind} {shape} {level}";
                Assert.Greater(made.tris.Count, 0, said);
                Assert.AreEqual(made.verts.Count, made.normals.Count, said);
                Assert.AreEqual(made.verts.Count, made.colors.Count, said);
                Assert.Less(made.tris.Max(), made.verts.Count, said);
                Assert.IsTrue(made.verts.All(v => !float.IsNaN(v.x + v.y + v.z)), said);
                float reach = IslandPlantShapes.ReachOf(kind);
                Assert.IsTrue(made.verts.All(v => Mathf.Abs(v.x) <= reach && Mathf.Abs(v.z) <= reach && v.y >= -reach * 0.5f && v.y <= reach * 2f), $"{said} out of its bounds, {reach} m: {made.verts.Max(v => Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.z)))} wide, {made.verts.Max(v => v.y)} high");
                if (level != IslandPlantShapes.Level.Far) Assert.Less(made.verts.Min(v => v.y), 0.25f, said + " floats");
                CollectionAssert.AreEqual(made.verts, IslandPlantShapes.Make(kind, shape, level).verts, said);
                tris.Add(made.tris.Count / 3);
            }
            Assert.LessOrEqual(tris[1], tris[0], $"{kind} {shape}");
            Assert.LessOrEqual(tris[2], tris[1], $"{kind} {shape}");
        }
    }

    [Test]
    public void EachLevelShowsFartherThanTheLast()
    {
        foreach (var (kind, _) in Planted().Distinct())
        {
            var to = IslandPlantShapes.LevelsOf(kind);
            Assert.Less(to.whole, to.low, kind.ToString());
            Assert.Less(to.low, to.far, kind.ToString());
        }
    }

    [Test]
    public void WhatIsSeenFartherThanTheSquaresIsLaidWithTheIsland()
    {
        foreach (string biome in PlantRules.Biomes)
            foreach (var rule in PlantRules.Of(biome))
                Assert.IsTrue(PlantSquares.Stands(rule) || IslandPlantShapes.LevelsOf(rule.kind).far <= PlantSquares.Near, $"{biome}: {rule.kind} is seen from {IslandPlantShapes.LevelsOf(rule.kind).far} m");
    }

    [Test]
    public void ACutTaroIsTheSamePlantWithAPlaceOnTheSheetForEveryCorner([Values(0, 1)] int shape, [Values] IslandPlantShapes.Level level)
    {
        var cut = IslandPlantShapes.CutTaro(shape, level);
        Assert.AreEqual(cut.verts.Count, cut.cut.Count);
        Assert.AreEqual(cut.verts.Count, cut.sway.Count);
        Assert.AreEqual(0, IslandPlantShapes.Make(IslandPlant.Taro, shape, level).cut.Count);
        Assert.LessOrEqual(cut.Tris, level == IslandPlantShapes.Level.Whole ? 80 : 30);
        float reach = IslandPlantShapes.ReachOf(IslandPlant.Taro);
        foreach (var v in cut.verts) Assert.Less(v.magnitude, reach);
    }
}
