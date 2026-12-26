// Home's plants cut from the leaves' sheets (#1709, -cut-leaves): each the same plant in size as it is without, in no more triangles, lighter from level to level, made the same twice; its trunk's faces first and every leaf's corner with a place on one sheet after them; and without the switch not one cut leaf.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class CutPlantsTests
{
    static readonly IslandPlant[] Cut = { IslandPlant.Breadfruit, IslandPlant.TallBreadfruit, IslandPlant.Candlenut, IslandPlant.HillTree, IslandPlant.UncutTree, IslandPlant.ButtressTree, IslandPlant.TreeFern, IslandPlant.WoodFern, IslandPlant.HillBush, IslandPlant.Hibiscus, IslandPlant.Ginger, IslandPlant.Bamboo, IslandPlant.Ironwood, IslandPlant.Pandanus, IslandPlant.Banana, IslandPlant.Taro, IslandPlant.SpiderLily, IslandPlant.Orchid };
    static readonly FloraKind[] Flora = { FloraKind.Breadfruit, FloraKind.Banana, FloraKind.Ti, FloraKind.Croton, FloraKind.RedHibiscus, FloraKind.Frangipani, FloraKind.Naupaka, FloraKind.TreeHeliotrope, FloraKind.TropicalAlmond, FloraKind.BeachMahogany };

    [TearDown]
    public void AsItWas() => CutLeaves.On = false;

    static ForestShapes.Shape With(bool cut, Func<ForestShapes.Shape> make)
    {
        CutLeaves.On = cut;
        var s = make();
        CutLeaves.On = false;
        return s;
    }

    static (float wide, float high) Size(ForestShapes.Shape s) => (s.verts.Max(v => Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.z))), s.verts.Max(v => v.y));

    static void Whole(ForestShapes.Shape s, string said)
    {
        Assert.IsTrue(s.Cut, said);
        Assert.AreEqual(s.verts.Count, s.cut.Count, said);
        Assert.AreEqual(s.verts.Count, s.sway.Count, said);
        Assert.AreEqual(s.verts.Count, s.normals.Count, said);
        Assert.IsTrue(s.normals.All(n => n.magnitude > 0.3f), said);
        Assert.Less(s.tris.Max(), s.verts.Count, said);
        for (int i = 0; i < s.tris.Count; i++) Assert.AreEqual(i >= s.CutFrom, s.cut[s.tris[i]] != Vector2.zero, said);
        Assert.Greater(s.tris.Count, s.CutFrom, said);
        Assert.AreEqual(s.verts.Count, s.Second().Count, said);
    }

    [Test]
    public void EachIsThePlantItWasInNoMoreTriangles([ValueSource(nameof(Cut))] IslandPlant kind, [Values] IslandPlantShapes.Level level)
    {
        for (int shape = 0; shape < IslandPlantShapes.ShapesOf(kind); shape++)
        {
            string said = $"{kind} {shape} {level}";
            int own = shape;
            var was = With(false, () => IslandPlantShapes.Make(kind, own, level));
            bool afar = false;
            var now = With(true, () =>
            {
                afar = level == IslandPlantShapes.Level.Far && PlantAfarKept.Has($"own {kind} {own} 2", out _);
                return IslandPlantShapes.Make(kind, own, level);
            });
            Assert.IsFalse(was.Cut, said);
            if (now.Cut) Whole(now, said);
            else Assert.AreEqual(IslandPlantShapes.Level.Far, level, said);
            CollectionAssert.AreEqual(now.verts, With(true, () => IslandPlantShapes.Make(kind, own, level)).verts, said);
            var (a, b) = (Size(was), Size(now));
            TestContext.Out?.WriteLine($"{said}: {was.Tris} triangles, now {now.Tris}; {a.wide:0.0} wide {a.high:0.0} high, now {b.wide:0.0} and {b.high:0.0}");
            Assert.LessOrEqual(now.Tris, kind == IslandPlant.Banana ? 260 : Mathf.Max(was.Tris, 60), said);
            bool low = kind is IslandPlant.WoodFern or IslandPlant.HillBush or IslandPlant.Ginger or IslandPlant.Taro or IslandPlant.SpiderLily or IslandPlant.Orchid;
            if (afar)
            {
                var c = Size(With(true, () => IslandPlantShapes.Make(kind, own, IslandPlantShapes.Level.Whole)));
                Assert.That(b.high / c.high, Is.InRange(0.8f, 1.05f), said + ", beside the plant itself");
                Assert.That(b.wide / c.wide, Is.InRange(0.7f, 1.05f), said + ", beside the plant itself");
                continue;
            }
            Assert.That(b.high / a.high, low ? Is.InRange(0.6f, 1.6f) : Is.InRange(0.75f, 1.35f), said);
            Assert.That(b.wide / a.wide, low ? Is.InRange(0.6f, 2f) : Is.InRange(0.65f, 1.45f), said);
            float reach = IslandPlantShapes.ReachOf(kind);
            Assert.IsTrue(now.verts.All(v => Mathf.Abs(v.x) <= reach && Mathf.Abs(v.z) <= reach && v.y <= reach * 2f && v.y >= -reach * 0.5f), said + " out of its bounds");
        }
    }

    [Test]
    public void AGardensOrAShoresPlantFillsTheUnitItsStandGivesIt([ValueSource(nameof(Flora))] FloraKind kind, [Values] bool whole)
    {
        Assert.IsTrue(IslandPlantShapes.Cuts(kind));
        for (int shape = 0; shape < FloraStand.ShapesOf(kind); shape++)
        {
            int own = shape;
            var was = With(false, () => FloraStand.Make(kind, own, whole));
            var now = With(true, () => FloraStand.Make(kind, own, whole));
            string said = $"{kind} {shape} {whole}";
            Assert.IsFalse(was.Cut, said);
            Whole(now, said);
            var (wide, high) = Size(now);
            Assert.AreEqual(0.5f, wide, whole ? 1e-3f : 0.08f, said);
            Assert.AreEqual(1f, high, 1e-3f, said);
            TestContext.Out?.WriteLine($"{said}: {was.Tris} triangles, now {now.Tris}");
            if (whole) Assert.LessOrEqual(now.Tris, was.Tris, said);
            Assert.Less(now.sway.Max(w => w.x), 1f, said);
        }
    }

    [Test]
    public void TheBeachsOwnFillTheirUnitAndLieLow([Values(0, 1, 2, 3)] int which)
    {
        var s = With(true, () => which switch { 0 => IslandPlantShapes.CutGlory(true), 1 => IslandPlantShapes.CutGlory(false), 2 => IslandPlantShapes.CutSeaTuft(), _ => IslandPlantShapes.CutWeed() });
        Whole(s, $"{which}");
        Assert.LessOrEqual(s.Tris, 30);
        Assert.IsTrue(s.verts.All(v => Mathf.Abs(v.x) <= 0.85f && v.y >= -1.6f && v.y <= 2f && v.z >= -0.85f && v.z <= 1.15f));
    }

    [Test]
    public void APalmLeansOnItsOwnSpineUnderACrownOfFeathers([Values(0, 1, 2, 3, 4)] int shape)
    {
        int seed = PalmPlan.Seed(1, shape), was = 0;
        float height = PalmPlan.Height(shape);
        var top = PalmPlan.Spine(seed, height, 1f);
        foreach (var level in new[] { IslandPlantShapes.Level.Whole, IslandPlantShapes.Level.Low, IslandPlantShapes.Level.Far })
        {
            var s = PalmCut.Make(seed, height, level);
            Whole(s, $"{shape} {level}");
            CollectionAssert.AreEqual(s.verts, PalmCut.Make(seed, height, level).verts);
            Assert.AreEqual(s.verts.Count, s.grew.Count);
            if (was > 0) Assert.Less(s.Tris, was);
            was = s.Tris;
            TestContext.Out?.WriteLine($"palm {shape} {level}: {s.Tris} triangles");
            Assert.Less(s.Tris, level == IslandPlantShapes.Level.Whole ? 1600 : level == IslandPlantShapes.Level.Low ? 420 : 120);
            var ways = new HashSet<float>();
            for (int i = 0; i < s.verts.Count; i++)
            {
                if (s.cut[i] == Vector2.zero) continue;
                ways.Add(s.sway[i].z);
                Assert.Less((s.verts[i] - top).magnitude, height * 0.75f + 1f);
                Assert.That(s.Second()[i].z, Is.EqualTo(s.grew[i]));
            }
            Assert.GreaterOrEqual(ways.Count, 9, "each frond moves in its own time");
            Assert.Less(s.verts.Min(v => v.y), 0f, "its foot is in the ground");
        }
    }

    const float PlateFrom = 0.02f, OffTheGround = 1f;

    static IEnumerable<(Vector3 at, float area)> BarePlates(ForestShapes.Shape s)
    {
        var of = Enumerable.Range(0, s.verts.Count).ToArray();
        int Root(int v) { while (of[v] != v) v = of[v] = of[of[v]]; return v; }
        for (int i = 0; i < s.CutFrom; i += 3)
        {
            of[Root(s.tris[i + 1])] = Root(s.tris[i]);
            of[Root(s.tris[i + 2])] = Root(s.tris[i]);
        }
        foreach (var part in Enumerable.Range(0, s.CutFrom / 3).GroupBy(t => Root(s.tris[3 * t])))
        {
            if (part.Count() < 4) continue;
            var faces = part.Select(t => Vector3.Cross(s.verts[s.tris[3 * t + 1]] - s.verts[s.tris[3 * t]], s.verts[s.tris[3 * t + 2]] - s.verts[s.tris[3 * t]]) * 0.5f).ToArray();
            var corners = part.SelectMany(t => new[] { s.verts[s.tris[3 * t]], s.verts[s.tris[3 * t + 1]], s.verts[s.tris[3 * t + 2]] }).ToArray();
            float area = faces.Sum(f => f.magnitude);
            var at = corners.Aggregate(Vector3.zero, (a, b) => a + b) / corners.Length;
            var whole = faces.Aggregate(Vector3.zero, (a, b) => a + b);
            if (area >= PlateFrom && at.y >= OffTheGround && whole.magnitude > 0.9f * area) yield return (at, area);
        }
    }

    [Test]
    public void NoPlantCutFromItsLeavesHasBareFlatPlatesInItsCrown()
    {
        var found = new List<string>();
        void Look(ForestShapes.Shape s, string said)
        {
            if (s == null || !s.Cut) return;
            var plates = BarePlates(s).ToList();
            if (plates.Count > 0) found.Add($"{said}: {plates.Count} plates, the widest {plates.Max(p => p.area):0.000} square metres, {plates[0].at.y:0.0} m up");
        }
        foreach (IslandPlant kind in Enum.GetValues(typeof(IslandPlant)))
            foreach (IslandPlantShapes.Level level in Enum.GetValues(typeof(IslandPlantShapes.Level)))
                for (int shape = 0; shape < IslandPlantShapes.ShapesOf(kind); shape++)
                {
                    int own = shape;
                    Look(With(true, () => IslandPlantShapes.Make(kind, own, level)), $"{kind} {shape} {level}");
                    foreach (LeafSheet sheet in Enum.GetValues(typeof(LeafSheet)))
                        Look(With(true, () => IslandPlantShapes.Leafed(kind, own, level, sheet)), $"{kind} {shape} {level} from {sheet}");
                }
        foreach (var flora in Flora)
            foreach (bool whole in new[] { true, false })
                for (int shape = 0; shape < 3; shape++)
                {
                    int own = shape;
                    Look(With(true, () => IslandPlantShapes.CutFlora(flora, own, whole)), $"{flora} {shape} whole {whole}");
                }
        Assert.IsEmpty(found, string.Join("\n", found));
    }
}
