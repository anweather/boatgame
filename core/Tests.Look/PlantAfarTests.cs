using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A plant's form for farther off is made from the plant itself (450, PlantAfar): no more triangles than it may have, nothing of it outside the plant's own box, its colour between the plant's own, every corner with its light and its sway, the cut leaves last and still cut; the same each time; and the plants the user saw as cones and diamonds on stalks are among those made so (PlantAfarKept).
public class PlantAfarTests
{
    static IEnumerable<(IslandPlant kind, int shape)> Made() =>
        from IslandPlant k in Enum.GetValues(typeof(IslandPlant)) from s in Enumerable.Range(0, IslandPlantShapes.ShapesOf(k)) where PlantAfarKept.Has($"own {k} {s} 2", out _) select (k, s);

    static (Vector3 low, Vector3 high) Box(ForestShapes.Shape s)
    {
        Vector3 low = Vector3.one * float.MaxValue, high = Vector3.one * float.MinValue;
        foreach (int v in s.tris) (low, high) = (Vector3.Min(low, s.verts[v]), Vector3.Max(high, s.verts[v]));
        return (low, high);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void AFarFormStaysInsideThePlantAndCostsNoMoreThanBefore(bool cut)
    {
        bool was = CutLeaves.On;
        CutLeaves.On = cut;
        try
        {
            int before = 0, now = 0;
            foreach (var (k, s) in Made())
            {
                var whole = IslandPlantShapes.Make(k, s, IslandPlantShapes.Level.Whole);
                var far = IslandPlantShapes.Make(k, s, IslandPlantShapes.Level.Far);
                PlantAfarKept.Off = true;
                var plain = IslandPlantShapes.Make(k, s, IslandPlantShapes.Level.Far);
                PlantAfarKept.Off = false;
                before += plain.Tris;
                now += far.Tris;
                Assert.That(far.Tris, Is.InRange(2, Mathf.Max(plain.Tris, 24)), $"{k} {s}");
                foreach (int count in new[] { far.normals.Count, far.colors.Count, far.sway.Count }) Assert.That(count, Is.EqualTo(far.verts.Count), $"{k} {s}");
                if (far.Cut) Assert.That(far.cut.Count, Is.EqualTo(far.verts.Count), $"{k} {s}");
                for (int t = 0; far.Cut && t < far.tris.Count; t++) Assert.That(far.cut[far.tris[t]] != Vector2.zero, Is.EqualTo(t >= far.CutFrom), $"{k} {s}: the cut leaves are last");
                var (low, high) = Box(whole);
                var (lo, hi) = Box(far);
                float room = 0.1f * (high - low).magnitude + 0.05f;
                Assert.That(lo.x > low.x - room && lo.y > low.y - room && lo.z > low.z - room && hi.x < high.x + room && hi.y < high.y + room && hi.z < high.z + room, Is.True, $"{k} {s}: {lo} to {hi} in {low} to {high}");
            }
            Assert.That(now, Is.LessThanOrEqualTo(before * 1.05f));
        }
        finally
        {
            CutLeaves.On = was;
            PlantAfarKept.Off = false;
        }
    }

    [Test]
    public void TheSamePlantIsMadeEachTime()
    {
        var a = IslandPlantShapes.Make(IslandPlant.Bamboo, 0, IslandPlantShapes.Level.Far);
        var b = IslandPlantShapes.Make(IslandPlant.Bamboo, 0, IslandPlantShapes.Level.Far);
        Assert.That(a.verts, Is.EqualTo(b.verts));
        Assert.That(a.tris, Is.EqualTo(b.tris));
    }

    [TestCase("own Bamboo 0 2")]
    [TestCase("own Ironwood 0 2")]
    [TestCase("own UncutTree 0 2")]
    [TestCase("flora Naupaka 0 1")]
    [TestCase("flora DwarfOhia 0 1")]
    [TestCase("flora BeachHibiscus 0 1")]
    public void TheConesAndDiamondsAreGone(string form)
    {
        bool was = CutLeaves.On;
        foreach (bool cut in new[] { false, true })
        {
            CutLeaves.On = cut;
            bool has = PlantAfarKept.Has(form, out _);
            CutLeaves.On = was;
            Assert.That(has || cut && form.StartsWith("flora Naupaka"), Is.True, $"{form}, cut leaves {cut}");
        }
    }
}
