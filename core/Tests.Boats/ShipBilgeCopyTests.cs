// The water in the ship as a second player's copy shows it (B330): only the water aboard is sent, so the copy works out its surface from that and her own heel and trim, and the sheet lies on her lower deck as the host's does, never at her middle over her main deck.
using NUnit.Framework;
using UnityEngine;

public class ShipBilgeCopyTests
{
    static float SheetHeight(Bilge b, Quaternion turned) => (turned * b.SurfacePoint).y;

    static Bilge Filled(float water, Quaternion turned, bool shown)
    {
        var ship = new CoreBoat(BoatDesign.Ship, new OpenSea(new SeaWaves()), Vector3.zero);
        var b = ship.step.Bilge;
        if (shown) b.Show(water);
        else b.Pour(water);
        b.Still(new Quaternion(-turned.x, -turned.y, -turned.z, turned.w) * Vector3.down);
        return b;
    }

    [Test]
    public void TheCopysSheetLiesOnHerLowerDeckAsTheHostsDoes()
    {
        foreach (float heel in new[] { 0f, 15f })
        {
            var turned = Quaternion.Euler(0f, 0f, heel);
            var host = Filled(20f, turned, false);
            var copy = Filled(20f, turned, true);
            float h = SheetHeight(host, turned), c = SheetHeight(copy, turned);
            TestContext.Out?.WriteLine($"heeled {heel:0} degrees, 20 m3 in her: the host's sheet {h:0.000} m, the copy's {c:0.000} m, her lower deck {ShipPlan.LowerDeck:0.00} m, her main deck {ShipPlan.MainDeck:0.00} m");
            Assert.AreEqual(h, c, 0.05f, $"heeled {heel}");
            Assert.Greater(c, ShipPlan.LowerDeck - 1.5f, $"heeled {heel}: not under her lower deck");
            Assert.Less(c, ShipPlan.MainDeck - 0.5f, $"heeled {heel}: well under her main deck");
        }
    }

    [Test]
    public void UprightTheSheetStandsAsDeepAsTheWaterOverHerLowerDeck()
    {
        var b = Filled(20f, Quaternion.identity, true);
        Assert.AreEqual(b.FloorY + 20f / (b.FloorWidth * b.FloorLength), b.SurfacePoint.y, 1e-3f);
    }
}
