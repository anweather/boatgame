using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The village gardens (F60, GardenFlora and GardenShapes) on the starting island: every kind grows in its count, the same plan gives the same garden, nothing stands in the village's own round (rebuilt apart), on the hill path or on the dock's way, ti line the path in rows, and each kind's shapes have leaves with their undersides, a plain level under a fifth of the whole and every vertex in the unit box.
public class GardenFloraTests
{
    sealed class Built
    {
        public IslandPlan plan;
        public List<FloraPiece> pieces;
    }

    static readonly Dictionary<int, Built> built = new();

    static Built Of(int seed)
    {
        lock (built)
        {
            if (built.TryGetValue(seed, out var b)) return b;
            var plan = IslandPlan.MakeKeptHome(seed);
            var heights = BeachPlants.Heights(plan, out int n, out float step);
            var layers = GroundLayers.Make(heights, n, step, plan.half, GroundLayers.WeatherFrom(seed), plan.seed);
            var palms = PalmGroves.Place(plan, seed);
            var stems = new List<Vector2>();
            foreach (var p in palms) stems.Add(p.Foot);
            return built[seed] = new Built { plan = plan, pieces = GardenFlora.Build(plan, heights, n, step, layers, PalmGroves.Shade(palms), stems) };
        }
    }

    static readonly int[] Seeds = { 1, 2, 3 };

    static string Counts(List<FloraPiece> pieces) => string.Join(", ", GardenShapes.Kinds.Select(k => $"{k} {GardenFlora.Count(pieces, k)}"));

    [Test]
    public void EveryKindGrowsInItsCount()
    {
        foreach (int seed in Seeds)
        {
            var b = Of(seed);
            TestContext.Out?.WriteLine($"seed {seed}: {Counts(b.pieces)}");
            Assert.That(GardenFlora.Count(b.pieces, FloraKind.Breadfruit), Is.InRange(7, 10), $"seed {seed} breadfruit");
            Assert.That(GardenFlora.Count(b.pieces, FloraKind.Frangipani), Is.InRange(3, 5), $"seed {seed} frangipani");
            Assert.That(GardenFlora.Count(b.pieces, FloraKind.Banana), Is.InRange(3, 6), $"seed {seed} banana");
            Assert.That(GardenFlora.Count(b.pieces, FloraKind.RedHibiscus), Is.InRange(6, 12), $"seed {seed} hibiscus");
            Assert.That(GardenFlora.Count(b.pieces, FloraKind.Croton), Is.InRange(3, 18), $"seed {seed} croton");
            Assert.That(GardenFlora.Count(b.pieces, FloraKind.Ti), Is.GreaterThanOrEqualTo(6), $"seed {seed} ti");
            Assert.That(b.pieces.Count, Is.LessThanOrEqualTo(GardenFlora.Most));
        }
    }

