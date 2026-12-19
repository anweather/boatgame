// The building kit's looks and themes (B223, KitPalette): the home village's theme is each look as painted, another theme tints every look and keeps it a true colour, wet wood is darker, below the tide line is wet, the thatch is laid in courses with a frayed fringe that stirs, and the carved tub is a unit tub hollowed out to a floor above its foot.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitTests
{
    [Test]
    public void HomeIsAsPaintedTheForestDarker()
    {
        var painted = new Color(0.5f, 0.42f, 0.32f, 1f);
        for (int i = 0; i < KitPalette.Looks; i++)
        {
            var look = (KitLook)i;
            Assert.AreEqual(painted, KitPalette.Of(painted, KitTheme.Home, look, false), look.ToString());
            var forest = KitPalette.Of(painted, KitTheme.Forest, look, false);
            Assert.That(forest.r + forest.g + forest.b, Is.LessThanOrEqualTo(painted.r + painted.g + painted.b + 1e-5f), look.ToString());
            Assert.That(forest.r, Is.GreaterThan(0f));
            var wet = KitPalette.Of(painted, KitTheme.Home, look, true);
            Assert.That(wet.r + wet.g + wet.b, Is.LessThan(painted.r + painted.g + painted.b), "wet is darker");
            Assert.AreEqual(painted.a, wet.a);
        }
    }

    [Test, Category("Smoke")]
    public void BelowTheTideLineIsWet()
    {
        Assert.IsTrue(KitPalette.Wet(0f));
        Assert.IsFalse(KitPalette.Wet(1f));
    }

    [TestCase(20)]
    [TestCase(4)]
    public void ThatchIsLayeredWithAFrayedFringe(int sides)
    {
        var s = ThatchShape.Build(sides, 1);
        int moving = s.sway.Count(w => !w.Equals(Vector4.zero));
        float lowest = s.verts.Min(v => v.y);
        TestContext.Out?.WriteLine($"{sides} sides: {s.verts.Count} points, {s.Tris} triangles, {moving} moving in the wind, the fringe to {lowest:0.00} below the eaves");
        Assert.That(moving, Is.GreaterThan(200), "strands that stir");
        Assert.That(lowest, Is.LessThan(-0.03f), "strands hang past the eaves");
        Assert.That(s.Tris, Is.LessThan(6000));
        Assert.AreEqual(s.verts.Count, s.colors.Count);
    }

    [Test]
    public void ALongRoofsStraightSidesAreStrawedInColumnsOfTheirOwn()
    {
        var s = ThatchShape.Long(20, 3);
        int alongSide = s.verts.Count(v => Mathf.Abs(v.x) < ThatchShape.Ridge * 0.8f && v.z > 0.3f && v.y < 0.6f);
        TestContext.Out?.WriteLine($"long roof: {s.verts.Count} points, {s.Tris} triangles, {alongSide} along a straight side");
        Assert.That(alongSide, Is.GreaterThan(200), "columns along the straight side, not one stretched face");
        Assert.That(s.Tris, Is.LessThan(9000));
        Assert.That(s.verts.Max(v => v.x), Is.InRange(1f + ThatchShape.Ridge, 1.3f + ThatchShape.Ridge), "the ends drawn out by the ridge");
    }

    [Test]
    public void TheTubIsHollowedToAFloorAboveItsFoot()
    {
        var s = TubShape.Build(TubShape.Sides);
        float widest = s.verts.Max(v => new Vector2(v.x, v.z).magnitude);
        float low = s.verts.Min(v => v.y), high = s.verts.Max(v => v.y);
        float floor = s.verts.Where(v => new Vector2(v.x, v.z).magnitude < 0.01f).Max(v => v.y);
        TestContext.Out?.WriteLine($"{s.verts.Count} points, {s.tris.Count / 3} triangles, {widest:0.00} across at most, {low:0.00} to {high:0.00} high, the floor at {floor:0.00}");
        Assert.That(widest, Is.LessThanOrEqualTo(0.5f + 1e-5f));
        Assert.AreEqual(-0.5f, low, 1e-5f);
        Assert.AreEqual(0.5f, high, 1e-5f);
        Assert.That(floor, Is.GreaterThan(low + 0.05f), "hollowed, its floor above its foot");
        Assert.AreEqual(s.verts.Count, s.normals.Count);
        Assert.AreEqual(s.verts.Count, s.uvs.Count);
        Assert.That(s.normals.All(n => Mathf.Abs(n.magnitude - 1f) < 1e-3f));
    }
}
