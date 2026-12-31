// The islands' plants with a drawn edge (#1709): every kind a sheet has a picture for has its shape at three levels, each lighter than the last, every corner with a place on the sheet and a normal, on its foot, no wider than its square is drawn, about as tall as the plant it stands for, its trunk where that plant's is; the plain plant that every rule reads is left as it was.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandPlantShapesLeafedTests
{
    static IEnumerable<(IslandPlant kind, int shape, LeafSheet sheet)> Leafed()
    {
        var seen = new HashSet<(IslandPlant, int, LeafSheet)>();
        foreach (string biome in PlantRules.Biomes)
            if (IslandLeaves.Of(biome) is { } sheet)
                foreach (var rule in PlantRules.Of(biome))
                    for (int s = 0; s < rule.shapes; s++)
                        if (IslandPlantShapes.Leafs(rule.kind, sheet) && seen.Add((rule.kind, rule.firstShape + s, sheet))) yield return (rule.kind, rule.firstShape + s, sheet);
        for (int s = 0; s < 5; s++) yield return (IslandPlant.BrowsedTree, s, LeafSheet.Jungle);
    }

    [Test]
    public void EveryLeafedShapeIsWholeAtThreeLevelsEachLighter()
    {
        foreach (var (kind, shape, sheet) in Leafed())
        {
            int before = int.MaxValue;
            foreach (IslandPlantShapes.Level level in Enum.GetValues(typeof(IslandPlantShapes.Level)))
            {
                var s = IslandPlantShapes.Leafed(kind, shape, level, sheet);
                string said = $"{kind} {shape} {level} on {sheet}";
                Assert.Greater(s.Tris, 0, said);
                Assert.LessOrEqual(s.Tris, before, said);
                before = s.Tris;
                Assert.AreEqual(s.verts.Count, s.cut.Count, said);
                Assert.AreEqual(s.verts.Count, s.sway.Count, said);
                Assert.AreEqual(0, s.CutFrom, said + " is all of one look");
                Assert.IsTrue(s.tris.All(t => t < s.verts.Count), said);
                Assert.IsTrue(s.normals.All(n => n.magnitude > 0.5f && n.magnitude < 2f), said);
                float reach = IslandPlantShapes.ReachOf(kind);
                Assert.IsTrue(s.verts.All(v => Mathf.Abs(v.x) <= reach && Mathf.Abs(v.z) <= reach && (kind == IslandPlant.BrowsedTree || v.y <= reach * 2f)), $"{said} out of its square: {s.verts.Max(v => Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.z)))} wide, {s.verts.Max(v => v.y)} high of {reach}");
                CollectionAssert.AreEqual(s.verts, IslandPlantShapes.Leafed(kind, shape, level, sheet).verts, said);
            }
        }
    }

    [Test]
    public void ATreeIsAsTallAsTheOneItStandsForAndItsTrunkStandsWhereThatOnesDoes()
    {
        foreach (var (kind, shape, sheet) in Leafed().Where(p => IslandPlantShapes.LevelsOf(p.kind).far >= 1500f))
        {
            ForestShapes.Shape was = IslandPlantShapes.Make(kind, shape, IslandPlantShapes.Level.Whole), now = IslandPlantShapes.Leafed(kind, shape, IslandPlantShapes.Level.Whole, sheet);
            float high = was.verts.Max(v => v.y);
            Assert.AreEqual(high, now.verts.Max(v => v.y), Mathf.Max(0.7f, 0.12f * high), $"{kind} {shape}");
            if (kind == IslandPlant.StiltTree) continue;
            static Vector3 Middle(ForestShapes.Shape s) => s.verts.Where(v => v.y < 1.5f).DefaultIfEmpty(Vector3.zero).Aggregate((a, b) => a + b) / Mathf.Max(1, s.verts.Count(v => v.y < 1.5f));
            Assert.Less(new Vector2(Middle(now).x, Middle(now).z).magnitude, 0.45f, $"{kind} {shape}");
        }
    }

    [Test]
    public void ThePlainPlantIsLeftAsItWas()
    {
        foreach (var (kind, shape, _) in Leafed()) Assert.AreEqual(0, IslandPlantShapes.Make(kind, shape, IslandPlantShapes.Level.Whole).cut.Count, kind.ToString());
        Assert.IsNull(IslandPlantShapes.Leafed(IslandPlant.Sarsen, 0, IslandPlantShapes.Level.Whole, LeafSheet.Downs));
        Assert.IsNull(IslandPlantShapes.Leafed(IslandPlant.RedPine, 0, IslandPlantShapes.Level.Whole, LeafSheet.Dry));
    }

    [Test]
    public void ALowPlantKeptStandsForWhatWasLeftOut()
    {
        foreach (IslandPlant kind in Enum.GetValues(typeof(IslandPlant)))
        {
            var (keeps, size) = IslandPlantShapes.StandsFor(kind, LeafSheet.Fells);
            Assert.That(keeps, Is.InRange(0.3f, 1f));
            Assert.That(size, Is.InRange(1f, 1.4f));
            if (IslandPlantShapes.LevelsOf(kind).far >= 1500f) Assert.AreEqual((1f, 1f), (keeps, size), kind + " is a tree and none is left out");
        }
    }

    [Test]
    public void AFarCrownIsAsHighAsItsTree()
    {
        foreach (IslandPlant kind in Enum.GetValues(typeof(IslandPlant)))
            for (int shape = 0; PlantedCrowns.Leaf(kind).a > 0f && shape < Mathf.Min(3, IslandPlantShapes.ShapesOf(kind)); shape++)
            {
                float high = IslandPlantShapes.Make(kind, shape, IslandPlantShapes.Level.Far).verts.Max(v => v.y);
                Assert.AreEqual(high, PlantedCrowns.Tall(kind, shape), 0.08f * high, $"{kind} {shape}");
                if (PlantAfarKept.Has($"own {kind} {shape} 2", out _)) Assert.AreEqual(IslandPlantShapes.Make(kind, shape, IslandPlantShapes.Level.Whole).verts.Max(v => v.y), high, 0.03f * high, $"{kind} {shape}, beside the plant itself");
            }
    }

    [Test]
    public void AFarCrownIsAsWideAndAsDeepAsItsTreesLeaves()
    {
        int asked = 0;
        foreach (IslandPlant kind in Enum.GetValues(typeof(IslandPlant)))
            for (int shape = 0; PlantedCrowns.Leaf(kind).a > 0f && shape < Mathf.Min(3, IslandPlantShapes.ShapesOf(kind)); shape++)
                foreach (LeafSheet sheet in Enum.GetValues(typeof(LeafSheet)))
                {
                    if (IslandPlantShapes.Leafed(kind, shape, IslandPlantShapes.Level.Whole, sheet) is not { } tree || LeafedWood.Without(sheet, tree) is not { verts: { Count: > 0 } } crown) continue;
                    var out_ = crown.verts.Select(v => new Vector2(v.x, v.z).magnitude).OrderBy(r => r).ToList();
                    var up = crown.verts.Select(v => v.y).OrderBy(y => y).ToList();
                    float wide = out_[out_.Count * 9 / 10], span = up[up.Count * 19 / 20] - up[up.Count / 20];
                    var (half, deep) = PlantedCrowns.Spread(kind, shape);
                    TestContext.Out?.WriteLine($"{kind} {shape} on {sheet}: {half:0.0} of {wide:0.0} m out, {deep:0.0} of {span:0.0} m deep");
                    Assert.That(half / wide, Is.InRange(0.6f, 1.35f), $"{kind} {shape} on {sheet}, how wide");
                    Assert.That(deep / span, Is.InRange(0.5f, 1.35f), $"{kind} {shape} on {sheet}, how deep");
                    asked++;
                    break;
                }
        Assert.That(asked, Is.GreaterThanOrEqualTo(20));
    }

    [Test]
    public void AFarCrownsHeapsLieWhereItsTreesLeavesAre()
    {
        int asked = 0;
        foreach (IslandPlant kind in Enum.GetValues(typeof(IslandPlant)))
            for (int shape = 0; PlantedCrowns.Leaf(kind).a > 0f && shape < Mathf.Min(3, IslandPlantShapes.ShapesOf(kind)); shape++)
                foreach (LeafSheet sheet in Enum.GetValues(typeof(LeafSheet)))
                {
                    if (IslandPlantShapes.Leafed(kind, shape, IslandPlantShapes.Level.Whole, sheet) is not { } tree || LeafedWood.Without(sheet, tree) is not { verts: { Count: > 0 } } crown) continue;
                    var heaps = PlantedHeaps.Of(kind, shape);
                    Assert.That(heaps, Has.Length.EqualTo(PlantedCrowns.Heaps(kind)), $"{kind} {shape}: node tools/ashore-bench/README.md, far-heaps");
                    float high = crown.verts.Max(v => v.y), low = crown.verts.Min(v => v.y);
                    for (int k = 0; k < heaps.Length; k++) Assert.That(heaps[k].corners, Has.Length.EqualTo(PlantedCrowns.Peaked(kind, k) ? 4 : 6), $"{kind} {shape}: far-heaps");
                    foreach (var h in heaps)
                    {
                        Assert.That(h.top.y, Is.InRange(low, high + 0.01f), $"{kind} {shape}");
                        Assert.That(crown.verts.Min(v => (v - h.top + Vector3.up * (h.deep * 0.4f)).magnitude), Is.LessThan(0.6f * h.half + 0.5f * h.deep), $"{kind} {shape}: no leaf near a heap");
                    }
                    Assert.That(heaps.Max(h => h.top.y), Is.GreaterThan(0.85f * high), $"{kind} {shape}");
                    asked++;
                    break;
                }
        Assert.That(asked, Is.GreaterThanOrEqualTo(20));
    }

    [TestCase(IslandPlant.Oak, LeafSheet.Downs)]
    [TestCase(IslandPlant.ButtressTree, LeafSheet.Jungle)]
    [TestCase(IslandPlant.RedPine, LeafSheet.Fells)]
    [TestCase(IslandPlant.UmbrellaThorn, LeafSheet.Dry)]
    public void ATreeFartherOffStandsOnATrunkThatReachesItsCrown(IslandPlant kind, LeafSheet sheet)
    {
        foreach (var level in new[] { IslandPlantShapes.Level.Low, IslandPlantShapes.Level.Far })
        {
            var tree = IslandPlantShapes.Leafed(kind, 0, level, sheet);
            var crown = LeafedWood.Without(sheet, tree);
            var wood = tree.verts.Except(crown.verts).ToList();
            float tall = tree.verts.Max(v => v.y);
            Assert.That(wood.Min(v => v.y), Is.LessThan(0.05f * tall), $"{kind} {level}");
            Assert.That(wood.Max(v => v.y), Is.GreaterThan(crown.verts.Min(v => v.y)), $"{kind} {level}");
            Assert.That(wood.Where(v => v.y < 0.2f * tall).Max(v => new Vector2(v.x, v.z).magnitude), Is.LessThan(0.35f * tall), $"{kind} {level}");
        }
    }
}
