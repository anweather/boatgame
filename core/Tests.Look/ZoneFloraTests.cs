using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The island flora's lowland, stream-bank and hilltop kinds (F60, ZoneFlora and ZoneShapes) on the starting island and the forest island: each kind grows in its own zone and count, the same plan gives the same plants, nothing stands on the path, in the village or on the dock's way, the hilltop kinds only above the hilltop line and no taller than a person's chest, the stream kinds only on a bank, and each kind's shapes keep to the unit box with a plain level under a fifth of the whole, no gloss, and undersides on their leaves.
public class ZoneFloraTests
{
    sealed class Built
    {
        public IslandPlan plan;
        public List<FloraPiece> pieces;
        public float[] heights;
        public int n;
        public float step, peak;
        public GroundLayers.Map layers;
    }

    static readonly Dictionary<string, Built> built = new();

    static Built Of(bool forest, int seed)
    {
        lock (built)
        {
            string key = (forest ? "forest " : "home ") + seed;
            if (built.TryGetValue(key, out var b)) return b;
            var plan = forest ? IslandPlan.Forest(seed) : IslandPlan.MakeKeptHome(seed);
            var heights = BeachPlants.Heights(plan, out int n, out float step);
            var layers = GroundLayers.Make(heights, n, step, plan.half, GroundLayers.WeatherFrom(seed), plan.seed);
            return built[key] = new Built { plan = plan, heights = heights, n = n, step = step, layers = layers, peak = InlandPlants.Peak(heights), pieces = ZoneFlora.Build(plan, heights, n, step, layers, null, null) };
        }
    }

    static readonly int[] Seeds = { 1, 2, 3 };

    static IEnumerable<Built> All() => Seeds.SelectMany(s => new[] { Of(false, s), Of(true, s) });

    static string Counts(List<FloraPiece> pieces) => string.Join(", ", ZoneShapes.Kinds.Select(k => $"{k} {ZoneFlora.Count(pieces, k)}"));

    [Test]
    public void EachKindGrowsOnTheStartingIslandInItsCount()
    {
        foreach (int seed in Seeds)
        {
            var p = Of(false, seed).pieces;
            TestContext.Out?.WriteLine($"home {seed}: {Counts(p)}");
            Assert.That(ZoneFlora.Count(p, FloraKind.BirdsNestFern), Is.InRange(20, 60), $"seed {seed} bird's-nest fern");
            Assert.That(ZoneFlora.Count(p, FloraKind.Ginger), Is.InRange(10, 30), $"seed {seed} ginger");
            Assert.That(ZoneFlora.Count(p, FloraKind.Heliconia), Is.InRange(10, 30), $"seed {seed} heliconia");
            Assert.That(ZoneFlora.Count(p, FloraKind.BeachHibiscus), Is.InRange(2, 6), $"seed {seed} hau");
            Assert.That(ZoneFlora.Count(p, FloraKind.DwarfOhia) + ZoneFlora.Count(p, FloraKind.Amau), Is.InRange(10, 40), $"seed {seed} hilltop shrubs and ferns");
            Assert.That(ZoneFlora.Count(p, FloraKind.Lichen), Is.EqualTo(0), $"seed {seed}: no lichen on the ground, where the grass hides it");
        }
    }

    [Test]
    public void EachKindGrowsOnTheForestIsland()
    {
        foreach (int seed in Seeds)
        {
            var p = Of(true, seed).pieces;
            TestContext.Out?.WriteLine($"forest {seed}: {Counts(p)}");
            foreach (var k in ZoneShapes.Kinds)
                Assert.That(ZoneFlora.Count(p, k), k == FloraKind.Lichen ? Is.EqualTo(0) : Is.GreaterThan(0), $"seed {seed} {k}");
        }
    }

    [Test]
    public void TheSamePlanGivesTheSamePlants()
    {
        var first = Of(false, 1);
        var again = ZoneFlora.Build(first.plan, first.heights, first.n, first.step, first.layers, null, null);
        Assert.AreEqual(first.pieces.Count, again.Count);
        for (int i = 0; i < again.Count; i++)
        {
            Assert.AreEqual(first.pieces[i].kind, again[i].kind);
            Assert.AreEqual(first.pieces[i].at, again[i].at);
            Assert.AreEqual(first.pieces[i].size, again[i].size);
            Assert.AreEqual(first.pieces[i].shape, again[i].shape);
        }
        Assert.That(Of(false, 2).pieces.Select(p => p.at), Is.Not.EquivalentTo(first.pieces.Select(p => p.at)));
    }

    [Test]
    public void NothingOnThePathInTheVillageOrOnTheDocksWay()
    {
        foreach (var b in All())
            foreach (var p in b.pieces)
            {
                var world = b.plan.centre + p.Local;
                if (b.plan.villageRound > 0f)
                {
                    Assert.That((world - b.plan.village).magnitude, Is.GreaterThanOrEqualTo(b.plan.villageRound * 1.6f), $"{p.kind} at {p.Local} in the village");
                    Assert.IsFalse(GardenFlora.OnTheDocksWay(b.plan, world, 0f), $"{p.kind} at {p.Local} on the dock's way");
                }
                if (b.plan.path != null) Assert.That(b.plan.path.From(world), Is.GreaterThanOrEqualTo(HillPath.Worn + InlandPlants.PathClear), $"{p.kind} at {p.Local} on the path");
                if (b.plan.tall != null) Assert.That(ZoneFlora.FromTheStream(b.plan, world), Is.GreaterThan(ZoneFlora.StreamClear), $"{p.kind} at {p.Local} in the stream");
            }
    }

