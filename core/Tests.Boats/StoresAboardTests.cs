using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The ship's stores and gear (C178, StoresAboard): inside her planking, standing on a deck, and on her rigging where a line meets wood.
public class StoresAboardTests
{
    static readonly ShipParts.Kind[] Stores = { ShipParts.Kind.Chest, ShipParts.Kind.Cask, ShipParts.Kind.Hoop, ShipParts.Kind.Table, ShipParts.Kind.Bench, ShipParts.Kind.Coil, ShipParts.Kind.Sack, ShipParts.Kind.Hammock, ShipParts.Kind.Strap };

    [Test]
    public void EveryStoreLiesInsideHerPlanking()
    {
        var stores = StoresAboard.Parts().Where(p => Stores.Contains(p.kind)).ToList();
        Assert.That(stores.Count, Is.GreaterThan(100));
        foreach (var p in stores)
        {
            float reach = 0f;
            foreach (var c in Corners(p)) reach = Mathf.Max(reach, Mathf.Abs(c.x) - ShipPlan.Inside(c.z, c.y));
            Assert.That(reach, Is.LessThan(0.02f), $"{p.owner}'s {p.kind} at {p.at} through her side");
        }
    }

    [Test]
    public void TheCabinTheSternRoomAndTheLowerDeckAreFurnished()
    {
        var stores = StoresAboard.Parts();
        int In(ShipPlan.Room r, ShipParts.Kind k) => stores.Count(p => p.kind == k && p.at.z > r.aft && p.at.z < r.fore && p.at.y > r.floor && p.at.y < r.floor + 2f);
        Assert.That(In(ShipPlan.Cabin, ShipParts.Kind.Chest), Is.GreaterThan(0), "a chest in the cabin");
        Assert.That(In(ShipPlan.Cabin, ShipParts.Kind.Table), Is.GreaterThan(0), "a table in the cabin");
        Assert.That(In(ShipPlan.SternRoom, ShipParts.Kind.Table), Is.GreaterThan(0), "a table in the stern room");
        Assert.That(In(ShipPlan.LowerDeckRoom, ShipParts.Kind.Cask), Is.GreaterThan(4), "casks on the lower deck");
        Assert.That(In(ShipPlan.LowerDeckRoom, ShipParts.Kind.Coil), Is.GreaterThan(0), "rope on the lower deck");
        Assert.That(stores.Count(p => p.kind == ShipParts.Kind.Hammock), Is.GreaterThan(0), "hammocks hung");
    }

    [Test]
    public void EachLaddersFootHasDeadeyesAndEachYardarmABlock()
    {
        var stores = StoresAboard.Parts();
        Assert.AreEqual(ShipPlan.Ladders.Length * 4, stores.Count(p => p.kind == ShipParts.Kind.Deadeye));
        int yards = ShipPlan.Masts.Sum(m => m.yards.Length);
        Assert.AreEqual(yards * 2, stores.Count(p => p.kind == ShipParts.Kind.Block && p.look == KitLook.Sealed));
    }

    static Vector3[] Corners(ShipParts.Part p)
    {
        var c = new Vector3[8];
        for (int i = 0; i < 8; i++)
            c[i] = p.at + p.turn * Vector3.Scale(p.size * 0.5f, new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f));
        return c;
    }
}
