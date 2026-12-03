// The ship's oars as they are seen (B349, ShipOars): at the drive's middle each blade at the plan's place, forward at the catch and aft at the finish, backed the other way, in the water through the drive, over the sea in the recovery and with nobody rowing, held still in the water on a side held, every oar of a side together, a place on her lower deck beside each for a figure, and moored with nobody at them shipped in a rack inside her lower deck (T116).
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

    [Test]
    public void ShippedWithNobodyAtTheOarsAndNobodyRowingAWhileMooredOrUnderSail()
    {
        Assert.IsTrue(ShipOars.Shipped(false, false, float.PositiveInfinity), "moored or under sail, never rowed");
        Assert.IsTrue(ShipOars.Shipped(false, false, ShipOars.ShipAfter), "under sail, the rowing stopped a while ago");
        Assert.IsFalse(ShipOars.Shipped(false, false, ShipOars.ShipAfter * 0.5f), "between strokes or just stopped: still out");
        Assert.IsFalse(ShipOars.Shipped(true, false, float.PositiveInfinity), "the station taken");
        Assert.IsFalse(ShipOars.Shipped(false, true, 0f), "rowed");
    }

    [Test]
    public void TheRackIsWorkedOutOnceAndEachFrameReadsItBack()
    {
        for (int i = 0; i < ShipOars.Count; i++) ShipOars.ShippedAt(i);
        int worked = ShipOars.RackWorkedOut;
        for (int frame = 0; frame < 100; frame++)
            for (int i = 0; i < ShipOars.Count; i++) Assert.AreEqual(ShipOars.RackPlace(i), ShipOars.ShippedAt(i), $"oar {i}");
        Assert.AreEqual(worked + 100 * ShipOars.Count, ShipOars.RackWorkedOut, "each frame's 24 racked oars read back, never worked out again");
    }

    [Test]
    public void ShippedEveryOarLiesInsideHerLowerDeckClearOfEveryOther()
    {
        var room = ShipPlan.LowerDeckRoom;
        for (int i = 0; i < ShipOars.Count; i++)
        {
            var at = ShipOars.ShippedAt(i);
            var along = ShipOars.ShippedPose(i) * Vector3.forward;
            Assert.That(Mathf.Sign(at.x), Is.EqualTo(Mathf.Sign(ShipOars.Ports[i].x)), $"oar {i} racked on its own side");
            for (float s = -ShipPlan.OarInboard; s <= ShipOars.Tip + 1e-3f; s += 0.05f)
            {
                var p = at + along * s;
                float half = s > ShipOars.Outboard - ShipOars.BladeLong * 0.5f ? ShipOars.BladeWide * 0.5f : ShipOars.Loom * 0.5f;
                Assert.That(p.z, Is.InRange(room.aft, room.fore), $"oar {i} between the lower deck's walls at {s:0.00}");
                Assert.Greater(p.y - half, room.floor, $"oar {i} above the lower deck at {s:0.00}");
                Assert.Less(p.y + half, room.ceiling, $"oar {i} under the main deck at {s:0.00}");
                foreach (float y in new[] { p.y - half, p.y + half })
                    Assert.Less(Mathf.Abs(p.x) + ShipOars.Loom * 0.5f, ShipPlan.Inside(p.z, y), $"oar {i} inside her wall at {s:0.00}");
            }
            for (int j = 0; j < i; j++)
            {
                if (ShipOars.Starboard(i) != ShipOars.Starboard(j)) continue;
                float apart = Mathf.Abs(ShipOars.RackHigh(i) - ShipOars.RackHigh(j));
                Assert.Greater(apart, ShipOars.Loom, $"oars {i} and {j} apart in the rack");
                if (ShipOars.BladeForwardInRack(i) == ShipOars.BladeForwardInRack(j)) Assert.Greater(apart, ShipOars.BladeWide, $"blades {i} and {j} apart in the rack");
            }
        }
    }
}
