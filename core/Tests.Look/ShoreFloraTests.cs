using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The beach and strand's new plants (F60) as numbers on the home island: every kind there in its count, the same every run, the hedge in its band, none in the village or on the path, the trees apart from the palms, and each kind's shapes whole and plain with leaves, undersides and the plain far lighter.
public class ShoreFloraTests
{
    sealed class Built
    {
        public IslandPlan plan;
        public float[] heights;
        public int n;
        public float step;
        public List<PalmPlan.Standing> palms;
        public List<Vector2> stems;
        public List<FloraPiece> pieces;
        public float Ground(Vector2 l) => BeachPlants.GroundAt(heights, n, step, plan.half, l);
    }

    static Built home;
    static readonly object making = new();

    static Built Make()
    {
        var plan = IslandPlan.MakeKeptHome(1);
        var b = new Built { plan = plan, heights = BeachPlants.Heights(plan, out int n, out float step) };
        b.n = n;
        b.step = step;
        var layers = GroundLayers.Make(b.heights, n, step, plan.half, GroundLayers.WeatherFrom(1), plan.seed);
        var placed = PalmGroves.Place(plan, 1);
        b.palms = PalmGroves.Shade(placed);
        b.stems = new List<Vector2>();
        foreach (var p in placed) b.stems.Add(p.Foot);
        var beach = BeachPlants.Build(plan, b.heights, n, step, b.stems);
        b.pieces = ShoreFlora.Build(plan, b.heights, n, step, layers, b.palms, beach, b.stems);
        return b;
    }

    static Built Home()
    {
        lock (making) return home ??= Make();
    }

    static int Count(FloraKind k)
    {
        int c = 0;
        foreach (var p in Home().pieces)
            if (p.kind == k) c++;
        return c;
    }

    [Test]
    public void EveryKindStandsOnTheHomeIslandInItsCount()
    {
        TestContext.Out?.WriteLine($"naupaka {Count(FloraKind.Naupaka)}, heliotrope {Count(FloraKind.TreeHeliotrope)}, almond {Count(FloraKind.TropicalAlmond)}, mahogany {Count(FloraKind.BeachMahogany)}");
        Assert.Greater(Count(FloraKind.Naupaka), 60);
        Assert.That(Count(FloraKind.TreeHeliotrope), Is.InRange(6, ShoreFlora.MostHeliotropes));
        Assert.That(Count(FloraKind.TropicalAlmond), Is.InRange(4, ShoreFlora.MostAlmonds));
        Assert.That(Count(FloraKind.BeachMahogany), Is.InRange(4, ShoreFlora.MostMahoganies));
    }

    [Test]
    public void TheyAreTheSameEveryRun()
    {
        var a = Home().pieces;
        var b = Make().pieces;
        Assert.AreEqual(a.Count, b.Count);
        for (int k = 0; k < a.Count; k++)
        {
            Assert.AreEqual(a[k].kind, b[k].kind);
            Assert.AreEqual(a[k].at, b[k].at);
            Assert.AreEqual(a[k].size, b[k].size);
            Assert.AreEqual(a[k].turn, b[k].turn);
            Assert.AreEqual(a[k].shape, b[k].shape);
        }
    }

    [Test]
    public void TheHedgeStandsJustAboveTheHighWater()
    {
        foreach (var p in Home().pieces)
        {
            if (p.kind != FloraKind.Naupaka) continue;
            float water = LandLook.HighWaterAt(p.Local);
            Assert.That(p.at.y, Is.InRange(water + 0.1f, water + ShoreFlora.HedgeRise + 0.01f), p.at.ToString());
            Assert.That(p.size.y, Is.InRange(1f, 3f));
        }
    }

    [Test]
    public void NoneInTheVillageNorOnThePath()
    {
        var b = Home();
        foreach (var p in b.pieces)
        {
            var world = b.plan.centre + p.Local;
            Assert.Greater((world - b.plan.village).magnitude, b.plan.villageRound + 2f, p.kind + " at " + p.at);
            Assert.Greater(b.plan.path.From(world), HillPath.Worn, p.kind + " on the path at " + p.at);
        }
    }