    [Test]
    public void TheHilltopKindsGrowOnlyAboveTheHilltopLineAndLow()
    {
        foreach (var b in All())
            foreach (var p in b.pieces)
            {
                bool above = p.at.y > ZoneFlora.HilltopLine(b.peak);
                Assert.AreEqual(ZoneFlora.Hilltop(p.kind), above, $"{p.kind} at {p.at.y:0.0} m, the line at {ZoneFlora.HilltopLine(b.peak):0.0}");
                if (ZoneFlora.Hilltop(p.kind)) Assert.That(p.size.y, Is.LessThanOrEqualTo(ZoneFlora.HilltopHigh), $"{p.kind} {p.size.y:0.0} m tall");
            }
    }

    [Test]
    public void TheStreamKindsGrowOnlyOnABank()
    {
        foreach (var b in All())
            foreach (var p in b.pieces.Where(p => ZoneFlora.ByTheStream(p.kind)))
                Assert.IsTrue(ZoneFlora.OnABank(b.plan, p.Local, b.layers.At(p.Local)), $"{p.kind} at {p.Local} off the bank");
    }

    [Test]
    public void TheDwarfOhiaLeansAwayFromTheWeather()
    {
        foreach (var b in All())
            foreach (var p in b.pieces.Where(p => p.kind == FloraKind.DwarfOhia))
                Assert.AreEqual(ZoneFlora.Leeward(b.plan), p.turn, 1e-3f);
    }

    [Test]
    public void EachShapeKeepsToTheUnitBoxWithAPlainLevelNoGlossAndUndersides()
    {
        foreach (var k in ZoneShapes.Kinds)
            for (int shape = 0; shape < ZoneShapes.ShapesOf(k); shape++)
            {
                var whole = ZoneShapes.Make(k, shape, true);
                var plain = ZoneShapes.Make(k, shape, false);
                TestContext.Out?.WriteLine($"{k} {shape}: whole {whole.Tris} triangles, plain {plain.Tris}");
                var under = FloraPalette.Of(k).underside;
                foreach (var s in new[] { whole, plain })
                {
                    Assert.That(s.Tris, Is.GreaterThan(0), $"{k}");
                    Assert.AreEqual(s.verts.Count, s.colors.Count, $"{k} colours");
                    Assert.AreEqual(s.verts.Count, s.sway.Count, $"{k} sway");
                    Assert.AreEqual(s.verts.Count, s.Unders().Count, $"{k} undersides' count");
                    Assert.That(s.colors.All(c => c.a == 0f), $"{k} no gloss");
                    if (!ZoneShapes.Still(k))
                    {
                        Assert.That(s.unders.Any(c => Mathf.Abs(c.r - under.r) + Mathf.Abs(c.g - under.g) + Mathf.Abs(c.b - under.b) < 1e-4f), $"{k} undersides");
                        Assert.That(s.sway.Any(w => w.x != 0f || w.y != 0f || w.z != 0f || w.w != 0f), $"{k} in the wind");
                    }
                    foreach (var v in s.verts)
                    {
                        Assert.That(Mathf.Abs(v.x), Is.LessThanOrEqualTo(0.5001f), $"{k} x");
                        Assert.That(Mathf.Abs(v.z), Is.LessThanOrEqualTo(0.5001f), $"{k} z");
                        Assert.That(v.y, Is.InRange(-0.0001f, 1.0001f), $"{k} y");
                    }
                }
                Assert.That(plain.Tris * 5, Is.LessThan(whole.Tris), $"{k} plain under a fifth");
                int budget = k == FloraKind.BeachHibiscus ? 2600 : k == FloraKind.Lichen ? 100 : 700;
                Assert.That(whole.Tris, Is.LessThanOrEqualTo(budget), $"{k} budget");
            }
    }

    [Test]
    public void AZonePlantStandsClearOfTheShoreAndGardenPlants()
    {
        var other = new FloraPiece { kind = FloraKind.Naupaka, at = Vector3.zero, size = new Vector3(3f, 2f, 3f) };
        var onIt = new FloraPiece { kind = FloraKind.BirdsNestFern, at = new Vector3(0.5f, 0f, 0f), size = new Vector3(1f, 0.6f, 1f) };
        var away = new FloraPiece { kind = FloraKind.BirdsNestFern, at = new Vector3(8f, 0f, 0f), size = new Vector3(1f, 0.6f, 1f) };
        var kept = ZoneFlora.ClearOf(new List<FloraPiece> { onIt, away }, new List<FloraPiece> { other });
        Assert.That(kept.Count, Is.EqualTo(1));
        Assert.That(kept[0].at.x, Is.EqualTo(8f));
    }

    [Test]
    public void TheHauSeenFromFarHasARoundedCrownOfGreenAndNoUprightSlabs()
    {
        var s = ZoneShapes.Make(FloraKind.BeachHibiscus, 0, false);
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            Vector3 a = s.verts[s.tris[t]], b = s.verts[s.tris[t + 1]], c = s.verts[s.tris[t + 2]];
            var n = Vector3.Cross(b - a, c - a);
            if (Mathf.Min(a.y, b.y, c.y) < 0.3f || n.magnitude < 0.01f) continue;
            Assert.That(Mathf.Abs(n.normalized.y), Is.GreaterThan(0.2f), $"the face at {(a + b + c) / 3f}");
            var leaf = s.colors[s.tris[t]];
            Assert.That(leaf.g, Is.GreaterThan(leaf.r * 1.1f).And.GreaterThan(leaf.b * 1.2f));
        }
    }
}
