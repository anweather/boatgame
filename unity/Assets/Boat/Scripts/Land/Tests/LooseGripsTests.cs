// Where a hand goes on a loose thing it carries (B217, LooseGrips): every kind of loose thing has a place for the hand (a new kind with none fails here), a hand takes a bar on its surface at the point nearest to where it reaches from, at the bar's ends no further than its end, and a hand already within a thing stays where it is.
using NUnit.Framework;
using UnityEngine;

public class LooseGripsTests
{
    [Test]
    public void EveryLooseThingHasAPlaceForTheHand()
    {
        foreach (LooseKind k in System.Enum.GetValues(typeof(LooseKind)))
            Assert.DoesNotThrow(() => LooseGrips.Axis(k), k.ToString());
    }

    [Test]
    public void AHandTakesABarOnItsSurfaceNearestToWhereItReachesFrom()
    {
        var on = LooseGrips.Hand(Vector3.zero, Vector3.right, 4f, 0.2f, new Vector3(0.5f, -1f, 0f));
        Assert.AreEqual(0.5f, on.x, 1e-5f);
        Assert.AreEqual(-0.2f, on.y, 1e-5f);
        Assert.AreEqual(0f, on.z, 1e-5f);
    }

    [Test]
    public void PastABarsEndAHandTakesItsEnd()
    {
        var on = LooseGrips.Hand(Vector3.zero, Vector3.forward, 1f, 0.1f, new Vector3(0f, 0f, 3f));
        Assert.AreEqual(0.6f, on.z, 1e-5f);
    }

    [Test, Category("Smoke")]
    public void AHandWithinAThingStaysWhereItIs()
    {
        var from = new Vector3(0.05f, 0.05f, 0.2f);
        Assert.AreEqual(from, LooseGrips.Hand(Vector3.zero, Vector3.forward, 1f, 0.1f, from));
    }

    [Test]
    public void ItReachesFromLowInFrontOfTheShoulder()
    {
        var from = LooseGrips.From(new Vector3(0.2f, 1.4f, 0f), Quaternion.Euler(0f, 90f, 0f));
        Assert.Less(from.y, 1.4f);
        Assert.Greater(from.x, 0.2f);
    }
}
