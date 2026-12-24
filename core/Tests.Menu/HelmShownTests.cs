// What the marks say of the steering oar and of the oars out of sight (HelmShown).
using NUnit.Framework;
using UnityEngine;

public class HelmShownTests
{
    [Test]
    public void TheKnobStandsInTheMiddleWithTheOarAndAtTheEndsWhenItIsHardOver()
    {
        Assert.AreEqual(0f, HelmShown.Over(0f, 35f));
        Assert.AreEqual(-1f, HelmShown.Over(-35f, 35f));
        Assert.AreEqual(1f, HelmShown.Over(50f, 35f));
    }

    [Test]
    public void AnOarOutOfSightIsShownAtTheEdgeOfThePictureOnItsOwnSide()
    {
        const float wide = 1600f, high = 900f, rim = high * HelmShown.Rim;
        Assert.AreEqual(new Vector2(800f, 450f), HelmShown.Kept(new Vector3(800f, 450f, 2f), wide, high));
        Assert.AreEqual(new Vector2(rim, 450f), HelmShown.Kept(new Vector3(-300f, 450f, 2f), wide, high));
        Assert.AreEqual(new Vector2(800f, high - rim), HelmShown.Kept(new Vector3(800f, -500f, 2f), wide, high));
        Assert.AreEqual(wide - rim, HelmShown.Kept(new Vector3(200f, 450f, -1f), wide, high).x, "what lies behind is mirrored on the picture");
    }
}
