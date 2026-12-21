// The waterline's sums (#1506, WaterlinePlan): shown near the surface and while drops run after coming up, a crossing either way and no other, the slope from three heights, the drops fading out.
using NUnit.Framework;

public class WaterlinePlanTests
{
    [Test]
    public void ShownNearTheSurfaceAndWhileTheDropsRun()
    {
        Assert.IsTrue(WaterlinePlan.Shown(0.2f, 99f));
        Assert.IsTrue(WaterlinePlan.Shown(-0.3f, 99f));
        Assert.IsFalse(WaterlinePlan.Shown(2f, 99f));
        Assert.IsFalse(WaterlinePlan.Shown(-2f, WaterlinePlan.DropsFor));
        Assert.IsTrue(WaterlinePlan.Shown(-2f, 0.5f));
    }

    [Test]
    public void CrossedEitherWayOnly()
    {
        Assert.IsTrue(WaterlinePlan.Crossed(0.1f, -0.1f));
        Assert.IsTrue(WaterlinePlan.Crossed(-0.1f, 0.1f));
        Assert.IsFalse(WaterlinePlan.Crossed(0.1f, 0.3f));
        Assert.IsFalse(WaterlinePlan.Crossed(-0.1f, -0.3f));
    }

    [Test]
    public void SlopeFromThreeHeights()
    {
        var slope = WaterlinePlan.Slope(1f, 1.1f, 0.9f);
        Assert.AreEqual(0.2f, slope.x, 1e-5f);
        Assert.AreEqual(-0.2f, slope.y, 1e-5f);
    }

    [Test]
    public void DropsFadeOut()
    {
        Assert.AreEqual(1f, WaterlinePlan.Drops(0f), 1e-6f);
        Assert.AreEqual(0.5f, WaterlinePlan.Drops(WaterlinePlan.DropsFor / 2f), 1e-6f);
        Assert.AreEqual(0f, WaterlinePlan.Drops(5f), 1e-6f);
    }
}
