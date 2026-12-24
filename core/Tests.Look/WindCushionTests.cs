// A wood in the wind is one green cushion (#1745, WindCushion): where each kind's crown begins is measured on its own shape; a cushion's top is where the wind keeps it, its crown at least half as high as it is wide and no trunk above the ground; the far shape of a sunk tree has no trunk and no more triangles; gaps close and what is hidden is left out.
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
        foreach (var kind in new[] { IslandPlant.HillTree, IslandPlant.Candlenut, IslandPlant.Breadfruit, IslandPlant.Ironwood, IslandPlant.ButtressTree, IslandPlant.Bamboo, IslandPlant.Oak, IslandPlant.Hawthorn, IslandPlant.Birch, IslandPlant.RedPine })
        {
            var (low, top, reach) = Leaves(IslandPlantShapes.Make(kind, 0, IslandPlantShapes.Level.Whole));
            TestContext.Out.WriteLine($"{kind}: begins {low:0.00} of {top:0.0} m, reach {reach:0.0}; said {WindCushion.Under(kind):0.00}");
            Assert.AreEqual(low, WindCushion.Under(kind), 0.12f, kind.ToString());
        }
        foreach (var kind in new[] { ForestTrees.Kind.Timber, ForestTrees.Kind.Resin, ForestTrees.Kind.Pine, ForestTrees.Kind.Aspen })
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
        var p = new PlantedPiece { kind = IslandPlant.HillTree, at = new Vector3(5f, 20f, 5f), size = 1f, high = 0.3f, up = WindPruned.Leaned(Vector3.up, 0.9f, West), blown = 0.9f };
        var made = WindCushion.Of(p, 15.5f, 4.9f, WindCushion.Under(p.kind), Vector2.zero, West, 1f);
        Assert.AreEqual(15.5f * 0.3f, 15.5f * made.high - made.sunk, 1e-3f, "its top is where the wind keeps it");
        Assert.Greater(made.size, p.size);
        float thick = 15.5f * made.high * (1f - WindCushion.Under(p.kind)), wide = 2f * 4.9f * made.size;
        Assert.GreaterOrEqual(thick, wide * 0.5f, "not under half as high as it is wide");
        Assert.LessOrEqual(15.5f * made.high * WindCushion.Under(p.kind), made.sunk + 1e-3f, "no trunk over the ground");
        Assert.AreEqual(p.at, made.at, "and it stands where it stood");
    }

    [Test]
    public void ARoofIsNoDearerThanItsTreeAndHasNoTrunk()
    {
        foreach (var (kind, own) in new[] { (IslandPlant.HillTree, 5), (IslandPlant.Candlenut, 3), (IslandPlant.Bamboo, 2) })
            foreach (var level in new[] { IslandPlantShapes.Level.Whole, IslandPlantShapes.Level.Low, IslandPlantShapes.Level.Far })
                for (int k = 0; k < Mathf.Min(own, 3); k++)
                {
                    ForestShapes.Shape tree = IslandPlantShapes.Make(kind, k, level), roof = IslandPlantShapes.Make(kind, k + own, level);
                    TestContext.Out.WriteLine($"{kind} {k} {level}: {tree.tris.Count / 3} triangles, its roof {roof.tris.Count / 3}");
                    Assert.Less(roof.tris.Count, tree.tris.Count);
                    Assert.Greater(roof.tris.Min(i => roof.verts[i].y), 0.1f * tree.verts.Max(v => v.y));
                }
    }

    [Test]
    public void AGapInAWoodIsClosedAndAMeadowIsLeftOpen()
    {
        var roof = new WindRoof(100f);
        roof.Lay(new Vector2(0f, 0f), 6f);
        Assert.IsTrue(roof.Over(new Vector2(2f, 2f)));
        Assert.IsTrue(roof.Gap(new Vector2(8f, 0f)));
        Assert.IsFalse(roof.Gap(new Vector2(40f, 0f)));
        Assert.IsTrue(roof.Hides(new Vector2(1f, 0f), 4f));
        Assert.IsFalse(roof.Hides(new Vector2(9f, 0f), 4f));
    }
}
