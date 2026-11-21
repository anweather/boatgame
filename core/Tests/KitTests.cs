// The building kit's looks and themes (B223, KitPalette): the home village's theme is each look as painted, another theme tints every look and keeps it a true colour, wet wood is darker, below the tide line is wet, and the thatch is laid in courses with a frayed fringe that stirs.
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

    [Test]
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
}
