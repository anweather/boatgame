using NUnit.Framework;
using UnityEngine;

// The palms' shadows (B401): a palm within PalmStand.ShadowReach of the eye casts one and a palm past it none, and that reach is past the near shadows' own distance with room for a tall palm's long shadow in it.
public class PalmShadowTests
{
    [Test]
    public void APalmNearTheEyeShadesAndAFarOneDoesNot()
    {
        Assert.IsTrue(PalmStand.Shades(0f));
        Assert.IsTrue(PalmStand.Shades(PalmStand.ShadowReach - 1f));
        Assert.IsFalse(PalmStand.Shades(PalmStand.ShadowReach + 1f));
        Assert.IsFalse(PalmStand.Shades(TreeLevels.PalmWholeTo));
    }

    [Test]
    public void TheShadingReachIsPastTheNearShadows()
    {
        const float NearShadows = 50f, TallPalm = 25f;
        Assert.That(PalmStand.ShadowReach, Is.GreaterThanOrEqualTo(NearShadows + TallPalm));
        Assert.That(PalmStand.ShadowReach, Is.LessThan(PalmStand.ShadeNear));
    }
}
