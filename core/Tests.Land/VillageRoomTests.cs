// A long house's room (VillageHomes, VillageRoom): its box is turned with the house, as wide across the door as its halfWide and as deep toward the door as its halfDeep, from a little under the floor to its peak; its reach holds every corner.
using NUnit.Framework;
using UnityEngine;

public class VillageRoomTests
{
    static VillageRoom Room(float turn) => new() { floor = new Vector3(40f, 3f, -12f), turn = turn, halfWide = 3f, halfDeep = 1.5f, high = 3.2f, wall = 2f };

    static Vector3 Across(float turn) => Quaternion.Euler(0f, turn, 0f) * Vector3.right;

    static Vector3 Front(float turn) => Quaternion.Euler(0f, turn, 0f) * Vector3.forward;

    [Test]
    public void ItsWidthLiesAcrossTheDoorAndItsDepthTowardIt()
    {
        foreach (float turn in new[] { 0f, 35f, 90f, 200f, -70f })
        {
            var r = Room(turn);
            var up = Vector3.up * 1f;
            Assert.IsTrue(r.Inside(r.floor + up + Across(turn) * 2.9f), $"turned {turn}: near the side wall, inside");
            Assert.IsTrue(r.Inside(r.floor + up - Across(turn) * 2.9f), $"turned {turn}: near the other side wall, inside");
            Assert.IsFalse(r.Inside(r.floor + up + Across(turn) * 3.1f), $"turned {turn}: past the side wall");
            Assert.IsTrue(r.Inside(r.floor + up + Front(turn) * 1.4f), $"turned {turn}: just in from the door");
            Assert.IsFalse(r.Inside(r.floor + up + Front(turn) * 2.5f), $"turned {turn}: out of the door");
            Assert.IsFalse(r.Inside(r.floor + up - Front(turn) * 2.5f), $"turned {turn}: through the back wall");
        }
    }

    [Test]
    public void ItsLocalPlaceIsAcrossAndTowardTheDoor()
    {
        var r = Room(57f);
        var p = r.floor + Across(57f) * 1.2f + Front(57f) * -0.7f + Vector3.up * 0.4f;
        var l = r.Local(p);
        Assert.AreEqual(1.2f, l.x, 1e-4f);
        Assert.AreEqual(0.4f, l.y, 1e-4f);
        Assert.AreEqual(-0.7f, l.z, 1e-4f);
    }

    [Test]
    public void ItRunsFromJustUnderTheFloorToThePeak()
    {
        var r = Room(0f);
        Assert.IsTrue(r.Inside(r.floor + Vector3.down * 0.2f), "a foot a little under the floor is in");
        Assert.IsFalse(r.Inside(r.floor + Vector3.down * 0.5f), "under the floor is out");
        Assert.IsTrue(r.Inside(r.floor + Vector3.up * 3.1f));
        Assert.IsFalse(r.Inside(r.floor + Vector3.up * 3.3f), "over the peak is out");
    }

    [Test]
    public void ItsReachHoldsEveryCorner()
    {
        var r = Room(123f);
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                var corner = r.floor + Across(123f) * (sx * r.halfWide) + Front(123f) * (sz * r.halfDeep);
                Assert.Less((corner - r.floor).magnitude, r.Reach);
            }
    }

    [Test]
    public void AHearthsCoalsDieDownThroughTheMorningAndStayBankedTillDusk()
    {
        Assert.AreEqual(1f, VillageLights.Embers(22f, true));
        float before = 1f;
        for (float hour = 6.5f; hour < 17.5f; hour += 0.5f)
        {
            float now = VillageLights.Embers(hour, false);
            Assert.LessOrEqual(now, before);
            before = now;
        }
        Assert.AreEqual(VillageLights.CoalsBanked, before, 1e-4f);
        Assert.AreEqual(1f, VillageLights.Embers(12f, true), "lit in the fog");
    }
}
