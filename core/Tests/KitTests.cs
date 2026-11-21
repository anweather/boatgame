// The building kit's looks and themes (B223, KitPalette): the home village's theme is each look as painted, another theme tints every look and keeps it a true colour, wet wood is darker, and below the tide line is wet.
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
}