    [Test]
    public void TheTreesStandApartFromThePalms()
    {
        var b = Home();
        foreach (var p in b.pieces)
        {
            if (!ShoreFlora.IsTree(p.kind)) continue;
            Assert.Greater(p.trunk, 0f);
            foreach (var s in b.stems) Assert.Greater((s - p.Local).magnitude, ShoreFlora.TreeClearOfStem - 0.01f, p.kind + " at " + p.at);
        }
    }

    static readonly FloraKind[] Kinds = { FloraKind.Naupaka, FloraKind.MorningGlory, FloraKind.TreeHeliotrope, FloraKind.TropicalAlmond, FloraKind.BeachMahogany };

    [Test]
    public void EachShapeHasLeavesUndersidesAndALighterPlainLevel()
    {
        foreach (var k in Kinds)
            for (int shape = 0; shape < ShoreShapes.ShapesOf(k); shape++)
            {
                var whole = ShoreShapes.Make(k, shape, true);
                var plain = ShoreShapes.Make(k, shape, false);
                TestContext.Out?.WriteLine($"{k} {shape}: whole {whole.Tris}, plain {plain.Tris}");
                foreach (var s in new[] { whole, plain })
                {
                    Assert.Greater(s.Tris, 0, k.ToString());
                    Assert.AreEqual(s.verts.Count, s.colors.Count);
                    Assert.AreEqual(s.verts.Count, s.sway.Count);
                    Assert.AreEqual(s.verts.Count, s.unders.Count, k + " undersides");
                    Assert.IsTrue(s.unders.Contains(FloraPalette.Of(k).underside), k + " has a leaf underside");
                    bool lean = k == FloraKind.BeachMahogany, runner = k == FloraKind.MorningGlory;
                    foreach (var v in s.verts)
                    {
                        Assert.That(v.y, Is.InRange(0f, 1.0001f), k.ToString());
                        Assert.That(v.x, Is.InRange(-0.5001f, 0.5001f), k.ToString());
                        Assert.That(v.z, Is.InRange(runner ? -0.2f : -0.5001f, lean ? 1f : runner ? 1.1f : 0.5001f), k.ToString());
                    }
                }
                Assert.Less(plain.Tris * 5, whole.Tris, k + " plain under a fifth");
            }
    }

    [Test]
    public void TheShapesAreTheSameEveryTime()
    {
        foreach (var k in Kinds)
        {
            var a = ShoreShapes.Make(k, 0, true);
            var b = ShoreShapes.Make(k, 0, true);
            Assert.AreEqual(a.verts, b.verts);
            Assert.AreEqual(a.colors, b.colors);
        }
    }

    [Test]
    public void TheHedgeRunsOnAsABand()
    {
        var hedge = new List<FloraPiece>();
        foreach (var p in Home().pieces)
            if (p.kind == FloraKind.Naupaka) hedge.Add(p);
        int touching = 0;
        foreach (var p in hedge)
            foreach (var q in hedge)
                if (!q.Equals(p) && (q.Local - p.Local).magnitude < 0.6f * (q.Reach + p.Reach))
                {
                    touching++;
                    break;
                }
        TestContext.Out?.WriteLine($"{touching} of {hedge.Count} naupaka touch another");
        Assert.That(touching, Is.GreaterThanOrEqualTo(hedge.Count * 0.6f), "the hedge's bushes run into each other");
    }

    [Test]
    public void TheMorningGloryOpensInTheMorningAndClosesByAfternoon()
    {
        Assert.That(ShoreShapes.GloryOpen(8f), Is.True);
        Assert.That(ShoreShapes.GloryOpen(16f), Is.False);
        Assert.That(ShoreShapes.GloryOpen(3f), Is.False);
        var pinks = FloraPalette.Of(FloraKind.MorningGlory).flowers;
        int Pink(ForestShapes.Shape sh)
        {
            int c = 0;
            foreach (var col in sh.colors)
                foreach (var pk in pinks)
                    if (Mathf.Abs(col.r - pk.r) + Mathf.Abs(col.g - pk.g) + Mathf.Abs(col.b - pk.b) < 0.01f) c++;
            return c;
        }
        Assert.That(Pink(ShoreShapes.Make(FloraKind.MorningGlory, 0, true)), Is.GreaterThan(0), "open trumpets");
        Assert.That(Pink(ShoreShapes.GloryClosed()), Is.EqualTo(0), "closed, the trumpets furled and faded");
    }
}
