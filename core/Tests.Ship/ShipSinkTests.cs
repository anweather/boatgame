// A ship that fills and sinks (B372): 300 m3, 400 m3 and her whole hold poured into her in still water, then two minutes; her place stays a number and within metres of where she filled, and she settles awash or goes down, never thrown.
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class ShipSinkTests
{
    [Test]
    public void AShipFilledToSinkingStaysWhereSheFilledAndHerPlaceStaysANumber()
    {
        var d = BoatDesign.Ship;
        foreach (float m3 in new[] { 300f, 400f, -1f })
        {
            var s = QuickRun.ShipSinks(d, m3);
            TestContext.Out?.WriteLine(s.line);
            Assert.That(float.IsFinite(s.farthest) && float.IsFinite(s.deepest), Is.True, "her place stays a number");
            Assert.That(s.farthest, Is.LessThan(40f), "she stays within metres of where she filled");
            Assert.That(s.fastest, Is.LessThan(15f), "she is never thrown");
        }
    }

    [Test]
    public void KnockedDownTo85DegreesSheRightsHerselfAndTakesLittleWater()
    {
        var r = QuickRun.ShipRights(85f, 60f);
        TestContext.Out?.WriteLine(r.line);
        Assert.That(r.backUnder5, Is.GreaterThan(0f), "she comes back upright");
        Assert.That(r.water, Is.LessThan(0.1f), "under a tenth of her hold taken while she lay over");
    }
}