    [Test]
    public void TheSamePlanGivesTheSameGarden()
    {
        var plan = IslandPlan.MakeKeptHome(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var layers = GroundLayers.Make(heights, n, step, plan.half, GroundLayers.WeatherFrom(1), plan.seed);
        var palms = PalmGroves.Place(plan, 1);
        var stems = new List<Vector2>();
        foreach (var p in palms) stems.Add(p.Foot);
        var again = GardenFlora.Build(plan, heights, n, step, layers, PalmGroves.Shade(palms), stems);
        var first = Of(1).pieces;
        Assert.AreEqual(first.Count, again.Count);
        for (int i = 0; i < first.Count; i++)
        {
            Assert.AreEqual(first[i].kind, again[i].kind);
            Assert.AreEqual(first[i].at, again[i].at);
            Assert.AreEqual(first[i].size, again[i].size);
            Assert.AreEqual(first[i].shape, again[i].shape);
        }
    }

    [Test]
    public void NothingStandsInTheVillagesOwnRound()
    {
        foreach (int seed in Seeds)
        {
            var b = Of(seed);
            var village = b.plan.village - b.plan.centre;
            foreach (var p in b.pieces)
                Assert.That((p.Local - village).magnitude, Is.GreaterThanOrEqualTo(b.plan.villageRound + GardenFlora.InnerGap), $"seed {seed} {p.kind} at {p.Local}");
        }
    }

    [Test]
    public void NothingOnThePathOrTheDocksWay()
    {
        foreach (int seed in Seeds)
        {
            var b = Of(seed);
            foreach (var p in b.pieces)
            {
                var world = b.plan.centre + p.Local;
                Assert.IsFalse(GardenFlora.OnTheDocksWay(b.plan, world, 0f), $"seed {seed} {p.kind} at {p.Local} on the dock's way");
                if (b.plan.path != null) Assert.That(b.plan.path.From(world), Is.GreaterThanOrEqualTo(HillPath.Worn + GardenFlora.PathClear), $"seed {seed} {p.kind} on the path");
            }
        }
    }

    [Test]
    public void TiLineThePathInRows()
    {
        foreach (int seed in Seeds)
        {
            var b = Of(seed);
            if (b.plan.path == null) continue;
            var beside = b.pieces.Where(p => p.kind == FloraKind.Ti && b.plan.path.From(b.plan.centre + p.Local) < GardenFlora.TiOff + 0.6f).ToList();
            Assert.That(beside.Count, Is.GreaterThanOrEqualTo(3), $"seed {seed}: ti beside the path");
            int inRows = beside.Count(p => beside.Any(o => !o.Equals(p) && (o.Local - p.Local).magnitude < GardenFlora.TiApart * 1.3f));
            Assert.That(inRows, Is.GreaterThanOrEqualTo(beside.Count * 2 / 3), $"seed {seed}: ti in rows");
        }
    }

    [Test]
    public void EachShapeHasLeavesUndersidesAPlainLevelAndStaysInTheUnitBox()
    {
        foreach (var k in GardenShapes.Kinds)
            for (int shape = 0; shape < GardenShapes.ShapesOf(k); shape++)
            {
                var whole = GardenShapes.Make(k, shape, true);
                var plain = GardenShapes.Make(k, shape, false);
                TestContext.Out?.WriteLine($"{k} {shape}: whole {whole.Tris} triangles, plain {plain.Tris}");
                var under = FloraPalette.Of(k).underside;
                foreach (var s in new[] { whole, plain })
                {
                    Assert.That(s.Tris, Is.GreaterThan(0), $"{k}");
                    Assert.AreEqual(s.verts.Count, s.colors.Count, $"{k} colours");
                    Assert.AreEqual(s.verts.Count, s.sway.Count, $"{k} sway");
                    Assert.That(s.unders.Any(c => Mathf.Abs(c.r - under.r) + Mathf.Abs(c.g - under.g) + Mathf.Abs(c.b - under.b) < 1e-4f), $"{k} undersides");
                    Assert.That(s.sway.Any(w => w.y > 0.5f), $"{k} leaves in the wind");
                    foreach (var v in s.verts)
                    {
                        Assert.That(Mathf.Abs(v.x), Is.LessThanOrEqualTo(0.5001f), $"{k} x");
                        Assert.That(Mathf.Abs(v.z), Is.LessThanOrEqualTo(0.5001f), $"{k} z");
                        Assert.That(v.y, Is.InRange(-0.0001f, 1.0001f), $"{k} y");
                    }
                }
                Assert.That(plain.Tris * 5, Is.LessThan(whole.Tris), $"{k} plain under a fifth");
                Assert.That(whole.Tris, Is.LessThanOrEqualTo(GardenShapes.IsTree(k) ? 3000 : 800), $"{k} budget");
            }
    }

    [Test]
    public void TheGardensStandOnGrassNotSand()
    {
        foreach (int seed in Seeds)
        {
            var b = Of(seed);
            var heights = BeachPlants.Heights(b.plan, out int n, out float step);
            foreach (var p in b.pieces)
            {
                float upright = BeachPlants.NormalAt(heights, n, step, b.plan.half, p.Local).y;
                Assert.That(LandLook.GreenAt(p.Local, p.at.y, upright), Is.GreaterThanOrEqualTo(GardenFlora.GrassFrom), $"seed {seed} {p.kind} at {p.Local}");
            }
        }
    }
}
