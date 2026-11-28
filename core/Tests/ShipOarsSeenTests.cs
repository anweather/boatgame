// The ship's oars as they are seen (B349, ShipOars): at the drive's middle each blade at the plan's place, forward at the catch and aft at the finish, backed the other way, in the water through the drive, over the sea in the recovery and with nobody rowing, held still in the water on a side held, every oar of a side together, and a place on her lower deck beside each for a figure.
using NUnit.Framework;
using UnityEngine;

public class ShipOarsSeenTests
{
    [Test]
    public void AtTheDrivesMiddleEveryBladeIsWhereThePlanPullsIt()
    {
        for (int i = 0; i < ShipOars.Count; i++)
            Assert.That((ShipOars.BladeAt(i, Oars.Drive * 0.5f, 1f, true) - ShipOars.Blades[i]).magnitude, Is.LessThan(1e-3f), $"oar {i}");
    }

    [Test]
    public void PulledTheBladesGoForwardToTheCatchAndAftThroughTheWaterAndBackedTheOtherWay()
    {
        for (int i = 0; i < ShipOars.Count; i++)
        {
            float rest = ShipOars.Blades[i].z;
            Assert.Greater(ShipOars.BladeAt(i, 0f, 1f, true).z, rest + 1f, $"oar {i} pulled: forward at the catch");
            Assert.Less(ShipOars.BladeAt(i, Oars.Drive - 0.001f, 1f, true).z, rest - 1f, $"oar {i} pulled: aft at the finish");
            Assert.Less(ShipOars.BladeAt(i, 0f, -1f, true).z, rest - 1f, $"oar {i} backed: aft at the catch");
            Assert.Greater(ShipOars.BladeAt(i, Oars.Drive - 0.001f, -1f, true).z, rest + 1f, $"oar {i} backed: forward at the finish");
            for (float t = 0.02f; t < Oars.Drive; t += 0.04f)
                Assert.Less(ShipOars.BladeAt(i, t, 1f, true).y, ShipPlan.Waterline, $"oar {i} in the water in the drive at {t:0.00}");
            Assert.Greater(ShipOars.BladeAt(i, 0.75f, 1f, true).y, ShipPlan.Waterline + 0.1f, $"oar {i} over the sea in the recovery");
            Assert.Greater(ShipOars.BladeAt(i, 0f, 0f, false).y, ShipPlan.Waterline + 0.1f, $"oar {i} lifted clear with nobody rowing");
            Assert.That((ShipOars.BladeAt(i, 0.3f, 0f, true) - ShipOars.Blades[i]).magnitude, Is.LessThan(1e-3f), $"oar {i} held: still in the water");
            Assert.Greater(Mathf.Abs(ShipOars.BladeAt(i, 0f, 1f, true).x), HullPlan.HalfWidth(BoatDesign.Ship, ShipOars.Ports[i].z) + 1f, $"oar {i}'s blade clear of her side at the catch");
        }
    }

    [Test]
    public void EveryOarOfASideMovesTogether()
    {
        foreach (float t in new[] { 0f, 0.2f, 0.45f, 0.7f, 0.9f })
            for (int i = 2; i < ShipOars.Count; i++)
            {
                var a = ShipOars.Along(i, t, 1f, true);
                var b = ShipOars.Along(i % 2, t, 1f, true);
                Assert.That((a - b).magnitude, Is.LessThan(0.02f), $"oar {i} with oar {i % 2} at {t}");
            }
    }

    [Test]
    public void BesideEveryOarIsAPlaceOnHerLowerDeckForAFigure()
    {
        for (int i = 0; i < ShipOars.Count; i++)
        {
            var at = ShipOars.FigureAt(i);
            Assert.IsTrue(ShipWalk.SurfaceAt(at, out float y), $"oar {i}'s place stands on a floor");
            Assert.That(y, Is.EqualTo(ShipPlan.LowerDeck).Within(0.01f), $"oar {i}'s place on her lower deck");
            Assert.That(Mathf.Sign(at.x), Is.EqualTo(Mathf.Sign(ShipOars.Ports[i].x)), $"oar {i}'s place on its own side");
        }
    }
}
