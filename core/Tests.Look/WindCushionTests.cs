// A wood in the wind is one green cushion (#1745, WindCushion): where each kind's crown begins is measured on its own shape; a cushion's top is where the wind keeps it, its crown at least half as high as it is wide and no trunk above the ground; the far shape of a sunk tree has no trunk and no more triangles; what is hidden is left out.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, NUnit.Framework.Property("Alone", "turns TrueSize and CutLeaves on and off")]
public class WindCushionTests
{
    static readonly Vector2 West = new(-1f, 0f);
    bool cut;

    [SetUp]
    public void AsPlayed() => (cut, CutLeaves.On, TrueSize.On) = (CutLeaves.On, true, true);

    [TearDown]
    public void AsBefore() => (CutLeaves.On, TrueSize.On) = (cut, false);

    static (float low, float top, float reach) Leaves(ForestShapes.Shape s)
    {
        var all = s.verts;
        float top = all.Max(v => v.y);
        var wide = all.Where(v => new Vector2(v.x, v.z).magnitude > 0.12f * top).ToList();
        var by = wide.Select(v => v.y).OrderBy(y => y).ToList();
        var far = wide.Select(v => new Vector2(v.x, v.z).magnitude).OrderBy(r => r).ToList();
        return (by[by.Count / 20] / top, top, far[far.Count * 9 / 10]);
    }

    [Test]
    public void ACrownBeginsWhereItsShapeSays() => Assert.Multiple(() =>
    {
        foreach (var kind in new[] { IslandPlant.ButtressTree, IslandPlant.Oak, IslandPlant.Hawthorn, IslandPlant.Birch, IslandPlant.RedPine })
        {
            var (low, top, reach) = Leaves(IslandPlantShapes.Make(kind, 0, IslandPlantShapes.Level.Whole));
            TestContext.Out.WriteLine($"{kind}: begins {low:0.00} of {top:0.0} m, reach {reach:0.0}; said {WindCushion.Under(kind):0.00}");
            Assert.AreEqual(low, WindCushion.Under(kind), 0.12f, kind.ToString());
        }
        foreach (var kind in new[] { ForestTrees.Kind.Timber, ForestTrees.Kind.Pine, ForestTrees.Kind.Aspen })
        {
            var (low, top, reach) = Leaves(ForestShapes.Of(kind, true));
            TestContext.Out.WriteLine($"{kind}: begins {low:0.00} of {top:0.0} m, reach {reach / top:0.00}; said {WindCushion.Wood(kind)}");
            Assert.AreEqual(low, WindCushion.Wood(kind).under, 0.12f, kind.ToString());
            Assert.AreEqual(reach / top, WindCushion.Wood(kind).reach, 0.1f, kind.ToString());
        }
    });

    [Test]
    public void ACushionIsThickItsTopStaysAndItsTrunkIsInTheGround()
    {
        const float Tall = 8.9f;
        var p = new PlantedPiece { kind = IslandPlant.Oak, at = new Vector3(5f, 20f, 5f), size = 1f, high = 0.3f, up = WindPruned.Leaned(Vector3.up, 0.9f, West), blown = 0.9f };
        var made = WindCushion.Of(p, Tall, 4.9f, WindCushion.Under(p.kind), Vector2.zero, West, 1f);
        Assert.AreEqual(Tall * 0.3f, Tall * made.high - made.sunk, 1e-3f, "its top is where the wind keeps it");
        Assert.Greater(made.size, p.size);
        float thick = Tall * made.high * (1f - WindCushion.Under(p.kind)), wide = 2f * 4.9f * made.size;
        Assert.GreaterOrEqual(thick, wide * 0.5f, "not under half as high as it is wide");
        Assert.LessOrEqual(Tall * made.high * WindCushion.Under(p.kind), made.sunk + 1e-3f, "no trunk over the ground");
        Assert.AreEqual(p.at, made.at, "and it stands where it stood");
    }

    [Test]
    public void ARoofIsItsTreeWithoutTheTrunk()
    {
        foreach (var (kind, own) in new[] { (IslandPlant.Oak, 3), (IslandPlant.Hawthorn, 2), (IslandPlant.Birch, 3), (IslandPlant.RedPine, 3), (IslandPlant.ButtressTree, 3) })
            foreach (var level in new[] { IslandPlantShapes.Level.Whole, IslandPlantShapes.Level.Low, IslandPlantShapes.Level.Far })
                for (int k = 0; k < own; k++)
                {
                    void Cut(ForestShapes.Shape tree, ForestShapes.Shape roof, string which)
                    {
                        TestContext.Out.WriteLine($"{kind} {k} {level}{which}: {tree.tris.Count / 3} triangles, its roof {roof.tris.Count / 3}");
                        Assert.Less(roof.tris.Count, tree.tris.Count);
                        Assert.Greater(roof.tris.Count, tree.tris.Count / 3, "its crown is all there");
                        Assert.Greater(roof.tris.Min(i => roof.verts[i].y), 0.1f * tree.verts.Max(v => v.y));
                    }
                    Cut(IslandPlantShapes.Make(kind, k, level), IslandPlantShapes.Make(kind, k + own, level), "");
                    foreach (LeafSheet sheet in System.Enum.GetValues(typeof(LeafSheet)))
                        if (IslandPlantShapes.Leafs(kind, sheet)) Cut(IslandPlantShapes.Leafed(kind, k, level, sheet), IslandPlantShapes.Leafed(kind, k + own, level, sheet), $", {sheet}");
                }
    }

    [Test]
    public void WhatStandsUnderACrownIsHidden()
    {
        var roof = new WindRoof(100f);
        roof.Lay(new Vector2(0f, 0f), 6f);
        Assert.IsTrue(roof.Over(new Vector2(2f, 2f)));
        Assert.IsFalse(roof.Over(new Vector2(12f, 0f)));
        Assert.IsTrue(roof.Hides(new Vector2(1f, 0f), 4f));
        Assert.IsFalse(roof.Hides(new Vector2(9f, 0f), 4f));
    }

    [Test]
    public void TheForestIslandsRoofKeepsItsTriangles()
    {
        int Triangles(bool on)
        {
            TrueSize.On = on;
            PlantAfarKept.Off = true;
            try { return ForestTrees.Place(new IslandWorld().Forest(1)).Sum(t => (t.roofed ? ForestShapes.Roofed(t.kind, false) : ForestShapes.Of(t.kind, false)).tris.Count / 3); }
            finally { PlantAfarKept.Off = false; }
        }
        int before = Triangles(false), now = Triangles(true);
        TestContext.Out.WriteLine($"{before} triangles before, {now} with the roof");
        Assert.AreEqual(680208, now, "the far shapes of the whole wood, as they were when home closed too");
        Assert.Less(now, before);
    }
}
