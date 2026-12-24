// The waterline's sums (#1506, WaterlinePlan): shown near the surface and while drops run after coming up, a crossing either way and no other, the slope from three heights, the drops fading out.
using NUnit.Framework;
using UnityEngine;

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

    [Test]
    public void DryAboardASwellStandingOverTheEyeOutsideHerPlanksShowsNoWaterAndThrowsNoSplash()
    {
        static (int splashes, int shown) Lying(bool dry)
        {
            int splashes = 0, shown = 0;
            float was = WaterlinePlan.Depth(-1f, dry);
            for (int i = 0; i < 60 * 60; i++)
            {
                float now = WaterlinePlan.Depth(-0.6f + 0.9f * Mathf.Sin(i / 60f * 2f * Mathf.PI / 8f), dry);
                if (WaterlinePlan.Crossed(was, now)) splashes++;
                if (WaterlinePlan.Shown(now, WaterlinePlan.DropsFor)) shown++;
                was = now;
            }
            return (splashes, shown);
        }
        Assert.Greater(Lying(false).splashes, 10, "a swimmer's eye in the same swell goes under and comes up");
        Assert.AreEqual((0, 0), Lying(true));
    }

    [Test]
    public void ClimbingAboardOutOfTheWaterStillSplashesOnceAndTheDropsStillRunDown()
    {
        float under = WaterlinePlan.Depth(0.4f, false), aboard = WaterlinePlan.Depth(0.4f, true);
        Assert.IsTrue(WaterlinePlan.Crossed(under, aboard));
        Assert.IsFalse(WaterlinePlan.Crossed(aboard, WaterlinePlan.Depth(-0.4f, true)));
        Assert.IsTrue(WaterlinePlan.Shown(aboard, 0.5f));
    }
}
