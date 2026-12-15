using NUnit.Framework;
using UnityEngine;

// A fire's colour from its heat (X36): red and dim at its edge, past white at its core, never darker as it grows hotter.
public class FireHeatTests
{
    [Test]
    public void TheEdgeIsADimRed()
    {
        var edge = FireHeat.Seen(0f);
        Assert.That(edge.r, Is.LessThan(0.3f));
        Assert.That(edge.g, Is.LessThan(edge.r * 0.35f));
        Assert.That(edge.b, Is.EqualTo(0f));
    }

    [Test]
    public void TheCoreIsPastWhiteInEveryColour()
    {
        var core = FireHeat.Seen(1f);
        Assert.That(core.r, Is.GreaterThan(2f));
        Assert.That(core.g, Is.GreaterThan(1.5f));
        Assert.That(core.b, Is.GreaterThan(1f));
    }

    [Test]
    public void HotterIsNeverDarkerNorRedder()
    {
        var ramp = FireHeat.Ramp();
        for (int i = 1; i < ramp.Length; i++)
        {
            float was = ramp[i - 1].r + ramp[i - 1].g + ramp[i - 1].b, now = ramp[i].r + ramp[i].g + ramp[i].b;
            Assert.That(now, Is.GreaterThanOrEqualTo(was), $"texel {i}");
            Assert.That(ramp[i].g / ramp[i].r, Is.GreaterThanOrEqualTo(ramp[i - 1].g / ramp[i - 1].r - 1e-4f), $"texel {i}");
        }
    }

    [Test]
    public void WhiteHotIsAtWhiteAt()
    {
        Assert.That(FireHeat.Bright(FireHeat.WhiteAt), Is.EqualTo(1f).Within(1e-5f));
    }
}
